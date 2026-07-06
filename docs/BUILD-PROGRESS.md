# qairt-tui v2 — build progress & architecture

A cross-platform .NET 10 TUI (SharpConsoleUI) that reimplements the PowerShell `gqt` console
(`scripts/Show-Console.ps1`, 4271 lines) at 1:1 feature parity. Local-only, hardened, the house C# style.

## Reference docs (in this folder)
- `feature-parity.md` — every screen, keybinding, data file, command, and threshold of the PS build.
- `sharpconsoleui-api.md` — idiomatic SharpConsoleUI usage (bootstrap, controls, dialogs, threading).
- `sharpconsoleui-reflection.md` — the library's full public API surface (ground truth).

## Solution layout (`qairt-tui.slnx`, .NET 10, central package management)
```
src/
  QairtTui.Models          records/enums; JSON shapes match the PS files exactly (interchangeable)
  QairtTui.Domain          pure logic (RAM fit, quant rank, readiness, catalog rank, parsing) + tests
  QairtTui.Shared          Result / Result<T>
  QairtTui.Repositories    repository + IAppPaths + ICrashLog contracts
  QairtTui.Infrastructure  JSON file stores (atomic writes), file logger, embedded chipsets.json
  QairtTui.Services        HF client, geniex/process runners, and one service per feature area
  QairtTui.App             SharpConsoleUI shell + screens (composition root)
tests/
  QairtTui.Tests           xUnit (domain + infrastructure)
```
Dependency flow: App → Services → Repositories → Infrastructure → Domain/Models (never upward).

## Key parity/architecture decisions
- **Persistence** stays JSON files under `~/.gqt` (settings/server/chat-history/logs/transcripts) and
  `~/.gqt/data` (catalog-cache, benchmarks). Same shapes as the PS build, so the two can share a home.
  Chosen over the CLAUDE.md SQLite/DPAPI suggestion because parity + cross-platform are hard requirements
  (DPAPI is Windows-only; SQLite would break file interchange). Atomic temp-file+replace writes fix the
  cumulative-corruption bug the PS build hit.
- **Scripting/Plugins projects omitted** — no parity feature needs them (YAGNI).
- **Logging** goes to `~/.gqt/logs` files only — never the console, which the TUI owns.
- **External tools** (geniex/python/git/llama-quantize/qai-hub) are invoked as processes, exactly like the
  PS scripts shelled out; the C# app performs the work itself (no dependency on PowerShell).

## Status — feature-complete
- [x] Toolchain verified (SDK 10.0.301, SharpConsoleUI 2.5.9 restores/builds)
- [x] Solution scaffold — builds 0 warnings / 0 errors
- [x] Models layer (all records/enums)
- [x] Domain layer + tests (RAM fit, quant rank, readiness, catalog, size/age/token/stat parsing, geniex list)
- [x] Repositories (contracts) + Infrastructure (atomic JSON stores, file logger, embedded chipsets)
- [x] Services: Geniex/Process runners, MemoryInfo, Settings, HuggingFaceClient, Catalog, Readiness,
      ModelStore, Server, Chat (SSE), Benchmark, Shootout, Bundle, Convert, Setup, Doctor
- [x] App: SharpConsoleUI shell (single full-screen window + navigator stack + live top/bottom panels),
      dialogs/toasts/modals, and every screen:
      Home, Find, Search, Check, ModelAction hub, My models, Cached-model menu, Bundles, Chat + entry,
      Endpoints, Server, Benchmarks, Convert, Doctor + network diagnostics, Settings, Help
- [x] Reusable widgets: OutputRunner (streaming command modal), SelectDialog, TextViewer,
      ServerConfigFlow, PullFlow (quant picker), ConvertFlow, ChatLauncher, Ui helpers
- [x] Tests: domain, persistence round-trips, full DI-graph resolution, every screen constructs,
      headless boot of the real window system (65 tests, all green)
- [x] Launchers (console.cmd / console.sh) + README

## Verified
- `dotnet build qairt-tui.slnx -c Release` → 0 warnings, 0 errors
- `dotnet test  qairt-tui.slnx` → 65 passed
- The executable boots, composes DI, loads settings, and guards non-interactive terminals cleanly

## Known adaptations from the PowerShell build (documented, deliberate)
- Long commands stream inside a modal **OutputRunner** window (cancellable with Esc) instead of dropping
  out of the TUI to a bare console — better UX, same operations.
- `/repl` (force-compute REPL) is surfaced as the **Compute shootout** (forced npu/gpu/cpu/hybrid one-shots)
  rather than a raw sub-shell, since the compositor owns the screen.
- Scrolling/paging use SharpConsoleUI's native wheel/PgUp/PgDn on scrollable panels, so the PowerShell
  view-freeze/scroll hacks are unnecessary.

## Build
```
dotnet build qairt-tui.slnx
dotnet test  qairt-tui.slnx
dotnet run --project src/QairtTui.App/QairtTui.App.csproj
```
