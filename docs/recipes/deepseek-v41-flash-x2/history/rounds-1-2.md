> History. This is the model folder's README as it stood at the end of Round 5, kept for the measurements of rounds 1 and 2. The Chat-*.cmd launchers it names are one-line wrappers around `run.py` (next to this file) and `run5.py`; the result files it cites are not in the repository. Use the recipe's main README to set up and run the model.

# DeepSeek V4.1 Flash 1214 on the ASUS Zenbook A16

Open one launcher at a time. The server binds to 127.0.0.1 on port 18419. It exposes the OpenAI-compatible endpoint at http://127.0.0.1:18419/v1 while chat is open. Type /new to clear the chat history or /exit to stop. Ctrl+C during a reply also stops the server. These launchers leave the existing local model router alone. Run large models one at a time.

* **Chat-Round5.cmd** is the current recommendation. It keeps about 24 GB of routed experts resident in RAM and routes among them with three experts per token, so decoding never waits for the disk: 15.7 tok/s with clearly better output than Vector. **Chat-Round5-Fast.cmd** uses two experts (16.9 tok/s, lower quality) and **Chat-Round5-Quality.cmd** four (14.7 tok/s). They need about 34 GB of free RAM for full quality. See [Round 5](round5/README.md) for measurements, limits and why 50 tok/s is out of reach on this hardware.
* **Chat-Vector.cmd** uses paired attention and ARM vector instructions on the A16 CPU. It keeps Turbo's quantization and two-expert routing. The launcher requests medium scheduling priority for the server. See the [performance and accuracy checks](round4/README.md).
* **Chat-Vector-Hybrid.cmd** adds the three-processor output projection to Vector. This requires the A16's installed Qualcomm AI runtime.
* **Chat-Turbo.cmd** is the preceding CPU preset. It packs eligible two-dimensional Q5_K weights as Q4_0 in RAM and schedules expert reads while processing the shared expert. It runs two routed experts per layer and favors recently used experts in the top eight. Even the first expert can change if a recently used candidate scores at least 90% of the highest positive router score. This affects correctness and reproducibility. Restart to clear routing history.
* **Chat-Hybrid-Full.cmd** runs the same packing and routing options as Turbo with the three-processor output split. See the [post-transfer tests](round3/README.md) for measurements.
* **Chat-Hybrid.cmd** is an experimental compact preset. It uses the CPU, NPU and GPU together on the last projection during generation. It uses Turbo's two-expert routing, with Q4 packing restricted to the shared experts and the output layer. It preserves Q5_K attention weights and needs a smaller packed buffer. Check the [chip comparison](round3/README.md) for limitations and the full packing option.
* Chat-Q4-Six.cmd uses the same in-memory packing and asynchronous reads with all six routed experts and no routing substitutions. It uses lower precision than Standard.
* Chat-Standard.cmd keeps all six routed experts per layer. Use it when fidelity matters.
* Chat-Two-Expert.cmd uses the highest-scoring two experts. This changes the model's computation.
* Chat-Fast.cmd uses two experts and keeps the first choice. For the second choice it favors recently used experts within the eight highest-ranked candidates. This is approximate and can reduce accuracy. Restart the chat to clear all routing history.

The nine launchers below Round 5 are text-only, greedy and single-slot, with a 2,048-token context and a 512-token output limit. Extended thinking is disabled. With this hardware, a long prompt can take minutes. Use /new for another task. Use the Standard profile to check important outputs from a faster profile.

## Round 5 summary

Measured 2026-12-27 with about 38 GB of RAM free, six prompts, two passes, 12 pinned threads. Perplexity is on a held-out 1,000-token text, lower is better.

| Launcher | Experts | tok/s | Perplexity |
| --- | ---: | ---: | ---: |
| Chat-Round5-Fast.cmd | 2 | 16.92 | 8.33 |
| Chat-Round5.cmd | 3 | 15.69 | 6.96 |
| Chat-Round5-Quality.cmd | 4 | 14.67 | 6.64 |
| Chat-Vector.cmd | 2 | 15.35 | 12.66 |

The Round 5 launchers share the limits of the others (text only, greedy, single slot, 2,048-token context, 512-token output limit). The figures in the sections below were measured in earlier rounds under tighter memory and are not directly comparable.

## Vector measurements

For speed, start with **Chat-Vector-Hybrid.cmd**. Across two passes of six prompts, Vector Hybrid reached 9.63 tok/s overall, Turbo 9.18 and CPU Vector 8.78. The fastest single reply was a 40-token CPU Vector answer at 14.16 tok/s. Speeds varied by pass. The hybrid and CPU Vector responses matched on 12 of 12 requests, including some language errors. The comparison ran Turbo at the same medium process priority as the two new profiles. The original Turbo launcher retains normal priority. See the [test results and timing breakdown](round4/README.md).

## Speed tests on the A16, second pass

Turbo and Fast used 12 pinned CPU threads, one stream, temperature zero and no prompt reuse. Turbo ran first for the first two prompts and last for the next two. Each pair started a new server. Windows could keep model pages cached between tests. These are single measurements on a machine running other apps. All eight replies stopped naturally. Decode excludes startup and prompt processing. Wall time covers the request after the model is ready.

| Prompt | Fast tok/s | Turbo tok/s | Fast wall | Turbo wall |
| --- | ---: | ---: | ---: | ---: |
| Astronaut in orbit | 7.12 | 9.49 | 9.67 s | 7.17 s |
| Mean in Python | 6.33 | 8.67 | 9.33 s | 4.92 s |
| Microwave | 6.37 | 10.03 | 7.19 s | 5.04 s |
| Squares in Python | 6.37 | 10.11 | 6.54 s | 4.52 s |
| Pooled decode and total request time | 6.60 | 9.58 | 32.72 s | 21.65 s |

Turbo took 8.03 and 8.14 seconds to start in these tests, versus 3.14 and 3.11 seconds for Fast. Turbo used a 3,455 MiB packed model buffer. Both produced some spelling and instruction-following errors. Responses differed in length. Pooled rates use total decode intervals divided by total decode time, matching this server's convention of excluding the first token per response.

Longer Turbo runs produced a 113-token sailing explanation at 9.24 tok/s and a 121-token Python example at 5.74 tok/s, for 7.02 tok/s pooled. Both stopped naturally. The sailing answer was imprecise about how sails work. With ten threads, the second response included an undefined variable and was cut off at 144 tokens. The six-expert accelerated profile reached 2.01 tok/s in a separate 40-token capped lens test. Speed varies substantially with memory pressure, storage reads and the experts a prompt selects. A separate trace (close90) showed about 30 to 31 ms median per token in attention matrix products alone. At 50 tok/s the total budget would be 20 ms per token. The current single-token path misses that target.

A streamed 486-token response reached 6.90 tok/s. Its timing is in results/Turbo-486.log. The first test harness lost the answer text during Windows character conversion, so only timing was verified for that run. After fixing UTF-8 capture, the launcher produced an 81-token Python answer at 4.27 tok/s and closed cleanly. See results/Turbo-reply.txt and results/Turbo-smoke.log. On the squares prompt the new build with DSpark accepted 20 of 24 proposed tokens and produced the same text as Turbo at 4.53 tok/s. Turbo reached 10.11 tok/s without a draft. See results/dsparkr2-0.json and results/turboAB1-1.json. The two runs were at different times with different cache conditions.

Run these commands from this directory to repeat the tests. Repeating replaces the matching result files. See results/fastAB*, results/turboAB*, results/long12*, results/fullq4* and round2/smoke.log for the local measurements. Run one instance at a time.

~~~powershell
py -3.13-arm64 round2\compare.py
py -3.13-arm64 round2\long.py
py -3.13-arm64 round2\summary.py
py -3.13-arm64 round2\smoke.py
~~~

For the Turbo API alone, run the following and use model ds41-1214-openuncensored-iq1s-turbo on the loopback endpoint above.

~~~powershell
py -3.13-arm64 run.py --accelerate --experts 2 --hot 8 --margin 0.90
~~~

## Custom quantization

The base is [ISTA-DASLab GSQ-RCO IQ1_S](https://huggingface.co/ISTA-DASLab/DeepSeek-V4.1-Flash-1214-GSQ-RCO-GGUF/tree/02631ea947c2548e52b520d72a8fe63d43804bf5). All five shards were checked against their published SHA-256 hashes. The [Xylolabs Q2_K Engram](https://huggingface.co/Xylolabs/DeepSeek-V4.1-Flash-1214-Uncensored-GGUF/tree/62bca59ceb7c2c7b7aaad8a64036fe53a867b076/engram) is memory-mapped locally and read on demand. Its source hash matched before the split number and shard count were updated to attach it to the five-shard base. No tensor bytes were changed.

The rank-two adapter uses the [OpenUncensored edit basis and bake report](https://huggingface.co/OpenUncensored/DeepSeek-V4.1-Flash-1214-Uncensored/tree/2d1d634fd464e987ab41fbe4ce073468192d064b). The conversion script computes A = transpose(B) W and D = -s B for each targeted Q5_K matrix W, with B the published two-column basis and s the published layer strength. The runtime adds D A to W using 124 adapter tensors for the 62 edited matrices. This applies the published projection to quantized weights. It differs from editing the original weights before quantization. No equivalence in model quality or refusal behavior has been established. The optional DSpark drafter is excluded from normal launches.

## Reproduce a benchmark

In PowerShell from this directory, run the following command. Change the label on subsequent runs to avoid overwriting test files.

    py -3.13-arm64 run.py --test --mode 3 --experts 2 --hot 8 --tokens 72 --label repeat1 --question "In about 40 words, explain what a heat pump does in winter."

Omit --hot 8 for unmodified ranking. Use --experts 6 without --hot for Standard. For an API server without chat, omit --test and the question. The model alias is ds41-1214-openuncensored-iq1s. Do not expose this local unauthenticated server to a network.

Raw responses and timing logs are in results. Run summarize.py to regenerate results/benchmarks.csv. Only completed responses have JSON records. One-expert and rank-16 trials had serious quality problems. The all-core run and parallel direct-read experiment were stopped early for poor performance. The initial direct cache experiment was stopped for memory pressure. Modes 0 through 3 use Windows file caching. Mode 4 is an experimental, slower direct-read path specific to this folder and machine.

## Engine

The ARM64 build uses a local copy of [llama.cpp](https://github.com/ggml-org/llama.cpp/tree/a08d6ab729313aececdd998b2c803edce9600b87) with Clang 23.1.7, NEON, i8mm and dot product instructions. The prefetch-bin build skips the whole-model startup read and groups pending expert reads from the three projections of a layer. The original Fast and top-one builds are frozen under round2/original. Turbo and Q4-Six use round2/turbo. Hybrid uses round3/bin and the installed Qualcomm runtime. The two Vector launchers use the runtime in round4/bin. Experimental scripts in round2 are for local development. Use the tested launchers for chat. The current local source is under src. Compile.cmd rebuilds x2/bin using this A16's installed toolchain. The launchers use the local ARM64 Python 3.13 and dependencies under deps. No global package updates are required.

## First pass on 2026-12-26

Single-stream llama.cpp decode rates exclude the prompt and load time. The same two questions were run once per profile with temperature zero and a 72-token limit. The Standard run went first, followed by Two-Expert and Fast. Prompt reuse was disabled in the benchmark, but Windows can retain weight pages between trials. All six replies reached a natural stop.

| Profile | Heat pump tok/s | Python tok/s | Heat pump request | Python request |
| --- | ---: | ---: | ---: | ---: |
| Standard | 1.56 | 1.08 | 37.49 s | 37.49 s |
| Two-Expert | 3.27 | 4.07 | 13.61 s | 10.66 s |
| Fast | 4.46 | 4.89 | 10.39 s | 8.38 s |

Fast reached 3.14 and 4.37 tok/s on separate fresh code and prose prompts. A warm 24-token repeat reached 6.46 tok/s using two experts. That short result overstates expected sustained speed. The 50 tok/s target remains unmet. One Fast chat smoke test repeated an answer with literal final tags. Reduced routing can cause formatting errors and incorrect output. Standard preserves the checkpoint's routing but still uses aggressive quantization.

The loaded text weights, lookup table and adapter total approximately 168.36 GB. An additional [MicaQuant DSpark draft](https://huggingface.co/MicaQuant/DeepSeek-V4.1-Flash-1214-DSpark-MRE/tree/c9247319d815e366b5ee1ac0a9a9650350c8e113) was tested using --dspark. It slowed generation on this machine. A few historical test flags changed while tuning. The first top1 test lacked normalization and the adreno run used the GPUOpenCL device. See each server log for the actual configuration. No other models or personal files were relocated.
