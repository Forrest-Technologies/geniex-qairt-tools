# Round 5: resident expert store

Round 5 keeps as many routed experts as fit in RAM permanently resident and routes each token only among resident experts. Decoding never waits for the SSD. The result is a steadier token rate and much better output quality at the same or higher speed than Round 4.

It does not reach 50 tok/s. The best measured rate is 16.9 tok/s pooled with two experts (17.8 for the fastest single reply) and 15.7 with three. The section "Why not 50" explains the limit.

## Launchers

| Launch | Experts per token | Speed, six prompts | Perplexity (lower is better) |
| --- | ---: | ---: | ---: |
| `run5.py --chat --experts 2` | 2 | 16.92 tok/s | 8.33 |
| **`run5.py --chat`** (recommended) | 3 | 15.69 tok/s | 6.96 |
| `run5.py --chat --experts 4` | 4 | 14.67 tok/s | 6.64 |
| Round 4 Vector, for comparison (see `../history`) | 2 | 15.35 tok/s | 12.66 |

All three start `round5\bin\llama-server.exe` on 127.0.0.1:18419.

~~~powershell
py -3.13-arm64 round5\run5.py --chat                # three experts per token
py -3.13-arm64 round5\run5.py --serve --experts 2   # API server only, model ds41-1214-openuncensored-iq1s-round5-k2
py -3.13-arm64 round5\run5.py --test                # one question with timings
~~~

Requirements and behaviour:

* Start-up takes 15 to 20 seconds: the dense weights are packed to Q4 and about 24 GB of experts are read into RAM.
* It wants about 34 GB of free RAM for the full store (24 GB of experts, 4.7 GB of packed dense weights, 5 GB left free). With less, the engine shrinks the store by itself. Speed stays the same and quality drops, because fewer of the experts the router asks for are resident. Below about 14 GB free the launcher refuses to start.
* The first reply after start-up is slower than later ones.
* Close the chat with /exit so the server releases its memory.

## How it works

The model has 384 experts per layer in 40 layers, about 96.8 GB in total at this quantization. About a fifth fits in RAM. Round 4 read experts from disk on demand and substituted a cached expert when the wanted one was not in the page cache. Its speed therefore depended on what Windows happened to have cached.

Round 5 changes three things:

1. **Warm set from a usage profile.** `experts.profile` counts how often each expert was selected over twelve held-out prompts with exact routing (1,696 tokens). At start the engine loads the most used experts per byte until the store is full (about 4,000 of 15,360).
2. **Resident-only routing.** For each token and layer the router's candidates are walked in score order and the first resident ones within the top 32 are used. The top 20% of experts cover 87% of top-2 selections, so most picks are the true ones.
3. **Background replacement.** When one of the two best experts for a token is absent, loader threads on the six slower cores fetch it and evict the least recently used one, about 8 to 9 loads per token on average. The current token never waits.

Memory is held with a hard working-set minimum instead of VirtualLock. On this Windows build VirtualLock on mapped file pages charges system commit one to one and fails with error 1455.

The batch thread pool, which processes prompts, is now pinned to the twelve prime cores. Unpinned, some of its threads ran on the slower cores and every operation waited for them. Prompt processing went from about 50 ms to about 28 ms per token.

## Measurements

Conditions: 12 threads pinned to the prime cores, one stream, temperature zero, no prompt reuse, tracing off, about 38 GB of RAM free, measured 2026-12-27 after a reboot. Decode rate is (tokens minus 1) divided by decode time, pooled over prompts.

Standard six prompts, two passes in one process:

| Configuration | First pass | Second pass | Pooled |
| --- | ---: | ---: | ---: |
| Round 4 Vector (2 experts, hot 8, margin 0.90) | 13.36 | 18.02 | 15.35 |
| Round 5, 2 experts | 16.61 | 17.27 | 16.92 |
| Round 5, 3 experts | 15.19 | 16.17 | 15.69 |
| Round 5, 4 experts | 14.53 | 14.80 | 14.67 |

Prompts the engine had not seen since boot, one pass. A prompt is only unseen once, so the rows use different prompts from `bench.py`:

| Configuration | Prompts | Pooled |
| --- | --- | ---: |
| Round 4 Vector | 6 to 9 | 14.06 |
| Round 5, 3 experts, final engine | 28 to 33 | 15.85 |
| Round 5, 3 experts, loads capped at 12 per token | 22 to 27 | 15.82 |
| Round 5, 2 experts, loads capped at 12 per token | 6 to 9, after Round 4 ran them | 16.95 |

Read these honestly:

* Round 4's second pass repeats the same prompts, so every expert it needs is already in the Windows page cache. That is its best case, and it is slightly faster than Round 5 with two experts (55.5 against 57.9 ms per token). **Round 5 did not lower the per-token floor of the engine.** It removed the dependence on cache luck and bought quality.
* All of these runs had 36 to 38 GB of RAM free, so Windows kept most recently read experts cached. That flatters Round 4.
* With less free RAM Round 4 falls further. Earlier in this work, with 22 to 27 GB free and tracing on, it measured 9.49 tok/s pooled on the same six prompts while Round 5 with three experts measured 15.04.
* Results files: `results\r5final-*.json` (final engine), `results\r5f-*.json` (runs before the load cap was removed) and the matching `.log` files.

### Quality

Perplexity on `ppl.txt` (about 1,000 tokens of mixed prose and code, context 256, one token per step so routing behaves as in chat). This text was not used for the profile.

| Routing | Perplexity |
| --- | ---: |
| Exact, native 6 experts | 5.56 |
| Exact, 3 experts | 5.81 |
| Round 5, 4 experts | 6.64 |
| Exact, 2 experts | 7.00 |
| Round 5, 3 experts | 6.96 |
| Round 5, 2 experts | 8.33 |
| Round 5, 2 experts, `--static` (earlier build) | 11.64 |
| Round 4 Vector | 12.66 |

Round 5 with three experts matches exact two-expert routing in quality (6.96 against 7.00) and is 13% faster than Round 4 Vector on unseen prompts. It is still well short of exact three-expert routing (5.81), because about a quarter of its picks are substitutes. Output shows occasional spelling slips; that comes from the 1-bit expert quantization and is present in every configuration.

## Why not 50

Each token reads every dense weight once: attention projections, the shared expert and the output layer, about 7.13 billion parameters. At Q4 (4.5 bits per weight) that is 4.0 GB per token. `bw.exe` measures 134.8 GB/s of memory bandwidth across the twelve prime cores, which puts the dense work alone at 30 ms per token, a ceiling of 33 tok/s with free experts and zero overhead. 50 tok/s would need 20 ms.

Where a token goes now, three experts, about 62 ms:

| Part | Time |
| --- | ---: |
| Attention projections | 29 ms |
| Routed experts | 13 ms |
| Shared expert | 7 ms |
| Small operations (norms, adds, routing) | 6 ms |
| Other matrix products | 4 ms |
| Output projection | 3 ms |

The dense path runs at about 78% of the bandwidth limit. A realistic ceiling on this CPU with every remaining trick is 20 to 25 tok/s.

## Tried and rejected in this round

| Idea | Result |
| --- | --- |
| Router look-ahead: predict layer l+3 picks from layer l's router input and preload | Prediction works (top-8 covers 86% of true picks) but the extra reads stall the Engram lookups. 8.4 tok/s. Off by default (`A16_XLOOK_D`). |
| Exact routing with look-ahead preloading | 4.2 tok/s. The SSD cannot keep up. |
| VirtualLock for the store | Charges commit, fails with error 1455. Replaced by touch plus hard working-set minimum. |
| Speculative decoding with the DSpark drafter | 11.0 tok/s as is, 14.2 with `--spec-draft-p-min 0.5`, 17.9 on a code prompt. Break-even overall: a verified extra token still costs about 31 ms because experts are per token. |
| Packing `attn_output_a` to Q4 (`A16_Q4A`) | About 1 ms faster, perplexity 7.00 to 7.15. Not worth it. |
| 3-bit dense weights (simulated, `A16_QSIM=3`) | Perplexity 7.00 to 7.87. Would save about 9 ms but needs a new kernel and the quality cost is high. |
| Scale search for Q4 packing (`A16_QSIM=4`) | Recovers about half of the Q4A loss. Slow to pack. Not enabled. |
| Tiny operations on one thread without barriers (`A16_SERIAL`) | Output bit-identical, speed 14.9 to 16.1 against 16.1. No gain. Off. |
| 18 threads | The six extra compute threads starve the expert loaders: start-up took 288 s. Not usable as is. |
| Capping background loads at 12 per token | No speed benefit on cold prompts (15.82 against 15.85 tok/s), perplexity 8.27 against 6.96. Default is uncapped (`A16_XRATE`). |
| Background loads for more than the two best slots (`A16_XWISH_TOP`) | About 1% better perplexity for 30 to 40% more disk reads. Not enabled. |

What is left with real upside is running the dense projections on the Adreno GPU in parallel with the CPU, if the memory bus has headroom beyond what twelve cores can pull. That is a separate project: the model's custom operations have no GPU implementation.

## Stability note

This machine has logged the same blue screen (bugcheck 0x18B, SECURE_KERNEL_ERROR, first parameter 0x1A) ten times since 2026-10-29, the first well before this work. One occurred during Round 5 benchmarking on 2026-12-27 at 00:20, seconds after a benchmark server holding about 29 GB was shut down. No cause was established. If it recurs when a Round 5 chat closes, lower `--store`.

## Engine switches

Set by `run5.py`; listed for experiments with `bench.py --env K=V`.

| Variable | Default | Meaning |
| --- | --- | --- |
| `A16_XSTORE` | off | Store size in MiB. 256 or more enables Round 5 routing. |
| `A16_XRESERVE` | 5000 | MiB of RAM to leave free when sizing the store. |
| `A16_XPROFILE` | none | Usage profile for the warm set. |
| `A16_XSAVE` | 0 | 1 rewrites the profile every 64 tokens from live counts. |
| `A16_XWANT` | 1 | 0 disables background replacement (`--static`). |
| `A16_XRATE` | 1000 | Cap on background loads per token. |
| `A16_XWISH_TOP` | 2 | Background loads are requested for this many of the best slots. |
| `A16_XINFLIGHT` | 16 | Background loads in flight at once. |
| `A16_SERIAL` | off | Element limit for running tiny operations on one thread. No gain measured. |
| `A16_XLOADERS` | 8 | Loader threads. `A16_XMASK` sets their cores. |
| `A16_HOT_RANK` | none | How deep in the router's ranking a resident substitute may be (32 here). |
| `A16_XLOOK_D`, `A16_XLOOK_K` | 3, 3 | Look-ahead distance and width. `run5.py` sets distance 0 (off). |
| `A16_XLOCK` | 0 | 1 uses VirtualLock (fails on this system). |
| `A16_TRACE` | off | 1 prints per-token timings, 2 adds page-fault counts. Costs speed. |

## Files

* `run5.py`: launcher. `bench.py`: speed harness. `ppl.py`: perplexity harness. `build.cmd`: builds `x2\bin`, which is then copied to `round5\bin`.
* `experts.profile`: int32[40][384] selection counts.
* Engine source changes: `src\ggml\src\ggml-cpu\a16-xstore.h` (new), `ggml-cpu.c`, `ops.cpp`, `src\src\llama-model-loader.cpp`.
* Analysis scripts: `route_stats.py`, `cache_sim.py`, `trace_stats.py`, `time_stats.py`, `detail_b.py`; probes `bw.c`, `lockprobe.c`.

Reproduce:

~~~powershell
$x = '--env','A16_XSTORE=24000','--env','A16_EXPERT_READ=0','--env','A16_XLOOK_D=0','--env','A16_XPROFILE=round5\experts.profile','--hot','32','--margin','0'
py -3.13-arm64 round5\bench.py --label k3 --backend round5/bin --experts 3 --repeat 2 @x
py -3.13-arm64 round5\bench.py --label r4 --backend round4/bin --repeat 2
py -3.13-arm64 round5\ppl.py --label ppl-k3 --backend round5/bin --experts 3 --hot 32 --env A16_XSTORE=24000 --env A16_EXPERT_READ=0 --env A16_XLOOK_D=0 --env A16_XPROFILE=round5\experts.profile
~~~
