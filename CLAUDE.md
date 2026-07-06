# qairt-tui — contributor guide

A cross-platform .NET 10 terminal UI (SharpConsoleUI) for taking HuggingFace models onto a
Qualcomm Snapdragon X Elite / X2 Elite NPU via the `geniex` runtime: find, check, pull, convert,
chat, serve, benchmark, calibrate compute, and offload/onload models to external drives or NAS.

## Commands

```bash
dotnet build qairt-tui.slnx          # zero warnings is the bar
dotnet test  qairt-tui.slnx          # xUnit; all tests must stay green
dotnet run -c Release --project src/QairtTui.App/QairtTui.App.csproj   # or console.cmd / console.sh
```

The app needs a real interactive terminal. All state lives under `~/.gqt`; logs go to
`~/.gqt/logs` (never the screen — the TUI owns the console).

## Repo map

```text
src/
  QairtTui.Models          records / enums / persisted JSON shapes (PowerShell-interchangeable)
  QairtTui.Domain          pure logic: RAM fit, quant rank, compute advisor, readiness, parsing
  QairtTui.Shared          Result / Result<T>
  QairtTui.Repositories    repository + IAppPaths + ICrashLog contracts
  QairtTui.Infrastructure  atomic JSON file stores, offload manifest, file logger, chipsets.json
  QairtTui.Services        HF client, geniex/process runners, compute advisor, model storage,
                           server, chat, benchmarks/shootout, catalog, doctor, setup
  QairtTui.App             SharpConsoleUI shell + screens + widgets (composition root)
tests/
  QairtTui.Tests           xUnit — domain, services, persistence, DI graph, headless boot
```

## Architecture rules

- Dependency flow is downward only: `App → Services → Repositories → Infrastructure → Domain/Models`.
  Never reference upward. `Domain` and `Models` stay pure (no IO, no framework types).
- Business rules live in Domain/Services, never in screens or widgets.
- Persistence is JSON under `~/.gqt` written atomically (temp file + replace) via `JsonFileStore`
  and `GqtJson.Options`. Shapes must stay interchangeable with the original PowerShell `gqt`
  console — do not rename persisted properties casually. Read-modify-write repositories guard
  with a `SemaphoreSlim`.
- External tools (`geniex`, `python`, `git`, `llama-quantize`) are wrapped as processes via
  `ProcessRunner` — always redirect with UTF-8 encodings, always support timeout + cancellation.
- Every user action is crash-guarded (`Navigator.RunGuarded`): exceptions log to
  `~/.gqt/logs/error.log`, toast, and return to a safe screen. `OperationCanceledException`
  is a quiet no-op, never an error.

## C# style (follow religiously)

- File-scoped namespaces (`namespace X;`), nullable enabled everywhere.
- Primary constructors for DI-heavy classes; use the parameters directly.
- Private fields `camelCase` — **no underscore prefix**. Properties/constants `PascalCase`.
- `#region Private Fields / Properties / Public Methods / Private Methods` in that order,
  with a blank line at the start and end of each region body.
- Async methods do **not** get an `Async` suffix (unless a sync twin exists).
- Collection expressions (`[]`, `[..x]`), target-typed `new()`, `is null` checks.
- Initialize nullable collection/string properties (`= [];`, `= string.Empty;`).
- `ILogger<T>` structured logging only — message templates, never interpolation.
  **Never `Console.Write*`** in app code: the TUI owns the console.
- Never block async (`.Result`, `.Wait()`); return the `Task` directly when not transforming.
- Services return `Result` / `Result<T>` (QairtTui.Shared) for expected failures; exceptions
  are for bugs.

## TUI rules (SharpConsoleUI)

- **All color routes through `App/Shell/Styles.cs`** semantic helpers (`Ok/Warn/Danger/Info/
  Accent/Body/Muted/Dim/Key/Title/Heading`, `RamFit`, `Tier`, `Hints`, `Ic.*` glyphs) over
  `Palette.cs`. Markup with no explicit color falls back to control defaults — wrap primary
  content in `Styles.Body(...)` or an explicit style, always.
- **Escape untrusted text** (process output, user input, model names) before it enters Spectre
  markup — brackets in raw text are parsed as tags and can throw at render time.
- Icons only from Geometric Shapes (25xx), Block Elements (258x), and Dingbats — those never
  tofu in Windows Terminal (`◆ ◉ ▷ ▣ ◈ ◎ ▚ ▤ ● ○ ▲ ▼ ★ ✓ ✗` are proven safe).
- UI mutations happen on the UI thread: `await` freely (a synchronization context is installed),
  and marshal background callbacks via `EnqueueOnUIThread` / the Navigator helpers. After any
  `await` in a screen `Build`, assume the user may have navigated away — respect the
  Navigator's staleness guard.
- Long-running commands stream in the cancellable `OutputRunner` modal; multi-step copies use
  the progress-dialog pattern (bytes, ETA, Esc-cancel).
- Every screen: hint bar with its hotkeys, an actionable empty state, Esc goes back.

## GenieX facts (v0.3.14 — hard-won; do not "simplify" these away)

- Only `geniex infer -c npu|gpu|cpu|hybrid` truly forces compute. `geniex run --compute` is
  silently dropped; `geniex serve` cannot be steered (request-body compute fields are ignored;
  `nctx`/`ngl` apply only at model load). GGUF load default = hybrid, QAIRT bundle = npu.
- **Only Q4_0 GGUF has real Hexagon NPU kernels.** K-quants fall back to CPU kernels — never
  force `npu` on non-Q4_0 (`QuantRanker.NpuRank` encodes this; `ComputeAdvisor` enforces it).
- The Oryon CPU can beat the NPU on decode for small models; NPU wins prefill and power.
  Per-model measurement (the compute shootout) is the only reliable selector — that is what
  `Compute = "auto"` + `ComputeAdvisor` implement.
- `geniex infer <name>` without `:PRECISION` blocks forever on an interactive picker when
  multiple quants exist — always pass `name:PRECISION` and always set a process timeout.
- `geniex serve --keepalive` idle-unloads but holds a second RAM copy while loaded — guard
  RAM-heavy operations (shootouts) against a server-held copy.
- The OpenAI server honors `max_completion_tokens` (silently ignores `max_tokens`); SSE final
  usage chunks can carry `prompt_tokens=0` — keep the last non-zero value.
- Model store: `~/.cache/geniex/models/<publisher>/<model>` (`GENIEX_DATADIR` overrides).
  `geniex list` prints a U+2502 box table — child process streams must be read as UTF-8.

## Offload/onload safety invariants

- A local model is deleted **only after** the shelf copy is fully written and verified
  (file count + per-file lengths); onload mirrors this in reverse. Cancel/failure always
  removes the partial destination and keeps the source.
- Every shelf probe (external drive or UNC/NAS path) races a ~2s timeout — a dead NAS must
  never hang the UI. Offline shelves are a normal state, not an error.
- Each shelf copy carries a `shelf-entry.json` marker so `offload.json` can be rebuilt
  (`ImportShelf`) after a lost `~/.gqt`.

## Hygiene

- No secrets in the repo — the HF token and endpoint API keys live in `~/.gqt/settings.json`
  (plaintext at rest by design; local-only tool) and must never be logged or committed.
- `bin/`, `obj/`, and IDE folders are gitignored; never `git add -f` build output (it embeds
  machine-specific absolute paths).
