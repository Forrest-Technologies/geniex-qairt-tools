# Long prompts and agent sessions

Round 5 was tuned on prompts of a few hundred tokens. Coding agents open with 10,000 to 16,000 tokens of system prompt and tool descriptions. The first real agent run took 577 s to answer one line, and the second never finished. This page records what was wrong, what was fixed and what the engine does now.

All figures: three experts per token, 12 threads on the prime cores, `-b 1024 -ub 256`, a 16,287-token prompt built from source files, measured 2026-12-27.

## What it costs now

Reading the prompt (no cache):

| Tokens read so far | Average speed so far |
| ---: | ---: |
| 1,024 | 59.8 tok/s |
| 2,048 | 56.0 tok/s |
| 4,096 | 49.3 tok/s |
| 6,144 | 44.0 tok/s |
| 10,240 | 35.5 tok/s |
| 12,288 | 32.5 tok/s |
| 16,287 | 27.5 tok/s (593 s in total) |

The cost per token grows linearly with the context already read, about 16.8 ms plus 2.45 ms for every 1,000 tokens of context. Attention over the earlier tokens is the growing part. At 16K the engine reads about 20 new tokens per second.

Micro-batch size matters a great deal, because the tokens of one batch share experts:

| `-ub` | Prompt speed, 3,235-token prompt |
| ---: | ---: |
| 16 | 27.7 tok/s |
| 256 | 50.2 tok/s |
| 512 | 53.3 tok/s |

Generation:

| Context | Attention kernel | Speed |
| ---: | --- | ---: |
| under 1K | paired | 15.7 tok/s |
| 4.5K | paired | 14.5 tok/s |
| 4.5K | keyed | 13.7 and 14.1 tok/s |
| 16.3K | paired | 12.6 tok/s |
| 16.3K | keyed | 13.2 and 13.4 tok/s (11.8 straight after reading the prompt) |

Saved state: 73.7 MB for 16,303 tokens, 35.8 MB for 4,544. Saving takes 40 to 140 ms and restoring 60 to 130 ms.

## Three defects, all fixed in the patch

### 1. The expert store lost track of memory during large batches

Symptom: while reading a 15K-token prompt the server's working set grew from 30 GB to 38.6 GB, free RAM fell to 400 MB, the system paged at 36,000 pages per second, and generation dropped to 6 tok/s.

Two causes:

* Batches of more than 64 tokens do not go through the resident-expert path. They use the stock grouped matrix product, which reads experts straight from the mapped files. The store did not see those reads, so it evicted experts that were in use, and the pages came back as page faults that nothing accounted for. Fix: in `ggml_compute_forward_mul_mat_id`, thread 0 now registers every selected expert with the store before the batch runs (`a16x_wait`).
* The working-set minimum was raised every few tokens to the current working set plus 3 GB and never lowered. Everything the process touched, including pages of the 61.5 GiB lookup table, became unevictable. Fix: the minimum is set once (store plus current working set plus 2 GiB). When the working set passes it, the store drops the lookup table's pages from the working set (`VirtualUnlock` on a mapped view does that) and only then, if free RAM allows, raises the minimum.

After the fix the working set stays between 29.2 and 30.9 GB through a 16K-token prompt, with 5 to 8 GB of RAM free and one trim of 56 ms.

### 2. A restored slot was thrown away when the server ran with an adapter

A router that ejects idle models saves the slot before stopping the server and restores it after the next start. With `--lora`, the first request after a restore logged "clearing cache for lora change. 0 loras -> 1 loras" and read the whole prompt again. The restored slot carried no adapter list, so it never matched the request's. Fix: one line in `tools/server/server-context.cpp` sets the slot's adapter list on restore.

After the fix: restore 16,303 tokens in 0.13 s, and the next request reuses all of them ("cached 16303").

### 3. Attention on long contexts

The paired kernel from Round 4 splits the 64 query heads across threads, and every thread walks the whole key/value cache. The new keyed kernel splits the keys across threads, converts each tile of keys and values to float once, and runs all 64 heads against it with two matrix products. Its output matches the reference to a relative error of 1e-6 (`A16_CHECK=1`).

It is not a clear win. It measured 3% slower at 4.5K tokens of context and about 5% faster at 16K, on single runs. The engine switches to it at 8,192 tokens of context. `A16_KEYED=n` sets the switch point and `A16_KEYED=0` turns it off.

An earlier reading of this problem was wrong and is worth recording: generation at 15K context first measured 168 ms per token, and attention was blamed. Almost all of that was the paging from defect 1.

## Settings that matter for agents

* **Client timeout.** A 16K-token first prompt takes about 10 minutes. A client that gives up after 5 minutes and retries makes the server read the prompt twice. Set 30 minutes.
* **`--cache-ram 2048`.** Agents send small side requests (a title, a summary) with a different system prompt. With one slot and no prompt cache, a side request replaces the cached 16K-token prompt and the next turn reads it all again. Verified with the cache on: main prompt restored, side request, then the main conversation again reused all 16,303 tokens.
* **Save and restore the slot around an idle eject.** With defect 2 fixed this costs 0.13 s instead of 10 minutes.

## Quality on long inputs

Mixed. Asked for two constants defined in a source file inside the prompt, the model got them wrong with 4,500 tokens of context (8080 and 60000 for 18204 and 120000) and right with 16,300 tokens of context, under the same settings. Treat what it says about long inputs as unreliable.
