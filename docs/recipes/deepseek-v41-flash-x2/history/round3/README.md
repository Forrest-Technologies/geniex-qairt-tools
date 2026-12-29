> History. Notes from round3 as written at the time; superseded by Round 5. Result files and binaries it cites are not in the repository. The small sources of the experiment are next to this file.

# DeepSeek V4.1 Flash 1214 on three A16 processors

Launch **Chat-Hybrid-Full.cmd** for the faster full packing or **Chat-Hybrid.cmd** for the smaller packed buffer. Both live in the parent folder. Use /exit to close the server. The console uses the same offline loopback endpoint and model files as Turbo. This is an experimental approximate model. Two experts are active per layer and the router favors recent candidates. Use the six-expert Standard profile to check important answers.

## After the NAS transfer

With about 25 GiB of free physical memory at the start, the same four short prompts produced identical text in both modes. All replies ended naturally. Both used the full 3,455 MiB packing in RAM. Model load and prompt processing are excluded from decode rates.

| Four-prompt run | Pooled tok/s | Fastest reply tok/s | Request time in total |
| --- | ---: | ---: | ---: |
| CPU Turbo | 10.29 | 11.38 | 20.43 s |
| Hybrid Full | 10.00 | 11.04 | 20.81 s |

Hybrid finished two prompts faster and two slower. Request times include prompt processing and exclude model loading. The 128 generated tokens per profile include the first token of each reply. The pooled decode calculation counts 124 timed token intervals. The fastest CPU reply misspelled microwaves, as did the equivalent hybrid reply. Treat this as a performance test. Other programs and memory pressure changed between rounds. The transfer alone cannot explain all of the variation.

See results/quietcpuAB*, results/quiettripleAB* and round3/quiet-summary.log. Repeat with round3/quiet.py, then round3/quiet_summary.py, from the parent directory with ARM64 Python 3.13. The Hybrid Full API alias is ds41-1214-openuncensored-iq1s-turbo-hybrid.

The follow-up long prompts produced identical 113-token and 121-token answers, with natural stops. CPU Turbo ran at 10.58 and 8.21 tok/s, for 9.21 tok/s pooled. Hybrid Full ran at 9.29 and 6.21 tok/s, for 7.39 tok/s pooled. Hybrid ran first on this pair, so the CPU run may have benefited from cached pages. See results/longcpu-*.json and results/longhybrid-*.json, or rerun round3/long.py. Both variants use aggressive quantization and altered routing. Use Turbo for speed and Hybrid Full to experiment with the split.

The Hybrid Full launcher smoke test produced a 32-token factorial function at 7.64 tok/s. See results/hybrid-full-reply.txt and results/hybrid-full-smoke.log. Both accelerator branches completed runtime checks. The installer move is recorded in round3/archive.json. No AI model files were relocated.

## Where the work goes

Each single-token output projection maps 5,120 hidden values to 129,280 vocabulary scores. The first 115,968 scores run on the ARM CPU, the next 1,024 on the Hexagon V81 NPU via Qualcomm QNN HTP, and the final 12,288 on the Adreno X2-90 GPU using a custom OpenCL kernel. The CPU starts both workers and processes its own rows while they run. Sampling waits for all three sets of scores. The model's attention, expert routing, expert weights and prompt processing still use the CPU. This split saves only a small fraction of the token time.

The GPU kernel consumes the existing packed Q4_0 blocks. The NPU receives a static FP16 graph derived from Q4_0 values. Both accelerators use FP16 inputs. The CPU uses its normal packed kernel. On the first call the two workers compare every seventeenth output with independent floating-point dot products using the same weights. The chosen split measured relative L2 errors of 0.030% for NPU and 0.052% for GPU on the sampled rows of the 12K trial. This checks implementation accuracy on one vector. It does not establish model quality or identical output for other inputs.

## Local launch options

Run from the parent directory in PowerShell. Omit the chat and token options for an API-only server. The compact hybrid model alias is ds41-1214-openuncensored-iq1s-turbo-hybrid-compact.

~~~powershell
py -3.13-arm64 run.py --chat --tokens 512 --hybrid --compact --experts 2 --hot 8 --margin 0.90
~~~

Omit --compact to pack the additional dense attention matrices to Q4. Omit --hybrid while keeping --compact to use the same compact packing on CPU alone. The compact packed buffer is 1,114 MiB and full packing takes 3,455 MiB. Other memory is needed for the model pages, compute scratch space, runtime and OS. The two new flags enable an automatic temporary file mapping when available memory commitment is tight. The mapping is deleted by Windows when the process and file views close. Disk space may take time to return. No model file is overwritten.

These tests used the installed Qualcomm AI Runtime 2.42.0.251225 on Windows ARM64. Hexagon needs the V81 runtime directory in ADSP_LIBRARY_PATH. The launcher sets this only for its own processes. The local OpenCL device must identify itself as Adreno. Check results/local-chat.log after a run for the device names, sampled errors and worker timings. An unavailable accelerator stops this experimental mode. Existing launchers continue to use their separate runtime copies.

## Measurements

A single server slot generated text with temperature zero. Rates use the total number of timed token intervals divided by their combined duration. Timing excludes loading and prompt ingestion. Repeating these runs can change the result as Windows caches, evicts or reloads experts. VMs, other apps and a NAS copy were active. These measurements cover the laptop under load.

| Alternating layer test | CPU median | Split median |
| --- | ---: | ---: |
| QNN on both devices, 4096 NPU and 2048 GPU rows | 2.889 ms | 3.044 ms |
| GPU Q4 kernel, 2048 NPU and 8192 GPU rows | 2.918 ms | 2.840 ms |
| GPU Q4 kernel, 1024 NPU and 12288 GPU rows | 2.878 ms | 2.767 ms |

For each row the output layer switched between CPU and split in an ABBA pattern within one reply. The rest of the model used the same compact packing. The 12K comparison contains 64 CPU and 63 hybrid samples. The difference of 0.111 ms is small compared with a full token. At 50 tokens per second the entire token must average 20 ms. Neither mode met that target.

## End-to-end results during the transfer

| Four-prompt test | CPU tok/s | Hybrid tok/s | Pairs with identical text |
| --- | ---: | ---: | ---: |
| Compact, separate servers | 7.13 | 6.30 | 4 of 4 |
| Compact, one server | 5.31 | 5.53 | 2 of 4 |
| Full Turbo packing, separate servers | 3.49 | 4.55 | 4 of 4 |
| Full Turbo packing, one server | 4.70 | 6.62 | 1 of 4 |

Each group used the same four short prompts from the earlier Turbo test. Separate-server tests ran two prompts per process and reversed the profile order for the second pair. In the last full-packing run the packed buffers were allocated in RAM, and the NAS copy was being verified. The CPU control used the original Turbo executable. All four answers matched and took 51.49 seconds on CPU and 42.38 seconds on Hybrid including prompt ingestion. The earlier one-server full-packing run used a temporary mapping. The same-server tests repeated each prompt and switched output execution by a shared memory flag with the order reversed on alternate pairs of prompts. Hybrid was first for prompts one and four. All these replies ended naturally. The fastest complete Hybrid answer in the compact separate-server test ran at 9.75 tok/s. The compact separate-server Hybrid requests including prompt processing took 38.67 seconds together versus 34.56 seconds on CPU.

Disabling prompt reuse does not clear the Windows file cache or guarantee the same context handling and expert history. Small numeric changes can also alter a greedy continuation. In the one-server full packing trial both modes returned an invalid closing bracket in the squares function. Compact produced correct Python for that prompt in the separate-server test. Do not infer a whole-model speedup from the faster full-packing run. The measured median output-layer times with full packing were 2.936 ms on CPU and 2.829 ms split. Most time is spent elsewhere.

## Reproduction

The release binary is pinned in round3/bin. The parent compile.cmd rebuilds the runtime in x2/bin. The round3/dll4.cmd script builds the worker DLL from hybrid4.cpp and cl4.h. Keep the release copy separate when experimenting. Testbin adds a memory-mapped mode switch for the within-process tests only. The release does not open that switch.

Run from the parent folder. The first three commands repeat actual inference and overwrite corresponding results. The remaining commands read existing measurements. Run full.py only with enough free memory for Turbo, which packs 3,455 MiB into RAM in addition to the ordinary server allocations.

~~~powershell
py -3.13-arm64 round3\smoke.py
py -3.13-arm64 round3\compare.py
py -3.13-arm64 round3\full.py
py -3.13-arm64 round3\full_summary.py
py -3.13-arm64 round3\summary.py
py -3.13-arm64 round3\within_stats.py withinC withinF
~~~

The compact chat smoke test generated a working 32-token factorial function at 7.03 tok/s. The captured reply and runtime log are results/hybrid-reply.txt and results/hybrid-smoke.log. Paired prompt measurements are in results/compactAB*, results/tripleAB*, results/fullcpuAB*, results/fulltripleAB*, results/withinC* and results/withinF*. Layer timing logs are results/hybridAB.log, results/packedAB.log and results/packed12k.log. The early hybrid1 run exceeded its initial 20-second shutdown timeout after sending both replies. The process exited, and the launcher now allows up to 120 seconds for shutdown.
