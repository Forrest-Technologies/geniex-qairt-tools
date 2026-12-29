# qairt-tui

A cross-platform **.NET 10 terminal UI** for taking HuggingFace models onto a Qualcomm **Snapdragon
X2 Elite** NPU via the `geniex` runtime — find, check, convert, pull, chat, serve, and benchmark,
all from one keyboard-driven console.

This is a from-scratch C# rewrite of the original PowerShell `gqt` console, built on
[**SharpConsoleUI**](https://github.com/nickprotop/ConsoleEx) (compositor windows, dialogs, toasts,
Spectre.Console markup, Markdig markdown) at 1:1 feature parity — and hardened.

[![Latest release](https://img.shields.io/github/v/release/Forrest-Technologies/geniex-qairt-tools?sort=semver&label=download)](https://github.com/Forrest-Technologies/geniex-qairt-tools/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4.svg)](https://dotnet.microsoft.com/)

## Download

Grab the **[latest release](https://github.com/Forrest-Technologies/geniex-qairt-tools/releases/latest)**,
unzip, and run `qairt-tui.exe` — it's self-contained, so **no .NET install is required**.

| Your machine | Download |
|---|---|
| **Snapdragon X Elite / X2 Elite** (Windows on ARM) | `qairt-tui-<version>-win-arm64.zip` |
| **Intel / AMD** (Windows x64) | `qairt-tui-<version>-win-x64.zip` |

Preview builds (tagged `…-preview`) are cut from `develop`; stable builds from `main`. Prefer to
build from source instead? See [Run it](#run-it) and [Build & test](#build--test).

## Run it

```bash
# Windows: double-click console.cmd, or:
dotnet run -c Release --project src/QairtTui.App/QairtTui.App.csproj

# macOS / Linux:
./console.sh
```

The console needs a real interactive terminal. Everything it stores lives under `~/.gqt`.

## What's inside

| Screen | What it does |
|---|---|
| **Find** | The Qualcomm catalog ranked for your chipset (filter / show-all / refresh) |
| **Search** | Search HuggingFace, or browse trending / newest GGUF, with size + RAM-fit estimates |
| **Check** | Any repo id → a bundle / GGUF / not-runnable verdict and the right fix |
| **My models** | The GenieX store: sizes, RAM fit, chat, benchmark, shootout, delete, pull, local bundles |
| **Storage** | Offload big models to an external drive or NAS, bring them back — verified copies, either direction |
| **Chat** | Streaming chat in the console — local NPU or a remote endpoint — with slash commands |
| **Server** | The hidden OpenAI server: start/stop/restart, test, model list, logs, LAN URLs |
| **Benchmarks** | decode tok/s / TTFT / load history, endpoint runs, and compute shootouts |
| **Convert** | Local (HF → GGUF Q4_0) or Cloud (AI Hub w4a16 QNN) |
| **Setup & doctor** | Toolchain checks, network diagnostics, one-key installs |
| **Settings** | HF token (validated), chipset, compute, chat defaults, endpoints, error log |

Keys: `↑/↓` move · `Enter` select · `Esc` back · `Ctrl+Q` quit · `?` help. In chat: `Enter` sends,
`Shift+Enter` newlines, `Esc` opens the menu (or stops a reply), and `/help` lists the slash commands.

## Architecture

Clean layered dependency flow — `App → Services → Repositories → Infrastructure → Domain/Models`:

```
src/
  QairtTui.Models          records / enums (JSON shapes match the PowerShell files — interchangeable)
  QairtTui.Domain          pure logic: RAM fit, quant rank, readiness, catalog rank, parsing (+ tests)
  QairtTui.Shared          Result / Result<T>
  QairtTui.Repositories    repository + IAppPaths + ICrashLog contracts
  QairtTui.Infrastructure  atomic JSON file stores, file logger, embedded chipsets.json
  QairtTui.Services        HF client, geniex/process runners, one service per feature
  QairtTui.App             SharpConsoleUI shell + screens (composition root)
tests/
  QairtTui.Tests           xUnit — domain, persistence, DI graph, headless boot
```

See [`docs/`](docs) for the full feature-parity spec, the SharpConsoleUI API reference, and the
build notes.

## Build & test

```bash
dotnet build qairt-tui.slnx
dotnet test  qairt-tui.slnx
```

## Notes

- **Local only, cross-platform.** Diagnostics log to `~/.gqt/logs` (never the screen). Any crash is
  caught, logged to `error.log`, and returns you to the menu — never a bare stack trace.
- **Persistence** is JSON under `~/.gqt` with atomic writes, matching the PowerShell layout so both
  front ends can share a home directory.
- **Q4_0** is the only quant with real Hexagon NPU kernels — the pull picker pre-selects the most
  NPU-friendly quant that fits your RAM.
- **Compute policy: auto** — measured per model via a one-key calibration (the compute shootout),
  falling back to a size/quant heuristic when unmeasured. Only Q4_0 GGUF has real NPU kernels; other
  quants fall back to CPU, so "auto" is the recommended policy over forcing `npu` everywhere.

## Recipes

Models that need more than the TUI's standard path are written up under `docs/recipes`:

- [DeepSeek V4.1 Flash 1214 (748B, OpenUncensored) on a Snapdragon X2 laptop](docs/recipes/deepseek-v41-flash-x2/README.md):
  a 168 GB mixture-of-experts model on 48 GB of RAM at 15 to 17 tok/s, with a patched llama.cpp on the
  CPU. One setup script, pinned downloads, and the measurements behind every setting.

## Security notes

- The HF token and any endpoint API keys are stored **in plaintext** in `~/.gqt/settings.json`. This
  is a local-only, single-user tool by design — there is no encryption at rest, so protect your home
  directory accordingly.
- The setup screen installs the `geniex` package from **TestPyPI** (Qualcomm's current distribution
  channel for it). Review what that installs before running this tool in a sensitive environment.

## License

qairt-tui is licensed under the [MIT License](LICENSE). Third-party dependencies retain their own
licenses (all permissive — MIT, BSD-2-Clause, and Apache-2.0) — see
[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) for attributions.
