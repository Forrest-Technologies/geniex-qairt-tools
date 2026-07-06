# gqt console — Feature-Parity Specification (for 1:1 C# re-implementation)

Subject: the repository root (this toolkit). A PowerShell toolkit that finds HuggingFace models, converts them, and runs/serves them on a Qualcomm Snapdragon X2 Elite NPU via the `geniex` CLI runtime. The front door is the full-screen TUI `scripts\Show-Console.ps1` (4271 lines). This spec enumerates every screen, keybinding, data file, external command, and domain rule so the behavior can be reproduced exactly.

Function names are cited (e.g. `Show-ChatFrame`, `Get-RamFit`) so you can jump to source. Line numbers below refer to `scripts\Show-Console.ps1` unless noted.

---

## 1. Entry / dispatch

### 1.1 `gqt.ps1` (thin dispatcher)
- Signature: `param([string]$Verb)`. Intentionally NO `[CmdletBinding()]` so trailing tokens land in `$args` and splat with `@args` preserving named params/switches.
- Verb→script map (`$map`):
  | Verb | Script |
  |---|---|
  | `ui` | `Show-Console.ps1` |
  | `console` | `Show-Console.ps1` |
  | `setup` | `Install-Toolchain.ps1` |
  | `find` | `Find-Models.ps1` |
  | `check` | `Test-Model.ps1` |
  | `get` | `Get-ModelBundle.ps1` |
  | `convert` | `Convert-Model.ps1` |
  | `run` | `Invoke-Model.ps1` |
  | `serve` | `Start-Server.ps1` |
- No verb → runs `scripts\Show-Console.ps1` (the TUI is the front door).
- `help` verb, or unknown verb → prints usage (unknown verb also prints "Unknown verb: X"). Usage text lists verbs `ui | setup | find | check | get | convert | run | serve` plus example commands.
- Otherwise `& scripts\<mapped> @args`. Missing script file → `throw "Missing script: ..."`.
- Also launchable: double-click `console.cmd` (TUI) or `bootstrap.cmd` (prereqs). These `.cmd` files exist per README but are not in the read set.

### 1.2 TUI startup sequence (bottom of `Show-Console.ps1`, lines ~4448–4483)
1. If `[Console]::IsInputRedirected` or `IsOutputRedirected` → print "needs an interactive terminal" and return (no TUI).
2. `Enable-Vt` — P/Invoke `SetConsoleMode` to add `ENABLE_VIRTUAL_TERMINAL_PROCESSING` (0x0004) for classic conhost / PS 5.1.
3. `[Console]::OutputEncoding = UTF8`.
4. `$script:S = Get-Settings`; `Set-TokenEnv`; `Sync-ServerVars`.
5. Enter alt screen + hide cursor: `Write ESC[?1049h ESC[?25l`.
6. Save `TreatControlCAsInput`, set it `$true`.
7. `Initialize-TuiInput` — sets up raw `ReadConsoleInput` engine (mouse wheel, resize, modifiers); falls back to `[Console]::ReadKey` if P/Invoke fails.
8. Outer guard loop: `Show-MainScreen`; on throw, log to error.log via `Write-GqtLog 'main loop error'` and `Show-ErrorScreen ... 'main menu'`, then restart the menu (never dumps to shell).
9. `finally`: `Suspend-TuiInput`, restore `TreatControlCAsInput`, show cursor + leave alt screen (`ESC[?25h ESC[?1049l`).
10. Print "gqt console closed. Come back any time: .\gqt.ps1".

---

## 2. Main menu (`Show-MainScreen`, lines ~4399–4446)

Crumb: `Home`. Rendered via `Show-Menu` with `LabelWidth 28`, `FooterExtra 'Q quit   ? help'`, `Selected` remembered across iterations. Info line: "The whole pipeline in one place: search -> check -> download -> chat -> serve -> measure."

Exact items (Key → Label → Hint → opens):

| Key | Label | Hint | Opens |
|---|---|---|---|
| `1` | Find NPU-ready models | Qualcomm catalog ranked for your chipset | `Show-FindScreen` |
| `2` | Search HuggingFace | search + trending + NEWEST GGUF drops, readiness-checked | `Show-SearchScreen` |
| `3` | Check a model id | bundle / GGUF / not-runnable verdict + fixes | `Show-CheckScreen` |
| `4` | My models | downloaded models: sizes, RAM fit, delete | `Show-MyModelsScreen` |
| `5` | Chat | streaming chat IN this console, local NPU or remote API | `Show-ChatScreen` |
| `6` | Server | OpenAI endpoint on :`<port>` - bind IP, keep-alive, logs | `Show-ServerScreen` |
| `7` | Benchmarks | measure tok/s per model, compare runs | `Show-BenchScreen` |
| `8` | Convert a model | Local GGUF (no account) or Cloud w4a16 (max perf) | `Show-ConvertScreen` |
| `9` | Setup & doctor | toolchain checks + network diagnostics | `Show-DoctorScreen` |
| `0` | Settings | HF token, endpoints, server, chat defaults | `Show-SettingsScreen` |
| `?` | Help | keys, scrolling, chat commands | `Show-ConsoleHelp` |
| `q` | Quit | — | returns |

Note the re-keyed layout: **7=Benchmarks, 8=Convert, 9=Doctor, 0=Settings**.

Behavior:
- Each screen dispatch is wrapped in `try/catch`; a screen throw → `Show-ErrorScreen -Err $_ -Where <Label>` and returns to menu.
- `q` returns (exit). `Esc` (Show-Menu returns -1) does NOT quit directly — it triggers `Confirm-Tui 'Quit' @('Leave the gqt console?')`; only a confirmed Esc quits, otherwise selection resets to index 0.

---

## 3. Every screen (purpose, display, keys, actions, data, commands, edge cases)

### 3.0 Cross-cutting UI primitives used by all screens
- **`Show-Menu`** (line 1421): items `@{Key;Label;Hint}`; returns index or -1 on Esc. Keys: Up/Down (wrap), wheel (up=prev, down=next, wrapping), Home/End, Enter=select, Esc=-1, hotkey char matches any item's Key (case-insensitive). Selected row rendered inverse. `LabelWidth` default 34.
- **`Show-Picker`** (line 1475): scrollable rows with `-RowText`/`-RowColor` scriptblocks, `-HeadRow`, `-Info`, `-Keys` hashtable (char→action), `-KeysHint`. Returns `@{Action; Index}` where `Index` maps to caller's `$Rows`. Actions: `select` (Enter), `esc` (Esc; first Esc clears active filter, second returns esc), `empty` (no rows), or custom key action. `/` enters find-as-you-type filter (case-insensitive over plain RowText). Wheel scrolls 3 rows/notch. PgUp/PgDn/Home/End. Overlong non-selected rows fall back to truncated plain text (ANSI can't be safely truncated). Hotkey actions are ignored when the filtered view is empty (Index would be -1 → PS negative-index bug).
- **`Show-Pager`** (line 1078): scroll logs/long text. Wheel/Up/Dn/PgUp/PgDn/Home/End; `/` search (regex-escaped), Enter jumps to first match at/after top; `n`/`N` next/prev match (case-sensitive N via `-ceq`); `q` or Esc exits. Matches highlighted yellow, non-matches dim. Footer shows `top-end/total`.
- **`Show-Message`** (line 1295): header + lines + footer ("press any key to continue"). `Clear-KeyBuffer` first. Only a key dismisses (wheel/resize repaint).
- **`Confirm-Tui`** (line 1310): y/n prompt. `Clear-KeyBuffer` first. `[y] yes  [n / Esc] no`.
- **`Read-TuiInput`** (line 1371): one-line editor with cursor. Enter=accept (Trim), Esc=cancel (returns `$null`), Ctrl+U clear, Left/Right (+Ctrl word jump), Home/End, Delete, Backspace (+Ctrl word delete), Ctrl+W word delete, printable insert. Windowed view with ellipsis (`Get-EditView`).
- **`Show-Busy`** (line 1281): header + one yellow status line (transient progress).
- **`New-HeaderLines`** (line 1233): 3-line header. L1: bold-cyan ` GQT CONSOLE ` + dim `HuggingFace -> Snapdragon X2 Elite NPU` + right-aligned yellow crumb. L2 status: geniex (✓/~via python/✗ missing), hf-token (✓/✗), server (● :port / ○ off), chipset (stripped of `qualcomm-snapdragon-`), compute, ram free/total GB. Sheds segments if too wide. L3: horizontal rule.
- **`Invoke-Inline`** (line 1609): leave alt-screen (`ESC[?1049l ESC[?25h`), `Suspend-TuiInput`, `TreatControlCAsInput=$false`, print `== Title ==`, run `$Action` (catch → red ERROR), unless `-NoPause` wait for key, restore alt-screen + raw input, `Update-EnvStatus -Force`.

---

### 3.1 Find models (`Show-FindScreen`, line 3314)
- **Purpose:** the Qualcomm-published catalog ranked for readiness on the target chipset.
- **Displays:** picker rows `MODEL | SIZE | BEST PATH | RUNTIMES | QAIRT`. Info shows chipset, current filter, "unsupported: shown/hidden". Row color by Tier: 1=green, 2=yellow, 3=blue, else dim.
- **Data read:** `Get-Catalog` (see §6.1) — HF qualcomm org scan + `release_assets.json` per model; cached in `data\catalog-cache.json` (6h TTL, keyed by chipset).
- **Keys:** `[f]` filter (wildcard, e.g. `Qwen*`/`*VL*`; blank→`*`), `[r]` refresh (`Get-Catalog -Refresh`), `[a]` toggle show-all (unsupported Tier 9). Enter → `Show-ModelActionScreen <Model>`. Esc → return.
- **Edge cases:** malformed wildcard → message + reset filter to `*`. Empty view: if filter≠`*` reset; else if not showAll, auto-widen (showAll=true); else message about a HF hiccup (empty result cached 6h) and return. Filter matches `qualcomm/<filter>` OR `<filter>`.

### 3.2 Search HuggingFace (`Show-SearchScreen`, line 3407)
- **Purpose:** search ANY HF model or browse trending/newest GGUF; readiness-checked before download.
- **First menu (`LabelWidth 30`):** `[s]` Search by name; `[t]` Trending GGUF; `[n]` Newest GGUF drops; `[q]` Back. Info explains readiness verdict + SIZE~ estimation.
  - `s` → `Read-TuiInput` query → mode `@{Q=<q>; Sort='downloads'}`.
  - `t` → `@{Q=''; Sort='trendingScore'}`.
  - `n` → `@{Q=''; Sort='createdAt'}`.
- **Sorts cycle order:** `trendingScore`, `createdAt`, `downloads` (display names trending/newest/downloads).
- **HF query built:** `models?limit=40&direction=-1&sort=<sort>`; if `Q` add `&search=<esc>`; else `&filter=gguf&pipeline_tag=text-generation`.
- **Rows:** `MODEL | FMT | AGE | DL | LIKES | SIZE~ | FIT~`. FMT badge: `GGUF` (tag gguf or id matches gguf, green), `QC` (id like qualcomm/*, cyan). AGE from `createdAt` via `Format-Age`. SIZE~ from name via `Get-ApproxSizeFromName` (~0.62 GB/B). FIT~ via `Get-RamFit` on the estimate.
- **Keys:** `[s]` cyclesort; `[n]` new search (cancel keeps current results). Enter → `Show-ModelActionScreen`. Esc → return.
- **Edge cases:** empty results → message; if `Q` present, prompt for a new query; else return.

### 3.3 Check a model id (`Show-CheckScreen`, line 3501)
- **Purpose:** verdict entry point. `Read-TuiInput` for a repo id (info text warns of the `-w4a16` safetensors trap) → `Show-ModelActionScreen <id>`.

### 3.4 Model action screen (`Show-ModelActionScreen`, line 3211) — the hub
- **Purpose:** any HF id → readiness verdict → correct next actions. Calls `Get-Readiness` (see §6.4).
- **By status:**
  - `bundle`: green "READY - Qualcomm NPU bundle for <chipset>"; runtimes + QAIRT. Actions `[c]` Chat (in console), `[s]` Serve on :port, `[d]` Download raw bundle.
  - `gguf`: green "READY - GGUF (GenieX llama.cpp; hybrid NPU+CPU)"; tip Q4_0. Actions `[c]` Chat, `[s]` Serve, `[z]` Show quant sizes + RAM fit.
  - `blocked`: red "NOT RUNNABLE by GenieX as-is"; reason (raw safetensors / `<fmts>` quantized checkpoint / no GGUF and no bundle). Actions `[g]` Find a GGUF of this model, `[l]` Convert locally to GGUF.
  - `missing`: red "Repo not found - or gated/private"; if no HF token, yellow hint to Settings.
- **Common actions (all statuses):** `[o]` Open on huggingface.co (`Start-Process https://huggingface.co/<Id>`), `[r]` Re-check (`Get-Readiness`), `[q]` Back.
- **Handlers:**
  - `c` → `Start-Chat -Target $Id`.
  - `s` → `Start-ServerFor -Model $Id`.
  - `z` → `Get-HfGgufQuants` then a Show-Message listing quant/size/RAM-fit + current RAM.
  - `d` → `Invoke-Inline` running `Get-ModelBundle.ps1 -Model $Id -Chipset <chipset>`.
  - `g` → `Get-GgufAlternatives $r.BaseName`; if hits, `Show-Picker` (REPO/DOWNLOADS/LIKES) → selecting recurses into `Show-ModelActionScreen`.
  - `l` → `Start-LocalConvert -HfModel $r.Id.Split(':')[0]`.

### 3.5 My models (`Show-MyModelsScreen`, line 3508)
- **Purpose:** manage the geniex model store: sizes, RAM fit, delete, chat, benchmark.
- **Data:** `Get-StoreInfo` → store path, `Get-GeniexModels` (parses `geniex list`), total bytes, disk free.
- **Rows:** `MODEL | SIZE | PREC | RAM FIT` (RAM fit colored by `Get-RamFit`). Info shows store path, GB used, disk free, RAM-fit legend.
- **Keys:** `[c]` chat, `[b]` bench (endpoint), `[d]` delete, `[p]` pull, `[l]` bundles, `[x]` geniex freeform. Enter → `Show-CachedModelMenu`.
- **Empty store menu:** `[p]` Pull a model, `[b]` Local bundles + GGUFs, `[x]` Run a geniex command, `[q]` Back.
- **Edge case:** `$store.Models -eq $null` (geniex list failed) → error message + return. (Empty `@()` ≠ null: "empty" vs "couldn't read".)
- **Delete:** `Remove-GeniexModel` (line 3576): Confirm-Tui → `Invoke-GeniexCapture @('remove', <name>, '-y', '--skip-update')`; verify gone; if still present, show tail of output.

### 3.6 Cached model menu (`Show-CachedModelMenu`, line 3593)
Per-model actions: `[c]` Chat (in console), `[r]` Chat (raw geniex REPL — appends `:PRECISION`), `[b]` Benchmark tok/s (endpoint), `[u]` Compute shootout, `[s]` Serve / endpoint info, `[o]` Open on HF, `[d]` Delete from disk, `[q]` Back. The `s` and `r` handlers append the first precision as `name:PREC` (a bare name makes `geniex infer` stop at an interactive precision picker → looks hung).

### 3.7 Local bundles (`Show-BundlesScreen`, line 3668)
- **Purpose:** repo-local `.\bundles` folder (downloaded/exported QNN bundles + GGUF dirs) via `Get-LocalBundles`.
- **Rows:** `NAME | TYPE | SIZE | MODIFIED` (type=`gguf` if any *.gguf recursively, else `bundle`). Sorted by Modified desc.
- **Keys:** `[d]` delete (Confirm-Tui → `Remove-Item -Recurse -Force`). Enter → submenu `[c]` Chat with this bundle (`Start-Chat -Target <path> -IsBundlePath`), `[o]` Open folder (`explorer.exe`), `[q]` Back.
- **Empty** → message + return.

### 3.8 geniex freeform (`Invoke-GeniexFreeform`, line 3718)
`Read-TuiInput` default `list` → `Invoke-Inline` running `geniex <args>` (or `python -m geniex <args>`). Splits args on whitespace.

### 3.9 Chat entry (`Show-ChatScreen`, line 3732)
- **Purpose:** pick where (local geniex or configured external endpoint) then a model, then chat.
- If >1 endpoints, a menu to choose (Info: "Where do you want to chat?"). Hints show BaseUrl + api-key state; local = "this laptop - models load on demand".
- Local: `Confirm-ServerUp` (auto-start). Then `Select-ServedModel` → `Start-TuiChat -Endpoint -Model -SizeBytes`. Adds selected model name to recents (local only).

### 3.10 Chat session — see §4 (full depth).

### 3.11 Server (`Show-ServerScreen`, line 3763) — see §8.

### 3.12 Benchmarks (`Show-BenchScreen`, line 3077)
- **Purpose:** history of decode tok/s / TTFT / load runs, per-model; compare.
- **Data:** `Get-BenchHistory` from `data\benchmarks.json` (reversed newest-first for display).
- **Rows:** `WHEN | MODEL | COMPUTE | DECODE | TTFT | LOAD | SIZE`. COMPUTE `server` = endpoint path; npu/hybrid/cpu/gpu = shootout rows.
- **Keys:** `[r]` endpoint run, `[c]` compute shootout, `[d]` delete entry (by object identity). Enter → `Show-BenchResult`. Esc → return.
- **Empty history** → menu with `[r]`, `[c]`, `[q]`.
- Pickers route to `Start-BenchPick 'endpoint'|'shootout'` (line 3126): pick a downloaded model; endpoint → `Confirm-ServerUp` + `Invoke-GqtBenchmark`; shootout → `Invoke-ComputeShootout`.

### 3.13 Convert (`Show-ConvertScreen`, line 3978) — see §10.

### 3.14 Setup & doctor (`Show-DoctorScreen`, line 4026) — see §9.

### 3.15 Chat endpoints (`Show-EndpointsScreen`, line 4152) — external OpenAI-compatible endpoints (see §7.2).

### 3.16 Settings (`Show-SettingsScreen`, line 4251) — see §7.

### 3.17 Help (`Show-ConsoleHelp`, line 4370)
`Show-Pager 'Help'` with static text: NAVIGATION (Up/Down/wheel, Enter/Esc, PgUp/PgDn/Home/End, `/` filter, hotkeys), CHAT (streaming, wheel/PgUp scroll mid-reply, Shift+Enter, Up/Down history, `/help`), PAGERS, GOOD TO KNOW (server runs hidden, Q4_0 = NPU offload, crash → error.log + back to menu).

### 3.18 Error screen (`Show-ErrorScreen`, line 406) — see §11.

### 3.19 Pull prompt (`Start-PullPrompt`, line 3657)
`Read-TuiInput` repo id → `Show-PullQuantFlow`; on success "Downloaded. It is now in My models."

---

## 4. Chat screen in depth (`Start-TuiChat`, line 2391)

### 4.1 State object `$st`
`Endpoint, Model, Msgs (List), Hist (List of rendered lines), ScrollUp, LastTotal, LastPromptTok, W (width), FitTxt, Buf (draft), Cur (cursor), HistIdx, HistStash, Opt`. `Opt` = `@{MaxTokens; Temperature; Nctx; Ngl=-1; Think}` seeded from settings. System prompt (if any) is added as first message. On open, if RAM fit verdict is `evict`/`disk`, a warning Show-Message.

### 4.2 SSE streaming (`Invoke-ChatStream`, line 968)
- POSTs `<BaseUrl>/chat/completions` via `System.Net.Http.HttpClient` (60-min timeout, `ResponseHeadersRead`). Body: `model`, `messages` (role/content only over the wire), `stream=true`, `stream_options={include_usage:true}`.
- Token cap: **local endpoint → `max_completion_tokens`** (geniex ignores `max_tokens`); **external → `max_tokens`**.
- `temperature` sent if non-empty. **Local only** load-time options: `nctx` (if >0), `ngl` (if ≥0), `enable_think` (bool).
- Auth header `Bearer <cleaned ApiKey>` if key set.
- Reads SSE lines starting `data:`; `[DONE]` ends. Captures `usage` (prompt/completion tokens), `finish_reason`, and `delta.content` (calls `$OnDelta`). Records `TtftMs` at first non-empty delta.
- Cancel: Esc or Ctrl+C via `$OnEvent` pump (checked before send completes and per-line, plus during 120ms waits). On cancel → `cts.Cancel()`, `Cancelled=$true`.
- Returns `@{Content; Usage; TtftMs; TotalMs; Cancelled; Error; FinishReason}`. HTTP non-2xx → `Error='HTTP <code> <phrase> <body-300chars>'`.

### 4.3 Hidden server lifecycle (see §8 for full)
- `Confirm-ServerUp` (line 882): if port up, probe `/models` 3× (700ms apart); if answers → true; if "ours but warming" → true; if a foreign process squats the port → message; else `Start-GqtServer`.
- On a chat error where the local server stopped answering: append yellow note, `Save-ServerStateFile $null`, `Confirm-ServerUp` (restart).

### 4.4 Rendering (`Show-ChatFrame`, line 1993)
- Layout: header / model line / rule / transcript view / scroll rule / (slash hints) / input editor / footer.
- Model line: `Model` (truncated) + optional `@ <endpoint name>` (yellow, external) + `FitTxt` badge + `ctx N/M tok` (from `LastPromptTok` vs `Opt.Nctx` or 4096).
- If width changed → `Invoke-ChatRebuild` (re-wrap whole transcript).
- **View-freeze:** while `ScrollUp>0`, appended lines don't drag the view (ScrollUp is adjusted by the delta). Scroll rule when scrolled up shows `▼ N lines below ─ Ctrl+End: latest` in yellow.
- **Markdown-lite** (`Format-ChatTurn`, `Get-MdBlocks`, `Format-MdInline`): fenced code blocks get a `│` gutter (yellow text) + `───` rule with lang label; `<think>…</think>` sections rendered dim as "(thinking)"; headings `#..######` bold-cyan; list indents preserved; inline `` `code` `` yellow and `**bold**` bold. User turns cyan `>`; system turns dim `sys:`.
- **Live stats footer** during stream (`Show-ChatStreamFrame`, line 2129): "streaming ~N tok X tok/s Ys   Esc stop   wheel/PgUp scroll   type your next message". Throttled to 80ms repaints (`Invoke-ChatCompletion` `$onDelta`).
- **Waiting spinner** (`$onWait`): `|/-\` + "waiting for the model (the server may be loading it into RAM)  Ns".
- **Post-reply stats** (`Get-ChatStatsLine`, line 1869): `● <tok/s>   <N> tok   first token Xs   total Ys   prompt N tok`. tok/s = `(ctok-1)/(decodeMs/1000)` when ctok>1 and decodeMs>200. If no usage, ctok estimated as `Content.Length/4`.

### 4.5 Input / keybindings (main loop lines 2434–2574)
| Key | Action |
|---|---|
| Enter | Send (Trim). Slash command if starts `/` and no newline. |
| Shift/Ctrl/Alt+Enter, or Enter with input queued (`Test-KeyQueued`) | Insert newline (paste heuristic) |
| wheel / PgUp / PgDn | Scroll transcript (PgUp/Dn = max(5, height-14)) |
| Ctrl+Home / Ctrl+End | Jump to top / newest (ScrollUp 1000000 / 0) |
| Esc | Open chat menu (`Show-ChatMenu`); while streaming = stop |
| Tab | Complete a `/command` (single hit completes+space; multiple → longest common prefix) |
| Up / Down | Prompt history (single-line) OR move between draft lines (multi-line). History shared across sessions. |
| Left/Right (+Ctrl word), Home/End (per logical line), Delete, Backspace (+Ctrl word), Ctrl+W, Ctrl+U | Draft editing |
| printable | insert at cursor, reset HistIdx |

Type-ahead: you can keep typing a next message while a reply streams (`$onEvent` in `Invoke-ChatCompletion` handles Backspace + printable + scroll + cancel).

### 4.6 Slash commands (`$script:ChatSlashCmds`, line 2061; dispatch `Invoke-ChatSlash`, line 2240)
Complete list (Cmd / Args / Desc):
| Cmd | Args | Behavior |
|---|---|---|
| `/help` | — | `Show-ChatHelp` pager (keys + commands) |
| `/new` (alias `/clear`) | — | Clear conversation (keep system msg + model); reset scroll/prompt-tok |
| `/model` | — | `Select-ServedModel` → switch model, update fit badge |
| `/system` | `[text]` | Set system prompt; `off`=clear; blank arg → `Read-TuiInput`; persisted to settings; rebuilds Msgs |
| `/params` | — | `Show-ChatParams` (max tokens/temp/ctx/think) |
| `/temp` | `<0..2\|off>` | Set temperature (regex `^\d+(\.\d+)?$` else clear); persisted |
| `/max` | `<n\|off>` | Set max tokens (int else 0); persisted |
| `/ctx` | `<n\|off>` | Set nctx (int else 0); persisted; "applies when the model reloads" |
| `/think` | `[on\|off]` | Toggle/set thinking; persisted |
| `/retry` | — | Remove last assistant msg, rebuild, `Invoke-ChatCompletion` |
| `/copy` | — | Copy last reply (strips `<think>…</think>`) to clipboard (`Copy-TextToClipboard`) |
| `/save` | — | `Save-ChatTranscript` → markdown in `~\.gqt\transcripts` |
| `/repl` | — | `Start-ReplChat` (local only; else yellow note) |
| `/quit` (alias `/exit`) | — | Leave chat |
| (default) | — | "unknown command … (/help lists everything)" |

`Get-ChatSlashHints` (line 1976) shows a live palette while typing `/xxx`; capped so ≥3 transcript rows stay visible.

### 4.7 Chat menu (`Show-ChatMenu`, line 2591)
Esc opens: `[r]` Resume, `[m]` Switch model, `[n]` New conversation, `[g]` Regenerate last (=/retry), `[c]` Copy last, `[s]` System prompt, `[p]` Parameters, `[t]` Save transcript, `[h]` Help; if local `[x]` Drop to raw geniex REPL (forces compute); `[q]` Leave chat.

### 4.8 Prompt history (`Get-ChatInputHistory`/`Add-ChatInputHistory`, lines 2078–2105)
Stored in `~\.gqt\chat-history.json` (JSON string array, max 200, dedupes consecutive). Shared across all chats/sessions.

### 4.9 REPL fallback (`Start-ReplChat`, line 1717)
Drops out of the TUI into raw `geniex infer` via `Invoke-Model.ps1` — the ONLY path that can force the compute unit (npu/gpu/cpu/hybrid). Warns if server running (may hold RAM) and if compute=npu on a non-Q4_0 quant (weak Hexagon support → forcing npu can be slower than hybrid).

---

## 5. Data & persistence

| Path | Written by | Purpose / schema |
|---|---|---|
| `~\.gqt\settings.json` | `Save-Settings` (line 361) | All settings (see §5.1). JSON depth 6, UTF8. |
| `~\.gqt\server.json` | `Save-ServerStateFile` (line 765) | Hidden-server state: `{Pid, Bind, Port, KeepAlive, StartedAt(ISO), LogPath}`. Deleted on stop. |
| `~\.gqt\logs\error.log` | `Write-GqtLog` (line 392) | Crash log: timestamp + message + exception type/message + PositionMessage + ScriptStackTrace (appended). |
| `~\.gqt\logs\server-YYYYMMDD-HHMMSS.log` (+`.err.log`) | `Start-GqtServer` | Captured stdout/stderr of `geniex serve`. |
| `~\.gqt\chat-history.json` | `Add-ChatInputHistory` | JSON string array of prompt inputs (max 200). |
| `~\.gqt\transcripts\chat-YYYYMMDD-HHMMSS.md` | `Save-ChatTranscript` (line 1886) | Markdown transcript: `# gqt chat transcript`, model/date, `## <role>` sections. |
| `data\catalog-cache.json` | `Get-Catalog` | `{FetchedAt(ISO), Chipset, Rows:[…]}`. 6h TTL, invalidated on chipset change. Row shape: `{Model, SizeB, Tier, Best, Runtimes(csv), QAIRT, Likes, Downloads}`. |
| `data\benchmarks.json` | `Save-BenchHistory` (line 2867) | JSON array. Row: `{At, Model, LoadS, TtftS, DecodeTps, PrefillTps, Tokens, Nctx, Compute, SizeGB}`. |
| `data\chipsets.json` | (static; read-only) | Chipset ids/aka/class/notes, runtimes, precisions reference. |

Paths (top of file, lines 43–58): `RepoRoot` = parent of scripts dir; `BundleDir` = `RepoRoot\bundles`; `DataDir` = `RepoRoot\data`; `GqtDir` = `$HOME\.gqt`. `HfApi` = `https://huggingface.co/api`. `Get-GeniexStoreDir` = `$env:GENIEX_DATADIR` or `$HOME\.cache\geniex`.

### 5.1 settings.json keys (defaults, `Get-Settings` line 328)
| Key | Default | Notes |
|---|---|---|
| `HfToken` | `''` | Cleaned to printable ASCII (`Get-CleanToken`). Exported as env (see §7.3). |
| `Chipset` | `qualcomm-snapdragon-x2-elite` | Changing clears catalog cache. |
| `Compute` | `npu` | REPL-only forced compute unit (npu/hybrid/gpu/cpu). |
| `MaxTokens` | `0` | 0 = geniex default. |
| `Nctx` | `0` | 0 = geniex default (4096). |
| `RecentModels` | `@()` | Last 10 (`Add-Recent`). |
| `ServerBind` | `127.0.0.1` | 127.0.0.1 / 0.0.0.0 / specific IP. |
| `ServerPort` | `18181` | 1–65535. |
| `ServerKeepAlive` | `300` | Idle unload seconds. |
| `Temperature` | `''` | '' = endpoint default. |
| `Think` | `$true` | `enable_think`. |
| `SystemPrompt` | `''` | |
| `Endpoints` | `@()` | Array of `{Name, BaseUrl, ApiKey}`. |

`Sync-ServerVars` (line 369) derives: `ServerPort` (int), `ConnectIp` (loopback unless bound to a specific interface IP), `BaseUrl` = `http://<ConnectIp>:<port>/v1`.

---

## 6. Domain logic to port

### 6.1 Catalog fetch + ranking (`Get-Catalog`, line 685; also `Find-Models.ps1`)
- Cache: if not `-Refresh` and cached <6h and same chipset → use `Rows`.
- Fetch: `Invoke-Hf 'models?author=qualcomm&filter=llm&limit=100'`. For each model, GET `https://huggingface.co/<id>/resolve/main/release_assets.json`.
- Per model detect: `hasQairtX` (chipset_assets.<chipset>.geniex_qairt), `hasGenie` (.genie), `hasGguf` (any `universal_assets.geniex_llamacpp`), and QAIRT version (`tool_versions.qairt`).
- **Tier:** 1=geniex_qairt (NPU best), 2=genie (NPU legacy), 3=gguf only, 9=none. `Best` labels: `NPU best`/`NPU legacy`/`gguf only`/`none`. `Runtimes` csv from `geniex_qairt`/`genie`/`llamacpp`.
- Size parse from id: `(\d+(\.\d+)?)\s*[bB]\b` or `(\d+(\.\d+)?)[bB](?:-|_|$)`, else +Infinity.
- **Sort:** `Tier`, `SizeB`, then `Likes` desc.

### 6.2 RAM-fit verdicts (`Get-RamFit`, line 510)
- Inputs: `SizeBytes`, `Nctx` (default 4096 if ≤0).
- `overhead = max(768MB, SizeBytes*0.08) + (Nctx/4096)*512MB`. `need = SizeBytes + overhead`. `free = FreePhysicalMemory`.
- Verdicts (returns `{Verdict; Badge; Color; Detail}`):
  - `need ≤ free*0.92` → **fits** / `RAM OK` / green.
  - `need ≤ free*1.15` → **tight** / `TIGHT` / yellow ("close other apps").
  - `need ≤ total*0.9` → **evict** / `SWAPPY` / yellow ("Windows will page other apps out").
  - else → **disk** / `ON DISK` / red ("will stream from disk, SLOW").
  - size/total unknown → `unknown` / `?` / dim.

### 6.3 Quant NPU ranking (`Get-QuantNpuRank`, line 2769) — lower is better
`Q4_0`→0; `Q4_K|IQ4|Q4_1|Q4`→1; `Q5`→2; `Q6|Q8_0`→3; `Q3|IQ3`→4; `Q2|IQ2|IQ1`→5; `F16|BF16|F32`→6; default→4.

### 6.4 Readiness (`Get-Readiness`, line 630; mirrors `Test-Model.ps1`)
- GET `models/<Id>`. From siblings/tags: `HasSafetensors`, `QuantFmts` (tags matching `compressed-tensors|awq|gptq|fp8|mlx|exl2`), `hasGguf` (`.gguf` file or `gguf` tag).
- GET `release_assets.json`; if a precision has `chipset_assets.<chipset>` → Status=`bundle`, collect Runtimes + QAIRT.
- Else `gguf` if hasGguf, else `blocked`. `missing` when the models API call returns nothing.
- `BaseName`: repo leaf stripped of trailing quant tokens (`$script:QuantTokens` = `w4a16|w8a16|w4a8|fp8|fp16|bf16|int4|int8|awq|gptq|gguf|mlx|exl2|[0-9]+bit|nvfp4|mxfp4|qad|quantized`).

### 6.5 HF API queries used (`Invoke-Hf`, line 618 — adds `User-Agent: gqt-console`, `Authorization: Bearer <token>` if set)
- Catalog: `models?author=qualcomm&filter=llm&limit=100`.
- Model info: `models/<id>` and `models/<id>?blobs=true` (for file sizes).
- Release manifest: `https://huggingface.co/<id>/resolve/main/release_assets.json`.
- GGUF alternatives: `models?search=<esc>&limit=50` filtered to gguf, sorted downloads desc, top 10.
- Search: `models?limit=40&direction=-1&sort=<trendingScore|createdAt|downloads>` [+`&search=<esc>` or `&filter=gguf&pipeline_tag=text-generation`].
- Token validation: `whoami-v2`. Doctor probe: `models?limit=1`.

### 6.6 GGUF quant discovery (`Get-HfGgufQuants`, line 2735)
`models/<id>?blobs=true` → group `.gguf` siblings (skip `imatrix`), strip `-NNNNN-of-NNNNN`, extract quant token (regex `I?Q\d+_[A-Z0-9_]+|Q\d+|F16|F32|BF16|MXFP4|IQ\d+`, else filename stem), sum multi-part sizes. Returns rows `{Quant, SizeBytes, Files}` sorted by size.

### 6.7 Pull quant flow (`Show-PullQuantFlow`, line 2783)
- Lists quants with size + RAM fit. If not a GGUF repo (`Get-HfGgufQuants` throws / empty) → `Invoke-PullModel $Id` (let geniex figure it out).
- **Recommend:** among quants that fit (FitRank ≤1 i.e. fits/tight), the most NPU-friendly (`Get-QuantNpuRank`), ties → larger (quality). Tag `BEST: NPU` if NpuRank 0 else `BEST HERE`; preselect it. Rows sorted by size.
- Guards: SWAPPY/ON DISK → Confirm-Tui; download > (disk free − 5GB) → refuse with message.
- Pull `<Id>:<Quant>` via `Invoke-PullModel`.

### 6.8 `geniex list` parsing (`Get-GeniexModels`, line 555)
`Invoke-GeniexCapture @('list','--skip-update')`. Returns `$null` if geniex unavailable or output contains "GenieX is not installed" / "geniex error:". Parses box-drawing table split on `│`/`|`, skips header/border rows, columns → `{Name, SizeBytes, SizeTxt, Precisions}`. `ConvertFrom-SizeText` parses `29 GiB`/`6.4 GiB`/`800 MiB`/`1.2 TB`.

### 6.9 Benchmark parsing (`Invoke-GqtBenchmark`, line 2875 — endpoint path)
3 phases against local server: (1) load probe (bare `{model}` POST, fallback to 1-token stream), Clear-KeyBuffer; (2) warm-up 8 tokens; (3) measured run 256 tokens, prompt = "Write a detailed, flowing 400-word essay …", temp 0.7. Computes `DecodeTps=(ctok-1)/(decodeMs/1000)`, `PrefillTps=ptok/(ttft/1000)`. Row saved with `Compute='server'`.

### 6.10 Compute shootout (`Invoke-ComputeShootout`, line 2972)
For each unit in `npu, hybrid, cpu, gpu`: `geniex infer <name:prec> -p "Write a short story about a lighthouse keeper." --max-tokens 128 -c <unit> --verbose --skip-update`. Parses geniex's own stats: `decode speed: X tok/s`, `prompt speed: X tok/s`, `decode tokens: N`. Winner = highest DecodeTps. Successful rows saved (Compute=unit). Offers to set the winning unit as `Compute` default.

### 6.11 Server start/stop/test — see §8. GGUF vs bundle detection — see §6.4 (Status). Delete — `geniex remove <name> -y --skip-update` (§3.5).

---

## 7. Settings screen (`Show-SettingsScreen`, line 4251)

Crumb `Settings`, `LabelWidth 28`. Info: "Saved to <path>. HF token also exported as HF_TOKEN / HUGGING_FACE_HUB_TOKEN for every tool this console launches."

| Key | Label | Effect |
|---|---|---|
| `h` | HuggingFace token | `Read-TuiInput` (blank=remove); `Get-CleanToken`; save; validate via `whoami-v2` (green "logged in as X" / yellow rejected). Rejects a token that cleans to empty. |
| `e` | Chat endpoints… | `Show-EndpointsScreen` |
| `s` | Server config… | `Show-ServerConfig` |
| `c` | Target chipset | Menu from `data\chipsets.json` `.chipsets`; sets `Chipset`, clears `$script:Catalog`, saves. |
| `u` | Compute unit (REPL) | Menu npu/hybrid/gpu/cpu (with hints); saves. |
| `m` | Max tokens | int or 0 |
| `n` | Context size | int or 0 |
| `t` | Temperature | `^\d+(\.\d+)?$` else '' |
| `k` | Thinking mode | toggle |
| `l` | View error log | `Show-Pager` tail 400 of error.log |
| `x` | Clear recent models | `RecentModels=@()` |
| `q` | Back | |

### 7.1 Server config (`Show-ServerConfig`, line 3865)
- `[b]` Bind address: menu 127.0.0.1 / 0.0.0.0 / custom (custom validated `^\d{1,3}(\.\d{1,3}){3}$`).
- `[p]` Port (1–65535).
- `[k]` Idle keep-alive: menu 60/300/1800/86400/custom.
- On leaving with a change while OUR server is alive → offer restart with new config.

### 7.2 Chat endpoints (`Show-EndpointsScreen`, line 4152)
List of external endpoints. `[a]` Add (name, base URL ending `/v1` — must be http(s), api key optional). Selecting one → submenu: `[t]` Test connection (GET /models), `[c]` Chat now, `[n]` Rename, `[u]` Change URL, `[k]` Change API key (blank removes), `[d]` Remove. `Test-EndpointInteractive` lists up to 8 model ids or reports the error (some servers lack /models → manual model id later).

### 7.3 Environment variables exported to children (`Set-TokenEnv`, line 380)
If HfToken set: `HF_TOKEN` and `HUGGING_FACE_HUB_TOKEN` = token; else both set to `$null`. Called on load and after every `Save-Settings`.

---

## 8. Server screen (`Show-ServerScreen`, line 3763)

- **Status probe:** `Get-ServerDetail` (line 774) — `Test-Port` (against `ConnectIp`, i.e. custom bind IP if bound to a specific interface), owner PID/name via `Get-NetTCPConnection`, `Mine` if PID matches server.json, and `/models` list. `Update-EnvStatus` refreshes `SrvOn` every 5s.
- **Displays:** RUNNING (green ●, base_url, pid/name, ours/outside) with bind/keepalive if ours; LAN URLs when bound to 0.0.0.0 (`Get-LanUrls`, line 3181 — all IPv4 except 127./169.254.); served model count. STOPPED (○) with configured bind/port/keepalive. Reminder: any api key works, keep 127.0.0.1 unless LAN trusted.
- **Actions (running):** `[t]` Send test chat, `[m]` List served models (pager), `[l]` View server log (pager, tail 400 of .log + .err.log), `[x]` Stop server (Confirm-Tui), `[b]` Restart with current config. **(stopped):** `[s]` Start server. **Always:** `[c]` Configure, `[r]` Refresh status, `[q]` Back.
- **Start (`Start-GqtServer`, line 801):** `geniex serve --skip-update --host <bind>:<port> --keepalive <ka>` hidden with stdout/stderr redirected to logs; save server.json; poll up to 40×500ms for port; if process exits early show log tail. Falls back to `python -m geniex`.
- **Stop (`Stop-GqtServer`, line 856):** kill child processes (Win32_Process ParentProcessId) then the PID; delete server.json; poll port down.
- **Test-Port** uses a 250ms async TcpClient connect against `ConnectIp`.

---

## 9. Doctor screen (`Show-DoctorScreen`, line 4026)

Runs `Update-EnvStatus -Force` + checks, rendering `✓`/`✗`/`○` lines:
- **python** (+`python --version`), **git**, **geniex** (`geniex --version`; note if only `python -m geniex`), **llama-quantize** (path or "needed only for local GGUF conversion"), **export env** (`.venv-export`), **huggingface** (`models?limit=1` reachable), **hf token** (valid via `whoami-v2` → "logged in as X" / rejected / not set), **memory** (free/total), **model store** (path + disk free).
- **Actions:** `[b]` Install base prerequisites (`Setup-Prerequisites.ps1`), `[l]` Download llama.cpp quantizer (`Setup-Prerequisites.ps1 -DownloadLlamaCpp`), `[g]` Install GenieX runtime (`Install-Toolchain.ps1`), `[e]` Set up cloud-export env (`Install-Toolchain.ps1 -ForExport -SkipGeniex [-AiHubToken]`), `[u]` **Update GenieX runtime** (`geniex update` or `python -m pip install --upgrade geniex`), `[n]` Network diagnostics, `[r]` Re-check, `[q]` Back.
- **Network diagnostics (`Show-NetworkDiagnostics`, line 4111):** HEAD probes to huggingface.co, HF API, HF CDN, aihub.qualcomm.com; lists proxy env vars (HTTPS_PROXY/HTTP_PROXY/ALL_PROXY/NO_PROXY); guidance for "Unable to reach the model hub".

---

## 10. Convert wizards (`Show-ConvertScreen`, line 3978)

Menu: `[1]` Local — HF to GGUF Q4_0; `[2]` Cloud — AI Hub w4a16 QNN; `[q]` Back. Info describes the friction ladder.

### 10.1 Local (`Start-LocalConvert`, line 3951 → `Convert-Model.ps1 -Mode Local`)
- Prompt HF repo id / local path (if not supplied by caller).
- Quant menu: `[1]` Q4_0 (RECOMMENDED — best Hexagon NPU), `[2]` Q4_K_M (better quality, weaker NPU), `[3]` Q8_0 (near-lossless, biggest).
- `Invoke-Inline` running `Convert-Model.ps1 -Mode Local -HfModel <id> -Quant <q> [-SetupTools if convert_hf_to_gguf.py missing]`.
- Script does: `python convert_hf_to_gguf.py <model> --outfile <f16> --outtype f16`; `llama-quantize <f16> <q>.gguf <Quant>`; removes f16. `-SetupTools` clones `ggml-org/llama.cpp` + pip installs `gguf transformers numpy sentencepiece protobuf torch`. GGUF-repo shortcut and missing-quantizer fallback handled.

### 10.2 Cloud (`Convert-Model.ps1 -Mode Cloud`)
- If `.venv-export` missing → Confirm-Tui then optionally take AI Hub token → `Install-Toolchain.ps1 -ForExport -SkipGeniex [-AiHubToken]`.
- Prompt qai-hub package (underscores, e.g. `qwen3_4b`), context length (optional).
- `Invoke-Inline` running `Convert-Model.ps1 -Mode Cloud -ModelPackage <pkg> -Chipset <chip> -InstallExtra [-ContextLength N]`.
- Script does: verify AI Hub token (`qai-hub list-devices`), `pip install qai-hub-models[<extra>]`, `python -m qai_hub_models.models.<pkg>.export --chipset <chip> --skip-profiling --output-dir <bundle> [--context-length N]`.

---

## 11. Cross-cutting

- **Crash guard:** each main-menu dispatch and the outer loop is `try/catch` → `Show-ErrorScreen` (logs to `~\.gqt\logs\error.log`, shows message, returns to menu). Never dumps to shell.
- **Key-buffer clearing (`Clear-KeyBuffer`, line 1289):** before Show-Message/Confirm-Tui and after blocking benchmark loads, so mashed keys don't answer the next prompt. Raw path uses `FlushConsoleInputBuffer`.
- **Width/height clamps:** `Get-Width` 60–170 (default 120); `Get-Height` ≥15 (default 35). `Trunc`/`PadText` clip to frame; overlong colored rows fall back to truncated plain text.
- **Colors/theme (ANSI, built from codepoints):** R(reset), Bold, Dim(90), Cyan(96), Grn(92), Yel(93), Red(91), Blu(94), Inv(7 reverse-video for selection/cursor).
- **Glyphs (`$script:GL`):** Ok `✓`(2713), No `×`(00D7), DotOn `●`(25CF), DotOff `○`(25CB), Hr `─`(2500), Ell `…`(2026), UpTri `▲`(25B2), DnTri `▼`(25BC), Bar `│`(2502).
- **Alt-screen handling:** enter `ESC[?1049h`+hide cursor `ESC[?25l` at start; `Invoke-Inline` toggles out/in for child console work; leave on exit. `Render` (line 1219) homes cursor (`ESC[H`), writes each line + `ESC[K` (clear-to-EOL), then `ESC[0J` (clear below).
- **Input engine (`GqtIn`):** `ReadConsoleInput`-based for mouse wheel + resize + true modifiers (Shift/Ctrl/Alt); disables QuickEdit; `Read-TuiEvent` returns `key`/`wheel`/`delta`/`resize`. `Suspend/Resume-TuiInput` around child processes. `Test-KeyQueued` (paste-newline heuristic), `Test-PrintableEvent`.
- **Token cleaning (`Get-CleanToken`):** strips non-printable-ASCII (`[^\x21-\x7E]`) — pasted tokens with BOM/newlines used to crash HTTP header assignment.

---

## Appendix A — Numbered list of ALL screens/menus

1. Main menu / Home (`Show-MainScreen`)
2. Find models (`Show-FindScreen`)
3. Search HuggingFace — entry menu + results (`Show-SearchScreen`)
4. Check a model id (`Show-CheckScreen`)
5. Model action screen — readiness verdict + actions (`Show-ModelActionScreen`)
6. GGUF alternatives picker (inside `Show-ModelActionScreen` `[g]`)
7. My models (`Show-MyModelsScreen`)
8. Cached model menu (`Show-CachedModelMenu`)
9. Local bundles (`Show-BundlesScreen`) + its per-bundle submenu
10. geniex freeform command (`Invoke-GeniexFreeform`)
11. Pull model prompt (`Start-PullPrompt`)
12. Pull quant flow / download picker (`Show-PullQuantFlow`)
13. Chat entry / endpoint chooser (`Show-ChatScreen`)
14. Select served model picker (`Select-ServedModel`)
15. TUI chat session (`Start-TuiChat`)
16. Chat menu (Esc) (`Show-ChatMenu`)
17. Chat parameters (`Show-ChatParams`)
18. Chat help pager (`Show-ChatHelp`)
19. Server screen (`Show-ServerScreen`)
20. Server config (`Show-ServerConfig`)
21. Benchmarks screen (`Show-BenchScreen`)
22. Benchmark model picker (`Start-BenchPick`)
23. Benchmark result (`Show-BenchResult`)
24. Compute shootout result (`Invoke-ComputeShootout`)
25. Convert screen (`Show-ConvertScreen`)
26. Local convert wizard (`Start-LocalConvert`)
27. Setup & doctor (`Show-DoctorScreen`)
28. Network diagnostics (`Show-NetworkDiagnostics`)
29. Chat endpoints (`Show-EndpointsScreen`) + per-endpoint submenu
30. Settings (`Show-SettingsScreen`)
31. Console help pager (`Show-ConsoleHelp`)
32. Error screen (`Show-ErrorScreen`)
33. Quit confirmation (`Confirm-Tui` from Home)
34. Generic pager (`Show-Pager`), generic picker (`Show-Picker`), generic menu (`Show-Menu`), message (`Show-Message`), confirm (`Confirm-Tui`), input (`Read-TuiInput`) — reusable primitives.

## Appendix B — Chat slash commands
`/help`, `/new` (alias `/clear`), `/model`, `/system [text|off]`, `/params`, `/temp <0..2|off>`, `/max <n|off>`, `/ctx <n|off>`, `/think [on|off]`, `/retry`, `/copy`, `/save`, `/repl`, `/quit` (alias `/exit`).

## Appendix C — Persisted data files
- `~\.gqt\settings.json` — all user settings (HF token, chipset, compute, max-tokens, nctx, recents, server bind/port/keepalive, temperature, think, system prompt, external endpoints).
- `~\.gqt\server.json` — hidden-server state (Pid, Bind, Port, KeepAlive, StartedAt, LogPath).
- `~\.gqt\chat-history.json` — shared prompt input history (max 200 strings).
- `~\.gqt\transcripts\chat-*.md` — saved chat transcripts (markdown).
- `~\.gqt\logs\error.log` — crash log.
- `~\.gqt\logs\server-*.log` / `server-*.err.log` — geniex serve output.
- `data\catalog-cache.json` — Qualcomm catalog cache (6h TTL, per chipset).
- `data\benchmarks.json` — benchmark + shootout history.
- `data\chipsets.json` — static chipset/runtime/precision reference.
