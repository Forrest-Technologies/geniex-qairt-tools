# SharpConsoleUI — Code-Level API Reference

> Grounded reference for building a full TUI app on **SharpConsoleUI** (repo `nickprotop/ConsoleEx`, branch `master`).
> Every API below was read from a real source/doc file in that repo; the source path is cited per section.
> Where the published NuGet docs disagree with the source, the **source wins** and the discrepancy is called out.

## Package facts

| Fact | Value | Source |
|---|---|---|
| NuGet package id | `SharpConsoleUI` | `SharpConsoleUI/SharpConsoleUI.csproj` |
| Version you are targeting | `2.5.9` (per your brief; the in-repo `<Version>` is the placeholder `0.0.1`, replaced by CI at pack time) | csproj |
| Target frameworks | `net8.0;net9.0;net10.0` (so **.NET 10** is a first-class TFM) | csproj |
| Nullable | `enable` | csproj |
| AOT | `IsAotCompatible=true`, `AllowUnsafeBlocks=true` | csproj |
| License | MIT | csproj |
| Templates package | `SharpConsoleUI.Templates` (`dotnet new install`): `tui-app`, `tui-dashboard`, `tui-multiwindow` | README |

### Key dependencies (from csproj)
- **Spectre.Console 0.55.0** — markup engine + `IRenderable` interop (`SpectreRenderableControl`).
- **Markdig 0.41.3** — Markdown rendering behind the `[markdown]…[/]` tag / `Controls.Markdown(...)`.
- **SixLabors.ImageSharp 3.1.12** — image/video frames (`ImageControl`, `VideoControl`).
- **AngleSharp 1.4.0 + AngleSharp.Css** — HTML control.
- **Wcwidth.Sources 4.0.1** — Unicode width (CJK/emoji) measurement.

### Namespaces you will `using`
```csharp
using SharpConsoleUI;              // ConsoleWindowSystem, Window, RenderMode-adjacent types
using SharpConsoleUI.Builders;     // WindowBuilder, Controls (static factory), all *Builder types
using SharpConsoleUI.Configuration;// ConsoleWindowSystemOptions, gradient defaults, watchdog
using SharpConsoleUI.Controls;     // control classes + IWindowControl
using SharpConsoleUI.Drivers;      // NetConsoleDriver, RenderMode
using SharpConsoleUI.Panel;        // Elements (StatusText/Clock/TaskBar/StartMenu) for panels
using SharpConsoleUI.Themes;       // ITheme, ThemeBuilder, ColorRole/ControlRole
using Color = SharpConsoleUI.Color;// often aliased to disambiguate from Spectre.Console.Color
```

---

## Table of contents
1. [Bootstrapping](#1-bootstrapping)
2. [WindowBuilder fluent API](#2-windowbuilder-fluent-api)
3. [Window class](#3-window-class)
4. [Controls — factory + per-control reference](#4-controls)
5. [Spectre.Console integration](#5-spectreconsole-integration)
6. [Dialogs](#6-dialogs)
7. [Notifications / toasts / status](#7-notifications--toasts--status)
8. [Threading & async model](#8-threading--async-model)
9. [Input handling](#9-input-handling)
10. [Themes](#10-themes)
11. [Markup & Markdown rendering](#11-markup--markdown-rendering)
12. [Layout](#12-layout)
13. [Gotchas](#13-gotchas)
14. [Example projects in the repo](#14-example-projects)

---

## 1. Bootstrapping

**Source:** `SharpConsoleUI/ConsoleWindowSystem.cs`, `SharpConsoleUI/Drivers/NetConsoleDriver.cs`, `SharpConsoleUI/Drivers/NetConsoleDriverOptions.cs`, `docs/CONFIGURATION.md`, `Examples/DemoApp/Program.cs`, `Examples/MultiDashboard/Program.cs`.

### 1.1 `ConsoleWindowSystem` constructors
```csharp
public ConsoleWindowSystem(RenderMode renderMode, ConsoleWindowSystemOptions? options = null, RegistryConfiguration? registryConfiguration = null)
public ConsoleWindowSystem(IConsoleDriver driver, ConsoleWindowSystemOptions? options = null, RegistryConfiguration? registryConfiguration = null)
public ConsoleWindowSystem(IConsoleDriver driver, string themeName, ConsoleWindowSystemOptions? options = null, RegistryConfiguration? registryConfiguration = null)
public ConsoleWindowSystem(IConsoleDriver driver, ITheme theme, ConsoleWindowSystemOptions? options = null, RegistryConfiguration? registryConfiguration = null)
```
Theme is a **constructor argument** (`themeName` string or `ITheme`), *not* a field on the options record.

### 1.2 `RenderMode` (only two values) + driver
`RenderMode.Buffer` (default; double-buffered, smooth) and `RenderMode.Direct` (writes straight to the console).
```csharp
public NetConsoleDriver(RenderMode renderMode = RenderMode.Buffer)
public NetConsoleDriver(NetConsoleDriverOptions options)
```
`NetConsoleDriverOptions` is a **class** with settable props: `RenderMode` (=Buffer), `BufferSize` (=8192), `CursorBlinkRate` (=500), `CursorBlink` (=Blinking); static `NetConsoleDriverOptions.Default`.

### 1.3 `ConsoleWindowSystemOptions` (record; from `docs/CONFIGURATION.md`)
Constructor parameters (defaults shown):
- `EnablePerformanceMetrics: bool = false`
- `EnableFrameRateLimiting: bool = true`
- `TargetFPS: int = 60`
- `TopPanelConfig: Func<PanelBuilder, PanelBuilder>? = null`
- `BottomPanelConfig: Func<PanelBuilder, PanelBuilder>? = null`
- `ShowTopPanel: bool = true`, `ShowBottomPanel: bool = true`
- `DesktopBackground: DesktopBackgroundConfig? = null`
- `InstallSynchronizationContext: bool = false`  (see §8)
- `Watchdog: WatchdogOptions`

Static helpers: `ConsoleWindowSystemOptions.Default`, `.Create(...)`, `.WithMetrics`, `.WithoutFrameRateLimiting`, `.WithTargetFPS(int)`.

Panel content uses `Elements.*` factories: `StatusText()`, `Separator()`, `TaskBar()`, `Clock()`, `Performance()`, `StartMenu()`, `Custom()`.

### 1.4 Run loop & lifecycle
```csharp
public int Run()                       // BLOCKING. Drives the main loop on the calling thread. Returns exit code.
public void Shutdown(int exitCode = 0) // stop + tear down
public void RequestExit(int exitCode)  // signal the loop to exit
public void ProcessOnce()              // single tick (for embedding / tests)
public bool IsRunning { get; }
```
There is **no `RunAsync`**. To run non-blocking, wrap in a task: `await Task.Run(() => system.Run());` (as `Examples/MultiDashboard/Program.cs` does). Clean shutdown = `RequestExit(int)` / `Shutdown(int)`; commonly wired to a global shortcut or a menu action.

### 1.5 Window management on the system
```csharp
public Window AddWindow(Window window, bool activateWindow = true)
public void   SetActiveWindow(Window window)
public bool   CloseWindow(Window? window, bool activateParent = true, bool force = false)
public void   CloseModalWindow(Window? modalWindow)
public void   CycleActiveWindow()
public Window? ActiveWindow { get; }
public IReadOnlyDictionary<string, Window> Windows { get; }
public ITheme Theme { get; }
public IConsoleDriver ConsoleDriver { get; }
public ConsoleWindowSystemOptions Options { get; }
```
Global shortcuts:
```csharp
public void RegisterGlobalShortcut(ConsoleModifiers modifiers, ConsoleKey key, Action action)
public void RegisterGlobalShortcut(ConsoleModifiers modifiers, ConsoleKey key, Func<bool> action) // return true = handled
```

### 1.6 Minimal "hello window" `Program.cs`
```csharp
using SharpConsoleUI;
using SharpConsoleUI.Builders;
using SharpConsoleUI.Configuration;
using SharpConsoleUI.Drivers;

var system = new ConsoleWindowSystem(
    new NetConsoleDriver(RenderMode.Buffer),
    ConsoleWindowSystemOptions.Default);

new WindowBuilder(system)
    .WithTitle("Hello")
    .WithSize(40, 10)
    .Centered()
    .AddControl(Controls.Markup("[bold yellow]Welcome to SharpConsoleUI![/]").Build())
    .BuildAndShow();           // Build() + system.AddWindow(window, activate:true)

return system.Run();           // blocks; returns exit code
```
The README's variant passes panel config and a gradient:
```csharp
var windowSystem = new ConsoleWindowSystem(
    new NetConsoleDriver(RenderMode.Buffer),
    options: new ConsoleWindowSystemOptions(
        BottomPanelConfig: panel => panel
            .Left(Elements.StartMenu())
            .Center(Elements.TaskBar())
            .Right(Elements.Clock())));
```

---

## 2. WindowBuilder fluent API

**Source:** `SharpConsoleUI/Builders/WindowBuilder.cs`. Constructor `WindowBuilder(ConsoleWindowSystem windowSystem)`. Every method returns `WindowBuilder` unless noted.

**Identity / title:** `WithTitle(string)`, `WithName(string)`, `HideTitle()`, `WithShowTitle(bool)`.

**Size & position:** `WithSize(int w, int h)`, `AtPosition(int x, int y)` (preferred; `WithPosition` is `[Obsolete]`), `WithBounds(int x,int y,int w,int h)`, `WithBounds(WindowBounds)`, `Centered()`, `WithMinimumSize(int,int)`, `WithMaximumSize(int,int)`.

**State:** `WithState(WindowState)`, `Maximized()`. (`WindowState` = `Normal | Minimized | Maximized`.)

**Modal:** `AsModal()` (preferred; `WithModal(bool)` is `[Obsolete]`). Modal windows must be closed with `system.CloseModalWindow(win)`.

**Interactivity toggles:** `Movable(bool=true)`, `Resizable(bool=true)`, `WithResizeDirections(ResizeBorderDirections)`, `Closable(bool=true)`, `Minimizable(bool=true)`, `Maximizable(bool=true)`, `HideCloseButton()`, `WithShowCloseButton(bool)`, `HideTitleButtons()`, `WithAlwaysOnTop(bool=true)`, `ShowInTaskbar(bool=true)`, `WithCloseOnDeactivate(bool=true)`, `WithDesktopPortals(bool=true)`.

**Borders / chrome / padding:** `WithBorderStyle(BorderStyle)`, `Borderless()`, `Frameless()`, `WithPadding(Padding)`, `WithPadding(int all)`, `WithPadding(int h, int v)`.

**Colors / gradient / theme:** `WithBackgroundColor(Color)`, `WithForegroundColor(Color)`, `WithColors(Color fg, Color bg)`, `WithBorderColor(Color)`, `WithActiveBorderColor(Color)`, `WithInactiveBorderColor(Color)`, `WithBackgroundGradient(ColorGradient, GradientDirection = default)`, `WithTransparencyBrush(TransparencyBrush)`, `WithTheme(ITheme)`, `WithTemplate(WindowTemplate)`, `WithParent(Window)`.

**Controls:**
```csharp
public WindowBuilder AddControl(IWindowControl control)
public WindowBuilder AddControls(params IWindowControl[] controls)
public WindowBuilder AddControl<T>(Action<T> configure) where T : class, IWindowControl, new()
```

**Async thread (see §8):** `WithAsyncWindowThread(Window.WindowThreadDelegateAsync asyncThreadMethod)`.

**Events (builder-level):** `OnActivated`, `OnDeactivated`, `OnKeyPressed(EventHandler<KeyPressedEventArgs>)`, `OnClosed`, `OnClosing(EventHandler<ClosingEventArgs>)`, `OnResize`, `OnShown`, `OnStateChanged(EventHandler<Window.WindowStateChangedEventArgs>)`.

**Terminal methods:**
```csharp
public Window Build()                        // returns the Window; you then call system.AddWindow(win)
public Window BuildAndShow(bool activate=true) // Build() + system.AddWindow(win, activate)
```

---

## 3. Window class

**Source:** `SharpConsoleUI/Window.cs`, `Window.Controls.cs`, `Window.State.cs`. `public partial class Window`.

### 3.1 Control management (`Window.Controls.cs`)
```csharp
public void AddControl(IWindowControl content)
public void InsertControl(int index, IWindowControl content)
public void RemoveContent(IWindowControl content)
public void ClearControls()
public bool ContainsControl(IWindowControl content)
public T? FindControl<T>(string name) where T : class, IWindowControl
public IWindowControl? FindControl(string name)
public List<IWindowControl> GetControls()
public List<T> GetControlsByType<T>() where T : IWindowControl
public IWindowControl? GetControlByIndex(int index)
public IWindowControl? GetControlByTag<T>(string tag) where T : IWindowControl
public int GetControlsCount()
public IReadOnlyDictionary<string, IWindowControl> GetNamedControls()
public void UpdateContentOrder(IWindowControl content, int newIndex)
```
`FindControl<T>("name")` is the primary way to reach a control from an async thread (controls get a name via each builder's `WithName(...)`).

### 3.2 Lifecycle / state (`Window.State.cs`)
```csharp
public bool Close(bool force = false)
public void Maximize(bool force = false)
public void Minimize(bool force = false)
public void Restore()
public void SetPosition(Point point)
public void SetSize(int width, int height)
public bool GetIsActive()
public void SetIsActive(bool value)
public WindowState State { get; set; }
```
There is **no `Window.Show()` / `Window.Activate()`** — a window becomes visible/active only via `system.AddWindow(win)` / `system.SetActiveWindow(win)` (the builder's `BuildAndShow()` wraps the add). (Example window wrapper classes define their own `Show()` that internally calls `AddWindow`.)

### 3.3 Properties (`Window.cs`)
`Title`, `Name`, `Width`, `Height`, `Left`, `Top`, `IsModal`, `State`, `BorderStyle`, `Padding`, `BackgroundColor`, `ForegroundColor`, `BackgroundGradient`, `ZIndex`, `AlwaysOnTop`, `IsClosable/IsMaximizable/IsMinimizable/IsMovable/IsResizable/IsScrollable`, `ShowCloseButton`, `ShowTitle`, `ShowInTaskbar`, `Tag`, `ParentWindow`, `FocusManager`, `SelectionManager`, `Guid`, `AsyncThreadCleanupTimeout`, and — important — `GetConsoleWindowSystem` (`ConsoleWindowSystem?`) to reach the system (and thus the marshalling APIs) from inside the window.

### 3.4 Events (`Window.cs`)
Sync + async twins:
```csharp
event EventHandler? Activated;              event Core.AsyncEventHandler<EventArgs>? ActivatedAsync;
event EventHandler? Deactivated;            event Core.AsyncEventHandler<EventArgs>? DeactivatedAsync;
event EventHandler<KeyPressedEventArgs>? PreviewKeyPressed;  // fires BEFORE controls (intercept keys)
event EventHandler<KeyPressedEventArgs>? KeyPressed;         // fires if unhandled by controls
event EventHandler? OnClosed;               event Core.AsyncEventHandler<EventArgs>? OnClosedAsync;
event EventHandler<ClosingEventArgs>? OnClosing;            // can veto the close
event EventHandler? OnResize;               event Core.AsyncEventHandler<EventArgs>? OnResizeAsync;
event EventHandler? OnShown;                event Core.AsyncEventHandler<EventArgs>? OnShownAsync;
event EventHandler<WindowStateChangedEventArgs>? StateChanged; // + StateChangedAsync
event EventHandler<Events.MouseEventArgs>? UnhandledMouseClick;
```
`Window` itself has **no** `Invoke`/`Post` — all UI-thread marshalling lives on `ConsoleWindowSystem` (§8).

---

## 4. Controls

### 4.1 The `Controls` static factory
**Source:** `SharpConsoleUI/Builders/Controls.cs` (namespace `SharpConsoleUI.Builders`, `public static class Controls`). This is the idiomatic entry point — call `Controls.Xxx()` to get a builder, chain fluent config, `.Build()` to get the control, then `window.AddControl(...)` or `WindowBuilder.AddControl(...)`. Most builders also have an **implicit conversion to their control**, so `.Build()` is often optional.

Complete factory list (57 methods):
```csharp
ButtonBuilder      Button(string text = "Button")
MarkupBuilder      Markup(string? initialLine = null)
MarkupBuilder      Markdown(string? markdown = null)         // renders Markdown via Markdig
RuleControl        Rule(string? title = null)
RuleControl        Separator()
MarkupControl      Label(string text)
MarkupControl      Header(string text, string color = "yellow")
MarkupControl      Info(string text)                         // pre-styled markup labels
MarkupControl      Warning(string text)
MarkupControl      Error(string text)
MarkupControl      Success(string text)
SeparatorControl   VerticalSeparator()  /  VerticalSeparator(int horizontalMargin)
ToolbarBuilder     Toolbar()
ListBuilder        List(string? title = null)
CheckboxBuilder    Checkbox(string label)
DropdownBuilder    Dropdown(string? prompt = null)
PromptBuilder      Prompt(string prompt = "> ")
TreeControlBuilder Tree()
MultilineEditControlBuilder MultilineEdit(string? content = null)
FigleControlBuilder Figlet(string? text = null)
MenuBuilder        Menu()
HorizontalGridBuilder HorizontalGrid()
GridBuilder        Grid()
ScrollablePanelBuilder ScrollablePanel()
TabControlBuilder  TabControl()
RuleBuilder        RuleBuilder()
SparklineBuilder   Sparkline()
BarGraphBuilder    BarGraph()
LineGraphBuilder   LineGraph()
ProgressBarBuilder ProgressBar()
SpinnerBuilder     Spinner()
TableControlBuilder Table()
PanelBuilder       Panel()  /  PanelControl Panel(string content)
FlowControlBuilder Flow()
WizardControlBuilder Wizard()
ChatTranscriptBuilder ChatTranscript()
CollapsiblePanelBuilder CollapsiblePanel(string? title = null)
TerminalBuilder    Terminal(string? exe = null)
ImageControl       Image(PixelBuffer source)  /  ImageControlBuilder Image()
CanvasControlBuilder Canvas(int? width = null, int? height = null)
VideoControlBuilder Video()  /  Video(string source)
NavigationViewBuilder NavigationView()
SplitterControlBuilder Splitter()
HorizontalSplitterBuilder HorizontalSplitter()
StatusBarBuilder   StatusBar()
TimePickerBuilder  TimePicker(string? prompt = null)
DatePickerBuilder  DatePicker(string? prompt = null)
SliderBuilder      Slider()
RangeSliderBuilder RangeSlider()
RadioGroupBuilder<T> RadioGroup<T>()
RadioBuilder<T>    Radio<T>(RadioGroup<T> group, T value, string label = "")
RadioBuilder<string> Radio(RadioGroup<string> group, string label)
FormBuilder        Form()
```
> **Note:** there is *no* `Controls.SpectreRenderable()` factory — embed Spectre content via `new SpectreRenderableControl(renderable)` or `new SpectreRenderableBuilder().WithRenderable(...)` (see §5).

### 4.2 Cross-cutting: async event handlers on controls
**Source:** `SharpConsoleUI/Core/AsyncEventHandler.cs`.
```csharp
public delegate Task AsyncEventHandler<TArgs>(object? sender, TArgs args);
```
Many controls expose a **synchronous** event (`Click`) *and* an **async twin** (`ClickAsync`). Each builder's `On...` method wires the **synchronous** event; to attach an async handler, subscribe to the control's `...Async` event after `Build()`:
```csharp
var btn = Controls.Button("Load").Build();
btn.ClickAsync += async (s, e) =>
{
    var data = await service.LoadAsync();
    await system.InvokeAsync(() => label.SetContent(new List<string> { data }));  // marshal back — see §8
};
```

### 4.3 Button — `Builders/ButtonBuilder.cs`, `Controls/ButtonControl.cs`
- Factory `Controls.Button("Save")`. Builder: `WithText`, `WithWidth(int)`, `Centered()`/`WithAlignment(HorizontalAlignment)`, `WithMargin(...)`, `WithName`, `Enabled(bool=true)`/`Disabled()`, `WithBorder(ButtonBorderStyle)`, `Outline(bool=true)`, `WithColors(fg,bg)`, `WithFocusedColors(fg,bg)`, `WithColorRole(ColorRole, ThemeMode?)`, `OnClick(EventHandler<ButtonControl>)`, `OnGotFocus`, `OnLostFocus`.
- Control props: `Text`, `IsEnabled`, `HasFocus`, `ButtonBorder`, `Outline`, `ColorRole`, `ContentWidth`.
- Events: `Click` (`EventHandler<ButtonControl>`), `ClickAsync` (async OK), plus mouse events.
- **Scroll:** no. **Selection:** no.
```csharp
var button = Controls.Button("Save").WithWidth(12).Centered()
    .OnClick((sender, btn) => SaveDocument()).Build();
```

### 4.4 Checkbox — `Builders/CheckboxBuilder.cs`, `Controls/CheckboxControl.cs`
- Factory `Controls.Checkbox("Enable X")`. Builder: `WithLabel`, `Checked(bool=true)`, `WithCheckmark(checked, unchecked=" ")`, `WithWidth`, `WithName`, `Outline`, `WithColorRole`, `OnCheckedChanged(EventHandler<bool>)`, `OnGotFocus`/`OnLostFocus`.
- Control ctor `CheckboxControl(string label = "Checkbox", bool isChecked = false)`. Props: `Checked`, `Label`, `IsEnabled`, `HasFocus`. Method `Toggle()`.
- Events: `CheckedChanged` (`EventHandler<bool>` — payload = new state), `CheckedChangedAsync` (async OK).
- **Scroll:** no. **Selection:** no.
```csharp
var cb = Controls.Checkbox("Enable notifications").Checked(true)
    .OnCheckedChanged((s, isChecked) => settings.Notify = isChecked).Build();
```

### 4.5 Prompt (single-line text input) — `Builders/PromptBuilder.cs`, `Controls/PromptControl.cs`
- Factory `Controls.Prompt("Name: ")`. Builder: `WithPrompt`, `WithInput(string)`, `UnfocusOnEnter(bool=true)`, `WithMaskCharacter(char)` (password), `WithInputWidth(int)`, `WithHistory(bool=true)`, `WithTabCompleter(Func<string,int,IEnumerable<string>?>)`, `OnEntered(EventHandler<string>)`, `OnInputChanged(EventHandler<string>)`, `OnGotFocus`/`OnLostFocus`.
- Control props: `Input`, `Prompt`, `MaskCharacter` (char?), `InputWidth` (int?), `UnfocusOnEnter`, `HistoryEnabled`, `TabCompleter`, `SelectedText` (read-only), `HasSelection`, `IsEnabled`. Methods: `SetInput`, `Paste(string)`, `ClearHistory()`, `GetLogicalCursorPosition()`/`SetLogicalCursorPosition(Point)`.
- Events: `Entered` (fires on Enter, payload = input string), `EnteredAsync` (async OK), `InputChanged` (per keystroke, sync only).
- **Scroll:** yes (horizontal on overflow). **Selection:** yes (text; `SelectedText`/`HasSelection`).
- **Correction vs published docs:** there is **no `MaxLength`** on `PromptControl`; use `MaskCharacter`/`InputWidth`.
```csharp
var prompt = Controls.Prompt("Name: ").WithInputWidth(30).WithHistory()
    .OnEntered((s, text) => Console.Title = text).Build();
```

### 4.6 MultilineEdit (code/text editor) — `Builders/MultilineEditControlBuilder.cs`, `Controls/MultilineEdit/MultilineEditControl.cs`
- Factory `Controls.MultilineEdit("initial")`. Builder: `WithContent`, `WithContentLines(...)`, `WithViewportHeight(int)`, `WithWidth`/`WithHeight`, `WithWrapMode(WrapMode)`/`NoWrap()`/`WrapWords()`/`WrapCharacters()`, `WithVerticalScrollbar(ScrollbarVisibility)`/`WithHorizontalScrollbar(...)`, `AsReadOnly(bool=true)`, `WithLineNumbers(bool=true)`, `WithTabSize(int)`, `WithUndoLimit(int)`, `WithMaxLength(int)`, `WithPlaceholder(string)`, `WithAutoIndent`, `WithHighlightCurrentLine`, `WithSyntaxHighlighter(ISyntaxHighlighter)`, `WithGutterRenderer(IGutterRenderer)`, `WithSelectionColors(fg,bg)`, `OnContentChanged(EventHandler<string>)`, `OnCursorPositionChanged(EventHandler<(int Line,int Column)>)`, `OnSelectionChanged`, `OnEditingModeChanged`, `OnOverwriteModeChanged`, focus events.
- Control ctors: `MultilineEditControl(int viewportHeight = ...)`, `MultilineEditControl(string initialContent, int viewportHeight = ...)`. Props: `Content`, `ViewportHeight`, `WrapMode`, `SyntaxHighlighter`, `HasSelection`, `IsEditing`, `ReadOnly`, `LineCount`, `CurrentLine`, `CurrentColumn`, `VerticalScrollOffset`, `HorizontalScrollOffset`, `ShowLineNumbers`, `HighlightCurrentLine`, `AutoIndent`, `OverwriteMode`, `PlaceholderText`. Methods `SetContent`/`GetContent`, `SetLineHighlight(int, Color?)`.
- Events: `ContentChanged` (+`ContentChangedAsync`), `CursorPositionChanged`, `SelectionChanged`, `EditingModeChanged` (+async), `OverwriteModeChanged` (+async), `GutterClick` (+async).
- **Scroll:** yes (both axes, configurable scrollbar visibility). **Selection:** yes (text). Implements `IPasteTarget`.
- Pair with a highlighter from `SharpConsoleUI.Highlighting` (C#, JSON, YAML, Bash, JS, CSS, HTML, XML, Razor, Dockerfile, SLN, Diff, Markdown): `.WithSyntaxHighlighter(SyntaxHighlighters.For("csharp"))`.
```csharp
var editor = Controls.MultilineEdit("initial text")
    .WithViewportHeight(20).WrapWords().WithLineNumbers()
    .OnContentChanged((s, content) => MarkDirty(content)).Build();
```

### 4.7 Dropdown — `Builders/DropdownBuilder.cs`, `Controls/DropdownControl/DropdownControl.cs`
- Factory `Controls.Dropdown("Choose:")`. Builder: `WithPrompt`, `AddItem(string text, string? value=null, Color? color=null)`, `AddItem(DropdownItem)`, `AddItems(params string[])`, `SelectedIndex(int)`, `WithWidth`, `WithName`, `Outline`, `WithColorRole`, `OnSelectionChanged(EventHandler<int>)`, `OnSelectedItemChanged(EventHandler<DropdownItem?>)`, `OnSelectedValueChanged(EventHandler<string?>)`, focus events.
- Control ctors: `DropdownControl(string prompt="Select an item:", IEnumerable<string>? items=null)`, `DropdownControl(string prompt, IEnumerable<DropdownItem>? items=null)`. Props: `SelectedIndex`, `SelectedItem`, `SelectedValue`, `Items` (`List<DropdownItem>`), `IsDropdownOpen`, `MaxVisibleItems`, `Prompt`, `AutoAdjustWidth`. Methods `AddItem(...)`, `ClearItems()`.
- Events: `SelectedIndexChanged` (+async), `SelectedItemChanged` (+async), `SelectedValueChanged` (+async).
- **Scroll:** yes (open list, `MaxVisibleItems`). **Selection:** yes (single-select; keyboard/mouse/type-ahead). Uses the portal system to render the popup above other content.
```csharp
var dd = Controls.Dropdown("Choose color:").AddItems("Red","Green","Blue")
    .SelectedIndex(0).OnSelectedValueChanged((s, val) => ApplyColor(val)).Build();
```

### 4.8 MarkupControl (rich text / markdown display) — `Builders/MarkupBuilder.cs`, `Controls/MarkupControl.cs` (+ partials)
- Factory `Controls.Markup("[bold]hi[/]")` or `Controls.Markdown("# H")`. Builder content: `AddLine`, `Append`, `AddText`, `AddLines(params string[])`, `AddEmptyLine`, `Clear`, `AddMarkdown(string)`/`WithMarkdown(string)`, `WithMarkdownStyle(Func<MarkdownStyle,MarkdownStyle>)`. Styling: `Centered`/`WithAlignment`, `WithWidth`, `WithColors(fg,bg)`, `WithBorder(BorderStyle)`/`Rounded()`/`NoBorder()`, `WithHeader(string)`, `WithPadding`. Selection/links/copy: `WithSelectionEnabled(bool=true)`, `WithSelectionColors(fg,bg)`, `WithFocusedLinkColors(fg,bg)`, `WithCopyEnabled(bool=true)`, `WithCopyKey(ConsoleKey, ConsoleModifiers=Control)`, `WithCopyMode(MarkupCopyMode)`, `OnLinkClicked(EventHandler<LinkClickedEventArgs>)`.
- Control ctor `MarkupControl(List<string> lines)`; static `MarkupControl.Create()` → `MarkupBuilder`. Content methods: `SetContent(List<string>)`, `SetMarkdown(string)`/`Markdown(string)`, `Append`, `AppendLine`, `AppendLines`, `AppendText(string, bool inline=false)`, `AppendInline`. Props: `Text`, `Wrap`, `Border`, `Header`, `Padding`, `HorizontalAlignment`, `MarkdownStyle`.
- Events: mouse events on the control; link clicks via builder `OnLinkClicked` (payload `LinkClickedEventArgs` with `.Text`/`.Url`). No async event twins.
- **Scroll:** yes (implements `IDragAutoScrollTarget`). **Selection:** opt-in (`WithSelectionEnabled(true)`). Implements `ICopyableControl`.
```csharp
var md = Controls.Markdown("# Title\n\nSome **bold** text and a [link](https://x)")
    .WithSelectionEnabled().WithCopyEnabled()
    .OnLinkClicked((s, e) => OpenBrowser(e.Url)).Build();
```

### 4.9 Slider — `Builders/SliderBuilder.cs`, `Controls/SliderControl/SliderControl.cs`
- Factory `Controls.Slider()`. Builder: `WithValue(double)`, `WithRange(double min, double max)`, `WithStep(double)`, `WithLargeStep(double)`, `Horizontal()`/`Vertical()`, `ShowValueLabel(bool=true)`, `ShowMinMaxLabels(bool=true)`, `WithValueFormat(string)`, color methods, `WithWidth`/`WithHeight`, `Stretch()`/`Fill()`, `WithName`, `OnValueChanged(EventHandler<double>)`.
- Control props: `Value` (clamped+snapped to `Step`), `MinValue`, `MaxValue`, `Step`, `LargeStep`, `Orientation` (`SliderOrientation`), `ShowValueLabel`, `ShowMinMaxLabels`, `ValueLabelFormat`, `IsEnabled`.
- Events: `ValueChanged` (`EventHandler<double>` — **synchronous only**, no async twin).
- **Scroll:** no. **Selection:** no. Also `RangeSlider` (two thumbs) via `Controls.RangeSlider()`.
- **Correction:** control props are `MinValue`/`MaxValue` (not `Minimum`/`Maximum`); builder uses `WithRange(min,max)`.
```csharp
var slider = Controls.Slider().WithRange(0,100).WithValue(50).WithStep(5)
    .ShowValueLabel().OnValueChanged((s, v) => volume = v).Build();
```

### 4.10 ProgressBar — `Builders/ProgressBarBuilder.cs`, `Controls/ProgressBarControl.cs`
- Factory `Controls.ProgressBar()`. Builder: `WithValue(double)`, `WithMaxValue(double)`, `WithPercentage(double)`, `Indeterminate(bool=true)`, `WithAnimationInterval(int ms)`, `WithPulseWidth(int)`, `WithHeader(string)`/`ShowHeader(bool=true)`, `WithBarWidth(int)`/`Stretch()`, `ShowPercentage(bool=true)`, color methods, `WithColorRole`, `Outline`, `WithName`.
- Control props: `Value`, `MaxValue`, `IsIndeterminate`, `AnimationInterval`, `PulseWidth`, `BarWidth`, `ShowPercentage`, `ShowHeader`, `Header`.
- Events: **none** (pure display; push `Value` on the UI thread to update).
- **Scroll:** no. **Selection:** no. Also `Controls.Spinner()` for indeterminate inline activity.
- **Correction:** no `Percentage` property on the control — state is `Value`+`MaxValue`.
```csharp
var bar = Controls.ProgressBar().WithMaxValue(100).WithValue(0).ShowPercentage().Build();
bar.Value = 42;   // on the UI thread
```

### 4.11 ListControl — `Controls/ListControl/*`, `Builders/ListBuilder.cs`
- Factory `Controls.List("Files")` → `ListBuilder` (also `ListControl.Create()`). Class implements `IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl`.
- Ctors include `ListControl()`, `ListControl(string title)`, `ListControl(IEnumerable<string>? items)`, `ListControl(string? title, IEnumerable<ListItem>? items)`.
- Props: `Items` (`List<ListItem>`), `StringItems`, `SelectedIndex`, `SelectedItem`, `SelectedValue`, `IsSelectable`, `CheckboxMode`, `MaxVisibleItems` (int?), `ScrollbarVisibility`, `HasFocus`, `Title`.
- Events (all with async twins): `SelectedIndexChanged` (`EventHandler<int>`), `SelectedItemChanged` (`EventHandler<ListItem?>`), `SelectedValueChanged` (`EventHandler<string?>`), `ItemActivated` (`EventHandler<ListItem>`), `CheckedItemsChanged`, `ItemHovered`.
- Builder: `WithTitle`, `AddItem(...)`, `AddItems(params string[])`, `MaxVisibleItems(int)`, `Selectable(bool=true)`, `WithCheckboxMode(bool=true)`, `WithScrollbarVisibility`, `WithDoubleClickActivation`, `OnItemActivated`, `OnSelectionChanged(EventHandler<int>)`, `OnSelectedItemChanged`, `OnSelectedValueChanged`, `OnCheckedItemsChanged`, `Build()`.
- `ListItem(string text, string? icon=null, Color? iconColor=null)`; props `Text/Icon/IconColor/IsEnabled/IsChecked/Tag/Lines`; implicit `string`→`ListItem`.
- **Scroll:** yes. **Selection:** yes (single; optional checkbox multi via `CheckboxMode` + `GetCheckedItems()`/`SetAllChecked(bool)`).
```csharp
var list = Controls.List("Files").AddItems("main.cs","readme.md","build.ps1")
    .MaxVisibleItems(10).WithScrollbarVisibility(ScrollbarVisibility.Auto)
    .OnItemActivated((s, item) => Open(item.Text)).Build();
```

### 4.12 TableControl — `Controls/TableControl/*`, `Builders/TableControlBuilder.cs`
- Factory `Controls.Table()` → `TableControlBuilder` (also `TableControl.Create()`). Implements `IInteractiveControl, IFocusableControl, IMouseAwareControl, IPasteTarget, IColorRoleableControl`. Richest data control: partials for Scrolling/Selection/Sorting/Filtering/Editing.
- Props: `Columns`, `Rows`, `RowCount`, `ColumnCount`, `BorderStyle`, `ShowHeader`, `Title`, `DataSource` (`ITableDataSource?`), `ReadOnly`; selection: `SelectedRowIndex`, `SelectedRow`, `SelectedColumnIndex`, `CellNavigationEnabled`, `MultiSelectEnabled`, `CheckboxMode`, `HoverEnabled`.
- Events (sync + async twins): `SelectedRowChanged` (`EventHandler<int>`), `MultiSelectionChanged`, `SelectedRowItemChanged` (`EventHandler<TableRow?>`), `RowActivated` (`EventHandler<int>`), `CellActivated` (`EventHandler<(int Row,int Column)>`), `HeaderClicked` (`EventHandler<int>`), `CellEditCompleted`/`CellEditCancelled`.
- Data methods: `AddColumn(string header, TextJustification=Left, int? width=null)`, `AddColumn(TableColumn)`, `AddRow(params string[])`, `AddRow(TableRow)`, `UpdateCell(int,int,string)`, `GetCell`, `GetRow`, `SetData(IEnumerable<TableRow>)`, `ClearRows`. Selection helpers: `SelectAll()`, `ClearSelection()`, `GetSelectedRows()`, `GetCheckedRows()`, `ToggleRowSelection(int)`.
- Builder: `WithColumns(params string[])`, `AddColumn(...)`, `AddRow(...)`, `WithDataSource(ITableDataSource)`, `Interactive()`, `WithCellNavigation()`, `WithMultiSelect()`, `WithCheckboxMode()`, `WithSorting()`, `WithColumnResize()`, `WithInlineEditing()`, `WithFiltering()`, `WithFuzzyFilter()`, `WithVerticalScrollbar`, `WithHorizontalScrollbar`, `OnSelectedRowChanged`, `OnRowActivated(EventHandler<int>)`, `OnCellActivated(EventHandler<(int,int)>)`, `OnCellEditCompleted(EventHandler<(int Row,int Column,string OldValue,string NewValue)>)`, `Build()`.
- **Scroll:** yes (both axes). **Selection:** yes (row/cell/multi/checkbox). Implements `IPasteTarget`.
```csharp
var table = Controls.Table().WithColumns("Name","Status","PID").AddRow("nginx","running","1421")
    .Interactive().WithSorting().WithFiltering().WithVerticalScrollbar(ScrollbarVisibility.Auto)
    .OnRowActivated((s, rowIndex) => Inspect(rowIndex)).Build();
```
Bind live data by implementing `ITableDataSource` and calling `.WithDataSource(...)` (virtualized rendering).

### 4.13 TreeControl — `Controls/TreeControl/*`, `Builders/TreeControlBuilder.cs`
- Factory `Controls.Tree()` → `TreeControlBuilder`. Props: `RootNodes`, `SelectedIndex`, `SelectedNode`, `Guide` (`TreeGuide`), `Indent`, `MaxVisibleItems`, `ScrollbarVisibility`, `HoverEnabled`, `SelectOnRightClick`, `LastRightClickedNode`.
- Events (sync + async twins): `NodeExpandCollapse` (`EventHandler<TreeNodeEventArgs>`), `SelectedNodeChanged`, `NodeActivated`.
- `TreeNode(string text)` (`INotifyPropertyChanged`): props `Text`, `Children`, `IsExpanded`, `Tag`, `TextColor`; methods `AddChild(TreeNode)`/`AddChild(string)`→`TreeNode`, `RemoveChild`, `ClearChildren`. Control methods: `ExpandAll`/`CollapseAll`, `SelectNode(TreeNode)`, `EnsureNodeVisible(TreeNode)`, `FindNodeByTag`, `FindNodeByText`.
- Builder: `AddRootNode(TreeNode)`/`AddRootNode(string)`→`TreeNode`, `WithGuide`, `WithIndent`, `WithMaxVisibleItems`, `WithScrollbarVisibility`, `OnNodeExpandCollapse`, `OnSelectedNodeChanged`, `Build()`. (Builder wires **sync** handlers only; async available on the control's `…Async` events.)
- **Scroll:** yes. **Selection:** yes (node).
```csharp
var tree = Controls.Tree().WithMaxVisibleItems(20)
    .OnSelectedNodeChanged((s, e) => Preview(e.Node)).Build();
var root = tree.AddRootNode("src"); root.AddChild("Program.cs");
```

### 4.14 MenuControl — `Controls/MenuControl/*`, `Builders/MenuBuilder.cs` + `MenuItemBuilder.cs`
- Factory `Controls.Menu()` → `MenuBuilder`. Props: `Items` (`MenuItemCollection`), `Orientation` (`MenuOrientation`), `IsSticky`.
- Events: `ItemSelected` (`EventHandler<MenuItem>`) + `ItemSelectedAsync`, `ItemHovered`.
- `MenuItem` (`INotifyPropertyChanged`): `Text`, `Shortcut` (string?), `IsEnabled`, `IsSeparator`, `Tag`, `Children`, `HasChildren`, and **`Action? Action`** (the click handler — synchronous `Action`, not `Func<Task>`).
- Builder: `Horizontal()`, `Vertical()`, `Sticky()`, `AddItem(string,Action)`, `AddItem(string,string shortcut,Action)`, `AddItem(string,Action<MenuItemBuilder> configure)` (submenus), `AddSeparator()`, `OnItemSelected(EventHandler<MenuItem>)`, `Build()`.
- **Scroll:** no. **Selection:** invocation (no persistent selected index). Menu actions are synchronous `Action`.
```csharp
var menu = Controls.Menu().Horizontal()
    .AddItem("File", file => file
        .AddItem("Open", "Ctrl+O", () => OpenFile())
        .AddSeparator()
        .AddItem("Exit", () => app.Quit()))
    .Build();
```

### 4.15 ToolbarControl — `Controls/ToolbarControl.cs`, `Builders/ToolbarBuilder.cs`
- Factory `Controls.Toolbar()` → `ToolbarBuilder` (also `ToolbarControl.Create()`). A horizontal container of child `IWindowControl`s (usually buttons) with focus traversal — **no** `ToolbarItem` type, no selection, no scroll region.
- Props: `Items` (`IReadOnlyList<IWindowControl>`), `ItemSpacing`, `Wrap`, `ShowAboveLine`, `ShowBelowLine`, `ContentPadding`. Events: mouse only (no async). Methods: `AddItem`, `InsertItem`, `RemoveItem`, `Clear()`.
- Builder: `AddButton(string, EventHandler<ButtonControl> onClick)`, `AddButton(ButtonBuilder)`, `AddButton(ButtonControl)`, `AddSeparator()`, `Add(IWindowControl)`, `WithSpacing`, `WithWrap`, `WithAboveLine`/`WithBelowLine`, `Build()` (+ implicit conversion).
```csharp
var toolbar = Controls.Toolbar()
    .AddButton("Run", (s, btn) => Run()).AddSeparator().AddButton("Stop", (s, btn) => Stop()).Build();
```

### 4.16 NavigationView — `Controls/NavigationView/*`, `Builders/NavigationViewBuilder.cs`
- Factory `Controls.NavigationView()` → `NavigationViewBuilder`. A responsive nav-pane + content shell (WinUI-style).
- Props: `NavPaneWidth`, `PaneHeader`, `PaneDisplayMode` (`NavigationViewDisplayMode`), `CurrentDisplayMode`, `ExpandedThreshold`/`CompactThreshold`/`CompactPaneWidth`, `AnimateTransitions`, `ContentPanel` (`ScrollablePanelControl`), `NavScrollPanel`, `ContentToolbar` (`ToolbarControl`).
- Events (sync + async twins where noted): `DisplayModeChanged` (`EventHandler<NavigationViewDisplayMode>`), `SelectedItemChanging` (`EventHandler<NavigationItemChangingEventArgs>`), `SelectedItemChanged` (`EventHandler<NavigationItemChangedEventArgs>`) + async, `ItemInvoked` + `ItemInvokedAsync`.
- `NavigationItem(string text, string? icon=null, string? subtitle=null)`; statics `CreateHeader(...)`, `CreateSeparator()`; implicit `string`→`NavigationItem`.
- Builder: `AddItem(string text, string? icon, string? subtitle, Action<ScrollablePanelControl>? content)`, `AddItem(string, IWindowControl content, ...)`, `AddHeader(string, Action<NavigationHeaderBuilder>)`, `WithNavWidth`, `WithPaneHeader`, `WithPaneDisplayMode(NavigationViewDisplayMode)`, `WithExpandedThreshold`/`WithCompactThreshold`, `WithAnimateTransitions`, `WithContentToolbar(Action<ToolbarControl>)`, `OnSelectedItemChanged(EventHandler<NavigationItemChangedEventArgs>)`, `Build()`.
- **Scroll:** yes (nav pane + content both scrollable). **Selection:** yes (nav item). Auto-collapses by display-mode thresholds.
```csharp
var nav = Controls.NavigationView().WithNavWidth(24)
    .AddItem("Overview", overview.Build(), icon: "📊")
    .AddItem("Logs", logsPanel, icon: "📜")
    .WithPaneDisplayMode(NavigationViewDisplayMode.Auto)
    .OnSelectedItemChanged((s, e) => Load(e)).Build();
```

### 4.17 TabControl — `Controls/TabControl/*`, `Builders/TabControlBuilder.cs`
- Factory `Controls.TabControl()` → `TabControlBuilder`. Props: `ActiveTabIndex`, `TabPages`, `ActiveTab`, `TabCount`, `HeaderStyle` (`TabHeaderStyle { Classic, Separator, AccentedSeparator }`), `ShowTabHeader`, `SelectOnRightClick`.
- Events: `TabChanging` (`EventHandler<TabChangingEventArgs>`), `TabChanged` (`EventHandler<TabChangedEventArgs>`) + `TabChangedAsync`, `TabAdded`/`TabAddedAsync`, `TabRemoved`/`TabRemovedAsync`, `TabCloseRequested`.
- `TabPage { string Title; IWindowControl Content; object? Tag; bool IsClosable; string? Tooltip; }`. Methods `AddTab(string title, IWindowControl content, bool isClosable=false)`, `InsertTab(...)`.
- Builder: `AddTab(string, IWindowControl)`, `AddTab(string, Func<IWindowControl> contentBuilder)` (lazy), `AddTabs(params (string,IWindowControl)[])`, `AddTabIf(bool,...)`, `WithActiveTab(int)`, `WithHeaderStyle(TabHeaderStyle)`, `Build()`. **The builder has no `OnTabChanged`** — subscribe to `TabChanged`/`TabChangedAsync` on the built control.
- **Scroll:** per-tab content (supply a `ScrollablePanel`). **Selection:** active tab.
```csharp
var tabs = Controls.TabControl()
    .AddTab("Editor", editorPanel)
    .AddTab("Output", () => BuildOutputPanel())     // lazy
    .WithHeaderStyle(TabHeaderStyle.AccentedSeparator).Build();
tabs.TabChangedAsync += async (s, e) => await RefreshAsync(e);
```

### 4.18 ScrollablePanelControl — `Controls/ScrollablePanelControl/*`, `Builders/ScrollablePanelBuilder.cs`
- Factory `Controls.ScrollablePanel()` → `ScrollablePanelBuilder` (also `.Create()`). **The library's core scroll primitive** (`IScrollableContainer`); hosts arbitrary children and scrolls them. No selection.
- Props: `ShowScrollbar`, `ScrollbarPosition`, `ScrollbarOverlay`, `HorizontalScrollMode`/`VerticalScrollMode` (`ScrollMode`), `EnableMouseWheel`, `AutoScroll` (tail-follow); read-only metrics `VerticalScrollOffset`, `HorizontalScrollOffset`, `TotalContentHeight/Width`, `ViewportHeight/Width`, `CanScrollUp/Down/Left/Right`.
- Events: `Scrolled` (`EventHandler<ScrollEventArgs>`). **Caveat:** `Mouse*` events are declared but never raised — use `Scrolled`.
- Builder: `AddControl(IWindowControl)`, `WithVerticalScroll(ScrollMode=Scroll)`, `WithHorizontalScroll(...)`, `WithScrollbar(bool=true)`, `WithScrollbarPosition`, `OverlayScrollbar`, `ScrollbarLeft()`/`ScrollbarRight()`, `WithMouseWheel`, `WithAutoScroll`, `OnScrolled(EventHandler<ScrollEventArgs>)`, `Build()` (+ implicit conversion).
```csharp
var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll)
    .WithAutoScroll().AddControl(bigMarkup).Build();
```

### 4.19 GridControl / HorizontalGridControl — `Controls/GridControl/*`, `Controls/HorizontalGridControl/*`
**GridControl (2-D):** `Controls.Grid()` → `GridBuilder`. Pure layout container, no events/selection/scroll. Props `RowDefinitions`/`ColumnDefinitions` (`IList<GridLength>`), `RowGap`, `ColumnGap`, indexer `this[int row, int col]` → `GridCell`. Methods `Place(IWindowControl, int row, int col, int rowSpan=1, int colSpan=1)`, `Cell(int,int)`, `AddControl`/`RemoveControl`/`ClearControls`. Builder: `Columns(params GridLength[])`, `Rows(...)`, `RowGap`/`ColumnGap`, `Place(...)`, `ColumnSplitterAfter(int)`, `RowSplitterAfter(int)`, `ColumnGridlines`/`RowGridlines`, `Build()`.

**HorizontalGridControl (columns + draggable splitters):** `Controls.HorizontalGrid()` → `HorizontalGridBuilder` (also `.Create()`, `ButtonRow(...)`, `FromControls(...)`). Props `Columns` (`List<ColumnContainer>`), `Splitters`, `FocusedContent`. Builder: `Column(Action<ColumnBuilder> configure)`, `WithSplitterAfter(int)`, `Build()`. Nested `ColumnBuilder`: `AsScrollable(...)`, `WithScrollbar`, `WithVerticalScroll`/`WithHorizontalScroll`, `Width(int)`, `MinWidth`/`MaxWidth`, `Flex(double=1.0)`, `Add(IWindowControl)` — **columns can be individually scrollable**.
```csharp
var cols = Controls.HorizontalGrid()
    .Column(c => c.Width(30).Add(fileTree))
    .WithSplitterAfter(0)
    .Column(c => c.Flex(1).AsScrollable().Add(editor)).Build();
```

### 4.20 Splitters — `Controls/SplitterControl.cs`, `Controls/HorizontalSplitterControl.cs`
**SplitterControl** (vertical bar between grid columns): `Controls.Splitter()` → `SplitterControlBuilder`. Drag-resize via arrow keys + mouse. Events `SplitterMoved` (`EventHandler<SplitterMovedEventArgs>`) + `SplitterMovedAsync`. Builder `WithColumns(ColumnContainer,ColumnContainer)`, `WithWidth`, color methods, `OnSplitterMoved`, `Build()`. Method `SetColumns(left, right, parentGrid?)`.

**HorizontalSplitterControl** (bar between above/below regions): `Controls.HorizontalSplitter()` → `HorizontalSplitterBuilder`. Ctor `(IWindowControl above, IWindowControl below)`. Props `AboveControl`, `BelowControl`, `MinHeightAbove`, `MinHeightBelow`. Events `SplitterMoved` (`EventHandler<HorizontalSplitterMovedEventArgs>`) + async. Builder `WithControls(above, below)`, `WithMinHeights(int,int)`, `OnSplitterMoved`, `Build()`.
```csharp
var split = Controls.HorizontalSplitter().WithControls(editor, outputLog)
    .WithMinHeights(above: 5, below: 3).Build();
```

### 4.21 StatusBarControl (in-window) — `Controls/StatusBarControl.cs`, `Builders/StatusBarBuilder.cs`
- Factory `Controls.StatusBar()` → `StatusBarBuilder`. Ctor `StatusBarControl(bool stickyBottom = true)`. Three zones (Left/Center/Right) of clickable items; no scroll/selection.
- Props: `LeftItems`/`CenterItems`/`RightItems` (`IReadOnlyList<StatusBarItem>`), `SeparatorChar`, `ItemSpacing`, `ShortcutLabelSeparator`, `ShowAboveLine`, `ShortcutForegroundColor`.
- Events: `ItemClicked` (`EventHandler<StatusBarItemClickedEventArgs>`) + `ItemClickedAsync`.
- Methods/Builder: `AddLeft(string shortcut, string label, Action? onClick=null)` (also `AddCenter`/`AddRight`), `AddLeftText`, `AddLeftSeparator`, `WithSeparatorChar`, `WithItemSpacing`, `OnItemClicked`, `Build()`.
```csharp
var status = Controls.StatusBar()
    .AddLeft("F1","Help", () => ShowHelp())
    .AddRight("Ctrl+Q","Quit", () => app.Quit()).Build();
```

### 4.22 LogViewerControl — `Controls/LogViewerControl.cs`  (no builder!)
- **No factory / no builder** — construct directly with a log service: `new LogViewerControl(ILogService logService)`. Backed internally by a virtualized `TableControl`.
- Props: `AutoScroll` (tail-follow), `FilterLevel` (`LogLevel`), `FilterCategory` (string?), `Title`, `IsPaused`, `ShowToolbar`, `ShowDetailPane`. Methods `SetCaptureLevel(LogLevel)`, `SelectEntry(int)`.
- **Scroll:** yes. **Selection:** yes (row). Purpose-built for a dev tool's log tail.
```csharp
var logViewer = new LogViewerControl(logService)
{ AutoScroll = true, FilterLevel = LogLevel.Information, ShowDetailPane = true };
window.AddControl(logViewer);
```

### 4.23 CollapsiblePanel — `Controls/CollapsiblePanel/*`, `Builders/CollapsiblePanelBuilder.cs`
- Factory `Controls.CollapsiblePanel("Advanced")` → `CollapsiblePanelBuilder`. Props: `Title`, `IsExpanded`, `Collapsible`, `ShowHeader`, `HeaderStyle` (`CollapsibleHeaderStyle`), `ExpandedIcon`/`CollapsedIcon`, `MaxContentHeight` (int?), `Children`.
- Event: `ExpandedChanged` (`EventHandler<bool>`) — no async twin. Methods `Expand()`/`Collapse()`/`Toggle()`, `AddControl(IWindowControl)`.
- Builder: `WithTitle`, `Expanded()`/`Collapsed()`, `Collapsible(bool)`, `WithHeaderStyle`, `WithIcons`, `WithMaxContentHeight(int)`, `Animated()`, `Bordered()`/`Rounded()`, `AddControl(...)`, `OnExpandedChanged(EventHandler<bool>)`, `Build()`.
- **Scroll:** clips to `MaxContentHeight` — nest a `ScrollablePanel` for true scrolling. **Selection:** no.

### 4.24 Controls quick-reference matrix (scroll / selection / async events)
| Control | Factory | Scroll | Selection | Async event on control |
|---|---|---|---|---|
| List | `Controls.List()` | Yes | single + checkbox | Yes |
| Table | `Controls.Table()` | Yes (both axes) | row/cell/multi/checkbox | Yes |
| Tree | `Controls.Tree()` | Yes | node | Yes |
| Menu | `Controls.Menu()` | No | invocation | `ItemSelectedAsync` |
| Toolbar | `Controls.Toolbar()` | No | No | No |
| NavigationView | `Controls.NavigationView()` | Yes (panes) | item | Yes |
| TabControl | `Controls.TabControl()` | per-tab content | active tab | `TabChangedAsync` |
| ScrollablePanel | `Controls.ScrollablePanel()` | **Yes (core)** | No | No |
| Grid | `Controls.Grid()` | No | No | No |
| HorizontalGrid | `Controls.HorizontalGrid()` | per-column | No | No |
| Splitter / HSplitter | `Controls.Splitter()` / `.HorizontalSplitter()` | drag-resize | No | `SplitterMovedAsync` |
| StatusBar | `Controls.StatusBar()` | No | No | `ItemClickedAsync` |
| LogViewer | **ctor only** | Yes | row | No |
| CollapsiblePanel | `Controls.CollapsiblePanel()` | clips | No | No (`ExpandedChanged` sync) |
| Button/Checkbox/Slider/ProgressBar | see §4.3–4.10 | No | No | Button/Checkbox: yes; Slider/ProgressBar: no |
| Prompt | `Controls.Prompt()` | horizontal | text | `EnteredAsync` |
| MultilineEdit | `Controls.MultilineEdit()` | both axes | text | `ContentChangedAsync` |
| Dropdown | `Controls.Dropdown()` | open list | single | Yes |
| Markup/Markdown | `Controls.Markup()`/`.Markdown()` | drag auto-scroll | opt-in text | No |

---

## 5. Spectre.Console integration

**Source:** `SharpConsoleUI/Controls/SpectreRenderableControl.cs`, `SharpConsoleUI/Builders/SpectreRenderableBuilder.cs`.

`SpectreRenderableControl : BaseControl, IMouseAwareControl` wraps a `Spectre.Console.Rendering.IRenderable` directly:
```csharp
public SpectreRenderableControl()
public SpectreRenderableControl(IRenderable renderable)
public IRenderable? Renderable { get; set; }         // setter invalidates -> re-renders
public void SetRenderable(IRenderable renderable)     // sets + Container?.Invalidate(Invalidation.Relayout)
```
Builder `SpectreRenderableBuilder : IControlBuilder<SpectreRenderableControl>`:
```csharp
WithRenderable(IRenderable renderable)   // the key method
WithAlignment(HorizontalAlignment) / WithVerticalAlignment(VerticalAlignment) / Centered()
WithMargin(...) / WithWidth(int) / Visible(bool=true) / Hidden()
WithName(string) / WithTag(object) / WithStickyPosition / StickyTop() / StickyBottom()
WithBackgroundColor / WithForegroundColor / WithColors
WithMouseEvents(bool=true) / CanFocusWithMouse(bool=true)
OnClick / OnDoubleClick / OnMouseEnter / OnMouseLeave / OnMouseMove (EventHandler<MouseEventArgs>)
SpectreRenderableControl Build()
implicit operator SpectreRenderableControl(SpectreRenderableBuilder)   // no explicit .Build() needed
```
There is **no `Controls.SpectreRenderable()` factory** — construct one of these two ways. Updating the renderable via `SetRenderable(...)` (or the `Renderable` setter) triggers a relayout/re-render, so this is how you refresh a live Spectre table/chart.
```csharp
using Spectre.Console;
using Spectre.Console.Rendering;

var table = new Table().AddColumn("Name").AddColumn("Value").AddRow("CPU", "42%");

// builder form (implicit-converts to the control)
SpectreRenderableControl spectre = new SpectreRenderableBuilder()
    .WithRenderable(table).Centered().Build();
window.AddControl(spectre);

// direct ctor with a Panel
window.AddControl(new SpectreRenderableControl(new Panel("Hello").Header("Status")));

// live update (call on the UI thread):
spectre.SetRenderable(new Table().AddColumn("X").AddRow("y"));
```
Because SharpConsoleUI's own markup is Spectre-compatible and `Color` implicitly converts to/from `Spectre.Console.Color`, you can freely mix native controls and Spectre renderables.

---

## 6. Dialogs

**Source:** `SharpConsoleUI/Dialogs/MessageDialogs.cs` (declares `public static class Dialogs`), `SharpConsoleUI/Dialogs/FileDialogs.cs`, `SharpConsoleUI/Dialogs/FolderPickerDialog.cs`, `docs/DIALOGS.md`.

> **Important correction vs published docs:** the docs show instance-style `windowSystem.ShowFolderPickerDialogAsync(...)` etc. The **real** API is static methods on `Dialogs` / `FileDialogs` that take the `ConsoleWindowSystem` as the first parameter. Trust these source signatures.

### 6.1 Message / confirm / prompt / progress — `static class Dialogs`
```csharp
public static Task<bool> ConfirmAsync(
    ConsoleWindowSystem windowSystem, string title, string message,
    string ok = "OK", string cancel = "Cancel",
    NotificationSeverityEnum severity = NotificationSeverityEnum.Info, Window? parent = null)
// true on OK, false on Cancel/Esc/close

public static Task<string?> PromptAsync(
    ConsoleWindowSystem windowSystem, string title, string message,
    string? initial = null,
    NotificationSeverityEnum severity = NotificationSeverityEnum.Info, Window? parent = null)
// entered text, or null on cancel

public static Task<T?> RunWithProgressAsync<T>(
    ConsoleWindowSystem windowSystem, string title, string description,
    Func<CancellationToken, IProgress<string>, Task<T>> work, Window? parent = null)
// runs work on a background thread with live IProgress<string> status; returns result, default(T) on cancel
```

### 6.2 File / folder — `static class FileDialogs` (+ `FolderPickerDialog`)
```csharp
public static Task<string?> ShowFolderPickerAsync(ConsoleWindowSystem ws, string? startPath = null, Window? parentWindow = null)
public static Task<string?> ShowFilePickerAsync (ConsoleWindowSystem ws, string? startPath = null, string? filter = null, Window? parentWindow = null)
public static Task<string?> ShowSaveFileAsync   (ConsoleWindowSystem ws, string? startPath = null, string? filter = null, string? defaultFileName = null, Window? parentWindow = null)
// FolderPickerDialog.ShowAsync(ws, startPath, title, parentWindow) is the underlying folder dialog
```
All return the selected path or `null` on cancel; never throw on dismissal.

### 6.3 System dialogs (from docs, unverified against source)
`ThemeSelectorDialog.Show(ws, parent)`, `PerformanceDialog.Show(ws, parent)`, `SettingsDialog.Show(ws, parent)`, `AboutDialog.Show(ws, parent)`. Also `windowSystem.ShowThemeSelectorDialog()`.

### 6.4 Usage pattern (show → await → result)
```csharp
if (await Dialogs.ConfirmAsync(windowSystem, "Delete?", "Remove this file?",
        ok: "Delete", cancel: "Keep", severity: NotificationSeverityEnum.Danger))
{
    string? name = await Dialogs.PromptAsync(windowSystem, "Rename", "New name:", initial: "file.txt");
    if (name is null) return; // cancelled

    var count = await Dialogs.RunWithProgressAsync(windowSystem, "Working", "Processing…",
        async (ct, progress) => { progress.Report("Step 1…"); await Task.Delay(500, ct); return 42; });

    string? path = await FileDialogs.ShowSaveFileAsync(windowSystem,
        filter: ".log", defaultFileName: "app.log", parentWindow: mainWindow);
    if (path is not null) { /* save to path */ }
}
```
These are awaited from the UI thread (e.g. inside a button `Click` handler); the dialog runs modally on top and the awaiting continuation resumes when the user answers.

---

## 7. Notifications / toasts / status

**Source:** `SharpConsoleUI/Core/ToastService.cs`, `SharpConsoleUI/Core/NotificationStateService.cs`, `SharpConsoleUI/Core/PanelStateService.cs`, `SharpConsoleUI/Core/NotificationSeverity.cs`, `SharpConsoleUI/ConsoleWindowSystem.cs`, `docs/NOTIFICATIONS.md`, `docs/STATUS_SYSTEM.md`.

### 7.1 Two severity types (don't confuse them)
- `enum NotificationSeverityEnum { Danger, Info, None, Success, Warning }` — used by the **dialog** methods (§6).
- `class NotificationSeverity` with static instances `Danger/Info/None/Success/Warning` (props `Severity`, `Icon`, `Name`; `FromSeverity(enum)`) — used by the **toast/notification services**.

### 7.2 ToastService (auto-dismiss overlays) — `windowSystem.ToastService`
```csharp
public string Show(string message, NotificationSeverity severity)
public string Show(string message, NotificationSeverity severity, ToastOptions options)   // returns toast id
public bool Dismiss(string id);  public void DismissAll();
public ObservableCollection<ToastInfo> ActiveToasts { get; }
public ToastPosition DefaultPosition { get; set; }
// record ToastOptions(int? Timeout, bool Sticky, ToastPosition? Position)   // Timeout = ms; default 3000, 6000 for Danger
// enum ToastPosition { BottomRight, TopRight, BottomLeft, TopLeft, BottomCenter }
```
```csharp
string id = windowSystem.ToastService.Show("Saved successfully", NotificationSeverity.Success);
windowSystem.ToastService.Show("Uploading…", NotificationSeverity.Info,
    new ToastOptions(Timeout: 10_000, Sticky: false, Position: ToastPosition.TopRight));
```

### 7.3 NotificationStateService (title+message, optionally UI-blocking) — `windowSystem.NotificationStateService`
```csharp
public string ShowNotification(string title, string message, NotificationSeverity severity,
    bool blockUi = false, int? timeout = ControlDefaults.NotificationDefaultTimeoutMs, Window? parentWindow = null)
public bool DismissNotification(string notificationId);  public void DismissAll();
```
```csharp
windowSystem.NotificationStateService.ShowNotification(
    "File Saved", "Your document has been saved.", NotificationSeverity.Success);
```

### 7.4 Status bars — `windowSystem.PanelStateService`
The top/bottom panels (configured in `ConsoleWindowSystemOptions`) carry status text; there is **no** separate `StatusBarService`.
```csharp
windowSystem.PanelStateService.TopStatus    = "[bold]My Application v1.0[/]";   // supports markup
windowSystem.PanelStateService.BottomStatus = "Ready | [dim]Press F1 for help[/]";
windowSystem.PanelStateService.ShowTopPanel = true;
```
(There is also a standalone `Controls.StatusBar()` control for in-window status bars — see §4 part 2.)

---

## 8. Threading & async model

**Source:** `docs/THREADING_AND_ASYNC.md`, `SharpConsoleUI/ConsoleWindowSystem.cs`, `SharpConsoleUI/Window.cs`.

**Model.** A **single cooperative UI thread** — `system.Run()` drives one main loop on the calling thread that does all rendering, input dispatch, and event handling. There is **no per-window UI thread** and no per-window `SynchronizationContext`. All click handlers, paint callbacks, and lifecycle events run on this UI thread.

**Per-window background work.** `WindowBuilder.WithAsyncWindowThread(...)` registers a background `Task` delegate (not a thread with UI affinity):
```csharp
public delegate Task WindowThreadDelegateAsync(Window window, CancellationToken cancellationToken);   // in Window.cs
```
It receives a `CancellationToken` that trips when the window closes. Update controls from it by marshalling back (below). `window.AsyncThreadCleanupTimeout` bounds shutdown wait.

**UI-thread marshalling — on `ConsoleWindowSystem`** (reach it via `window.GetConsoleWindowSystem`):
```csharp
public void EnqueueOnUIThread(Action action)             // fire-and-forget; runs next loop tick
public void EnqueueOnUIThread(Action action, string? label)
public Task InvokeAsync(Action work)                     // marshal + await; runs inline if already on UI thread
public Task<T> InvokeAsync<T>(Func<T> work)
public bool IsOnUIThread { get; }
public void VerifyAccess()                               // throws if not on UI thread
```
These are the **only** marshalling methods — there is no `Invoke`/`Post`/`QueueAction`/`RunOnUiThread`, and none on `Window`.

**Idiomatic async-window loop** (from `Examples/MultiDashboard/Windows/ClockWindow.cs`; note `SetContent` on `MarkupControl` is called directly from the background loop, which the framework tolerates for content pushes — for anything non-trivial prefer marshalling):
```csharp
_window = new WindowBuilder(_windowSystem)
    .WithTitle("Digital Clock").WithSize(40, 12).AtPosition(120, 2)
    .WithColors(Color.Cyan1, Color.Black)
    .WithAsyncWindowThread(UpdateLoopAsync)
    .Build();

private async Task UpdateLoopAsync(Window window, CancellationToken ct)
{
    while (!ct.IsCancellationRequested)
    {
        var now = DateTime.Now;
        var time = window.FindControl<MarkupControl>("timeDisplay");
        time?.SetContent(new List<string> { $"[bold cyan]{now:HH:mm:ss}[/]" });
        await Task.Delay(1000, ct);
    }
}
```
**Marshalling from a background task (the safe pattern):**
```csharp
var ws = window.GetConsoleWindowSystem!;
ws.EnqueueOnUIThread(() => RefreshList());                       // fire-and-forget
int sel = await ws.InvokeAsync(() => list.SelectedIndex);        // read UI state and await
await ws.InvokeAsync(() => label.SetContent(new List<string>{data}));  // update + await
```

**Async event handlers.** Controls/windows expose `...Async` twins (`ClickAsync`, `CheckedChangedAsync`, `ActivatedAsync`, …) with signature `Task Handler(object? sender, TArgs args)`. Code before the first `await` runs on the UI thread; where it resumes after `await` depends on `InstallSynchronizationContext`:
- **Default (`false`)** — continuations resume on the thread pool; you **must** marshal UI updates with `InvokeAsync`/`EnqueueOnUIThread`.
- **`true`** (set in `ConsoleWindowSystemOptions`) — WPF/WinForms-style: `await` resumes back on the UI thread automatically.

**Thread-safety rules (from docs):**
- Never block the UI thread: no `.Wait()`/`.Result`, no synchronous I/O, no `Thread.Sleep` in handlers — "blocking the UI thread freezes rendering and input for every open window."
- Never touch controls from a background thread without marshalling — it races the render loop.
- A **watchdog** on a separate timer thread raises `Unresponsive` (do **not** touch UI in that handler) and `Recovered` (fires on the UI thread — safe). Both are events on `ConsoleWindowSystem`.

---

## 9. Input handling

**Source:** `SharpConsoleUI/Controls/IInteractiveControl.cs`, `SharpConsoleUI/Drivers/MouseFlags.cs`, `SharpConsoleUI/Window.cs`.

**Key delivery to controls.** Interactive controls implement:
```csharp
public interface IInteractiveControl {
    bool IsEnabled { get; set; }
    bool ProcessKey(ConsoleKeyInfo key);   // return true = handled (consumed), false = let it bubble
    bool WantsTabKey { get; }              // default false; true => Tab/Shift+Tab go to ProcessKey instead of focus traversal
}
```
There is no `HandleKey`. Return `true` to consume a key (e.g. Esc, PgUp/PgDn, Ctrl+End inside a scrollable control), `false` to let the framework handle it (default Tab traversal, global shortcuts, window-level handlers).

**Focus movement.** Tab / Shift+Tab move focus between controls by default. A control that needs Tab internally sets `WantsTabKey => true`. Each window owns a `FocusManager` (`window.FocusManager`).

**Window-level key interception.** `Window.PreviewKeyPressed` (`EventHandler<KeyPressedEventArgs>`) fires **before** controls — use it to intercept keys globally for a window; `Window.KeyPressed` fires when no control consumed the key. App-wide: `system.RegisterGlobalShortcut(ConsoleModifiers, ConsoleKey, Action|Func<bool>)`.

**Mouse / scroll-wheel.** `[Flags] enum MouseFlags` — buttons `Button1..Button4` × `Pressed/Released/Clicked/DoubleClicked/TripleClicked/Dragged`; modifiers `ButtonShift/ButtonCtrl/ButtonAlt`; **wheel `WheeledUp/WheeledDown/WheeledLeft/WheeledRight`**; `MouseEnter/MouseLeave`; `ReportMousePosition`; `AllEvents`. Controls opt into mouse via `IMouseAwareControl`; most builders expose `OnClick/OnDoubleClick/OnMouseEnter/OnMouseLeave/OnMouseMove`.

---

## 10. Themes

**Source:** `SharpConsoleUI/Themes/ITheme.cs`, `ThemeBuilder.cs`, `ColorRole.cs`, `ModernGrayTheme.cs`, `SharpConsoleUI/Color.cs`, `docs/THEMES.md`.

**Built-in themes.** Default is `ModernGrayTheme` (`: ThemeBase`; dark greyscale + `Cyan1` accents, `WindowBackgroundColor = Grey15`, `WindowForegroundColor = Grey93`). Registered seed themes by name: **Ocean, Amber, Forest, Crimson, Slate, Daylight** (palette-generated).

**Setting the theme** (system-level; no per-window theme property found):
```csharp
new ConsoleWindowSystem(new NetConsoleDriver(RenderMode.Buffer));                        // default
new ConsoleWindowSystem(new NetConsoleDriver(RenderMode.Buffer), themeName: "Ocean");    // by name
new ConsoleWindowSystem(new NetConsoleDriver(RenderMode.Buffer), theme: new ModernGrayTheme());
// runtime:
windowSystem.ThemeStateService.SwitchTheme("Ocean");
windowSystem.ThemeStateService.SetTheme(new ModernGrayTheme());
windowSystem.ShowThemeSelectorDialog();
```

**Building / customizing** (`static class Theme` + `ThemeBuilder`):
```csharp
public static ThemeBuilder Theme.From(ITheme baseTheme);
public static MutableTheme  Theme.FromPalette(Palette palette);
// ThemeBuilder: WithName(string), WithDescription(string), With(Action<MutableTheme> mutate), MutableTheme Build()

var myDark = Theme.From(new ModernGrayTheme())
    .WithName("MyDark")
    .With(t => {
        t.ButtonBackgroundColor = Color.DarkRed;
        t.ActiveBorderForegroundColor = Color.Orange1;
        t.ScrollbarThumbColor = Color.Orange1;
    })
    .Build();
// register + switch:
windowSystem.ThemeRegistryService.RegisterTheme("MyDark", "My dark variant", () => myDark);
windowSystem.ThemeStateService.SwitchTheme("MyDark");
```
Palette-based: `Theme.FromPalette(new Palette { Primary = Color.FromHex("#2DD4BF"), Background = Color.FromHex("#0B1F2A") })` (members: `Primary, Secondary, Tertiary, Background, Foreground, Success, Warning, Danger, Info, Mode`).

**Semantic roles.** `enum ColorRole { Default, Primary, Secondary, Tertiary, Info, Success, Warning, Danger }` (+ `ColorRoleState { Normal, Focused, Disabled }`, record struct `ColorRoleSet`). Apply per control via `WithColorRole(ColorRole, ThemeMode?)` on builders or the control's `ColorRole` property.
> **Correction:** `docs/THEMES.md` prose calls this `ControlRole`, but the real enum is **`ColorRole`** (`SharpConsoleUI/Themes/ColorRole.cs`). Use `ColorRole`.

**`ITheme`** is a large interface (~150 mostly-`Color?` properties: `PrimaryColor`…`DangerColor`, plus per-control families for Button/Table/Tab/Dropdown/List/Tree/Slider/Checkbox/ProgressBar/Menu/DatePicker/TimePicker, scrollbar colors, modal shadow flags). Derive from `ThemeBase` rather than implementing `ITheme`.

**`Color`** (`SharpConsoleUI/Color.cs`) — a `readonly struct` with an alpha channel:
```csharp
public Color(byte r, byte g, byte b, byte a = 255);
public Color(string hex);
public static Color FromHex(string hex);
public static Color FromInt32(int index);
public static bool TryFromName(string name, out Color color);
public static Color Default { get; }   public static Color Transparent { get; }
public Color WithAlpha(byte a);
// named statics: Color.Black, Color.Red, Color.Cyan1, Color.Grey15, Color.Orange1, ...
// implicit conversions to/from Spectre.Console.Color
```

---

## 11. Markup & Markdown rendering

**Source:** `docs/MARKUP_SYNTAX.md`, `Builders/MarkupBuilder.cs`, `Builders/Controls.cs`, `Examples/DemoApp/DemoWindows/MarkdownDemoWindow.cs`, csproj (Markdig).

**Markup** is Spectre-compatible `[tag]text[/]`, parsed directly into typed `Cell` structs (no ANSI intermediate, no ANSI dependency). Supported:
- Named colors (16 standard + 60+ extended like `orange1`, `coral`, `steelblue`), greyscale `grey0`–`grey100`.
- Hex/RGB: `[#RRGGBB]`, `[#RGB]`, `[#RRGGBBAA]` (**alpha channel** — e.g. `[#00DCDC80]` = 50% cyan, composited over the background), `[rgb(r,g,b)]`.
- Decorations: `bold, dim, italic, underline, strikethrough/strike, invert/reverse, blink/slowblink/rapidblink`.
- Background: `[fg on bg]…[/]` or `[on bg]…[/]`. Self-closing `[fillwidth]` extends bg to line end.
- Inline spinners: `[spinner]`, `[spinner dots 250]`, etc.
- Escaping: `[[` and `]]` for literal brackets.

**Markdown IS supported (Markdig-backed).** There is **no dedicated `MarkdownControl`** — Markdown renders through `MarkupControl`, three ways:
1. `Controls.Markdown("# H\n\n**bold**")` — factory returns a `MarkupBuilder` that internally calls `AddMarkdown(...)`.
2. `MarkupBuilder.AddMarkdown(string)` / `.WithMarkdown(string)` / `.WithMarkdownStyle(Func<MarkdownStyle,MarkdownStyle>)`.
3. `MarkupControl.SetMarkdown(string)` at runtime.
4. The `[markdown]…[/]` markup tag inline anywhere markup is accepted (labels, table cells, tree nodes, status bars).

Supported constructs: headings, emphasis, inline code, links, lists, blockquotes, horizontal rules, fenced/indented code blocks (auto syntax-highlighted by language hint via `SharpConsoleUI.Highlighting`), and GitHub-style tables.
```csharp
var c = Controls.Markdown("# Report\n\n**Status:** OK\n\n```csharp\nvar x = 1;\n```")
    .WithSelectionEnabled().WithCopyEnabled()
    .OnLinkClicked((s, e) => ws.NotificationStateService.ShowNotification(
        "Link", $"{e.Text} → {e.Url}", NotificationSeverity.Info))
    .Build();
```

---

## 12. Layout

**Source:** `docs/DOM_LAYOUT_SYSTEM.md`, `docs/PANELS.md`, `SharpConsoleUI/Layout/ILayoutContainer.cs`.

Windows host a DOM-like **Measure → Arrange → Paint** pipeline (`IDOMPaintable` with `MeasureDOM()` + `PaintDOM()`; `LayoutNode`, `CharacterBuffer`, `VerticalStackLayout`).

**Sizing modes:**
- **Fixed** — explicit `int? Width` / height on the control.
- **Auto** — measured from content, bounded by a `LayoutConstraints` record struct (`MinWidth/MaxWidth/MinHeight/MaxHeight`).
- **Fill** — via alignment `Stretch`/`Fill`.

**Alignment** (`Layout/ILayoutContainer.cs`), exposed as `HorizontalAlignment`/`VerticalAlignment` on controls:
```csharp
enum HorizontalAlignment { Left, Center, Right, Stretch }   // Stretch = fill width
enum VerticalAlignment   { Top, Center, Bottom, Fill }      // Fill = fill height
```
**Docking / sticky:** `enum StickyPosition { None, Top, Bottom }` pins a control while its container scrolls (also `StickyTop()`/`StickyBottom()` on many builders).

**Grids & splitters:** `Controls.Grid()` / `Controls.HorizontalGrid()` distribute space by explicit widths + flex factors; `Controls.Splitter()` / `Controls.HorizontalSplitter()` add draggable resize bars between regions. `Controls.ScrollablePanel()` provides a clipped, scrollable viewport region.

**Panels (status zones, distinct from DOM layout):** top/bottom panels each have **Left / Center / Right** zones; elements size **Fixed** (`WithFixedWidth(int)`) or **Flexible** (`WithFlexGrow(int)`). Configured via `ConsoleWindowSystemOptions.TopPanelConfig/BottomPanelConfig`, mutated at runtime via `PanelStateService`.

---

## 13. Gotchas

**Source:** `docs/AOT.md`, `docs/CLIPBOARD.md`, `docs/THREADING_AND_ASYNC.md`, csproj.

- **NativeAOT:** library is `IsAotCompatible=true` and produces zero trim/AOT warnings; a CI `AotSmoke` fixture publishes with `PublishAot=true` + `IlcTreatWarningsAsErrors=true` exercising Markdig, highlighters, Spectre, ImageSharp, and the binding engine (which uses `LambdaExpression.Compile()`, falling back to the interpreter under AOT). **App-level AOT is still your responsibility** — use `System.Text.Json` source generators, avoid reflection.
- **HtmlControl + AOT:** `AngleSharp.Css` emits 4 `IL2072` trim warnings (reflective `Activator.CreateInstance` in CSS `calc()`) — false positives; the docs give MSBuild targets to suppress (`TrimmerSingleWarn`, `--nowarn:IL2104`). Only relevant if you use `Controls`-hosted HTML.
- **Never block the UI thread** (see §8): `.Wait()`/`.Result`/`Thread.Sleep`/sync I/O in handlers freeze *all* windows. Marshal background updates via `InvokeAsync`/`EnqueueOnUIThread`.
- **Modal windows** must be closed with `system.CloseModalWindow(win)`, not just `CloseWindow`.
- **Clipboard over SSH/tmux/screen:** `ClipboardHelper` uses platform tools or OSC 52 (`Osc52Mode = Auto/Enabled/Disabled`, `MaxOsc52Bytes` default 74000); `TerminalCapabilities` detects remote sessions. Paste targets implement `IPasteTarget.Paste(string)` (`MultilineEditControl`, `PromptControl`, `TableControl`).
- No dedicated disposal/resize/redraw caveats doc was found in the repo; `Window.OnResize`/`OnResizeAsync` fire on resize and the compositor redraws automatically (double-buffered in `RenderMode.Buffer`). `system.ForceFullRedraw()`/`ForceRender()` exist if you need a manual repaint.

---

## 14. Example projects

All under `Examples/` in the repo. Each is a runnable `.csproj` — the best source of idiomatic patterns. Read `Program.cs` first, then window/component files.

**Dashboards / multi-window (best for a data/dev-tool TUI):**
- `Examples/MultiDashboard/` — six independent windows (Clock, LogStream, News, Stock, SystemMonitor, Weather) each with `WithAsyncWindowThread`; services in `Services/`, windows in `Windows/`. Shows the async-per-window pattern and `Task.Run(() => system.Run())`.
- `Examples/BizDashboard/`, `Examples/GridDashboard/`, `Examples/GridGallery/` — grid-heavy dashboards (`Pages.cs`, `Simulation.cs`).
- `Examples/AgentStudio/` — LLM/agent chat UI: `ChatTranscript`, command palette + session-manager modals, tool-call panels, `MockAiService`. Very close to a dev-tool shape.
- `Examples/ClinicFlow/` — structured app: sidebar + timeline + action bar + panels, `UI/` component split, simulated data.

**Core demos:**
- `Examples/DemoApp/` — the big kitchen-sink (~55 `DemoWindows/*.cs`): `TableDemoWindow`, `DataGridWindow`, `ListViewWindow`, `LogViewerWindow`, `MarkdownDemoWindow`, `MarkupSyntaxWindow`, `TabDemoWindow`, `TreeControl`/`GridDemoWindow`, `DialogsWindow`, `NotificationsWindow`, `ToastsWindow`, `FormDemoWindow`, `DropdownWindow`, `PromptDemoWindow`, `SliderDemoWindow`, `IdeLayoutWindow`, `FileExplorerWindow`, `TerminalWindow`, `DataBindingWindow`, etc. `Program.cs` shows panels + global shortcuts + launcher.
- `Examples/TableDemo/`, `Examples/TabControlDemo/`, `Examples/MenuDemo/`, `Examples/NavigationViewDemo/`, `Examples/PanelDemo/`, `Examples/StartMenuDemo/`, `Examples/TextEditorExample/` — focused single-control demos.

**Specialized:**
- `Examples/FullScreenExample/`, `Examples/FrameRateDemo/`, `Examples/BenchmarkApp/` — full-screen / perf.
- `Examples/CompositorEffectsExample/` — fade/blur/matrix-rain/particles/wipe transitions.
- `Examples/CanvasDemo/`, `Examples/FigleShowcaseExample/`, `Examples/SpectreMouseExample/`, `Examples/SnakeGame/`, `Examples/MarkupCacheDemo/`, `Examples/PluginShowcaseExample/`.

**Docs worth reading directly** (`docs/`): `WINDOWS.md`, `THREADING_AND_ASYNC.md`, `CONFIGURATION.md`, `CONTROLS.md`, `BUILDERS.md`, `DIALOGS.md`, `NOTIFICATIONS.md`, `STATUS_SYSTEM.md`, `THEMES.md`, `MARKUP_SYNTAX.md`, `SYNTAX_HIGHLIGHTING.md`, `PANELS.md`, `DOM_LAYOUT_SYSTEM.md`, `AOT.md`, `CLIPBOARD.md`, plus `docs/tutorials/` and `docs/controls/`.

---

*End of reference. Every API above was read from a source/doc file in `nickprotop/ConsoleEx@master`. Where the published NuGet docs and the source disagreed, the source signatures were used and the discrepancy noted (dialog method names, `ColorRole` vs `ControlRole`, no `PromptControl.MaxLength`, no `ProgressBarControl.Percentage`, no `Controls.SpectreRenderable()`/`Controls.LogViewer()` factories, single shared UI thread with `Run()` blocking + `EnqueueOnUIThread`/`InvokeAsync` marshalling).*
