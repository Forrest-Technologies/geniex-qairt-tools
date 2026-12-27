# DeepSeek V4.1 Flash 1214 (748B, OpenUncensored) on a Snapdragon X2 laptop

A reproducible recipe for running the 748-billion-parameter DeepSeek V4.1 Flash 1214 with the OpenUncensored edit on one laptop: ASUS Zenbook A16, Snapdragon X2 Elite Extreme (X2E-96-100, 18 cores), 48 GB RAM, Windows 11 on ARM. It serves an OpenAI-compatible endpoint at 15 to 17 tokens per second on short contexts.

This recipe runs on the **CPU**, with a patched llama.cpp. It does not use `geniex` or QAIRT bundles. The Hexagon NPU and the Adreno GPU were tried for part of the work and did not pay off for this model (see `history/round3`).

The model is 168 GB on disk and the machine has 48 GB of RAM. It works because the model is a mixture of experts: each token uses a few of the 384 experts in each layer. The engine keeps the most used fifth of the experts in RAM, routes each token among those, and swaps experts in the background.

## Results

Measured 2026-12-27, 12 threads pinned to the prime cores, about 38 GB of RAM free, temperature zero.

| Experts per token | Decode speed | Perplexity (lower is better) |
| ---: | ---: | ---: |
| 2 | 16.92 tok/s | 8.33 |
| **3** (default) | 15.69 tok/s | 6.96 |
| 4 | 14.67 tok/s | 6.64 |
| 6, exact routing (the unmodified model) | 1 to 2 tok/s | 5.56 |

These are short-context figures. Speed falls as the context fills, and reading a long prompt takes minutes. `findings/long-context.md` has the numbers.

The original goal was 50 tok/s. It is out of reach on this hardware: the dense part of the model alone reads 4.0 GB of weights per token, and the memory bus delivers 135 GB/s, which caps the machine at 33 tok/s before any expert is touched. `findings/round5.md` has the full accounting.

## What you get

| Folder | Contents |
| --- | --- |
| `setup.ps1` | One script: fetch llama.cpp at the pinned commit, patch, build, download and check the model, build the adapter. |
| `engine/` | `a16-round5.patch` (all engine changes, 13 files), `revision.txt` (the llama.cpp commit), `build.cmd`. |
| `model/` | Download and conversion scripts. Every download is pinned to a revision and checked against a SHA-256. |
| `run/` | `run5.py` (chat, server, test), `bench.py` (speed), `ppl.py` (quality), `experts.profile` (which experts to load first), analysis scripts. |
| `integration/` | Settings for serving it to coding agents (OpenCode, Pi, the DeepSeek harness) through a model router, and `slim-prompt.cjs`, which removes 57% to 80% of their prompt before the model reads it. |
| `findings/` | What was measured, what worked, what did not, and why 50 tok/s is not reachable. |
| `history/` | Rounds 1 to 4: earlier launchers, the NPU and GPU experiment, notes. Kept for the record; Round 5 replaces them. |

No model weights are in this repository.

## Requirements

* Windows 11 on ARM64 with a Snapdragon X2 Elite Extreme. The launchers pin threads to cores 6 to 17, the twelve prime cores of that chip. Other chips need a different mask (`-C` in `run5.py`).
* 48 GB of RAM, of which about 34 GB must be free when the model starts.
* 175 GB of free space on a fast internal SSD.
* ARM64 Python 3.13, git, CMake, Visual Studio 2022 with the ARM64 C++ tools, LLVM/Clang 23 for ARM64, Ninja.

## Setup

1. Set the three tool paths at the top of `engine\build.cmd`.
2. Run:

~~~powershell
.\setup.ps1 -ModelDir D:\models\ds41
~~~

The download is about 168 GB and can be resumed by running the script again. `-SkipModel` builds only the engine, `-SkipEngine` fetches only the model.

What the script does, in order:

| Step | Script | Result |
| --- | --- | --- |
| Engine source | (setup.ps1) | `src\`: llama.cpp at the commit in `engine\revision.txt` with `a16-round5.patch` applied |
| Engine build | `engine\build.cmd` | `x2\bin`, copied to `round5\bin` |
| Base model | `fetch.py` | Five IQ1_S shards from `ISTA-DASLab/DeepSeek-V4.1-Flash-1214-GSQ-RCO-GGUF`, 104 GB |
| Headers | `layout.py` | `.header` files the adapter script reads |
| Lookup table | `q2download.py` | `Engram-Q2_K.gguf` from `Xylolabs/DeepSeek-V4.1-Flash-1214-Uncensored-GGUF`, 64.5 GB, relabelled as shard 6 of 6 |
| Edit | `get_edit.py` | `edit.safetensors` and `bake.json` from `OpenUncensored/DeepSeek-V4.1-Flash-1214-Uncensored` |
| Adapter | `overlay.py` | `OpenUncensored-1214-r2.gguf`, a rank-2 adapter |

### About the OpenUncensored edit

OpenUncensored published its edit as a two-column basis B per layer and a strength s per layer. `overlay.py` computes, for each of the 62 edited matrices W in the quantized model, A = Bᵀ·W and D = -s·B, and stores them as an adapter that the engine adds at load time (W + D·A). That is the published projection applied to the quantized weights. It is not a quantization of weights that were edited first, and no test here establishes that the two refuse the same things.

## Run

~~~powershell
cd D:\models\ds41
py -3.13-arm64 round5\run5.py --test                # one question with timings
py -3.13-arm64 round5\run5.py --chat                # chat in the console, three experts per token
py -3.13-arm64 round5\run5.py --chat --experts 2    # faster, lower quality
py -3.13-arm64 round5\run5.py --serve               # OpenAI-compatible server on 127.0.0.1:18419
~~~

Start-up takes 15 to 20 seconds. With less than 34 GB free the engine shrinks its expert store; speed stays the same and answers get worse.

To check a build against the published numbers:

~~~powershell
$x = '--env','A16_XSTORE=24000','--env','A16_EXPERT_READ=0','--env','A16_XLOOK_D=0','--env','A16_XPROFILE=round5\experts.profile','--hot','32','--margin','0'
py -3.13-arm64 round5\bench.py --label k3 --backend round5/bin --experts 3 --repeat 2 @x     # expect about 15.7 tok/s pooled
py -3.13-arm64 round5\ppl.py --label ppl-k3 --backend round5/bin --experts 3 --hot 32 --env A16_XSTORE=24000 --env A16_EXPERT_READ=0 --env A16_XLOOK_D=0 --env A16_XPROFILE=round5\experts.profile     # expect 6.96
~~~

## What makes it fast

In order of effect. Each item is a switch in the patch and is described in `findings/`.

1. **Resident expert store** (`a16-xstore.h`). 24 GB of experts stay in RAM under a hard working-set minimum. Each token is routed among resident experts within the router's top 32. Missing experts are fetched by loader threads on the six slower cores, and the token never waits for the disk.
2. **Fewer experts per token.** Three instead of six. With resident-only routing this matches exact two-expert routing in quality.
3. **Dense weights repacked to Q4_0 in RAM** at load, with ARM i8mm kernels, from the Q5_K the files ship with.
4. **Paired attention kernel.** The model shares one key/value head among 64 query heads; the decode path computes the 64 heads together.
5. **Thread placement.** Twelve threads on the twelve prime cores, for both the decode pool and the batch pool. An unpinned batch pool nearly halved prompt speed.
6. **Lazy mapping of the lookup table.** The 61.5 GiB Engram table is memory-mapped and never read ahead; its pages are dropped from the working set when they would push experts out.
7. **Large batches for prompts.** `-ub 256` reads prompts about twice as fast as `-ub 16`, because tokens in a batch share experts.

## Limits

* Quality is that of a 1-bit expert quantization with approximate routing. It makes spelling slips and misreads details in long inputs. Check anything that matters.
* Text only, one request at a time.
* Long prompts are slow to read. Budget about 10 minutes for the first 16,000-token prompt of an agent session; later turns reuse it.
* Windows on ARM only. The store uses Win32 memory calls, and the kernels assume ARMv8.6 with i8mm.
* The patch is pinned to one llama.cpp commit and will not apply to a newer one without work.

## Licences

The patch is a modification of [llama.cpp](https://github.com/ggml-org/llama.cpp) (MIT). The model, the lookup table and the edit belong to their publishers and are downloaded from them under their own terms; the scripts pin the exact revisions.
