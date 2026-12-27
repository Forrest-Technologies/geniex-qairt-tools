> History. Notes from round4 as written at the time; superseded by Round 5. Result files and binaries it cites are not in the repository. The small sources of the experiment are next to this file.

# Vector on the ASUS A16

Open **Chat-Vector.cmd** in the parent folder to use the CPU, or **Chat-Vector-Hybrid.cmd** to also put a slice of the final output projection on the Hexagon V81 NPU and Adreno X2-90. Close the current chat with /exit before opening another. The existing Turbo and six-expert Standard launchers remain available.

These profiles use the same custom IQ1_S shards, Q2_K Engram and rank-two OpenUncensored projection as Turbo. They re-quantize eligible dense projections to Q4 in memory. They retain two of six routed experts and favor recent experts. Model quality is approximate. Check important answers, especially code. A short microwave explanation contained a malformed word and a longer sailing answer garbled the name of the maneuver. The six-expert Standard launcher preserves the original routing.

The launchers pin 12 CPU threads and request llama.cpp priority 1 (medium) while the server runs. This can affect other active applications. To use normal priority, omit --medium-priority from the following command. For the API alone, omit --chat and --tokens 512. The endpoint is http://127.0.0.1:18419/v1 and the CPU model alias is ds41-1214-openuncensored-iq1s-turbo-vector.

~~~powershell
py -3.13-arm64 run.py --vector --medium-priority --experts 2 --hot 8 --margin 0.90 --chat --tokens 512
~~~

## Matched decode rates in tokens per second

| Profile | First pass | Reverse pass | Short prompts | Longer prompts | Combined | Peak |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Turbo | 9.15 | 9.22 | 8.87 | 9.35 | 9.18 | 11.52 |
| Vector | 10.36 | 7.56 | 8.28 | 9.07 | 8.78 | 14.16 |
| Vector Hybrid | 8.84 | 10.64 | 8.86 | 10.11 | 9.63 | 13.27 |

Request times include prompt processing and exclude startup. Replies differed in length. Counts include the first token of each reply. Syntax checks only parse the Python examples and do not test behavior.

| Profile | Tokens | Total request time | Capped replies | Python parse failures |
| --- | ---: | ---: | ---: | ---: |
| Turbo | 753 | 103.16 s | 1 | 1 |
| Vector | 716 | 102.78 s | 0 | 0 |
| Vector Hybrid | 716 | 97.11 s | 0 | 0 |

## What changed

* The CPU computes two attention heads together at a single decode position. They share key and value loads and use the ARM half precision multiply with 32-bit accumulation. This targets 64 query heads, one shared key/value head and 512 channels. Unsupported shapes follow the regular path.
* The ARM IQ1_S dot product uses NEON vector sums, scales and signed offsets. A separate microbenchmark compared both routines using 4,096 generated weight rows and the same quantized input. All results were bit-identical. Median time for 10 sweeps dropped from 7.41 to 5.08 ms on this microbenchmark.
* For single tokens the expert kernel splits rows of the two selected matrices directly between workers. It skips the general 384-expert mapping and counter reset. The asynchronous read helper avoids redundant prefetch requests for the last 24 positions.

The median time attributed to flash attention across the layers in two diagnostic runs dropped from 13.83 to 1.66 ms per token. The linear attention projections are separate and still expensive. These traces used different continuations under changing machine load. A reference check against the original per-head attention routine on the first head across 960 layer calls found a maximum relative L2 difference of 0.0421% or less. The check covers one prompt. Changes in floating-point arithmetic and expert history can alter the output.

## Where the time goes

In results/wide4.log, across 223 single-token trace entries, the median attention matrix products took 33.61 ms per token. The routed expert matrix products took 30.25 ms and the final output matrix product took 2.78 ms, each measured separately. The hybrid path splits that final matrix between the CPU, 1,024 rows on Hexagon and 12,288 rows on Adreno. Even removing that entire operation would leave each of the two largest stages above the 20 ms budget for 50 tok/s. These timings describe this implementation on this machine. They do not establish a device speed limit.

The CPU and hybrid launchers both returned the same 51-token factorial answer in their separate startup checks. They measured 9.46 and 12.93 tok/s respectively. These single answers are excluded from the table.

## Test method

One generation stream, greedy decoding, prompt reuse disabled, 160-token limit. All three profiles used the same scheduling priority, weights, packing, expert count and routing options. Each pass used a fresh process per profile and six prompts from the earlier A16 tests. The first pass ran Vector then Turbo. The other pass reversed the profiles and the order of prompt pairs. Vector Hybrid ran both prompt orders after the CPU comparisons. Each hybrid process registered the NPU and GPU and checked sampled output rows against a CPU reference. Hardware conditions varied between runs. Windows may cache or evict mapped pages. Single-run timings vary. Decode rates pool timed intervals, excluding the first token in each response, and exclude loading and prompt processing. The request times include prompt processing after startup.

An earlier four-prompt test at normal scheduling priority gave 10.20 tok/s on Turbo and 9.03 on Vector, with two identical replies. This is recorded in round4/summary.log. The normal-priority comparison used fresh processes every two prompts, a 96-token cap and a different cache state. The later run does not establish an isolated effect of priority.

## Repeating the checks

Use the parent directory as the working directory. The first command reads the stored results. The other commands rerun inference and replace their corresponding benchmark and chat logs. Do not run them at the same time as a chat.

~~~powershell
py -3.13-arm64 round4\read.py base4+base4r boost4+boost4r tri4+tri4r
py -3.13-arm64 round4\repeat.py
py -3.13-arm64 round4\smoke-Vector.py
py -3.13-arm64 round4\smoke-Vector-Hybrid.py
~~~

The raw JSON responses and timings are under results with the prefixes base4, base4r, boost4, boost4r, tri4 and tri4r. Diagnostic logs are results/verify4.log, results/prime4.log and results/wide4.log. The standalone dot product test is round4/bench.cmd. The release runtime is in round4/bin and uses the existing ARM64 Python dependencies. The edited runtime source is in src. The parent compile.cmd rebuilds into x2/bin without overwriting the frozen launchers. The earlier helper scripts in round4 include snapshots of intermediate experiments. Use the launchers for normal operation.
