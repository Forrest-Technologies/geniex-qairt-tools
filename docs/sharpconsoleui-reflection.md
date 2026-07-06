# SharpConsoleUI public API dump
Assembly: SharpConsoleUI 2.5.9.0

Total public types: 604

## namespace SharpConsoleUI
### enum BorderStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: DoubleLine, Single, Rounded, None, Frameless

### class ClosingEventArgs : EventArgs
  ctor(Boolean force = ...)
  prop Boolean Allow { get;set; }
  prop Boolean Force { get; }

### struct Color : ValueType [impl: IEquatable<Color>]
  ctor(Byte r, Byte g, Byte b, Byte a = ...)
  ctor(String hex)
  prop Byte A { get; }
  prop Color Aqua { get; }
  prop Color Aquamarine1 { get; }
  prop Color Aquamarine1_1 { get; }
  prop Color Aquamarine3 { get; }
  prop Byte B { get; }
  prop Color Black { get; }
  prop Color Blue { get; }
  prop Color Blue1 { get; }
  prop Color Blue3 { get; }
  prop Color Blue3_1 { get; }
  prop Color BlueViolet { get; }
  prop Color CadetBlue { get; }
  prop Color CadetBlue_1 { get; }
  prop Color Chartreuse1 { get; }
  prop Color Chartreuse2 { get; }
  prop Color Chartreuse2_1 { get; }
  prop Color Chartreuse3 { get; }
  prop Color Chartreuse3_1 { get; }
  prop Color Chartreuse4 { get; }
  prop Color Coral { get; }
  prop Color CornflowerBlue { get; }
  prop Color Cornsilk1 { get; }
  prop Color Cyan { get; }
  prop Color Cyan1 { get; }
  prop Color Cyan2 { get; }
  prop Color Cyan3 { get; }
  prop Color DarkBlue { get; }
  prop Color DarkCyan { get; }
  prop Color DarkGoldenrod { get; }
  prop Color DarkGreen { get; }
  prop Color DarkKhaki { get; }
  prop Color DarkMagenta { get; }
  prop Color DarkMagenta_1 { get; }
  prop Color DarkOliveGreen1 { get; }
  prop Color DarkOliveGreen1_1 { get; }
  prop Color DarkOliveGreen1_2 { get; }
  prop Color DarkOliveGreen2 { get; }
  prop Color DarkOliveGreen3 { get; }
  prop Color DarkOliveGreen3_1 { get; }
  prop Color DarkOliveGreen3_2 { get; }
  prop Color DarkOrange { get; }
  prop Color DarkOrange3 { get; }
  prop Color DarkOrange3_1 { get; }
  prop Color DarkRed { get; }
  prop Color DarkRed_1 { get; }
  prop Color DarkSeaGreen { get; }
  prop Color DarkSeaGreen1 { get; }
  prop Color DarkSeaGreen1_1 { get; }
  prop Color DarkSeaGreen2 { get; }
  prop Color DarkSeaGreen2_1 { get; }
  prop Color DarkSeaGreen3 { get; }
  prop Color DarkSeaGreen3_1 { get; }
  prop Color DarkSeaGreen4 { get; }
  prop Color DarkSeaGreen4_1 { get; }
  prop Color DarkSlateGray1 { get; }
  prop Color DarkSlateGray2 { get; }
  prop Color DarkSlateGray3 { get; }
  prop Color DarkTurquoise { get; }
  prop Color DarkViolet { get; }
  prop Color DarkViolet_1 { get; }
  prop Color DarkYellow { get; }
  prop Color DeepPink1 { get; }
  prop Color DeepPink1_1 { get; }
  prop Color DeepPink2 { get; }
  prop Color DeepPink3 { get; }
  prop Color DeepPink3_1 { get; }
  prop Color DeepPink4 { get; }
  prop Color DeepPink4_1 { get; }
  prop Color DeepPink4_2 { get; }
  prop Color DeepSkyBlue1 { get; }
  prop Color DeepSkyBlue2 { get; }
  prop Color DeepSkyBlue3 { get; }
  prop Color DeepSkyBlue3_1 { get; }
  prop Color DeepSkyBlue4 { get; }
  prop Color DeepSkyBlue4_1 { get; }
  prop Color DeepSkyBlue4_2 { get; }
  prop Color Default { get; }
  prop Color DodgerBlue1 { get; }
  prop Color DodgerBlue2 { get; }
  prop Color DodgerBlue3 { get; }
  prop Color Fuchsia { get; }
  prop Byte G { get; }
  prop Color Gold1 { get; }
  prop Color Gold3 { get; }
  prop Color Gold3_1 { get; }
  prop Color Gray { get; }
  prop Color Green { get; }
  prop Color Green1 { get; }
  prop Color Green3 { get; }
  prop Color Green3_1 { get; }
  prop Color Green4 { get; }
  prop Color GreenYellow { get; }
  prop Color Grey { get; }
  prop Color Grey0 { get; }
  prop Color Grey100 { get; }
  prop Color Grey11 { get; }
  prop Color Grey15 { get; }
  prop Color Grey19 { get; }
  prop Color Grey23 { get; }
  prop Color Grey27 { get; }
  prop Color Grey3 { get; }
  prop Color Grey30 { get; }
  prop Color Grey35 { get; }
  prop Color Grey37 { get; }
  prop Color Grey39 { get; }
  prop Color Grey42 { get; }
  prop Color Grey46 { get; }
  prop Color Grey50 { get; }
  prop Color Grey53 { get; }
  prop Color Grey54 { get; }
  prop Color Grey58 { get; }
  prop Color Grey62 { get; }
  prop Color Grey63 { get; }
  prop Color Grey66 { get; }
  prop Color Grey69 { get; }
  prop Color Grey7 { get; }
  prop Color Grey70 { get; }
  prop Color Grey74 { get; }
  prop Color Grey78 { get; }
  prop Color Grey82 { get; }
  prop Color Grey84 { get; }
  prop Color Grey85 { get; }
  prop Color Grey89 { get; }
  prop Color Grey93 { get; }
  prop Color Honeydew2 { get; }
  prop Color HotPink { get; }
  prop Color HotPink_1 { get; }
  prop Color HotPink2 { get; }
  prop Color HotPink3 { get; }
  prop Color HotPink3_1 { get; }
  prop Color IndianRed { get; }
  prop Color IndianRed_1 { get; }
  prop Color IndianRed1 { get; }
  prop Color IndianRed1_1 { get; }
  prop Boolean IsDefault { get; }
  prop Color Khaki1 { get; }
  prop Color Khaki3 { get; }
  prop Color LightBlue { get; }
  prop Color LightCoral { get; }
  prop Color LightCyan1 { get; }
  prop Color LightCyan3 { get; }
  prop Color LightGoldenrod1 { get; }
  prop Color LightGoldenrod2 { get; }
  prop Color LightGoldenrod2_1 { get; }
  prop Color LightGoldenrod2_2 { get; }
  prop Color LightGoldenrod3 { get; }
  prop Color LightGoldenrodYellow { get; }
  prop Color LightGreen { get; }
  prop Color LightGreen_1 { get; }
  prop Color LightPink1 { get; }
  prop Color LightPink3 { get; }
  prop Color LightPink4 { get; }
  prop Color LightSalmon1 { get; }
  prop Color LightSalmon3 { get; }
  prop Color LightSalmon3_1 { get; }
  prop Color LightSeaGreen { get; }
  prop Color LightSkyBlue1 { get; }
  prop Color LightSkyBlue3 { get; }
  prop Color LightSkyBlue3_1 { get; }
  prop Color LightSlateBlue { get; }
  prop Color LightSlateGrey { get; }
  prop Color LightSteelBlue { get; }
  prop Color LightSteelBlue1 { get; }
  prop Color LightSteelBlue3 { get; }
  prop Color LightYellow1 { get; }
  prop Color LightYellow3 { get; }
  prop Color Lime { get; }
  prop Color Magenta { get; }
  prop Color Magenta1 { get; }
  prop Color Magenta2 { get; }
  prop Color Magenta2_1 { get; }
  prop Color Magenta3 { get; }
  prop Color Magenta3_1 { get; }
  prop Color Magenta3_2 { get; }
  prop Color Maroon { get; }
  prop Color MediumOrchid { get; }
  prop Color MediumOrchid1 { get; }
  prop Color MediumOrchid1_1 { get; }
  prop Color MediumOrchid3 { get; }
  prop Color MediumPurple { get; }
  prop Color MediumPurple1 { get; }
  prop Color MediumPurple2 { get; }
  prop Color MediumPurple2_1 { get; }
  prop Color MediumPurple3 { get; }
  prop Color MediumPurple3_1 { get; }
  prop Color MediumPurple4 { get; }
  prop Color MediumSeaGreen { get; }
  prop Color MediumSlateBlue { get; }
  prop Color MediumSpringGreen { get; }
  prop Color MediumTurquoise { get; }
  prop Color MediumVioletRed { get; }
  prop Color MistyRose1 { get; }
  prop Color MistyRose3 { get; }
  prop Color NavajoWhite1 { get; }
  prop Color NavajoWhite3 { get; }
  prop Color Navy { get; }
  prop Color NavyBlue { get; }
  prop Color Olive { get; }
  prop Color Orange1 { get; }
  prop Color Orange3 { get; }
  prop Color Orange4 { get; }
  prop Color Orange4_1 { get; }
  prop Color OrangeRed1 { get; }
  prop Color Orchid { get; }
  prop Color Orchid1 { get; }
  prop Color Orchid2 { get; }
  prop Color PaleGreen1 { get; }
  prop Color PaleGreen1_1 { get; }
  prop Color PaleGreen3 { get; }
  prop Color PaleGreen3_1 { get; }
  prop Color PaleTurquoise1 { get; }
  prop Color PaleTurquoise4 { get; }
  prop Color PaleVioletRed { get; }
  prop Color PaleVioletRed1 { get; }
  prop Color Pink1 { get; }
  prop Color Pink3 { get; }
  prop Color Plum1 { get; }
  prop Color Plum2 { get; }
  prop Color Plum3 { get; }
  prop Color Plum4 { get; }
  prop Color Purple { get; }
  prop Color Purple_1 { get; }
  prop Color Purple_2 { get; }
  prop Color Purple3 { get; }
  prop Color Purple4 { get; }
  prop Color Purple4_1 { get; }
  prop Byte R { get; }
  prop Color Red { get; }
  prop Color Red1 { get; }
  prop Color Red3 { get; }
  prop Color Red3_1 { get; }
  prop Color RosyBrown { get; }
  prop Color RoyalBlue1 { get; }
  prop Color Salmon1 { get; }
  prop Color SandyBrown { get; }
  prop Color SeaGreen1 { get; }
  prop Color SeaGreen1_1 { get; }
  prop Color SeaGreen2 { get; }
  prop Color SeaGreen3 { get; }
  prop Color Silver { get; }
  prop Color SkyBlue1 { get; }
  prop Color SkyBlue2 { get; }
  prop Color SkyBlue3 { get; }
  prop Color SlateBlue1 { get; }
  prop Color SlateBlue3 { get; }
  prop Color SlateBlue3_1 { get; }
  prop Color SpringGreen1 { get; }
  prop Color SpringGreen2 { get; }
  prop Color SpringGreen2_1 { get; }
  prop Color SpringGreen3 { get; }
  prop Color SpringGreen3_1 { get; }
  prop Color SpringGreen4 { get; }
  prop Color SteelBlue { get; }
  prop Color SteelBlue1 { get; }
  prop Color SteelBlue1_1 { get; }
  prop Color SteelBlue3 { get; }
  prop Color Tan { get; }
  prop Color Teal { get; }
  prop Color Thistle1 { get; }
  prop Color Thistle3 { get; }
  prop Color Transparent { get; }
  prop Color Turquoise2 { get; }
  prop Color Turquoise4 { get; }
  prop Color Violet { get; }
  prop Color Wheat1 { get; }
  prop Color Wheat4 { get; }
  prop Color White { get; }
  prop Color Yellow { get; }
  prop Color Yellow1 { get; }
  prop Color Yellow2 { get; }
  prop Color Yellow3 { get; }
  prop Color Yellow3_1 { get; }
  prop Color Yellow4 { get; }
  prop Color Yellow4_1 { get; }
  method Color Blend(Color src, Color dst)
  method Boolean Equals(Color other)
  method Boolean Equals(Object obj)
  method Color FromHex(String hex)
  method Color FromInt32(Int32 index)
  method Int32 GetHashCode()
  method String ToMarkup()
  method String ToString()
  method Boolean TryFromHex(String hex, Color& color)
  method Boolean TryFromName(String name, Color& color)
  method Color WithAlpha(Byte a)

### class ConsoleWindowSystem
  ctor(RenderMode renderMode, ConsoleWindowSystemOptions options = ..., RegistryConfiguration registryConfiguration = ...)
  ctor(IConsoleDriver driver, ConsoleWindowSystemOptions options = ..., RegistryConfiguration registryConfiguration = ...)
  ctor(IConsoleDriver driver, String themeName, ConsoleWindowSystemOptions options = ..., RegistryConfiguration registryConfiguration = ...)
  ctor(IConsoleDriver driver, ITheme theme, ConsoleWindowSystemOptions options = ..., RegistryConfiguration registryConfiguration = ...)
  prop Window ActiveWindow { get; }
  prop AnimationManager Animations { get; }
  prop Panel BottomPanel { get; }
  prop IConsoleDriver ConsoleDriver { get;set; }
  prop DesktopBackgroundConfig DesktopBackground { get;set; }
  prop Nullable<Color> DesktopBackgroundColor { get;set; }
  prop DesktopBackgroundService DesktopBackgroundService { get; }
  prop Point DesktopBottomRight { get; }
  prop Size DesktopDimensions { get; }
  prop DesktopPortalService DesktopPortalService { get; }
  prop Point DesktopUpperLeft { get; }
  prop Boolean IsIdle { get; }
  prop Boolean IsOnUIThread { get; }
  prop Boolean IsRunning { get; }
  prop ILogService LogService { get; }
  prop ModalStateService ModalStateService { get; }
  prop NotificationStateService NotificationStateService { get; }
  prop ConsoleWindowSystemOptions Options { get;set; }
  prop PanelStateService PanelStateService { get; }
  prop String PipedInput { get; }
  prop String[] PipedLines { get; }
  prop PluginStateService PluginStateService { get; }
  prop RegistryStateService RegistryStateService { get; }
  prop SettingsRegistrationService SettingsRegistrationService { get; }
  prop Boolean SynchronizationContextInstalled { get;set; }
  prop ITheme Theme { get; }
  prop ThemeRegistryStateService ThemeRegistryService { get; }
  prop ThemeStateService ThemeStateService { get; }
  prop ToastService ToastService { get; }
  prop Panel TopPanel { get; }
  prop IReadOnlyDictionary<String, Window> Windows { get; }
  prop WindowStateService WindowStateService { get; }
  event EventHandler<IdleStateEventArgs> IdleStateChanged
  event EventHandler<RecoveredEventArgs> Recovered
  event EventHandler<UnresponsiveEventArgs> Unresponsive
  event EventHandler<Size> WindowResized
  method Window AddWindow(Window window, Boolean activateWindow = ...)
  method Void CloseModalWindow(Window modalWindow)
  method Boolean CloseWindow(Window window, Boolean activateParent = ..., Boolean force = ...)
  method Void CycleActiveWindow()
  method Void EnqueueOnUIThread(Action action)
  method Void EnqueueOnUIThread(Action action, String label)
  method Void ForceFullRedraw()
  method Void ForceFullRepaint()
  method Void ForceRender()
  method Window GetWindowAtPoint(Point point)
  method Task InvokeAsync(Action work)
  method Task InvokeAsync(Action work, String label)
  method Task<T> InvokeAsync(Func<T> work)
  method Task<T> InvokeAsync(Func<T> work, String label)
  method Void ProcessOnce()
  method Void RegisterDragAutoScroll(IDragAutoScrollTarget target)
  method Void RegisterGlobalShortcut(ConsoleModifiers modifiers, ConsoleKey key, Action action)
  method Void RegisterGlobalShortcut(ConsoleModifiers modifiers, ConsoleKey key, Func<Boolean> action)
  method Void RegisterSettingsGroup(String name, Color accentColor, Action<SettingsGroupBuilder> configure)
  method Void RegisterSettingsPage(String name, String icon = ..., String subtitle = ..., Action<ScrollablePanelControl> content = ...)
  method Void RequestExit(Int32 exitCode)
  method Int32 Run()
  method Void SetActiveWindow(Window window)
  method Void Shutdown(Int32 exitCode = ...)
  method Void UnregisterDragAutoScroll(IDragAutoScrollTarget target)
  method Void VerifyAccess()

### enum Direction : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Up, Down, Left, Right

### enum FrameWork : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Repaint, Relayout

### enum Invalidation : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Repaint, Relayout

### class KeyPressedEventArgs : EventArgs
  ctor(ConsoleKeyInfo keyInfo, Boolean alreadyHandled)
  prop Boolean AlreadyHandled { get;set; }
  prop Boolean Handled { get;set; }
  prop ConsoleKeyInfo KeyInfo { get; }

### static class PtyShim
  method Boolean RunIfShim(String[] args)

### class Renderer
  ctor(ConsoleWindowSystem consoleWindowSystem)
  method Void BlitDesktopRegion(Int32 left, Int32 top, Int32 width, Int32 height, ITheme theme)
  method Void ClearArea(Int32 left, Int32 top, Int32 width, Int32 height, ITheme theme, IReadOnlyDictionary<String, Window> windows)
  method Void FillDesktopBackground(ITheme theme, Int32 screenWidth, Int32 screenHeight)
  method Void FillRect(Int32 left, Int32 top, Int32 width, Int32 height, Char character, Nullable<Color> backgroundColor, Nullable<Color> foregroundColor)
  method List<Rectangle> GetOverlappingRegions(Window window1, Window window2)
  method HashSet<Window> GetOverlappingWindows(Window window, HashSet<Window> visited = ...)
  method Boolean IsOverlapping(Window window1, Window window2)
  method Void RenderRegion(Window window, Rectangle region)
  method Void RenderWindow(Window window)

### enum ResizeBorderDirections : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, TopExpand, TopContract, Top, BottomExpand, BottomContract, Bottom, LeftExpand, LeftContract, Left, RightExpand, ExpandOnly, RightContract, ContractOnly, Right, All

### enum ResizeDirection : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Top, Bottom, Left, Right, TopLeft, TopRight, BottomLeft, BottomRight

### enum TextDecoration : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Bold, Italic, Underline, Dim, Strikethrough, Invert, Blink

### class VisibleRegions
  ctor(ConsoleWindowSystem consoleWindowSystem)
  method List<Rectangle> CalculateVisibleRegions(Window window, List<Window> overlappingWindows)
  method List<Rectangle> CalculateVisibleRegions(Rectangle area, List<Window> overlappingWindows)

### class Window [impl: IContainer, IControlHost, IPortalHost]
  ctor(ConsoleWindowSystem windowSystem, WindowThreadDelegateAsync windowThreadMethod, Window parentWindow = ...)
  ctor(ConsoleWindowSystem windowSystem, Window parentWindow = ...)
  prop Color ActiveBorderForegroundColor { get;set; }
  prop Color ActiveTitleForegroundColor { get;set; }
  prop ResizeBorderDirections AllowedResizeDirections { get;set; }
  prop Boolean AlwaysOnTop { get;set; }
  prop TimeSpan AsyncThreadCleanupTimeout { get;set; }
  prop Color BackgroundColor { get;set; }
  prop GradientBackground BackgroundGradient { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop CharacterBuffer Buffer { get; }
  prop Boolean CloseOnDeactivate { get;set; }
  prop Int32 CreationOrder { get; }
  prop FocusManager FocusManager { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop String Guid { get; }
  prop Int32 Height { get;set; }
  prop Color InactiveBorderForegroundColor { get;set; }
  prop Color InactiveTitleForegroundColor { get;set; }
  prop Boolean IsClosable { get;set; }
  prop Boolean IsContentVisible { get;set; }
  prop Boolean IsMaximizable { get;set; }
  prop Boolean IsMinimizable { get;set; }
  prop Boolean IsModal { get;set; }
  prop Boolean IsMovable { get;set; }
  prop Boolean IsResizable { get;set; }
  prop Boolean IsScrollable { get;set; }
  prop Int32 LastFrameRequests { get;set; }
  prop Int32 Left { get;set; }
  prop String Name { get;set; }
  prop Padding Padding { get;set; }
  prop Window ParentWindow { get; }
  prop FrameWork PendingWork { get; }
  prop LayoutNode RootLayoutNode { get; }
  prop Int32 ScrollOffset { get;set; }
  prop SelectionManager SelectionManager { get;set; }
  prop Boolean ShowCloseButton { get;set; }
  prop Boolean ShowInTaskbar { get;set; }
  prop Boolean ShowTitle { get;set; }
  prop WindowState State { get;set; }
  prop Object Tag { get;set; }
  prop String Title { get;set; }
  prop Int32 Top { get;set; }
  prop Int32 TotalLines { get; }
  prop TransparencyBrush TransparencyBrush { get;set; }
  prop Boolean UseDesktopPortals { get;set; }
  prop Boolean UseDOMLayout { get; }
  prop Int32 Width { get;set; }
  prop Int32 ZIndex { get;set; }
  event EventHandler Activated
  event AsyncEventHandler<EventArgs> ActivatedAsync
  event EventHandler Deactivated
  event AsyncEventHandler<EventArgs> DeactivatedAsync
  event EventHandler<KeyPressedEventArgs> KeyPressed
  event EventHandler OnClosed
  event AsyncEventHandler<EventArgs> OnClosedAsync
  event EventHandler<ClosingEventArgs> OnClosing
  event EventHandler OnResize
  event AsyncEventHandler<EventArgs> OnResizeAsync
  event EventHandler OnShown
  event AsyncEventHandler<EventArgs> OnShownAsync
  event BufferPaintDelegate PostBufferPaint
  event BufferPaintDelegate PreBufferPaint
  event EventHandler<KeyPressedEventArgs> PreviewKeyPressed
  event EventHandler<WindowStateChangedEventArgs> StateChanged
  event AsyncEventHandler<WindowStateChangedEventArgs> StateChangedAsync
  event EventHandler<MouseEventArgs> UnhandledMouseClick
  method Void AddControl(IWindowControl content)
  method Boolean CanClose(Boolean force = ...)
  method Void ClearControls()
  method Boolean Close(Boolean force = ...)
  method Boolean ContainsControl(IWindowControl content)
  method LayoutNode CreatePortal(IWindowControl ownerControl, IWindowControl portalContent)
  method T FindControl(String name)
  method IWindowControl FindControl(String name)
  method Void FocusControl(IInteractiveControl control)
  method Void ForceRebuildLayout()
  method IWindowControl GetContentFromDesktopCoordinates(Nullable<Point> point)
  method IWindowControl GetControlByIndex(Int32 index)
  method IWindowControl GetControlByTag(String tag)
  method List<IWindowControl> GetControls()
  method List<T> GetControlsByType()
  method Int32 GetControlsCount()
  method Nullable<Point> GetCursorContentPosition(IWindowControl control)
  method Nullable<Point> GetCursorScreenPosition(IWindowControl control)
  method Boolean GetIsActive()
  method LayoutNode GetLayoutNode(IWindowControl control)
  method IReadOnlyDictionary<String, IWindowControl> GetNamedControls()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void GoToBottom()
  method Void GoToTop()
  method Void InsertControl(Int32 index, IWindowControl content)
  method Void Invalidate(Invalidation work, IWindowControl caller = ...)
  method Void Invalidate(Boolean redrawAll)
  method Void Maximize(Boolean force = ...)
  method Void Minimize(Boolean force = ...)
  method Void RemoveContent(IWindowControl content)
  method Void RemovePortal(IWindowControl ownerControl, LayoutNode portalNode)
  method List<String> RenderAndGetVisibleContent(List<Rectangle> visibleRegions = ...)
  method Void Restore()
  method Void ScrollBy(Int32 delta)
  method Void ScrollToControl(IWindowControl control)
  method Void SetIsActive(Boolean value)
  method Void SetPosition(Point point)
  method Void SetSize(Int32 width, Int32 height)
  method Void SwitchFocus(Boolean backward = ...)
  method Void UnfocusCurrentControl()
  method Void UpdateContentOrder(IWindowControl content, Int32 newIndex)
  method Void WindowIsAdded()

### enum WindowState : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Normal, Minimized, Maximized

### class WindowStateChangedEventArgs : EventArgs
  ctor(WindowState newState)
  prop WindowState NewState { get; }

### class WindowThreadDelegateAsync : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Window window, CancellationToken cancellationToken, AsyncCallback callback, Object object)
  method Task EndInvoke(IAsyncResult result)
  method Task Invoke(Window window, CancellationToken cancellationToken)

### enum WindowTopologyAction : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Resize, Move

## namespace SharpConsoleUI.Animation
### class AnimationManager
  ctor()
  prop Int32 ActiveCount { get; }
  prop Boolean HasActiveAnimations { get; }
  prop Boolean IsEnabled { get;set; }
  method Void Add(IAnimation animation)
  method IAnimation Animate(Single from, Single to, TimeSpan duration, EasingFunction easing = ..., Action<Single> onUpdate = ..., Action onComplete = ...)
  method IAnimation Animate(Int32 from, Int32 to, TimeSpan duration, EasingFunction easing = ..., Action<Int32> onUpdate = ..., Action onComplete = ...)
  method IAnimation Animate(Byte from, Byte to, TimeSpan duration, EasingFunction easing = ..., Action<Byte> onUpdate = ..., Action onComplete = ...)
  method IAnimation Animate(Color from, Color to, TimeSpan duration, EasingFunction easing = ..., Action<Color> onUpdate = ..., Action onComplete = ...)
  method IAnimation Animate(T from, T to, TimeSpan duration, IInterpolator<T> interpolator, EasingFunction easing = ..., Action<T> onUpdate = ..., Action onComplete = ...)
  method Void Cancel(IAnimation animation)
  method Void CancelAll()
  method Void Update(TimeSpan deltaTime)

### class ByteInterpolator [impl: IInterpolator<Byte>]
  ctor()
  method Byte Interpolate(Byte from, Byte to, Double t)

### class ColorInterpolator [impl: IInterpolator<Color>]
  ctor()
  method Color Interpolate(Color from, Color to, Double t)

### class EasingFunction : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Double t, AsyncCallback callback, Object object)
  method Double EndInvoke(IAsyncResult result)
  method Double Invoke(Double t)

### static class EasingFunctions
  method Double Bounce(Double t)
  method Double EaseIn(Double t)
  method Double EaseInOut(Double t)
  method Double EaseOut(Double t)
  method Double Elastic(Double t)
  method Double Linear(Double t)
  method Double SinePulse(Double t)

### class FloatInterpolator [impl: IInterpolator<Single>]
  ctor()
  method Single Interpolate(Single from, Single to, Double t)

### class FrameCycleAnimation [impl: IAnimation]
  ctor(Int32 frameCount, TimeSpan interval, Action<Int32> onFrame)
  prop Int32 CurrentFrame { get;set; }
  prop Boolean IsComplete { get; }
  method Void Cancel()
  method Void Update(TimeSpan deltaTime)

### interface IAnimation
  prop Boolean IsComplete { get; }
  method Void Cancel()
  method Void Update(TimeSpan deltaTime)

### interface IInterpolator<T>
  method T Interpolate(T from, T to, Double t)

### class IntInterpolator [impl: IInterpolator<Int32>]
  ctor()
  method Int32 Interpolate(Int32 from, Int32 to, Double t)

### enum SlideDirection : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Right, Top, Bottom

### class Tween<T> [impl: IAnimation]
  ctor(T from, T to, TimeSpan duration, EasingFunction easing, IInterpolator<T> interpolator, Action<T> onUpdate = ..., Action onComplete = ...)
  prop Boolean IsComplete { get;set; }
  method Void Cancel()
  method Void Update(TimeSpan deltaTime)

### static class WindowAnimations
  method IAnimation FadeIn(Window window, Nullable<TimeSpan> duration = ..., Nullable<Color> fadeColor = ..., EasingFunction easing = ..., Action onComplete = ...)
  method IAnimation FadeOut(Window window, Nullable<TimeSpan> duration = ..., Nullable<Color> fadeColor = ..., EasingFunction easing = ..., Action onComplete = ...)
  method IAnimation SlideIn(Window window, SlideDirection direction, Nullable<TimeSpan> duration = ..., EasingFunction easing = ..., Action onComplete = ...)
  method IAnimation SlideOut(Window window, SlideDirection direction, Nullable<TimeSpan> duration = ..., EasingFunction easing = ..., Action onComplete = ...)

## namespace SharpConsoleUI.Builders
### class BarGraphBuilder [impl: IControlBuilder<BarGraphControl>]
  ctor()
  method BarGraphControl Build()
  method BarGraphBuilder Outline(Boolean outline = ...)
  method BarGraphBuilder ShowLabel(Boolean show = ...)
  method BarGraphBuilder ShowValue(Boolean show = ...)
  method BarGraphBuilder Visible(Boolean visible)
  method BarGraphBuilder WithAlignment(HorizontalAlignment alignment)
  method BarGraphBuilder WithBackgroundColor(Color color)
  method BarGraphBuilder WithBarWidth(Int32 width)
  method BarGraphBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method BarGraphBuilder WithColors(Color filled, Color unfilled)
  method BarGraphBuilder WithFilledColor(Color color)
  method BarGraphBuilder WithForegroundColor(Color color)
  method BarGraphBuilder WithGradient(ColorThreshold[] thresholds)
  method BarGraphBuilder WithLabel(String label)
  method BarGraphBuilder WithLabelWidth(Int32 width)
  method BarGraphBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method BarGraphBuilder WithMargin(Margin margin)
  method BarGraphBuilder WithMaxValue(Double maxValue)
  method BarGraphBuilder WithName(String name)
  method BarGraphBuilder WithSmoothGradient(ColorGradient gradient)
  method BarGraphBuilder WithSmoothGradient(String gradientSpec)
  method BarGraphBuilder WithSmoothGradient(Color[] colors)
  method BarGraphBuilder WithStandardGradient()
  method BarGraphBuilder WithUnfilledColor(Color color)
  method BarGraphBuilder WithValue(Double value)
  method BarGraphBuilder WithValueFormat(String format)
  method BarGraphBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method BarGraphBuilder WithWidth(Int32 width)

### class ButtonBuilder [impl: IControlBuilder<ButtonControl>]
  ctor()
  method ButtonControl Build()
  method ButtonBuilder Centered()
  method ButtonBuilder Disabled()
  method ButtonBuilder Enabled(Boolean enabled = ...)
  method ButtonBuilder OnClick(EventHandler<ButtonControl> handler)
  method ButtonBuilder OnClick(WindowEventHandler<ButtonControl> handler)
  method ButtonBuilder OnGotFocus(EventHandler handler)
  method ButtonBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method ButtonBuilder OnLostFocus(EventHandler handler)
  method ButtonBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method ButtonBuilder Outline(Boolean outline = ...)
  method ButtonBuilder StickyBottom()
  method ButtonBuilder StickyTop()
  method ButtonBuilder Visible(Boolean visible = ...)
  method ButtonBuilder WithAlignment(HorizontalAlignment alignment)
  method ButtonBuilder WithBackgroundColor(Color color)
  method ButtonBuilder WithBorder(ButtonBorderStyle style)
  method ButtonBuilder WithBorderBackgroundColor(Color color)
  method ButtonBuilder WithBorderColor(Color color)
  method ButtonBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method ButtonBuilder WithColors(Color foregroundColor, Color backgroundColor)
  method ButtonBuilder WithDisabledBackgroundColor(Color color)
  method ButtonBuilder WithDisabledForegroundColor(Color color)
  method ButtonBuilder WithFocusedBackgroundColor(Color color)
  method ButtonBuilder WithFocusedColors(Color foregroundColor, Color backgroundColor)
  method ButtonBuilder WithFocusedForegroundColor(Color color)
  method ButtonBuilder WithForegroundColor(Color color)
  method ButtonBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ButtonBuilder WithMargin(Int32 margin)
  method ButtonBuilder WithName(String name)
  method ButtonBuilder WithStickyPosition(StickyPosition position)
  method ButtonBuilder WithTag(Object tag)
  method ButtonBuilder WithText(String text)
  method ButtonBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method ButtonBuilder WithWidth(Int32 width)

### class CanvasControlBuilder [impl: IControlBuilder<CanvasControl>]
  ctor()
  method CanvasControlBuilder AutoClear(Boolean autoClear = ...)
  method CanvasControlBuilder AutoSize(Boolean autoSize = ...)
  method CanvasControl Build()
  method CanvasControlBuilder Enabled(Boolean enabled = ...)
  method CanvasControlBuilder OnGotFocus(EventHandler handler)
  method CanvasControlBuilder OnKeyPressed(EventHandler<ConsoleKeyInfo> handler)
  method CanvasControlBuilder OnLostFocus(EventHandler handler)
  method CanvasControlBuilder OnMouseClick(EventHandler<CanvasMouseEventArgs> handler)
  method CanvasControlBuilder OnMouseMove(EventHandler<CanvasMouseEventArgs> handler)
  method CanvasControlBuilder OnMouseRightClick(EventHandler<CanvasMouseEventArgs> handler)
  method CanvasControlBuilder OnPaint(EventHandler<CanvasPaintEventArgs> handler)
  method CanvasControlBuilder StickyBottom()
  method CanvasControlBuilder StickyTop()
  method CanvasControlBuilder Visible(Boolean visible = ...)
  method CanvasControlBuilder WithAlignment(HorizontalAlignment alignment)
  method CanvasControlBuilder WithBackgroundColor(Color color)
  method CanvasControlBuilder WithCanvasHeight(Int32 height)
  method CanvasControlBuilder WithCanvasWidth(Int32 width)
  method CanvasControlBuilder WithColors(Color foreground, Color background)
  method CanvasControlBuilder WithForegroundColor(Color color)
  method CanvasControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method CanvasControlBuilder WithMargin(Int32 margin)
  method CanvasControlBuilder WithName(String name)
  method CanvasControlBuilder WithSize(Int32 width, Int32 height)
  method CanvasControlBuilder WithStickyPosition(StickyPosition position)
  method CanvasControlBuilder WithTag(Object tag)
  method CanvasControlBuilder WithVerticalAlignment(VerticalAlignment alignment)

### class CheckboxBuilder [impl: IControlBuilder<CheckboxControl>]
  ctor()
  method CheckboxControl Build()
  method CheckboxBuilder Checked(Boolean isChecked = ...)
  method CheckboxBuilder OnCheckedChanged(EventHandler<Boolean> handler)
  method CheckboxBuilder OnCheckedChanged(WindowEventHandler<Boolean> handler)
  method CheckboxBuilder OnGotFocus(EventHandler handler)
  method CheckboxBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method CheckboxBuilder OnLostFocus(EventHandler handler)
  method CheckboxBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method CheckboxBuilder Outline(Boolean outline = ...)
  method CheckboxBuilder StickyBottom()
  method CheckboxBuilder StickyTop()
  method CheckboxBuilder Visible(Boolean visible = ...)
  method CheckboxBuilder WithAlignment(HorizontalAlignment alignment)
  method CheckboxBuilder WithCheckedCharacter(String character)
  method CheckboxBuilder WithCheckmark(String checkedCharacter, String uncheckedCharacter = ...)
  method CheckboxBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method CheckboxBuilder WithLabel(String label)
  method CheckboxBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method CheckboxBuilder WithMargin(Int32 margin)
  method CheckboxBuilder WithName(String name)
  method CheckboxBuilder WithStickyPosition(StickyPosition position)
  method CheckboxBuilder WithTag(Object tag)
  method CheckboxBuilder WithUncheckedCharacter(String character)
  method CheckboxBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method CheckboxBuilder WithWidth(Int32 width)

### class CollapsiblePanelBuilder [impl: IControlBuilder<CollapsiblePanel>]
  ctor()
  method CollapsiblePanelBuilder AddControl(IWindowControl control)
  method CollapsiblePanelBuilder Animated()
  method CollapsiblePanelBuilder Bordered()
  method CollapsiblePanel Build()
  method CollapsiblePanelBuilder Collapsed()
  method CollapsiblePanelBuilder Collapsible(Boolean collapsible = ...)
  method CollapsiblePanelBuilder Expanded()
  method CollapsiblePanelBuilder HideHeader()
  method CollapsiblePanelBuilder NonCollapsible()
  method CollapsiblePanelBuilder OnExpandedChanged(EventHandler<Boolean> handler)
  method CollapsiblePanelBuilder Outline(Boolean outline = ...)
  method CollapsiblePanelBuilder Rounded()
  method CollapsiblePanelBuilder ShowHeader(Boolean show = ...)
  method CollapsiblePanelBuilder Visible(Boolean visible = ...)
  method CollapsiblePanelBuilder WithAnimation(CollapsibleAnimationMode mode)
  method CollapsiblePanelBuilder WithBackgroundColor(Color color)
  method CollapsiblePanelBuilder WithBorderColor(Color color)
  method CollapsiblePanelBuilder WithCollapsedIcon(String icon)
  method CollapsiblePanelBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method CollapsiblePanelBuilder WithExpandedIcon(String icon)
  method CollapsiblePanelBuilder WithFocusedBackgroundColor(Color color)
  method CollapsiblePanelBuilder WithFocusedColors(Color foreground, Color background)
  method CollapsiblePanelBuilder WithFocusedForegroundColor(Color color)
  method CollapsiblePanelBuilder WithForegroundColor(Color color)
  method CollapsiblePanelBuilder WithHeaderAlignment(HorizontalAlignment alignment)
  method CollapsiblePanelBuilder WithHeaderSeparator(Boolean show = ...)
  method CollapsiblePanelBuilder WithHeaderStyle(CollapsibleHeaderStyle style)
  method CollapsiblePanelBuilder WithIcons(String expanded, String collapsed)
  method CollapsiblePanelBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method CollapsiblePanelBuilder WithMargin(Int32 margin)
  method CollapsiblePanelBuilder WithMargin(Margin margin)
  method CollapsiblePanelBuilder WithMaxContentHeight(Int32 rows)
  method CollapsiblePanelBuilder WithName(String name)
  method CollapsiblePanelBuilder WithTitle(String title)
  method CollapsiblePanelBuilder WithWidth(Int32 width)

### class ColumnBuilder
  ctor()
  method ColumnBuilder Add(IWindowControl control)
  method ColumnBuilder AsScrollable(Action<ScrollablePanelControl> configure = ...)
  method ColumnBuilder Flex(Double factor = ...)
  method ColumnBuilder MaxWidth(Int32 maxWidth)
  method ColumnBuilder MinWidth(Int32 minWidth)
  method ColumnBuilder Width(Int32 width)
  method ColumnBuilder WithHorizontalScroll(ScrollMode mode)
  method ColumnBuilder WithMouseWheel(Boolean enable)
  method ColumnBuilder WithScrollbar(Boolean show, ScrollbarPosition position = ...)
  method ColumnBuilder WithVerticalScroll(ScrollMode mode)

### static class Controls
  method BarGraphBuilder BarGraph()
  method ButtonBuilder Button(String text = ...)
  method CanvasControlBuilder Canvas(Nullable<Int32> width = ..., Nullable<Int32> height = ...)
  method CheckboxBuilder Checkbox(String label)
  method CollapsiblePanelBuilder CollapsiblePanel(String title = ...)
  method DatePickerBuilder DatePicker(String prompt = ...)
  method DropdownBuilder Dropdown(String prompt = ...)
  method MarkupControl Error(String text)
  method FigleControlBuilder Figlet(String text = ...)
  method FlowControlBuilder Flow()
  method GridBuilder Grid()
  method MarkupControl Header(String text, String color = ...)
  method HorizontalGridBuilder HorizontalGrid()
  method HorizontalSplitterBuilder HorizontalSplitter()
  method ImageControl Image(PixelBuffer source)
  method ImageControlBuilder Image()
  method MarkupControl Info(String text)
  method MarkupControl Label(String text)
  method LineGraphBuilder LineGraph()
  method ListBuilder List(String title = ...)
  method MarkupBuilder Markdown(String markdown = ...)
  method MarkupBuilder Markup(String initialLine = ...)
  method MenuBuilder Menu()
  method MultilineEditControlBuilder MultilineEdit(String content = ...)
  method NavigationViewBuilder NavigationView()
  method PanelBuilder Panel()
  method PanelControl Panel(String content)
  method ProgressBarBuilder ProgressBar()
  method PromptBuilder Prompt(String prompt = ...)
  method RangeSliderBuilder RangeSlider()
  method RuleControl Rule(String title = ...)
  method RuleBuilder RuleBuilder()
  method ScrollablePanelBuilder ScrollablePanel()
  method RuleControl Separator()
  method SliderBuilder Slider()
  method SparklineBuilder Sparkline()
  method SpinnerBuilder Spinner()
  method SplitterControlBuilder Splitter()
  method StatusBarBuilder StatusBar()
  method MarkupControl Success(String text)
  method TabControlBuilder TabControl()
  method TableControlBuilder Table()
  method TerminalBuilder Terminal(String exe = ...)
  method TimePickerBuilder TimePicker(String prompt = ...)
  method ToolbarBuilder Toolbar()
  method TreeControlBuilder Tree()
  method SeparatorControl VerticalSeparator()
  method SeparatorControl VerticalSeparator(Int32 horizontalMargin)
  method VideoControlBuilder Video()
  method VideoControlBuilder Video(String source)
  method MarkupControl Warning(String text)
  method WizardControlBuilder Wizard()

### class DatePickerBuilder [impl: IControlBuilder<DatePickerControl>]
  ctor()
  method DatePickerControl Build()
  method DatePickerBuilder OnGotFocus(EventHandler handler)
  method DatePickerBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method DatePickerBuilder OnLostFocus(EventHandler handler)
  method DatePickerBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method DatePickerBuilder OnSelectedDateChanged(EventHandler<Nullable<DateTime>> handler)
  method DatePickerBuilder OnSelectedDateChanged(WindowEventHandler<Nullable<DateTime>> handler)
  method DatePickerBuilder Outline(Boolean outline = ...)
  method DatePickerBuilder StickyBottom()
  method DatePickerBuilder StickyTop()
  method DatePickerBuilder Visible(Boolean visible = ...)
  method DatePickerBuilder WithAlignment(HorizontalAlignment alignment)
  method DatePickerBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method DatePickerBuilder WithCulture(CultureInfo culture)
  method DatePickerBuilder WithFirstDayOfWeek(DayOfWeek dayOfWeek)
  method DatePickerBuilder WithFormat(String format)
  method DatePickerBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method DatePickerBuilder WithMargin(Int32 margin)
  method DatePickerBuilder WithMaxDate(Nullable<DateTime> date)
  method DatePickerBuilder WithMinDate(Nullable<DateTime> date)
  method DatePickerBuilder WithName(String name)
  method DatePickerBuilder WithPrompt(String prompt)
  method DatePickerBuilder WithSelectedDate(Nullable<DateTime> date)
  method DatePickerBuilder WithStickyPosition(StickyPosition position)
  method DatePickerBuilder WithTag(Object tag)
  method DatePickerBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method DatePickerBuilder WithWidth(Int32 width)

### class DialogTemplate : WindowTemplate
  ctor(String title, Int32 width = ..., Int32 height = ...)
  method WindowBuilder Configure(WindowBuilder builder)

### class DropdownBuilder [impl: IControlBuilder<DropdownControl>]
  ctor()
  method DropdownBuilder AddItem(String text, String value = ..., Nullable<Color> color = ...)
  method DropdownBuilder AddItem(DropdownItem item)
  method DropdownBuilder AddItems(String[] items)
  method DropdownBuilder AddItems(IEnumerable<DropdownItem> items)
  method DropdownControl Build()
  method DropdownBuilder OnGotFocus(EventHandler handler)
  method DropdownBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method DropdownBuilder OnLostFocus(EventHandler handler)
  method DropdownBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method DropdownBuilder OnSelectedItemChanged(EventHandler<DropdownItem> handler)
  method DropdownBuilder OnSelectedItemChanged(WindowEventHandler<DropdownItem> handler)
  method DropdownBuilder OnSelectedValueChanged(EventHandler<String> handler)
  method DropdownBuilder OnSelectedValueChanged(WindowEventHandler<String> handler)
  method DropdownBuilder OnSelectionChanged(EventHandler<Int32> handler)
  method DropdownBuilder OnSelectionChanged(WindowEventHandler<Int32> handler)
  method DropdownBuilder Outline(Boolean outline = ...)
  method DropdownBuilder SelectedIndex(Int32 index)
  method DropdownBuilder StickyBottom()
  method DropdownBuilder StickyTop()
  method DropdownBuilder Visible(Boolean visible = ...)
  method DropdownBuilder WithAlignment(HorizontalAlignment alignment)
  method DropdownBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method DropdownBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method DropdownBuilder WithMargin(Int32 margin)
  method DropdownBuilder WithName(String name)
  method DropdownBuilder WithPrompt(String prompt)
  method DropdownBuilder WithStickyPosition(StickyPosition position)
  method DropdownBuilder WithTag(Object tag)
  method DropdownBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method DropdownBuilder WithWidth(Int32 width)

### class FigleControlBuilder [impl: IControlBuilder<FigleControl>]
  ctor()
  method FigleControl Build()
  method FigleControlBuilder Centered()
  method FigleControlBuilder Large()
  method FigleControlBuilder Outline(Boolean outline = ...)
  method FigleControlBuilder Small()
  method FigleControlBuilder StickyBottom()
  method FigleControlBuilder StickyTop()
  method FigleControlBuilder Visible(Boolean visible = ...)
  method FigleControlBuilder WithAlignment(HorizontalAlignment alignment)
  method FigleControlBuilder WithColor(Color color)
  method FigleControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method FigleControlBuilder WithCustomFont(FigletFont font)
  method FigleControlBuilder WithFontPath(String fontPath)
  method FigleControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method FigleControlBuilder WithMargin(Int32 margin)
  method FigleControlBuilder WithName(String name)
  method FigleControlBuilder WithRightPadded(Boolean rightPadded)
  method FigleControlBuilder WithSize(FigletSize size)
  method FigleControlBuilder WithStickyPosition(StickyPosition position)
  method FigleControlBuilder WithTag(Object tag)
  method FigleControlBuilder WithText(String text)
  method FigleControlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method FigleControlBuilder WithWidth(Int32 width)
  method FigleControlBuilder WithWrapMode(WrapMode wrapMode)

### class FlowControlBuilder : FlowControlBuilderBase<FlowControlBuilder> [impl: IControlBuilder<FlowControl>]
  ctor()
  method FlowControl Build()

### abstract class FlowControlBuilderBase<TSelf>
  method TSelf StickyBottom()
  method TSelf StickyTop()
  method TSelf Visible(Boolean visible = ...)
  method TSelf WithHeight(Int32 height)
  method TSelf WithHorizontalAlignment(HorizontalAlignment alignment)
  method TSelf WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method TSelf WithMargin(Int32 margin)
  method TSelf WithMargin(Margin margin)
  method TSelf WithName(String name)
  method TSelf WithPlaceholder(IWindowControl placeholder)
  method TSelf WithStickyPosition(StickyPosition position)
  method TSelf WithTag(Object tag)
  method TSelf WithVerticalAlignment(VerticalAlignment alignment)
  method TSelf WithWidth(Int32 width)

### class GridBuilder [impl: IControlBuilder<GridControl>]
  ctor()
  method GridBuilder Add(IWindowControl control)
  method GridControl Build()
  method GridBuilder ColumnGap(Int32 gap)
  method GridBuilder ColumnGridlines(Boolean show = ...)
  method GridBuilder Columns(GridLength[] columns)
  method GridBuilder ColumnSplitterAfter(Int32 afterIndex)
  method GridBuilder GridlineAfterColumn(Int32 index)
  method GridBuilder GridlineAfterRow(Int32 index)
  method GridBuilder GridlineColor(Color color)
  method GridBuilder GridlineStyle(BorderStyle style)
  method GridBuilder Outline(Boolean outline = ...)
  method GridBuilder Place(IWindowControl control, Int32 row, Int32 col, Int32 rowSpan = ..., Int32 colSpan = ...)
  method GridBuilder RowGap(Int32 gap)
  method GridBuilder RowGridlines(Boolean show = ...)
  method GridBuilder Rows(GridLength[] rows)
  method GridBuilder RowSplitterAfter(Int32 afterIndex)
  method GridBuilder WithAlignment(HorizontalAlignment alignment)
  method GridBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method GridBuilder WithHeight(Int32 height)
  method GridBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method GridBuilder WithMargin(Margin margin)
  method GridBuilder WithName(String name)
  method GridBuilder WithPadding(Padding padding)
  method GridBuilder WithPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method GridBuilder WithSize(Int32 width, Int32 height)
  method GridBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method GridBuilder WithWidth(Int32 width)

### class HorizontalGridBuilder [impl: IControlBuilder<HorizontalGridControl>]
  ctor()
  method HorizontalGridControl Build()
  method HorizontalGridBuilder Column(Action<ColumnBuilder> configure)
  method HorizontalGridBuilder StickyBottom()
  method HorizontalGridBuilder StickyTop()
  method HorizontalGridBuilder Visible(Boolean visible = ...)
  method HorizontalGridBuilder WithAlignment(HorizontalAlignment alignment)
  method HorizontalGridBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method HorizontalGridBuilder WithMargin(Int32 margin)
  method HorizontalGridBuilder WithMargin(Margin margin)
  method HorizontalGridBuilder WithName(String name)
  method HorizontalGridBuilder WithSplitterAfter(Int32 columnIndex)
  method HorizontalGridBuilder WithStickyPosition(StickyPosition position)
  method HorizontalGridBuilder WithTag(Object tag)
  method HorizontalGridBuilder WithVerticalAlignment(VerticalAlignment alignment)

### class HorizontalSplitterBuilder [impl: IControlBuilder<HorizontalSplitterControl>]
  ctor()
  method HorizontalSplitterControl Build()
  method HorizontalSplitterBuilder OnSplitterMoved(EventHandler<HorizontalSplitterMovedEventArgs> handler)
  method HorizontalSplitterBuilder Outline(Boolean outline = ...)
  method HorizontalSplitterBuilder Visible(Boolean visible = ...)
  method HorizontalSplitterBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method HorizontalSplitterBuilder WithControls(IWindowControl above, IWindowControl below)
  method HorizontalSplitterBuilder WithDraggingColors(Color foreground, Color background)
  method HorizontalSplitterBuilder WithFocusedColors(Color foreground, Color background)
  method HorizontalSplitterBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method HorizontalSplitterBuilder WithMargin(Int32 margin)
  method HorizontalSplitterBuilder WithMinHeightAbove(Int32 minHeight)
  method HorizontalSplitterBuilder WithMinHeightBelow(Int32 minHeight)
  method HorizontalSplitterBuilder WithMinHeights(Int32 above, Int32 below)
  method HorizontalSplitterBuilder WithName(String name)
  method HorizontalSplitterBuilder WithStickyPosition(StickyPosition position)
  method HorizontalSplitterBuilder WithTag(Object tag)

### class HtmlBuilder [impl: IControlBuilder<HtmlControl>]
  ctor()
  method HtmlControl Build()
  method HtmlBuilder Create()
  method HtmlBuilder OnContentLoaded(EventHandler handler)
  method HtmlBuilder OnLinkClicked(EventHandler<LinkClickedEventArgs> handler)
  method HtmlBuilder OnLinkHover(EventHandler<LinkHoverEventArgs> handler)
  method HtmlBuilder OnLoadError(EventHandler<LoadErrorEventArgs> handler)
  method HtmlBuilder OnLoadingCompleted(EventHandler handler)
  method HtmlBuilder WithBackgroundColor(Color color)
  method HtmlBuilder WithBaseUrl(String baseUrl)
  method HtmlBuilder WithBlockSpacing(Int32 spacing)
  method HtmlBuilder WithColors(Color foreground, Color background)
  method HtmlBuilder WithContent(String content)
  method HtmlBuilder WithContent(String content, String baseUrl)
  method HtmlBuilder WithForegroundColor(Color color)
  method HtmlBuilder WithHeight(Int32 height)
  method HtmlBuilder WithHorizontalAlignment(HorizontalAlignment alignment)
  method HtmlBuilder WithLinkColor(Color color)
  method HtmlBuilder WithLoadingText(String loadingText)
  method HtmlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method HtmlBuilder WithMargin(Int32 margin)
  method HtmlBuilder WithName(String name)
  method HtmlBuilder WithScrollbarVisibility(ScrollbarVisibility visibility)
  method HtmlBuilder WithShowBulletPoints(Boolean show = ...)
  method HtmlBuilder WithShowImages(Boolean show = ...)
  method HtmlBuilder WithTabSize(Int32 tabSize)
  method HtmlBuilder WithTag(Object tag)
  method HtmlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method HtmlBuilder WithVisible(Boolean visible = ...)
  method HtmlBuilder WithVisitedLinkColor(Color color)
  method HtmlBuilder WithWidth(Int32 width)

### class ImageControlBuilder [impl: IControlBuilder<ImageControl>]
  ctor()
  method ImageControl Build()
  method ImageControlBuilder Fill()
  method ImageControlBuilder Fit()
  method ImageControlBuilder NoScaling()
  method ImageControlBuilder StickyBottom()
  method ImageControlBuilder StickyTop()
  method ImageControlBuilder Stretch()
  method ImageControlBuilder Visible(Boolean visible = ...)
  method ImageControlBuilder WithAlignment(HorizontalAlignment alignment)
  method ImageControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ImageControlBuilder WithMargin(Int32 margin)
  method ImageControlBuilder WithName(String name)
  method ImageControlBuilder WithScaleMode(ImageScaleMode scaleMode)
  method ImageControlBuilder WithSource(PixelBuffer source)
  method ImageControlBuilder WithStickyPosition(StickyPosition position)
  method ImageControlBuilder WithTag(Object tag)
  method ImageControlBuilder WithVerticalAlignment(VerticalAlignment alignment)

### class LineGraphBuilder [impl: IControlBuilder<LineGraphControl>]
  ctor()
  method LineGraphBuilder AddReferenceLine(Double value, Color color, Char lineChar = ..., String label = ..., LabelPosition labelPosition = ...)
  method LineGraphBuilder AddSeries(String name, Color color, ColorGradient gradient = ...)
  method LineGraphBuilder AddSeries(String name, Color color, String gradientSpec)
  method LineGraphBuilder AddValueMarker(Double value, String label, Color arrowColor, Color labelColor, MarkerSide side = ...)
  method LineGraphControl Build()
  method LineGraphBuilder Outline(Boolean outline = ...)
  method LineGraphBuilder Stretch()
  method LineGraphBuilder Visible(Boolean visible)
  method LineGraphBuilder WithAlignment(HorizontalAlignment alignment)
  method LineGraphBuilder WithAutoFitDataPoints(Boolean autoFit = ...)
  method LineGraphBuilder WithAxisLabelColor(Color color)
  method LineGraphBuilder WithBackgroundColor(Color color)
  method LineGraphBuilder WithBaseline(Boolean show = ..., Char baselineChar = ..., Nullable<Color> color = ..., TitlePosition position = ...)
  method LineGraphBuilder WithBorder(BorderStyle style)
  method LineGraphBuilder WithBorder(BorderStyle style, Color color)
  method LineGraphBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method LineGraphBuilder WithData(String seriesName, IEnumerable<Double> data)
  method LineGraphBuilder WithData(IEnumerable<Double> data)
  method LineGraphBuilder WithHeight(Int32 height)
  method LineGraphBuilder WithHighLowLabels(Boolean show = ..., Nullable<Color> highColor = ..., Nullable<Color> lowColor = ..., MarkerSide side = ...)
  method LineGraphBuilder WithInlineTitleBaseline(Boolean inline = ...)
  method LineGraphBuilder WithLineColor(Color color)
  method LineGraphBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method LineGraphBuilder WithMargin(Margin margin)
  method LineGraphBuilder WithMaxDataPoints(Int32 maxPoints)
  method LineGraphBuilder WithMaxValue(Double maxValue)
  method LineGraphBuilder WithMinValue(Double minValue)
  method LineGraphBuilder WithMode(LineGraphMode mode)
  method LineGraphBuilder WithName(String name)
  method LineGraphBuilder WithTitle(String title)
  method LineGraphBuilder WithTitle(String title, Color color)
  method LineGraphBuilder WithTitlePosition(TitlePosition position)
  method LineGraphBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method LineGraphBuilder WithWidth(Int32 width)
  method LineGraphBuilder WithYAxisLabels(Boolean show = ..., String format = ...)

### class ListBuilder [impl: IControlBuilder<ListControl>]
  ctor()
  method ListBuilder AddItem(String text, Object tag = ...)
  method ListBuilder AddItem(String text, String icon, Nullable<Color> iconColor = ..., Object tag = ...)
  method ListBuilder AddItem(ListItem item)
  method ListBuilder AddItems(String[] items)
  method ListBuilder AddItems(IEnumerable<ListItem> items)
  method ListBuilder AutoAdjustWidth(Boolean autoAdjust = ...)
  method ListControl Build()
  method ListBuilder MaxVisibleItems(Int32 count)
  method ListBuilder OnCheckedItemsChanged(EventHandler<EventArgs> handler)
  method ListBuilder OnGotFocus(EventHandler handler)
  method ListBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method ListBuilder OnItemActivated(EventHandler<ListItem> handler)
  method ListBuilder OnItemActivated(WindowEventHandler<ListItem> handler)
  method ListBuilder OnItemHovered(EventHandler<Int32> handler)
  method ListBuilder OnItemHovered(WindowEventHandler<Int32> handler)
  method ListBuilder OnLostFocus(EventHandler handler)
  method ListBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method ListBuilder OnMouseDoubleClick(EventHandler<MouseEventArgs> handler)
  method ListBuilder OnMouseDoubleClick(WindowEventHandler<MouseEventArgs> handler)
  method ListBuilder OnSelectedItemChanged(EventHandler<ListItem> handler)
  method ListBuilder OnSelectedItemChanged(WindowEventHandler<ListItem> handler)
  method ListBuilder OnSelectedValueChanged(EventHandler<String> handler)
  method ListBuilder OnSelectedValueChanged(WindowEventHandler<String> handler)
  method ListBuilder OnSelectionChanged(EventHandler<Int32> handler)
  method ListBuilder OnSelectionChanged(WindowEventHandler<Int32> handler)
  method ListBuilder Outline(Boolean outline = ...)
  method ListBuilder Selectable(Boolean selectable = ...)
  method ListBuilder SimpleMode()
  method ListBuilder StickyBottom()
  method ListBuilder StickyTop()
  method ListBuilder Visible(Boolean visible = ...)
  method ListBuilder WithAlignment(HorizontalAlignment alignment)
  method ListBuilder WithAutoHighlightOnFocus(Boolean enabled = ...)
  method ListBuilder WithBackgroundColor(Color color)
  method ListBuilder WithCheckboxMode(Boolean enabled = ...)
  method ListBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method ListBuilder WithColors(Color foreground, Color background)
  method ListBuilder WithDoubleClickActivation(Boolean enabled = ..., Int32 thresholdMs = ...)
  method ListBuilder WithFocusedBackgroundColor(Color color)
  method ListBuilder WithFocusedColors(Color foreground, Color background)
  method ListBuilder WithFocusedForegroundColor(Color color)
  method ListBuilder WithForegroundColor(Color color)
  method ListBuilder WithHighlightBackgroundColor(Color color)
  method ListBuilder WithHighlightColors(Color foreground, Color background)
  method ListBuilder WithHighlightForegroundColor(Color color)
  method ListBuilder WithHoverHighlighting(Boolean enabled = ...)
  method ListBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ListBuilder WithMargin(Int32 margin)
  method ListBuilder WithMouseWheelScrollSpeed(Int32 speed)
  method ListBuilder WithName(String name)
  method ListBuilder WithScrollbarVisibility(ScrollbarVisibility visibility)
  method ListBuilder WithStickyPosition(StickyPosition position)
  method ListBuilder WithTag(Object tag)
  method ListBuilder WithTitle(String title)
  method ListBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method ListBuilder WithWidth(Int32 width)

### class MarkupBuilder [impl: IControlBuilder<MarkupControl>]
  ctor()
  method MarkupBuilder AddEmptyLine()
  method MarkupBuilder AddLine(String markup)
  method MarkupBuilder AddLines(String[] markupLines)
  method MarkupBuilder AddMarkdown(String markdown)
  method MarkupBuilder AddText(String markup)
  method MarkupBuilder AlignBottom()
  method MarkupBuilder AlignTop()
  method MarkupBuilder Append(String markup)
  method MarkupControl Build()
  method MarkupBuilder Centered()
  method MarkupBuilder Clear()
  method MarkupBuilder FillVertical()
  method MarkupBuilder NoBorder()
  method MarkupBuilder OnLinkClicked(EventHandler<LinkClickedEventArgs> handler)
  method MarkupBuilder Outline(Boolean outline = ...)
  method MarkupBuilder Rounded()
  method MarkupBuilder StickyBottom()
  method MarkupBuilder StickyTop()
  method MarkupBuilder UseSafeBorder(Boolean useSafe = ...)
  method MarkupBuilder VerticallyCentered()
  method MarkupBuilder Visible(Boolean visible = ...)
  method MarkupBuilder WithAlignment(HorizontalAlignment alignment)
  method MarkupBuilder WithBackgroundColor(Color color)
  method MarkupBuilder WithBorder(BorderStyle style)
  method MarkupBuilder WithBorderColor(Color color)
  method MarkupBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method MarkupBuilder WithColors(Color foreground, Color background)
  method MarkupBuilder WithCopyEnabled(Boolean enabled = ...)
  method MarkupBuilder WithCopyKey(ConsoleKey key, ConsoleModifiers modifiers = ...)
  method MarkupBuilder WithCopyMode(MarkupCopyMode mode)
  method MarkupBuilder WithFocusedLinkColors(Color foreground, Color background)
  method MarkupBuilder WithForegroundColor(Color color)
  method MarkupBuilder WithHeader(String header)
  method MarkupBuilder WithHeaderAlignment(TextJustification alignment)
  method MarkupBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method MarkupBuilder WithMargin(Int32 margin)
  method MarkupBuilder WithMarkdown(String markdown)
  method MarkupBuilder WithMarkdownStyle(Func<MarkdownStyle, MarkdownStyle> configure)
  method MarkupBuilder WithName(String name)
  method MarkupBuilder WithPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method MarkupBuilder WithSelectionColors(Color foreground, Color background)
  method MarkupBuilder WithSelectionEnabled(Boolean enabled = ...)
  method MarkupBuilder WithStickyPosition(StickyPosition position)
  method MarkupBuilder WithTag(Object tag)
  method MarkupBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method MarkupBuilder WithWidth(Int32 width)

### class MenuBuilder [impl: IControlBuilder<MenuControl>]
  ctor()
  method MenuBuilder AddItem(String text, Action<MenuItemBuilder> configure)
  method MenuBuilder AddItem(String text, String shortcut, Action action)
  method MenuBuilder AddItem(String text, Action action)
  method MenuBuilder AddItem(String text, Action action, Color foregroundColor)
  method MenuBuilder AddItem(String text, String shortcut, Action action, Color foregroundColor)
  method MenuBuilder AddSeparator()
  method MenuControl Build()
  method MenuBuilder Horizontal()
  method MenuBuilder OnItemHovered(EventHandler<MenuItem> handler)
  method MenuBuilder OnItemSelected(EventHandler<MenuItem> handler)
  method MenuBuilder OnItemSelected(WindowEventHandler<MenuItem> handler)
  method MenuBuilder Outline(Boolean outline = ...)
  method MenuBuilder Sticky()
  method MenuBuilder Vertical()
  method MenuBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method MenuBuilder WithDropdownBackgroundColor(Color color)
  method MenuBuilder WithDropdownColors(Color background, Color foreground, Color highlightBackground, Color highlightForeground)
  method MenuBuilder WithDropdownForegroundColor(Color color)
  method MenuBuilder WithDropdownHighlightBackgroundColor(Color color)
  method MenuBuilder WithDropdownHighlightForegroundColor(Color color)
  method MenuBuilder WithMenuBarBackgroundColor(Color color)
  method MenuBuilder WithMenuBarColors(Color background, Color foreground, Color highlightBackground, Color highlightForeground)
  method MenuBuilder WithMenuBarForegroundColor(Color color)
  method MenuBuilder WithMenuBarHighlightBackgroundColor(Color color)
  method MenuBuilder WithMenuBarHighlightForegroundColor(Color color)
  method MenuBuilder WithName(String name)

### class MenuItemBuilder
  ctor(String text)
  method MenuItemBuilder AddItem(String text, Action action)
  method MenuItemBuilder AddItem(String text, Action action, Color foregroundColor)
  method MenuItemBuilder AddItem(String text, String shortcut, Action action)
  method MenuItemBuilder AddItem(String text, String shortcut, Action action, Color foregroundColor)
  method MenuItemBuilder AddItem(String text, Action<MenuItemBuilder> configure)
  method MenuItemBuilder AddSeparator()
  method MenuItemBuilder Disabled()
  method MenuItemBuilder WithAction(Action action)
  method MenuItemBuilder WithForegroundColor(Color color)
  method MenuItemBuilder WithShortcut(String shortcut)
  method MenuItemBuilder WithTag(Object tag)

### class MultilineEditControlBuilder [impl: IControlBuilder<MultilineEditControl>]
  ctor()
  method MultilineEditControlBuilder AsReadOnly(Boolean readOnly = ...)
  method MultilineEditControl Build()
  method MultilineEditControlBuilder Centered()
  method MultilineEditControlBuilder Disabled()
  method MultilineEditControlBuilder Enabled(Boolean enabled = ...)
  method MultilineEditControlBuilder IsEditing(Boolean isEditing = ...)
  method MultilineEditControlBuilder NoWrap()
  method MultilineEditControlBuilder OnContentChanged(EventHandler<String> handler)
  method MultilineEditControlBuilder OnContentChanged(WindowEventHandler<String> handler)
  method MultilineEditControlBuilder OnCursorPositionChanged(EventHandler<ValueTuple<Int32, Int32>> handler)
  method MultilineEditControlBuilder OnEditingModeChanged(EventHandler<Boolean> handler)
  method MultilineEditControlBuilder OnGotFocus(EventHandler handler)
  method MultilineEditControlBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method MultilineEditControlBuilder OnLostFocus(EventHandler handler)
  method MultilineEditControlBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method MultilineEditControlBuilder OnOverwriteModeChanged(EventHandler<Boolean> handler)
  method MultilineEditControlBuilder OnSelectionChanged(EventHandler<String> handler)
  method MultilineEditControlBuilder Outline(Boolean outline = ...)
  method MultilineEditControlBuilder Visible(Boolean visible = ...)
  method MultilineEditControlBuilder WithAlignment(HorizontalAlignment alignment)
  method MultilineEditControlBuilder WithAutoIndent(Boolean autoIndent = ...)
  method MultilineEditControlBuilder WithBackgroundColor(Color color)
  method MultilineEditControlBuilder WithBorderColor(Color color)
  method MultilineEditControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method MultilineEditControlBuilder WithColors(Color foreground, Color background)
  method MultilineEditControlBuilder WithContent(String content)
  method MultilineEditControlBuilder WithContentLines(String[] lines)
  method MultilineEditControlBuilder WithContentLines(IEnumerable<String> lines)
  method MultilineEditControlBuilder WithCurrentLineHighlightColor(Color color)
  method MultilineEditControlBuilder WithEditingHints(Boolean show = ...)
  method MultilineEditControlBuilder WithEscapeExitsEditMode(Boolean exits = ...)
  method MultilineEditControlBuilder WithFocusedColors(Color foreground, Color background)
  method MultilineEditControlBuilder WithForegroundColor(Color color)
  method MultilineEditControlBuilder WithGutterRenderer(IGutterRenderer renderer)
  method MultilineEditControlBuilder WithHeight(Int32 height)
  method MultilineEditControlBuilder WithHighlightCurrentLine(Boolean highlight = ...)
  method MultilineEditControlBuilder WithHorizontalScrollbar(ScrollbarVisibility visibility)
  method MultilineEditControlBuilder WithLineNumberColor(Color color)
  method MultilineEditControlBuilder WithLineNumbers(Boolean show = ...)
  method MultilineEditControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method MultilineEditControlBuilder WithMargin(Int32 margin)
  method MultilineEditControlBuilder WithMaxLength(Int32 maxLength)
  method MultilineEditControlBuilder WithName(String name)
  method MultilineEditControlBuilder WithOverwriteMode(Boolean overwrite = ...)
  method MultilineEditControlBuilder WithPlaceholder(String placeholderText)
  method MultilineEditControlBuilder WithScrollbarColors(Color trackColor, Color thumbColor)
  method MultilineEditControlBuilder WithSelectionColors(Color foreground, Color background)
  method MultilineEditControlBuilder WithShowWhitespace(Boolean show = ...)
  method MultilineEditControlBuilder WithStickyPosition(StickyPosition position)
  method MultilineEditControlBuilder WithSyntaxHighlighter(ISyntaxHighlighter highlighter)
  method MultilineEditControlBuilder WithTabSize(Int32 tabSize)
  method MultilineEditControlBuilder WithTag(Object tag)
  method MultilineEditControlBuilder WithUndoLimit(Int32 limit)
  method MultilineEditControlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method MultilineEditControlBuilder WithVerticalScrollbar(ScrollbarVisibility visibility)
  method MultilineEditControlBuilder WithViewportHeight(Int32 height)
  method MultilineEditControlBuilder WithWidth(Int32 width)
  method MultilineEditControlBuilder WithWrapMode(WrapMode mode)
  method MultilineEditControlBuilder WrapCharacters()
  method MultilineEditControlBuilder WrapWords()

### class NavigationHeaderBuilder
  method NavigationHeaderBuilder AddItem(String text, String icon = ..., String subtitle = ..., Action<ScrollablePanelControl> content = ...)
  method NavigationHeaderBuilder AddItem(NavigationItem item, Action<ScrollablePanelControl> content = ...)
  method NavigationHeaderBuilder AddItem(String text, IWindowControl content, String icon = ..., String subtitle = ...)
  method NavigationHeaderBuilder AddItem(NavigationItem item, IWindowControl content)
  method NavigationHeaderBuilder WithColor(Color color)

### class NavigationViewBuilder [impl: IControlBuilder<NavigationView>]
  ctor()
  method NavigationViewBuilder AddHeader(String text, Action<NavigationHeaderBuilder> configure)
  method NavigationViewBuilder AddHeader(String text, Color color, Action<NavigationHeaderBuilder> configure)
  method NavigationViewBuilder AddItem(String text, String icon = ..., String subtitle = ..., Action<ScrollablePanelControl> content = ...)
  method NavigationViewBuilder AddItem(NavigationItem item, Action<ScrollablePanelControl> content = ...)
  method NavigationViewBuilder AddItem(String text, IWindowControl content, String icon = ..., String subtitle = ...)
  method NavigationViewBuilder AddItem(NavigationItem item, IWindowControl content)
  method NavigationView Build()
  method NavigationViewBuilder Fill()
  method NavigationViewBuilder OnSelectedItemChanged(EventHandler<NavigationItemChangedEventArgs> handler)
  method NavigationViewBuilder OnSelectedItemChanging(EventHandler<NavigationItemChangingEventArgs> handler)
  method NavigationViewBuilder Outline(Boolean outline = ...)
  method NavigationViewBuilder Visible(Boolean visible = ...)
  method NavigationViewBuilder WithAlignment(HorizontalAlignment alignment)
  method NavigationViewBuilder WithAnimateTransitions(Boolean animate)
  method NavigationViewBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method NavigationViewBuilder WithCompactPaneWidth(Int32 width)
  method NavigationViewBuilder WithCompactThreshold(Int32 threshold)
  method NavigationViewBuilder WithContentBackground(Color color)
  method NavigationViewBuilder WithContentBorder(BorderStyle style)
  method NavigationViewBuilder WithContentBorderColor(Color color)
  method NavigationViewBuilder WithContentHeader(Boolean show)
  method NavigationViewBuilder WithContentPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method NavigationViewBuilder WithContentToolbar(Action<ToolbarControl> configure)
  method NavigationViewBuilder WithExpandedThreshold(Int32 threshold)
  method NavigationViewBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method NavigationViewBuilder WithMargin(Margin margin)
  method NavigationViewBuilder WithName(String name)
  method NavigationViewBuilder WithNavWidth(Int32 width)
  method NavigationViewBuilder WithPaneDisplayMode(NavigationViewDisplayMode mode)
  method NavigationViewBuilder WithPaneHeader(String markup)
  method NavigationViewBuilder WithSelectedColors(Color foreground, Color background)
  method NavigationViewBuilder WithSelectedIndex(Int32 index)
  method NavigationViewBuilder WithSelectionIndicator(Char indicator)
  method NavigationViewBuilder WithStickyPosition(StickyPosition position)
  method NavigationViewBuilder WithTag(Object tag)
  method NavigationViewBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method NavigationViewBuilder WithWidth(Int32 width)

### class PanelBuilder [impl: IControlBuilder<PanelControl>]
  ctor()
  method PanelBuilder AddControl(IWindowControl control)
  method PanelControl Build()
  method PanelBuilder DoubleLine()
  method PanelBuilder FillVertical()
  method PanelBuilder HeaderCenter()
  method PanelBuilder HeaderLeft()
  method PanelBuilder HeaderRight()
  method PanelBuilder NoBorder()
  method PanelBuilder Outline(Boolean outline = ...)
  method PanelBuilder Rounded()
  method PanelBuilder SingleLine()
  method PanelBuilder StickyBottom()
  method PanelBuilder StickyTop()
  method PanelBuilder StretchHorizontal()
  method PanelBuilder UseSafeBorder(Boolean useSafe = ...)
  method PanelBuilder Visible(Boolean visible = ...)
  method PanelBuilder WithAlignment(HorizontalAlignment alignment)
  method PanelBuilder WithBackgroundColor(Color color)
  method PanelBuilder WithBorderColor(Color color)
  method PanelBuilder WithBorderStyle(BorderStyle style)
  method PanelBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method PanelBuilder WithContent(String text)
  method PanelBuilder WithForegroundColor(Color color)
  method PanelBuilder WithHeader(String header)
  method PanelBuilder WithHeaderAlignment(TextJustification alignment)
  method PanelBuilder WithHeight(Int32 height)
  method PanelBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method PanelBuilder WithMargin(Int32 margin)
  method PanelBuilder WithMargin(Margin margin)
  method PanelBuilder WithName(String name)
  method PanelBuilder WithPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method PanelBuilder WithPadding(Int32 padding)
  method PanelBuilder WithPadding(Int32 horizontal, Int32 vertical)
  method PanelBuilder WithStickyPosition(StickyPosition position)
  method PanelBuilder WithTag(Object tag)
  method PanelBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method PanelBuilder WithWidth(Int32 width)
  method PanelBuilder WordWrap(Boolean wrap = ...)

### class ProgressBarBuilder [impl: IControlBuilder<ProgressBarControl>]
  ctor()
  method ProgressBarControl Build()
  method ProgressBarBuilder Indeterminate(Boolean indeterminate = ...)
  method ProgressBarBuilder Outline(Boolean outline = ...)
  method ProgressBarBuilder ShowHeader(Boolean show = ...)
  method ProgressBarBuilder ShowPercentage(Boolean show = ...)
  method ProgressBarBuilder StickyBottom()
  method ProgressBarBuilder StickyTop()
  method ProgressBarBuilder Stretch()
  method ProgressBarBuilder Visible(Boolean visible)
  method ProgressBarBuilder WithAlignment(HorizontalAlignment alignment)
  method ProgressBarBuilder WithAnimationInterval(Int32 milliseconds)
  method ProgressBarBuilder WithBackgroundColor(Color color)
  method ProgressBarBuilder WithBarWidth(Int32 width)
  method ProgressBarBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method ProgressBarBuilder WithColors(Color filled, Color unfilled)
  method ProgressBarBuilder WithFilledColor(Color color)
  method ProgressBarBuilder WithHeader(String header)
  method ProgressBarBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ProgressBarBuilder WithMargin(Margin margin)
  method ProgressBarBuilder WithMaxValue(Double maxValue)
  method ProgressBarBuilder WithName(String name)
  method ProgressBarBuilder WithPercentage(Double percentage)
  method ProgressBarBuilder WithPercentageColor(Color color)
  method ProgressBarBuilder WithPulseWidth(Int32 width)
  method ProgressBarBuilder WithTag(Object tag)
  method ProgressBarBuilder WithUnfilledColor(Color color)
  method ProgressBarBuilder WithValue(Double value)
  method ProgressBarBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method ProgressBarBuilder WithWidth(Int32 width)

### class PromptBuilder [impl: IControlBuilder<PromptControl>]
  ctor()
  method PromptControl Build()
  method PromptBuilder OnEntered(EventHandler<String> handler)
  method PromptBuilder OnEntered(WindowEventHandler<String> handler)
  method PromptBuilder OnGotFocus(EventHandler handler)
  method PromptBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method PromptBuilder OnInputChanged(EventHandler<String> handler)
  method PromptBuilder OnInputChanged(WindowEventHandler<String> handler)
  method PromptBuilder OnLostFocus(EventHandler handler)
  method PromptBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method PromptBuilder Outline(Boolean outline = ...)
  method PromptBuilder StickyBottom()
  method PromptBuilder StickyTop()
  method PromptBuilder UnfocusOnEnter(Boolean unfocus = ...)
  method PromptBuilder Visible(Boolean visible = ...)
  method PromptBuilder WithAlignment(HorizontalAlignment alignment)
  method PromptBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method PromptBuilder WithHistory(Boolean enabled = ...)
  method PromptBuilder WithInput(String input)
  method PromptBuilder WithInputBackgroundColor(Color color)
  method PromptBuilder WithInputFocusedBackgroundColor(Color color)
  method PromptBuilder WithInputFocusedForegroundColor(Color color)
  method PromptBuilder WithInputForegroundColor(Color color)
  method PromptBuilder WithInputWidth(Int32 width)
  method PromptBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method PromptBuilder WithMargin(Int32 margin)
  method PromptBuilder WithMaskCharacter(Char mask)
  method PromptBuilder WithName(String name)
  method PromptBuilder WithPrompt(String prompt)
  method PromptBuilder WithStickyPosition(StickyPosition position)
  method PromptBuilder WithTabCompleter(Func<String, Int32, IEnumerable<String>> completer)
  method PromptBuilder WithTag(Object tag)
  method PromptBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method PromptBuilder WithWidth(Int32 width)

### class RangeSliderBuilder [impl: IControlBuilder<RangeSliderControl>]
  ctor()
  method RangeSliderControl Build()
  method RangeSliderBuilder Fill()
  method RangeSliderBuilder Horizontal()
  method RangeSliderBuilder OnHighValueChanged(EventHandler<Double> handler)
  method RangeSliderBuilder OnLowValueChanged(EventHandler<Double> handler)
  method RangeSliderBuilder OnRangeChanged(EventHandler<ValueTuple<Double, Double>> handler)
  method RangeSliderBuilder Outline(Boolean outline = ...)
  method RangeSliderBuilder ShowMinMaxLabels(Boolean show = ...)
  method RangeSliderBuilder ShowValueLabel(Boolean show = ...)
  method RangeSliderBuilder Stretch()
  method RangeSliderBuilder Vertical()
  method RangeSliderBuilder Visible(Boolean visible)
  method RangeSliderBuilder WithAlignment(HorizontalAlignment alignment)
  method RangeSliderBuilder WithBackgroundColor(Color color)
  method RangeSliderBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method RangeSliderBuilder WithFilledTrackColor(Color color)
  method RangeSliderBuilder WithFocusedThumbColor(Color color)
  method RangeSliderBuilder WithHeight(Int32 height)
  method RangeSliderBuilder WithHighValue(Double value)
  method RangeSliderBuilder WithLargeStep(Double largeStep)
  method RangeSliderBuilder WithLowValue(Double value)
  method RangeSliderBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method RangeSliderBuilder WithMargin(Margin margin)
  method RangeSliderBuilder WithMinRange(Double minRange)
  method RangeSliderBuilder WithName(String name)
  method RangeSliderBuilder WithRange(Double min, Double max)
  method RangeSliderBuilder WithStep(Double step)
  method RangeSliderBuilder WithTag(Object tag)
  method RangeSliderBuilder WithThumbColor(Color color)
  method RangeSliderBuilder WithTrackColor(Color color)
  method RangeSliderBuilder WithValueFormat(String format)
  method RangeSliderBuilder WithValues(Double low, Double high)
  method RangeSliderBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method RangeSliderBuilder WithWidth(Int32 width)

### class RuleBuilder [impl: IControlBuilder<RuleControl>]
  ctor()
  method RuleControl Build()
  method RuleBuilder Outline(Boolean outline = ...)
  method RuleBuilder StickyBottom()
  method RuleBuilder StickyTop()
  method RuleBuilder TitleCenter()
  method RuleBuilder TitleLeft()
  method RuleBuilder TitleRight()
  method RuleBuilder Visible(Boolean visible = ...)
  method RuleBuilder WithAlignment(HorizontalAlignment alignment)
  method RuleBuilder WithBorderStyle(BorderStyle style)
  method RuleBuilder WithColor(Color color)
  method RuleBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method RuleBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method RuleBuilder WithMargin(Int32 margin)
  method RuleBuilder WithMargin(Margin margin)
  method RuleBuilder WithName(String name)
  method RuleBuilder WithStickyPosition(StickyPosition position)
  method RuleBuilder WithTag(Object tag)
  method RuleBuilder WithTitle(String title)
  method RuleBuilder WithTitleAlignment(TextJustification alignment)
  method RuleBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method RuleBuilder WithWidth(Int32 width)

### class ScrollablePanelBuilder [impl: IControlBuilder<ScrollablePanelControl>]
  ctor()
  method ScrollablePanelBuilder AddControl(IWindowControl control)
  method ScrollablePanelControl Build()
  method ScrollablePanelBuilder OnGotFocus(EventHandler handler)
  method ScrollablePanelBuilder OnLostFocus(EventHandler handler)
  method ScrollablePanelBuilder OnScrolled(EventHandler<ScrollEventArgs> handler)
  method ScrollablePanelBuilder Outline(Boolean outline = ...)
  method ScrollablePanelBuilder OverlayScrollbar(Boolean overlay = ...)
  method ScrollablePanelBuilder Rounded()
  method ScrollablePanelBuilder ScrollbarLeft()
  method ScrollablePanelBuilder ScrollbarRight()
  method ScrollablePanelBuilder SingleBorder()
  method ScrollablePanelBuilder StickyBottom()
  method ScrollablePanelBuilder StickyTop()
  method ScrollablePanelBuilder Visible(Boolean visible = ...)
  method ScrollablePanelBuilder WithAlignment(HorizontalAlignment alignment)
  method ScrollablePanelBuilder WithAutoScroll(Boolean enabled = ...)
  method ScrollablePanelBuilder WithBackgroundColor(Color color)
  method ScrollablePanelBuilder WithBorderColor(Color color)
  method ScrollablePanelBuilder WithBorderStyle(BorderStyle style)
  method ScrollablePanelBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method ScrollablePanelBuilder WithColors(Color foreground, Color background)
  method ScrollablePanelBuilder WithForegroundColor(Color color)
  method ScrollablePanelBuilder WithHeader(String header)
  method ScrollablePanelBuilder WithHeaderAlignment(TextJustification alignment)
  method ScrollablePanelBuilder WithHeight(Int32 height)
  method ScrollablePanelBuilder WithHorizontalScroll(ScrollMode mode = ...)
  method ScrollablePanelBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ScrollablePanelBuilder WithMargin(Int32 margin)
  method ScrollablePanelBuilder WithMargin(Margin margin)
  method ScrollablePanelBuilder WithMouseWheel(Boolean enable = ...)
  method ScrollablePanelBuilder WithName(String name)
  method ScrollablePanelBuilder WithPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ScrollablePanelBuilder WithPadding(Padding padding)
  method ScrollablePanelBuilder WithScrollbar(Boolean show = ...)
  method ScrollablePanelBuilder WithScrollbarColors(Color trackColor, Color thumbColor)
  method ScrollablePanelBuilder WithScrollbarPosition(ScrollbarPosition position)
  method ScrollablePanelBuilder WithStickyPosition(StickyPosition position)
  method ScrollablePanelBuilder WithTag(Object tag)
  method ScrollablePanelBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method ScrollablePanelBuilder WithVerticalScroll(ScrollMode mode = ...)
  method ScrollablePanelBuilder WithWidth(Int32 width)

### class SliderBuilder [impl: IControlBuilder<SliderControl>]
  ctor()
  method SliderControl Build()
  method SliderBuilder Fill()
  method SliderBuilder Horizontal()
  method SliderBuilder OnValueChanged(EventHandler<Double> handler)
  method SliderBuilder Outline(Boolean outline = ...)
  method SliderBuilder ShowMinMaxLabels(Boolean show = ...)
  method SliderBuilder ShowValueLabel(Boolean show = ...)
  method SliderBuilder StickyBottom()
  method SliderBuilder StickyTop()
  method SliderBuilder Stretch()
  method SliderBuilder Vertical()
  method SliderBuilder Visible(Boolean visible)
  method SliderBuilder WithAlignment(HorizontalAlignment alignment)
  method SliderBuilder WithBackgroundColor(Color color)
  method SliderBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method SliderBuilder WithFilledTrackColor(Color color)
  method SliderBuilder WithFocusedThumbColor(Color color)
  method SliderBuilder WithHeight(Int32 height)
  method SliderBuilder WithLargeStep(Double largeStep)
  method SliderBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method SliderBuilder WithMargin(Margin margin)
  method SliderBuilder WithName(String name)
  method SliderBuilder WithRange(Double min, Double max)
  method SliderBuilder WithStep(Double step)
  method SliderBuilder WithTag(Object tag)
  method SliderBuilder WithThumbColor(Color color)
  method SliderBuilder WithTrackColor(Color color)
  method SliderBuilder WithValue(Double value)
  method SliderBuilder WithValueFormat(String format)
  method SliderBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method SliderBuilder WithWidth(Int32 width)

### class SparklineBuilder [impl: IControlBuilder<SparklineControl>]
  ctor()
  method SparklineControl Build()
  method SparklineBuilder Outline(Boolean outline = ...)
  method SparklineBuilder Visible(Boolean visible)
  method SparklineBuilder WithAlignment(HorizontalAlignment alignment)
  method SparklineBuilder WithAutoFitDataPoints(Boolean autoFit = ...)
  method SparklineBuilder WithBackgroundColor(Color color)
  method SparklineBuilder WithBarColor(Color color)
  method SparklineBuilder WithBaseline(Boolean show = ..., Char baselineChar = ..., Nullable<Color> color = ..., TitlePosition position = ...)
  method SparklineBuilder WithBidirectionalData(IEnumerable<Double> primaryData, IEnumerable<Double> secondaryData)
  method SparklineBuilder WithBorder(BorderStyle style)
  method SparklineBuilder WithBorder(BorderStyle style, Color color)
  method SparklineBuilder WithBorderColor(Color color)
  method SparklineBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method SparklineBuilder WithData(IEnumerable<Double> dataPoints)
  method SparklineBuilder WithGradient(ColorGradient gradient)
  method SparklineBuilder WithGradient(String gradientSpec)
  method SparklineBuilder WithGradient(Color[] colors)
  method SparklineBuilder WithHeight(Int32 height)
  method SparklineBuilder WithInlineTitleBaseline(Boolean inline = ...)
  method SparklineBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method SparklineBuilder WithMargin(Margin margin)
  method SparklineBuilder WithMaxDataPoints(Int32 maxPoints)
  method SparklineBuilder WithMaxValue(Double maxValue)
  method SparklineBuilder WithMinValue(Double minValue)
  method SparklineBuilder WithMode(SparklineMode mode)
  method SparklineBuilder WithName(String name)
  method SparklineBuilder WithSecondaryBarColor(Color color)
  method SparklineBuilder WithSecondaryData(IEnumerable<Double> dataPoints)
  method SparklineBuilder WithSecondaryGradient(ColorGradient gradient)
  method SparklineBuilder WithSecondaryGradient(String gradientSpec)
  method SparklineBuilder WithSecondaryGradient(Color[] colors)
  method SparklineBuilder WithSecondaryMaxValue(Double maxValue)
  method SparklineBuilder WithTitle(String title)
  method SparklineBuilder WithTitle(String title, Color color)
  method SparklineBuilder WithTitleColor(Color color)
  method SparklineBuilder WithTitlePosition(TitlePosition position)
  method SparklineBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method SparklineBuilder WithWidth(Int32 width)

### class SpectreRenderableBuilder [impl: IControlBuilder<SpectreRenderableControl>]
  ctor()
  method SpectreRenderableControl Build()
  method SpectreRenderableBuilder CanFocusWithMouse(Boolean canFocus = ...)
  method SpectreRenderableBuilder Centered()
  method SpectreRenderableBuilder Hidden()
  method SpectreRenderableBuilder OnClick(EventHandler<MouseEventArgs> handler)
  method SpectreRenderableBuilder OnDoubleClick(EventHandler<MouseEventArgs> handler)
  method SpectreRenderableBuilder OnMouseEnter(EventHandler<MouseEventArgs> handler)
  method SpectreRenderableBuilder OnMouseLeave(EventHandler<MouseEventArgs> handler)
  method SpectreRenderableBuilder OnMouseMove(EventHandler<MouseEventArgs> handler)
  method SpectreRenderableBuilder StickyBottom()
  method SpectreRenderableBuilder StickyTop()
  method SpectreRenderableBuilder Visible(Boolean visible = ...)
  method SpectreRenderableBuilder WithAlignment(HorizontalAlignment alignment)
  method SpectreRenderableBuilder WithBackgroundColor(Color color)
  method SpectreRenderableBuilder WithColors(Color foreground, Color background)
  method SpectreRenderableBuilder WithForegroundColor(Color color)
  method SpectreRenderableBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method SpectreRenderableBuilder WithMargin(Int32 margin)
  method SpectreRenderableBuilder WithMargin(Margin margin)
  method SpectreRenderableBuilder WithMouseEvents(Boolean wants = ...)
  method SpectreRenderableBuilder WithName(String name)
  method SpectreRenderableBuilder WithRenderable(IRenderable renderable)
  method SpectreRenderableBuilder WithStickyPosition(StickyPosition position)
  method SpectreRenderableBuilder WithTag(Object tag)
  method SpectreRenderableBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method SpectreRenderableBuilder WithWidth(Int32 width)

### class SpinnerBuilder [impl: IControlBuilder<SpinnerControl>]
  ctor()
  method SpinnerControl Build()
  method SpinnerBuilder Outline(Boolean outline = ...)
  method SpinnerBuilder Spinning(Boolean spinning = ...)
  method SpinnerBuilder StickyBottom()
  method SpinnerBuilder StickyTop()
  method SpinnerBuilder Visible(Boolean visible)
  method SpinnerBuilder WithAlignment(HorizontalAlignment alignment)
  method SpinnerBuilder WithColor(Color color)
  method SpinnerBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method SpinnerBuilder WithFrames(String[] frames)
  method SpinnerBuilder WithInterval(Int32 milliseconds)
  method SpinnerBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method SpinnerBuilder WithMargin(Margin margin)
  method SpinnerBuilder WithName(String name)
  method SpinnerBuilder WithStyle(SpinnerStyle style)
  method SpinnerBuilder WithTag(Object tag)
  method SpinnerBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method SpinnerBuilder WithWidth(Int32 width)

### class SplitterControlBuilder [impl: IControlBuilder<SplitterControl>]
  ctor()
  method SplitterControl Build()
  method SplitterControlBuilder OnSplitterMoved(EventHandler<SplitterMovedEventArgs> handler)
  method SplitterControlBuilder Outline(Boolean outline = ...)
  method SplitterControlBuilder Visible(Boolean visible = ...)
  method SplitterControlBuilder WithBorderColor(Color color)
  method SplitterControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method SplitterControlBuilder WithColumns(ColumnContainer left, ColumnContainer right)
  method SplitterControlBuilder WithDraggingColors(Color foreground, Color background)
  method SplitterControlBuilder WithFocusedColors(Color foreground, Color background)
  method SplitterControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method SplitterControlBuilder WithMargin(Int32 margin)
  method SplitterControlBuilder WithName(String name)
  method SplitterControlBuilder WithStickyPosition(StickyPosition position)
  method SplitterControlBuilder WithTag(Object tag)
  method SplitterControlBuilder WithWidth(Int32 width)

### class StatusBarBuilder [impl: IControlBuilder<StatusBarControl>]
  ctor()
  method StatusBarBuilder AddCenter(String shortcut, String label, Action onClick = ...)
  method StatusBarBuilder AddCenter(StatusBarItem item)
  method StatusBarBuilder AddCenterSeparator()
  method StatusBarBuilder AddCenterText(String text, Action onClick = ...)
  method StatusBarBuilder AddLeft(String shortcut, String label, Action onClick = ...)
  method StatusBarBuilder AddLeft(StatusBarItem item)
  method StatusBarBuilder AddLeftSeparator()
  method StatusBarBuilder AddLeftText(String text, Action onClick = ...)
  method StatusBarBuilder AddRight(String shortcut, String label, Action onClick = ...)
  method StatusBarBuilder AddRight(StatusBarItem item)
  method StatusBarBuilder AddRightSeparator()
  method StatusBarBuilder AddRightText(String text, Action onClick = ...)
  method StatusBarControl Build()
  method StatusBarBuilder OnItemClicked(EventHandler<StatusBarItemClickedEventArgs> handler)
  method StatusBarBuilder Outline(Boolean outline = ...)
  method StatusBarBuilder StickyBottom()
  method StatusBarBuilder StickyTop()
  method StatusBarBuilder WithAboveLine(Boolean show = ...)
  method StatusBarBuilder WithAboveLineColor(Color color)
  method StatusBarBuilder WithAlignment(HorizontalAlignment alignment)
  method StatusBarBuilder WithBackgroundColor(Color color)
  method StatusBarBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method StatusBarBuilder WithForegroundColor(Color color)
  method StatusBarBuilder WithItemSpacing(Int32 spacing)
  method StatusBarBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method StatusBarBuilder WithMargin(Int32 margin)
  method StatusBarBuilder WithMargin(Margin margin)
  method StatusBarBuilder WithName(String name)
  method StatusBarBuilder WithSeparatorChar(String separator)
  method StatusBarBuilder WithShortcutForegroundColor(Color color)
  method StatusBarBuilder WithShortcutLabelSeparator(String separator)
  method StatusBarBuilder WithStickyPosition(StickyPosition position)
  method StatusBarBuilder WithTag(Object tag)

### class TabControlBuilder [impl: IControlBuilder<TabControl>]
  ctor()
  method TabControlBuilder AddTab(String title, IWindowControl content)
  method TabControlBuilder AddTab(String title, Func<IWindowControl> contentBuilder)
  method TabControlBuilder AddTabIf(Boolean condition, String title, IWindowControl content)
  method TabControlBuilder AddTabIf(Boolean condition, String title, Func<IWindowControl> contentBuilder)
  method TabControlBuilder AddTabs(ValueTuple`2[] tabs)
  method TabControl Build()
  method TabControlBuilder Centered()
  method TabControlBuilder Fill()
  method TabControlBuilder Outline(Boolean outline = ...)
  method TabControlBuilder StickyBottom()
  method TabControlBuilder StickyTop()
  method TabControlBuilder Visible(Boolean visible = ...)
  method TabControlBuilder WithActiveFocusedColors(Color foreground, Color background)
  method TabControlBuilder WithActiveTab(Int32 index)
  method TabControlBuilder WithActiveUnfocusedColors(Color foreground, Color background)
  method TabControlBuilder WithAlignment(HorizontalAlignment alignment)
  method TabControlBuilder WithBackgroundColor(Color color)
  method TabControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method TabControlBuilder WithForegroundColor(Color color)
  method TabControlBuilder WithHeaderStyle(TabHeaderStyle style)
  method TabControlBuilder WithHeight(Int32 height)
  method TabControlBuilder WithInactiveFocusedColors(Color foreground, Color background)
  method TabControlBuilder WithInactiveUnfocusedColors(Color foreground, Color background)
  method TabControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method TabControlBuilder WithMargin(Int32 margin)
  method TabControlBuilder WithMargin(Margin margin)
  method TabControlBuilder WithName(String name)
  method TabControlBuilder WithStickyPosition(StickyPosition position)
  method TabControlBuilder WithTag(Object tag)
  method TabControlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method TabControlBuilder WithWidth(Int32 width)

### class TableControlBuilder [impl: IControlBuilder<TableControl>]
  ctor()
  method TableControlBuilder AddColumn(String header, TextJustification alignment = ..., Nullable<Int32> width = ...)
  method TableControlBuilder AddColumn(TableColumn column)
  method TableControlBuilder AddRow(String[] cells)
  method TableControlBuilder AddRow(TableRow row)
  method TableControlBuilder AlignBottom()
  method TableControl Build()
  method TableControlBuilder Centered()
  method TableControlBuilder CenterHorizontal()
  method TableControlBuilder CenterVertical()
  method TableControlBuilder DoubleLine()
  method TableControlBuilder DoubleLineBorder()
  method TableControlBuilder Hidden()
  method TableControlBuilder HideHeader()
  method TableControlBuilder Interactive()
  method TableControlBuilder NoBorder()
  method TableControlBuilder OnCellActivated(EventHandler<ValueTuple<Int32, Int32>> handler)
  method TableControlBuilder OnCellEditCompleted(EventHandler<ValueTuple<Int32, Int32, String, String>> handler)
  method TableControlBuilder OnRightClick(EventHandler<MouseEventArgs> handler)
  method TableControlBuilder OnRowActivated(EventHandler<Int32> handler)
  method TableControlBuilder OnSelectedRowChanged(EventHandler<Int32> handler)
  method TableControlBuilder Outline(Boolean outline = ...)
  method TableControlBuilder Rounded()
  method TableControlBuilder ScrollbarGutter(Boolean enabled = ...)
  method TableControlBuilder ShowHeader(Boolean show = ...)
  method TableControlBuilder ShowRowSeparators(Boolean show = ...)
  method TableControlBuilder SingleLine()
  method TableControlBuilder StickyBottom()
  method TableControlBuilder StickyTop()
  method TableControlBuilder StretchHorizontal()
  method TableControlBuilder WithBackgroundColor(Nullable<Color> color)
  method TableControlBuilder WithBorderColor(Color color)
  method TableControlBuilder WithBorderStyle(BorderStyle style)
  method TableControlBuilder WithCellNavigation()
  method TableControlBuilder WithCheckboxMode()
  method TableControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method TableControlBuilder WithColors(Nullable<Color> foreground, Nullable<Color> background)
  method TableControlBuilder WithColumnResize()
  method TableControlBuilder WithColumns(String[] headers)
  method TableControlBuilder WithColumnSeparator(Char separator, Nullable<Color> color = ..., Boolean padded = ...)
  method TableControlBuilder WithDataSource(ITableDataSource dataSource)
  method TableControlBuilder WithFiltering()
  method TableControlBuilder WithForegroundColor(Nullable<Color> color)
  method TableControlBuilder WithFuzzyFilter()
  method TableControlBuilder WithHeaderColors(Color foreground, Color background)
  method TableControlBuilder WithHeight(Int32 height)
  method TableControlBuilder WithHorizontalAlignment(HorizontalAlignment alignment)
  method TableControlBuilder WithHorizontalScrollbar(ScrollbarVisibility visibility)
  method TableControlBuilder WithHoverDisabled()
  method TableControlBuilder WithInlineEditing()
  method TableControlBuilder WithMargin(Int32 margin)
  method TableControlBuilder WithMargin(Int32 horizontal, Int32 vertical)
  method TableControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method TableControlBuilder WithMultiSelect()
  method TableControlBuilder WithName(String name)
  method TableControlBuilder WithRows(IEnumerable<TableRow> rows)
  method TableControlBuilder WithSafeBorder(Boolean useSafe = ...)
  method TableControlBuilder WithSorting()
  method TableControlBuilder WithStickyPosition(StickyPosition position)
  method TableControlBuilder WithTag(Object tag)
  method TableControlBuilder WithTitle(String title, TextJustification alignment = ...)
  method TableControlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method TableControlBuilder WithVerticalScrollbar(ScrollbarVisibility visibility)
  method TableControlBuilder WithVisibility(Boolean visible)
  method TableControlBuilder WithWidth(Int32 width)

### class TerminalBuilder
  ctor()
  method TerminalControl Build()
  method Void Open(ConsoleWindowSystem ws, Nullable<Int32> width = ..., Nullable<Int32> height = ...)
  method TerminalBuilder WithArgs(String[] a)
  method TerminalBuilder WithBackgroundColor(Color color)
  method TerminalBuilder WithExe(String exe)
  method TerminalBuilder WithLogService(ILogService logService)
  method TerminalBuilder WithWorkingDirectory(String dir)

### class TimePickerBuilder [impl: IControlBuilder<TimePickerControl>]
  ctor()
  method TimePickerControl Build()
  method TimePickerBuilder Enabled(Boolean enabled = ...)
  method TimePickerBuilder OnGotFocus(EventHandler handler)
  method TimePickerBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method TimePickerBuilder OnLostFocus(EventHandler handler)
  method TimePickerBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method TimePickerBuilder OnSelectedTimeChanged(EventHandler<Nullable<TimeSpan>> handler)
  method TimePickerBuilder OnSelectedTimeChanged(WindowEventHandler<Nullable<TimeSpan>> handler)
  method TimePickerBuilder Outline(Boolean outline = ...)
  method TimePickerBuilder StickyBottom()
  method TimePickerBuilder StickyTop()
  method TimePickerBuilder Visible(Boolean visible = ...)
  method TimePickerBuilder With12HourFormat()
  method TimePickerBuilder With24HourFormat()
  method TimePickerBuilder WithAlignment(HorizontalAlignment alignment)
  method TimePickerBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method TimePickerBuilder WithCulture(CultureInfo culture)
  method TimePickerBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method TimePickerBuilder WithMargin(Int32 margin)
  method TimePickerBuilder WithMaxTime(TimeSpan maxTime)
  method TimePickerBuilder WithMinTime(TimeSpan minTime)
  method TimePickerBuilder WithName(String name)
  method TimePickerBuilder WithPrompt(String prompt)
  method TimePickerBuilder WithSeconds(Boolean show = ...)
  method TimePickerBuilder WithSelectedTime(TimeSpan time)
  method TimePickerBuilder WithStickyPosition(StickyPosition position)
  method TimePickerBuilder WithTag(Object tag)
  method TimePickerBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method TimePickerBuilder WithWidth(Int32 width)

### class ToolbarBuilder [impl: IControlBuilder<ToolbarControl>]
  ctor()
  method ToolbarBuilder Add(IWindowControl control)
  method ToolbarBuilder AddButton(String text, EventHandler<ButtonControl> onClick)
  method ToolbarBuilder AddButton(String text, WindowEventHandler<ButtonControl> onClick)
  method ToolbarBuilder AddButton(ButtonBuilder builder)
  method ToolbarBuilder AddButton(ButtonControl button)
  method ToolbarBuilder AddSeparator()
  method ToolbarBuilder AddSeparator(Int32 horizontalMargin)
  method ToolbarControl Build()
  method ToolbarBuilder OnGotFocus(EventHandler handler)
  method ToolbarBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method ToolbarBuilder OnLostFocus(EventHandler handler)
  method ToolbarBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method ToolbarBuilder Outline(Boolean outline = ...)
  method ToolbarBuilder StickyBottom()
  method ToolbarBuilder StickyTop()
  method ToolbarBuilder Visible(Boolean visible = ...)
  method ToolbarBuilder WithAboveLine(Boolean show = ...)
  method ToolbarBuilder WithAboveLineColor(Color color)
  method ToolbarBuilder WithAlignment(HorizontalAlignment alignment)
  method ToolbarBuilder WithBackgroundColor(Nullable<Color> color)
  method ToolbarBuilder WithBelowLine(Boolean show = ...)
  method ToolbarBuilder WithBelowLineColor(Color color)
  method ToolbarBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method ToolbarBuilder WithContentPadding(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ToolbarBuilder WithContentPadding(Int32 horizontal, Int32 vertical)
  method ToolbarBuilder WithContentPadding(Int32 all)
  method ToolbarBuilder WithForegroundColor(Nullable<Color> color)
  method ToolbarBuilder WithHeight(Int32 height)
  method ToolbarBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method ToolbarBuilder WithMargin(Int32 margin)
  method ToolbarBuilder WithMargin(Margin margin)
  method ToolbarBuilder WithName(String name)
  method ToolbarBuilder WithSpacing(Int32 spacing)
  method ToolbarBuilder WithStickyPosition(StickyPosition position)
  method ToolbarBuilder WithTag(Object tag)
  method ToolbarBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method ToolbarBuilder WithWidth(Int32 width)
  method ToolbarBuilder WithWrap(Boolean wrap = ...)

### class ToolWindowTemplate : WindowTemplate
  ctor(String title, Point position, Size size)
  method WindowBuilder Configure(WindowBuilder builder)

### class TreeControlBuilder [impl: IControlBuilder<TreeControl>]
  ctor()
  method TreeControlBuilder AddRootNode(TreeNode node)
  method TreeNode AddRootNode(String text)
  method TreeControlBuilder AddRootNodes(TreeNode[] nodes)
  method TreeControlBuilder AddRootNodes(IEnumerable<TreeNode> nodes)
  method TreeControl Build()
  method TreeControlBuilder Centered()
  method TreeControlBuilder Disabled()
  method TreeControlBuilder Enabled(Boolean enabled = ...)
  method TreeControlBuilder OnGotFocus(EventHandler handler)
  method TreeControlBuilder OnGotFocus(WindowEventHandler<EventArgs> handler)
  method TreeControlBuilder OnLostFocus(EventHandler handler)
  method TreeControlBuilder OnLostFocus(WindowEventHandler<EventArgs> handler)
  method TreeControlBuilder OnNodeExpandCollapse(EventHandler<TreeNodeEventArgs> handler)
  method TreeControlBuilder OnNodeExpandCollapse(WindowEventHandler<TreeNodeEventArgs> handler)
  method TreeControlBuilder OnSelectedNodeChanged(EventHandler<TreeNodeEventArgs> handler)
  method TreeControlBuilder OnSelectedNodeChanged(WindowEventHandler<TreeNodeEventArgs> handler)
  method TreeControlBuilder Outline(Boolean outline = ...)
  method TreeControlBuilder Visible(Boolean visible = ...)
  method TreeControlBuilder WithAlignment(HorizontalAlignment alignment)
  method TreeControlBuilder WithBackgroundColor(Color color)
  method TreeControlBuilder WithColorRole(ColorRole role, Nullable<ThemeMode> mode = ...)
  method TreeControlBuilder WithColors(Color foreground, Color background)
  method TreeControlBuilder WithForegroundColor(Color color)
  method TreeControlBuilder WithGuide(TreeGuide guide)
  method TreeControlBuilder WithHeight(Int32 height)
  method TreeControlBuilder WithHighlightColors(Color foreground, Color background)
  method TreeControlBuilder WithIndent(String indent)
  method TreeControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method TreeControlBuilder WithMargin(Int32 margin)
  method TreeControlBuilder WithMaxVisibleItems(Int32 count)
  method TreeControlBuilder WithName(String name)
  method TreeControlBuilder WithScrollbarVisibility(ScrollbarVisibility visibility)
  method TreeControlBuilder WithStickyPosition(StickyPosition position)
  method TreeControlBuilder WithTag(Object tag)
  method TreeControlBuilder WithVerticalAlignment(VerticalAlignment alignment)
  method TreeControlBuilder WithWidth(Int32 width)

### class VideoControlBuilder [impl: IControlBuilder<VideoControl>]
  ctor()
  method VideoControl Build()
  method VideoControlBuilder Fill()
  method VideoControlBuilder OnPlaybackEnded(EventHandler handler)
  method VideoControlBuilder OnPlaybackStateChanged(EventHandler<VideoPlaybackState> handler)
  method VideoControlBuilder Stretch()
  method VideoControlBuilder WithAlignment(HorizontalAlignment alignment)
  method VideoControlBuilder WithFile(String filePath)
  method VideoControlBuilder WithLooping(Boolean loop = ...)
  method VideoControlBuilder WithMargin(Int32 left, Int32 top, Int32 right, Int32 bottom)
  method VideoControlBuilder WithName(String name)
  method VideoControlBuilder WithOverlay(Boolean enabled = ...)
  method VideoControlBuilder WithRenderMode(VideoRenderMode mode)
  method VideoControlBuilder WithSource(String source)
  method VideoControlBuilder WithTargetFps(Int32 fps)
  method VideoControlBuilder WithVerticalAlignment(VerticalAlignment alignment)

### class WindowBounds [impl: IEquatable<WindowBounds>]
  ctor(Int32 X, Int32 Y, Int32 Width, Int32 Height)
  prop Int32 Bottom { get; }
  prop Point Center { get; }
  prop Int32 Height { get;set; }
  prop Int32 Left { get; }
  prop Point Location { get; }
  prop Int32 Right { get; }
  prop Size Size { get; }
  prop Int32 Top { get; }
  prop Int32 Width { get;set; }
  prop Int32 X { get;set; }
  prop Int32 Y { get;set; }
  method WindowBounds <Clone>$()
  method Boolean Contains(Int32 x, Int32 y)
  method Void Deconstruct(Int32& X, Int32& Y, Int32& Width, Int32& Height)
  method Boolean Equals(Object obj)
  method Boolean Equals(WindowBounds other)
  method WindowBounds FromRectangle(Rectangle rectangle)
  method Int32 GetHashCode()
  method Boolean IntersectsWith(WindowBounds other)
  method WindowBounds Offset(Int32 deltaX, Int32 deltaY)
  method Rectangle ToRectangle()
  method String ToString()
  method WindowBounds WithPosition(Int32 x, Int32 y)
  method WindowBounds WithSize(Int32 width, Int32 height)

### class WindowBuilder
  ctor(ConsoleWindowSystem windowSystem)
  method WindowBuilder AddControl(IWindowControl control)
  method WindowBuilder AddControl(Action<T> configure)
  method WindowBuilder AddControls(IWindowControl[] controls)
  method WindowBuilder AsModal()
  method WindowBuilder AtPosition(Int32 x, Int32 y)
  method WindowBuilder Borderless()
  method Window Build()
  method Window BuildAndShow(Boolean activate = ...)
  method WindowBuilder Centered()
  method WindowBuilder Closable(Boolean closable = ...)
  method WindowBuilder Frameless()
  method WindowBuilder HideCloseButton()
  method WindowBuilder HideTitle()
  method WindowBuilder HideTitleButtons()
  method WindowBuilder Maximizable(Boolean maximizable = ...)
  method WindowBuilder Maximized()
  method WindowBuilder Minimizable(Boolean minimizable = ...)
  method WindowBuilder Movable(Boolean movable = ...)
  method WindowBuilder OnActivated(EventHandler handler)
  method WindowBuilder OnClosed(EventHandler handler)
  method WindowBuilder OnClosing(EventHandler<ClosingEventArgs> handler)
  method WindowBuilder OnDeactivated(EventHandler handler)
  method WindowBuilder OnKeyPressed(EventHandler<KeyPressedEventArgs> handler)
  method WindowBuilder OnResize(EventHandler handler)
  method WindowBuilder OnShown(EventHandler handler)
  method WindowBuilder OnStateChanged(EventHandler<WindowStateChangedEventArgs> handler)
  method WindowBuilder Resizable(Boolean resizable = ...)
  method WindowBuilder ShowInTaskbar(Boolean show = ...)
  method WindowBuilder WithActiveBorderColor(Color color)
  method WindowBuilder WithAlwaysOnTop(Boolean alwaysOnTop = ...)
  method WindowBuilder WithAsyncWindowThread(WindowThreadDelegateAsync asyncThreadMethod)
  method WindowBuilder WithBackgroundColor(Color color)
  method WindowBuilder WithBackgroundGradient(ColorGradient gradient, GradientDirection direction = ...)
  method WindowBuilder WithBorderColor(Color color)
  method WindowBuilder WithBorderStyle(BorderStyle borderStyle)
  method WindowBuilder WithBounds(Int32 x, Int32 y, Int32 width, Int32 height)
  method WindowBuilder WithBounds(WindowBounds bounds)
  method WindowBuilder WithCloseOnDeactivate(Boolean close = ...)
  method WindowBuilder WithColors(Color foregroundColor, Color backgroundColor)
  method WindowBuilder WithDesktopPortals(Boolean use = ...)
  method WindowBuilder WithDOMLayout(Boolean enabled = ...)
  method WindowBuilder WithForegroundColor(Color color)
  method WindowBuilder WithInactiveBorderColor(Color color)
  method WindowBuilder WithMaximumSize(Int32 maxWidth, Int32 maxHeight)
  method WindowBuilder WithMinimumSize(Int32 minWidth, Int32 minHeight)
  method WindowBuilder WithModal(Boolean isModal = ...)
  method WindowBuilder WithName(String name)
  method WindowBuilder WithPadding(Padding padding)
  method WindowBuilder WithPadding(Int32 all)
  method WindowBuilder WithPadding(Int32 horizontal, Int32 vertical)
  method WindowBuilder WithParent(Window parent)
  method WindowBuilder WithPosition(Int32 x, Int32 y)
  method WindowBuilder WithResizeDirections(ResizeBorderDirections directions)
  method WindowBuilder WithShowCloseButton(Boolean show)
  method WindowBuilder WithShowTitle(Boolean show)
  method WindowBuilder WithSize(Int32 width, Int32 height)
  method WindowBuilder WithState(WindowState state)
  method WindowBuilder WithTemplate(WindowTemplate template)
  method WindowBuilder WithTheme(ITheme theme)
  method WindowBuilder WithTitle(String title)
  method WindowBuilder WithTransparencyBrush(TransparencyBrush brush)

### class WindowEventHandler<T> : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Object sender, T args, Window window, AsyncCallback callback, Object object)
  method Void EndInvoke(IAsyncResult result)
  method Void Invoke(Object sender, T args, Window window)

### abstract class WindowTemplate
  method WindowBuilder Configure(WindowBuilder builder)

### class WizardControlBuilder : FlowControlBuilderBase<WizardControlBuilder> [impl: IControlBuilder<WizardControl>]
  ctor()
  method WizardControl Build()

## namespace SharpConsoleUI.Configuration
### static class AnimationDefaults

### class ConsoleWindowSystemOptions [impl: IEquatable<ConsoleWindowSystemOptions>]
  ctor(Boolean EnablePerformanceMetrics = ..., Boolean EnableFrameRateLimiting = ..., Int32 TargetFPS = ..., Boolean ClampToWindowWidth = ..., DirtyTrackingMode DirtyTrackingMode = ..., Single SmartModeCoverageThreshold = ..., Int32 SmartModeFragmentationThreshold = ..., Boolean EnableAnimations = ..., Boolean ClearDestinationOnWindowMove = ..., Boolean EnableDiagnostics = ..., Int32 DiagnosticsRetainFrames = ..., DiagnosticsLayers DiagnosticsLayers = ..., Boolean EnableQualityAnalysis = ..., Boolean EnablePerformanceProfiling = ..., Func<PanelBuilder, PanelBuilder> TopPanelConfig = ..., Func<PanelBuilder, PanelBuilder> BottomPanelConfig = ..., Boolean ShowTopPanel = ..., Boolean ShowBottomPanel = ..., DesktopBackgroundConfig DesktopBackground = ..., TerminalTransparencyMode TerminalTransparencyMode = ..., Nullable<ConsoleKey> WindowCycleKey = ..., Nullable<ConsoleKey> ExitKey = ..., WatchdogOptions Watchdog = ..., Boolean InstallSynchronizationContext = ...)
  prop Func<PanelBuilder, PanelBuilder> BottomPanelConfig { get;set; }
  prop Boolean ClampToWindowWidth { get;set; }
  prop Boolean ClearDestinationOnWindowMove { get;set; }
  prop ConsoleWindowSystemOptions Default { get; }
  prop DesktopBackgroundConfig DesktopBackground { get;set; }
  prop DiagnosticsLayers DiagnosticsLayers { get;set; }
  prop Int32 DiagnosticsRetainFrames { get;set; }
  prop DirtyTrackingMode DirtyTrackingMode { get;set; }
  prop Boolean EnableAnimations { get;set; }
  prop Boolean EnableDiagnostics { get;set; }
  prop Boolean EnableFrameRateLimiting { get;set; }
  prop Boolean EnablePerformanceMetrics { get;set; }
  prop Boolean EnablePerformanceProfiling { get;set; }
  prop Boolean EnableQualityAnalysis { get;set; }
  prop Nullable<ConsoleKey> ExitKey { get;set; }
  prop Boolean InstallSynchronizationContext { get;set; }
  prop Int32 MinFrameTime { get; }
  prop Boolean ShowBottomPanel { get;set; }
  prop Boolean ShowTopPanel { get;set; }
  prop Single SmartModeCoverageThreshold { get;set; }
  prop Int32 SmartModeFragmentationThreshold { get;set; }
  prop Int32 TargetFPS { get;set; }
  prop TerminalTransparencyMode TerminalTransparencyMode { get;set; }
  prop Func<PanelBuilder, PanelBuilder> TopPanelConfig { get;set; }
  prop WatchdogOptions Watchdog { get;set; }
  prop Nullable<ConsoleKey> WindowCycleKey { get;set; }
  prop ConsoleWindowSystemOptions WithMetrics { get; }
  prop ConsoleWindowSystemOptions WithoutFrameRateLimiting { get; }
  method ConsoleWindowSystemOptions <Clone>$()
  method ConsoleWindowSystemOptions Create(Nullable<Boolean> enableMetrics = ..., Nullable<Boolean> enableFrameRateLimiting = ..., Nullable<Int32> targetFPS = ...)
  method Void Deconstruct(Boolean& EnablePerformanceMetrics, Boolean& EnableFrameRateLimiting, Int32& TargetFPS, Boolean& ClampToWindowWidth, DirtyTrackingMode& DirtyTrackingMode, Single& SmartModeCoverageThreshold, Int32& SmartModeFragmentationThreshold, Boolean& EnableAnimations, Boolean& ClearDestinationOnWindowMove, Boolean& EnableDiagnostics, Int32& DiagnosticsRetainFrames, DiagnosticsLayers& DiagnosticsLayers, Boolean& EnableQualityAnalysis, Boolean& EnablePerformanceProfiling, Func`2& TopPanelConfig, Func`2& BottomPanelConfig, Boolean& ShowTopPanel, Boolean& ShowBottomPanel, DesktopBackgroundConfig& DesktopBackground, TerminalTransparencyMode& TerminalTransparencyMode, Nullable`1& WindowCycleKey, Nullable`1& ExitKey, WatchdogOptions& Watchdog, Boolean& InstallSynchronizationContext)
  method Boolean Equals(Object obj)
  method Boolean Equals(ConsoleWindowSystemOptions other)
  method Int32 GetHashCode()
  method String ToString()
  method ConsoleWindowSystemOptions WithTargetFPS(Int32 fps)

### static class ControlDefaults

### enum DiagnosticsLayers : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, CharacterBuffer, AnsiLines, ConsoleBuffer, ConsoleOutput, All

### enum DirtyTrackingMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Line, Cell, Smart

### static class GradientDefaults

### static class ImagingDefaults

### static class LayoutDefaults

### class MarkdownStyle [impl: IEquatable<MarkdownStyle>]
  ctor()
  prop Color BorderColor { get;set; }
  prop String BulletGlyph { get;set; }
  prop Color CodeBackground { get;set; }
  prop Color CodeForeground { get;set; }
  prop IReadOnlyDictionary<String, ISyntaxHighlighter> CodeHighlighters { get;set; }
  prop MarkdownStyle Default { get;set; }
  prop Nullable<Color> H1Color { get;set; }
  prop Nullable<Color> H2Color { get;set; }
  prop Nullable<Color> H3Color { get;set; }
  prop Nullable<Color> H4Color { get;set; }
  prop Nullable<Color> H5Color { get;set; }
  prop Nullable<Color> H6Color { get;set; }
  prop Color LinkColor { get;set; }
  prop Int32 ListIndent { get;set; }
  prop Color QuoteColor { get;set; }
  prop String QuoteGlyph { get;set; }
  prop Boolean TableRowSeparators { get;set; }
  method MarkdownStyle <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(MarkdownStyle other)
  method MarkdownStyle FromTheme(ITheme theme)
  method Int32 GetHashCode()
  method String ToString()

### class RegistryConfiguration [impl: IEquatable<RegistryConfiguration>]
  ctor(String FilePath = ..., Boolean EagerFlush = ..., Nullable<TimeSpan> FlushInterval = ..., IRegistryStorage Storage = ...)
  prop RegistryConfiguration Default { get; }
  prop Boolean EagerFlush { get;set; }
  prop String FilePath { get;set; }
  prop Nullable<TimeSpan> FlushInterval { get;set; }
  prop IRegistryStorage Storage { get;set; }
  method RegistryConfiguration <Clone>$()
  method Void Deconstruct(String& FilePath, Boolean& EagerFlush, Nullable`1& FlushInterval, IRegistryStorage& Storage)
  method Boolean Equals(Object obj)
  method Boolean Equals(RegistryConfiguration other)
  method RegistryConfiguration ForFile(String filePath)
  method String GetDefaultFilePath()
  method Int32 GetHashCode()
  method String ToString()

### class StartMenuCategory
  ctor()
  prop Action<ScrollablePanelControl> ContentFactory { get;set; }
  prop String Icon { get;set; }
  prop String Name { get;set; }
  prop Int32 Order { get;set; }

### enum StartMenuLayout : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: SingleColumn, TwoColumn

### class StartMenuOptions
  ctor()
  prop String AppName { get;set; }
  prop String AppVersion { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop GradientBackground BackgroundGradient { get;set; }
  prop List<IWindowControl> BottomBarItems { get; }
  prop List<StartMenuCategory> Categories { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop String HeaderIcon { get;set; }
  prop Nullable<Color> HighlightBackgroundColor { get;set; }
  prop Nullable<Color> HighlightForegroundColor { get;set; }
  prop List<String> InfoStripItems { get; }
  prop StartMenuLayout Layout { get;set; }
  prop Boolean ShowIcons { get;set; }
  prop Boolean ShowSystemCategory { get;set; }
  prop Boolean ShowWindowList { get;set; }
  prop StartMenuSidebarStyle SidebarStyle { get;set; }
  event EventHandler OptionsChanged
  method Void RaiseOptionsChanged()

### enum StartMenuSidebarStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: IconRail, IconLabel, TextLabel

### static class SystemDefaults

### enum TerminalTransparencyMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: PreserveWindowColor, PreserveTerminalTransparency

### static class VideoDefaults

### class WatchdogOptions [impl: IEquatable<WatchdogOptions>]
  ctor(Boolean Enabled = ..., Int32 StaleThresholdMs = ..., Int32 UnresponsiveThresholdMs = ..., Int32 PollIntervalMs = ..., Boolean ShowUnresponsiveBanner = ..., Boolean FullRefreshOnRecovery = ...)
  prop Boolean Enabled { get;set; }
  prop Boolean FullRefreshOnRecovery { get;set; }
  prop Int32 PollIntervalMs { get;set; }
  prop Boolean ShowUnresponsiveBanner { get;set; }
  prop Int32 StaleThresholdMs { get;set; }
  prop Int32 UnresponsiveThresholdMs { get;set; }
  method WatchdogOptions <Clone>$()
  method Void Deconstruct(Boolean& Enabled, Int32& StaleThresholdMs, Int32& UnresponsiveThresholdMs, Int32& PollIntervalMs, Boolean& ShowUnresponsiveBanner, Boolean& FullRefreshOnRecovery)
  method Boolean Equals(Object obj)
  method Boolean Equals(WatchdogOptions other)
  method Int32 GetHashCode()
  method String ToString()

## namespace SharpConsoleUI.Controls
### enum ActiveThumb : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Low, High

### class BarGraphControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Int32 BarWidth { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IReadOnlyList<ColorThreshold> ColorThresholds { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color FilledColor { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop String Label { get;set; }
  prop Nullable<Int32> LabelWidth { get;set; }
  prop Margin Margin { get;set; }
  prop Double MaxValue { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean ShowLabel { get;set; }
  prop Boolean ShowValue { get;set; }
  prop ColorGradient SmoothGradient { get;set; }
  prop Color UnfilledColor { get;set; }
  prop Double Value { get;set; }
  prop String ValueFormat { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Void ClearColorThresholds()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void SetColorThresholds(ColorThreshold[] thresholds)

### abstract class BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged]
  prop Int32 ActualHeight { get; }
  prop Int32 ActualWidth { get; }
  prop Int32 ActualX { get; }
  prop Int32 ActualY { get; }
  prop BindingCollection Bindings { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Margin Margin { get;set; }
  prop String Name { get;set; }
  prop StickyPosition StickyPosition { get;set; }
  prop Object Tag { get;set; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler GotFocus
  event EventHandler LostFocus
  event PropertyChangedEventHandler PropertyChanged
  method Void Dispose()
  method Size GetLogicalContentSize()
  method Void Invalidate(Invalidation work)
  method Void Invalidate()
  method Void Invalidate(Boolean redrawAll)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)

### enum ButtonBorderStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Pipe, Full, Rounded

### class ButtonControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Nullable<Color> BorderBackgroundColor { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop ButtonBorderStyle ButtonBorder { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> DisabledBackgroundColor { get;set; }
  prop Color DisabledForegroundColor { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean Outline { get;set; }
  prop String Text { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<ButtonControl> Click
  event AsyncEventHandler<ButtonControl> ClickAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### class CanvasControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl]
  ctor()
  ctor(Int32 canvasWidth, Int32 canvasHeight)
  prop Boolean AutoClear { get;set; }
  prop Boolean AutoSize { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Int32 CanvasHeight { get;set; }
  prop Int32 CanvasWidth { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<ConsoleKeyInfo> CanvasKeyPressed
  event AsyncEventHandler<ConsoleKeyInfo> CanvasKeyPressedAsync
  event EventHandler<CanvasMouseEventArgs> CanvasMouseClick
  event EventHandler<CanvasMouseEventArgs> CanvasMouseMove
  event EventHandler<CanvasMouseEventArgs> CanvasMouseRightClick
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<CanvasPaintEventArgs> Paint
  method CanvasGraphics BeginPaint()
  method Void Clear()
  method Void Clear(Color bg)
  method Void EndPaint()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void Refresh()

### class CheckboxControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor(String label = ..., Boolean isChecked = ...)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Boolean Checked { get;set; }
  prop String CheckedCharacter { get;set; }
  prop Color CheckmarkColor { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> DisabledBackgroundColor { get;set; }
  prop Color DisabledForegroundColor { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop String Label { get;set; }
  prop Boolean Outline { get;set; }
  prop String UncheckedCharacter { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<Boolean> CheckedChanged
  event AsyncEventHandler<Boolean> CheckedChangedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void Toggle()

### enum CollapsibleAnimationMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Height

### enum CollapsibleHeaderStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Borderless, Bordered, Rounded, DoubleLine

### class CollapsiblePanel : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IContainerControl, IControlHost, IMouseAwareControl, IInteractiveControl, IFocusableControl, IFocusableContainerWithHeader, ILogicalCursorProvider, IColorRoleableControl]
  ctor()
  prop CollapsibleAnimationMode AnimationMode { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop IReadOnlyList<IWindowControl> Children { get; }
  prop String CollapsedIcon { get;set; }
  prop Boolean Collapsible { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop String ExpandedIcon { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Nullable<Color> FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop HorizontalAlignment HeaderAlignment { get;set; }
  prop CollapsibleHeaderStyle HeaderStyle { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsExpanded { get;set; }
  prop Nullable<Int32> MaxContentHeight { get;set; }
  prop Boolean Outline { get;set; }
  prop Padding Padding { get;set; }
  prop Boolean ShowHeader { get;set; }
  prop Boolean ShowHeaderSeparator { get;set; }
  prop String Title { get;set; }
  prop Boolean UseSafeBorder { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<Boolean> ExpandedChanged
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void AddControl(IWindowControl control)
  method Void ClearControls()
  method Void Collapse()
  method Void Expand()
  method IReadOnlyList<IWindowControl> GetChildren()
  method Nullable<Point> GetLogicalCursorPosition()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveControl(IWindowControl control)
  method Void SetLogicalCursorPosition(Point position)
  method Void Toggle()

### struct ColorThreshold : ValueType [impl: IEquatable<ColorThreshold>]
  ctor(Double Threshold, Color Color)
  prop Color Color { get;set; }
  prop Double Threshold { get;set; }
  method Void Deconstruct(Double& Threshold, Color& Color)
  method Boolean Equals(Object obj)
  method Boolean Equals(ColorThreshold other)
  method Int32 GetHashCode()
  method String ToString()

### class ColumnContainer [impl: IContainer, IInteractiveControl, IFocusableControl, IWindowControl, IDisposable, IMouseAwareControl, ILayoutAware, IDOMPaintable, IContainerControl, IControlHost, ILogicalCursorProvider]
  ctor(HorizontalGridControl horizontalGridContent)
  prop Int32 ActualHeight { get; }
  prop Int32 ActualWidth { get; }
  prop Int32 ActualX { get; }
  prop Int32 ActualY { get; }
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop IContainer Container { get;set; }
  prop IReadOnlyList<IWindowControl> Contents { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean DoubleClickEnabled { get;set; }
  prop Int32 DoubleClickThresholdMs { get;set; }
  prop Double FlexFactor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get;set; }
  prop Boolean HasFocus { get; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop HorizontalGridControl HorizontalGridContent { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Margin Margin { get;set; }
  prop Nullable<Int32> MaxWidth { get;set; }
  prop Nullable<Int32> MinWidth { get;set; }
  prop String Name { get;set; }
  prop StickyPosition StickyPosition { get;set; }
  prop Object Tag { get;set; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void AddContent(IWindowControl content)
  method Void ClearContents()
  method Boolean ContainsControl(IInteractiveControl control)
  method Void Dispose()
  method IReadOnlyList<IWindowControl> GetChildren()
  method Nullable<Int32> GetContentWidth()
  method IInteractiveControl GetControlAtPosition(Point position)
  method Point GetControlRelativePosition(IInteractiveControl control, Point columnPosition)
  method List<IInteractiveControl> GetInteractiveContents()
  method LayoutRequirements GetLayoutRequirements()
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void InsertContent(Int32 index, IWindowControl content)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method Void Invalidate(Invalidation work)
  method Void InvalidateOnlyColumnContents(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void OnLayoutAllocated(LayoutAllocation allocation)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveContent(IWindowControl content)
  method Void SetLogicalCursorPosition(Point position)

### class CompoundFilterExpression
  ctor()
  prop String RawText { get;set; }
  prop List<FilterTerm> Terms { get;set; }

### class DatePickerControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, ICursorShapeProvider, IColorRoleableControl]
  ctor(String prompt = ...)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop CultureInfo Culture { get;set; }
  prop String DateFormatOverride { get;set; }
  prop Nullable<DayOfWeek> FirstDayOfWeekOverride { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsCalendarOpen { get; }
  prop Boolean IsEnabled { get;set; }
  prop Nullable<DateTime> MaxDate { get;set; }
  prop Nullable<DateTime> MinDate { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop String Prompt { get;set; }
  prop Nullable<Color> SegmentBackgroundColor { get;set; }
  prop Color SegmentForegroundColor { get;set; }
  prop Nullable<DateTime> SelectedDate { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Nullable<DateTime>> SelectedDateChanged
  event AsyncEventHandler<Nullable<DateTime>> SelectedDateChangedAsync
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### class DropdownControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor(String prompt = ..., IEnumerable<String> items = ...)
  ctor(String prompt, IEnumerable<DropdownItem> items = ...)
  ctor(String prompt)
  prop Boolean AutoAdjustWidth { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentHeight { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Color HighlightBackgroundColor { get;set; }
  prop Color HighlightForegroundColor { get;set; }
  prop Boolean IsDropdownOpen { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop ItemFormatterEvent ItemFormatter { get;set; }
  prop List<DropdownItem> Items { get;set; }
  prop Int32 MaxVisibleItems { get;set; }
  prop Boolean Outline { get;set; }
  prop String Prompt { get;set; }
  prop Int32 SelectedIndex { get;set; }
  prop DropdownItem SelectedItem { get;set; }
  prop String SelectedValue { get;set; }
  prop List<String> StringItems { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Int32> SelectedIndexChanged
  event AsyncEventHandler<Int32> SelectedIndexChangedAsync
  event EventHandler<DropdownItem> SelectedItemChanged
  event AsyncEventHandler<DropdownItem> SelectedItemChangedAsync
  event EventHandler<String> SelectedValueChanged
  event AsyncEventHandler<String> SelectedValueChangedAsync
  method Void AddItem(DropdownItem item)
  method Void AddItem(String text, String icon, Nullable<Color> iconColor = ...)
  method Void AddItem(String text)
  method Void ClearItems()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### class DropdownItem
  ctor(String text, String icon = ..., Nullable<Color> iconColor = ...)
  prop String Icon { get;set; }
  prop Nullable<Color> IconColor { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Object Tag { get;set; }
  prop String Text { get;set; }
  prop String Value { get;set; }

### class FigleControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Nullable<Color> Color { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop FigletFont CustomFont { get;set; }
  prop String FontPath { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean RightPadded { get;set; }
  prop FigletSize Size { get;set; }
  prop String Text { get;set; }
  prop WrapMode WrapMode { get;set; }
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void SetColor(Color color)
  method Void SetText(String text)

### enum FigletSize : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Small, Default, Large, Custom

### class FilterExpression
  ctor()
  prop String ColumnName { get;set; }
  prop FilterOperator Operator { get;set; }
  prop String RawText { get;set; }
  prop String Value { get;set; }

### enum FilterMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Typing, Confirmed

### enum FilterOperator : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Contains, GreaterThan, LessThan

### class FilterTerm
  ctor()
  prop List<FilterExpression> Alternatives { get;set; }

### class FlowControl : GridControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IContainerControl, IControlHost, IColorRoleableControl, IGridSource, IFillReportsMinimumHeight, IInteractiveControl, IFocusableControl, IMouseAwareControl, IFocusScope, ILogicalCursorProvider, ICursorShapeProvider]
  ctor()
  prop IContainer Container { get;set; }
  prop IWindowControl Placeholder { get;set; }
  method IFlowHost AsHost()
  method Task<FlowResult<T>> Run(Func<FlowContext, Task<T>> body)
  method Task<FlowResult<Boolean>> Run(Func<FlowContext, Task> body)
  method Task<FlowResult<TState>> Run(FlowWizardBuilder<TState> wizard)

### enum FocusReason : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Programmatic, Mouse, Keyboard, WindowActivation

### struct GridCell : ValueType
  prop Nullable<Color> Background { get;set; }
  prop BorderStyle Border { get;set; }
  prop Int32 Col { get; }
  prop IWindowControl Content { get;set; }
  prop Boolean IsEmpty { get; }
  prop Padding Padding { get;set; }
  prop Nullable<GridPlacement> Placement { get; }
  prop Int32 Row { get; }
  method Void Clear()
  method Void ResetStyle()

### class GridControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IContainerControl, IControlHost, IColorRoleableControl, IGridSource, IFillReportsMinimumHeight, IInteractiveControl, IFocusableControl, IMouseAwareControl, IFocusScope, ILogicalCursorProvider, ICursorShapeProvider]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop IReadOnlyList<IWindowControl> Children { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IList<GridLength> ColumnDefinitions { get; }
  prop Int32 ColumnGap { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Nullable<Color> GridlineColor { get;set; }
  prop BorderStyle GridlineStyle { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop GridCell Item { get; }
  prop IReadOnlyList<ValueTuple<IWindowControl, GridPlacement>> OrderedCells { get; }
  prop Boolean Outline { get;set; }
  prop Padding Padding { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop IList<GridLength> RowDefinitions { get; }
  prop Int32 RowGap { get;set; }
  prop IFocusableControl SavedFocus { get;set; }
  prop Boolean ShowColumnGridlines { get;set; }
  prop Boolean ShowRowGridlines { get;set; }
  prop Nullable<Color> SplitterColor { get;set; }
  prop Nullable<Color> SplitterDraggingBackground { get;set; }
  prop Nullable<Color> SplitterDraggingForeground { get;set; }
  prop Nullable<Color> SplitterFocusedBackground { get;set; }
  prop Nullable<Color> SplitterFocusedForeground { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method GridControl AddColumnSplitterAfter(Int32 afterIndex)
  method Void AddControl(IWindowControl control)
  method Void AddGridlineAfterColumn(Int32 index)
  method Void AddGridlineAfterRow(Int32 index)
  method GridControl AddRowSplitterAfter(Int32 afterIndex)
  method IAnimation AnimateColumnWidth(Int32 columnIndex, Int32 targetCells, TimeSpan duration, EasingFunction easing = ...)
  method IAnimation AnimateRowHeight(Int32 rowIndex, Int32 targetCells, TimeSpan duration, EasingFunction easing = ...)
  method GridCell Cell(Int32 row, Int32 col)
  method Void ClearActiveSplitter()
  method Void ClearControls()
  method Void ClearGridlines()
  method Void ClearSplitters()
  method Void FocusColumnSplitter(Int32 afterIndex)
  method Void FocusRowSplitter(Int32 afterIndex)
  method IReadOnlyList<IWindowControl> GetChildren()
  method Int32 GetColumnArrangedWidth(Int32 index)
  method IFocusableControl GetInitialFocus(Boolean backward)
  method Nullable<Point> GetLogicalCursorPosition()
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)
  method Int32 GetRowArrangedHeight(Int32 index)
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Boolean HasColumnSplitterAfter(Int32 afterIndex)
  method Boolean HasGridlineAfterColumn(Int32 index)
  method Boolean HasGridlineAfterRow(Int32 index)
  method Boolean HasRowSplitterAfter(Int32 afterIndex)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)
  method GridControl Place(IWindowControl control, Int32 row, Int32 col, Int32 rowSpan = ..., Int32 colSpan = ...)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveAt(Int32 row, Int32 col)
  method GridControl RemoveColumnSplitterAfter(Int32 afterIndex)
  method Void RemoveControl(IWindowControl control)
  method Void RemoveGridlineAfterColumn(Int32 index)
  method Void RemoveGridlineAfterRow(Int32 index)
  method GridControl RemoveRowSplitterAfter(Int32 afterIndex)
  method Void ReplaceControl(IWindowControl oldControl, IWindowControl newControl)
  method Void SetLogicalCursorPosition(Point position)

### class GutterClickEventArgs : EventArgs
  ctor()
  prop Int32 GutterX { get;set; }
  prop MouseEventArgs MouseEventArgs { get;set; }
  prop Int32 SourceLineIndex { get;set; }

### struct GutterRenderContext : ValueType
  prop Color BackgroundColor { get;set; }
  prop CharacterBuffer Buffer { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get;set; }
  prop Boolean IsCursorLine { get;set; }
  prop Boolean IsFirstWrappedSegment { get;set; }
  prop Int32 SourceLineIndex { get;set; }
  prop Int32 TotalLineCount { get;set; }
  prop Int32 X { get;set; }
  prop Int32 Y { get;set; }

### class HorizontalGridControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, ILogicalCursorProvider, IMouseAwareControl, ICursorShapeProvider, IContainerControl, IFocusScope]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop List<ColumnContainer> Columns { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop IInteractiveControl FocusedContent { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop IFocusableControl SavedFocus { get;set; }
  prop IReadOnlyList<SplitterControl> Splitters { get; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void AddColumn(ColumnContainer column)
  method SplitterControl AddColumnWithSplitter(ColumnContainer column)
  method Boolean AddSplitter(Int32 leftColumnIndex, SplitterControl splitterControl)
  method Boolean AddSplitterAfter(ColumnContainer column, SplitterControl splitter = ...)
  method Boolean AddSplitterBefore(ColumnContainer column, SplitterControl splitter = ...)
  method IAnimation AnimateColumnWidth(Int32 columnIndex, Int32 targetWidth, TimeSpan duration, EasingFunction easing = ...)
  method HorizontalGridControl ButtonRow(ButtonControl[] buttons)
  method HorizontalGridControl ButtonRow(IEnumerable<ButtonControl> buttons, HorizontalAlignment alignment = ...)
  method Void ClearColumns()
  method HorizontalGridBuilder Create()
  method HorizontalGridControl FromControls(IEnumerable<IWindowControl> controls, HorizontalAlignment alignment = ...)
  method HorizontalGridControl FromControls(IWindowControl[] controls)
  method IReadOnlyList<IWindowControl> GetChildren()
  method IFocusableControl GetInitialFocus(Boolean backward)
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)
  method Int32 GetSplitterLeftColumnIndex(SplitterControl splitter)
  method Void Invalidate(Invalidation work)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveColumn(ColumnContainer column)
  method Void SetLogicalCursorPosition(Point position)

### class HorizontalSplitterControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  ctor(IWindowControl aboveControl, IWindowControl belowControl)
  prop IWindowControl AboveControl { get; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop IWindowControl BelowControl { get; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color DraggingBackgroundColor { get;set; }
  prop Color DraggingForegroundColor { get;set; }
  prop Color FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsDragging { get; }
  prop Boolean IsEnabled { get;set; }
  prop Int32 MinHeightAbove { get;set; }
  prop Int32 MinHeightBelow { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<HorizontalSplitterMovedEventArgs> SplitterMoved
  event AsyncEventHandler<HorizontalSplitterMovedEventArgs> SplitterMovedAsync
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void MoveSplitter(Int32 delta)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetControls(IWindowControl aboveControl, IWindowControl belowControl)

### class HorizontalSplitterMovedEventArgs : EventArgs
  ctor(Int32 delta, Int32 aboveControlHeight, Int32 belowControlHeight)
  prop Int32 AboveControlHeight { get; }
  prop Int32 BelowControlHeight { get; }
  prop Int32 Delta { get; }

### class HtmlControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop Int32 BlockSpacing { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Int32 ContentHeight { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop String CurrentUrl { get; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsLoading { get; }
  prop Color LinkColor { get;set; }
  prop String LoadingStatus { get; }
  prop String LoadingText { get;set; }
  prop Int32 MouseWheelScrollSpeed { get;set; }
  prop String RawHtml { get; }
  prop ScrollbarVisibility ScrollbarVisibility { get;set; }
  prop Int32 ScrollOffset { get;set; }
  prop Boolean ShowBulletPoints { get;set; }
  prop Boolean ShowImages { get;set; }
  prop Int32 TabSize { get;set; }
  prop Color VisitedLinkColor { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  event EventHandler ContentLoaded
  event AsyncEventHandler<EventArgs> ContentLoadedAsync
  event EventHandler<LinkClickedEventArgs> LinkClicked
  event AsyncEventHandler<LinkClickedEventArgs> LinkClickedAsync
  event EventHandler<LinkHoverEventArgs> LinkHover
  event EventHandler<LoadErrorEventArgs> LoadError
  event AsyncEventHandler<LoadErrorEventArgs> LoadErrorAsync
  event EventHandler LoadingCompleted
  event AsyncEventHandler<EventArgs> LoadingCompletedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method HtmlControl Create()
  method Task LoadUrlAsync(String url)
  method Task LoadUrlAsync(String url, CancellationToken ct)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetContent(String html)
  method Void SetContent(String html, String baseUrl)

### interface IColorRoleableControl
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Boolean Outline { get;set; }

### interface IContainer
  prop Color BackgroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method Void Invalidate(Boolean redrawAll, IWindowControl callerControl = ...)

### interface IContainerControl
  method IReadOnlyList<IWindowControl> GetChildren()

### interface IControlHost
  prop IReadOnlyList<IWindowControl> Children { get; }
  method Void AddControl(IWindowControl control)
  method Void ClearControls()
  method Void RemoveControl(IWindowControl control)

### interface ICopyableControl [impl: ISelectableControl, IWindowControl, IDisposable]
  prop Boolean CopyEnabled { get; }
  prop ConsoleKey CopyKey { get; }
  prop ConsoleModifiers CopyModifiers { get; }
  method Boolean CopySelectionToClipboard()

### interface IDragAutoScrollTarget
  prop Boolean IsDragSelecting { get; }
  prop Boolean IsViewportReady { get; }
  prop Int32 LastDragRelativeY { get; }
  prop Int32 ViewportHeightRows { get; }
  method Void AutoScrollStep(Int32 rows)
  method Void ExtendSelectionToRevealedEdge(Int32 direction)

### interface IFocusableContainerWithHeader

### interface IFocusableControl [impl: IWindowControl, IDisposable]
  prop Boolean CanReceiveFocus { get; }

### interface IFocusScope
  prop IFocusableControl SavedFocus { get;set; }
  method IFocusableControl GetInitialFocus(Boolean backward)
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)

### interface IGutterRenderer
  event EventHandler Invalidated
  method Int32 GetWidth(Int32 totalLineCount)
  method Void Render(GutterRenderContext& context, Int32 width)

### interface IInteractiveControl
  prop Boolean IsEnabled { get;set; }
  prop Boolean WantsTabKey { get; }
  method Boolean ProcessKey(ConsoleKeyInfo key)

### interface ILayoutAware
  method LayoutRequirements GetLayoutRequirements()
  method Void OnLayoutAllocated(LayoutAllocation allocation)

### interface ILogicalCursorProvider
  method Nullable<Point> GetLogicalCursorPosition()
  method Void SetLogicalCursorPosition(Point position)

### class ImageControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged]
  ctor()
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Int32 MinimumHeight { get;set; }
  prop Int32 MinimumWidth { get;set; }
  prop ImageScaleMode ScaleMode { get;set; }
  prop PixelBuffer Source { get;set; }
  method Size GetLogicalContentSize()
  method Void InvalidateImageCache()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)

### interface IMouseAwareControl [impl: IWindowControl, IDisposable]
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### interface IPasteTarget
  method Void Paste(String text)

### interface IPortalHost
  method LayoutNode CreatePortal(IWindowControl ownerControl, IWindowControl portalContent)
  method Void RemovePortal(IWindowControl ownerControl, LayoutNode portalNode)

### interface IScrollableContainer
  method Void ScrollChildIntoView(IWindowControl child)
  method Void ScrollChildRegionIntoView(IWindowControl child, Int32 childRelativeTop, Int32 regionHeight)

### interface ISelectableControl [impl: IWindowControl, IDisposable]
  prop Boolean HasSelection { get; }
  event EventHandler<String> SelectionChanged
  method Void ClearSelection()
  method String GetSelectedText()

### interface ISyntaxHighlighter
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### interface ITableDataSource [impl: INotifyCollectionChanged]
  prop Boolean CanFilter { get; }
  prop Int32 ColumnCount { get; }
  prop Int32 RowCount { get; }
  method Void ApplyFilter(String filterText, String columnName, FilterOperator op)
  method Boolean CanSort(Int32 columnIndex)
  method Void ClearFilter()
  method String GetCellValue(Int32 rowIndex, Int32 columnIndex)
  method TextJustification GetColumnAlignment(Int32 columnIndex)
  method String GetColumnHeader(Int32 columnIndex)
  method Nullable<Int32> GetColumnWidth(Int32 columnIndex)
  method Nullable<Color> GetRowBackgroundColor(Int32 rowIndex)
  method Nullable<Color> GetRowForegroundColor(Int32 rowIndex)
  method Object GetRowTag(Int32 rowIndex)
  method Boolean IsRowEnabled(Int32 rowIndex)
  method Void Sort(Int32 columnIndex, SortDirection direction)

### class ItemFormatterEvent : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(DropdownItem item, Boolean isSelected, Boolean hasFocus, AsyncCallback callback, Object object)
  method String EndInvoke(IAsyncResult result)
  method String Invoke(DropdownItem item, Boolean isSelected, Boolean hasFocus)

### class ItemFormatterEvent : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(ListItem item, Boolean isSelected, Boolean hasFocus, AsyncCallback callback, Object object)
  method String EndInvoke(IAsyncResult result)
  method String Invoke(ListItem item, Boolean isSelected, Boolean hasFocus)

### interface IWindowControl [impl: IDisposable]
  prop Int32 ActualHeight { get; }
  prop Int32 ActualWidth { get; }
  prop Int32 ActualX { get; }
  prop Int32 ActualY { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Margin Margin { get;set; }
  prop String Name { get;set; }
  prop StickyPosition StickyPosition { get;set; }
  prop Object Tag { get;set; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Size GetLogicalContentSize()
  method Void Invalidate(Invalidation work)
  method Void Invalidate()
  method Void Invalidate(Boolean redrawAll)

### enum LabelPosition : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Left, Right

### class LineGraphControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Boolean AutoFitDataPoints { get;set; }
  prop Color AxisLabelColor { get;set; }
  prop String AxisLabelFormat { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Char BaselineChar { get;set; }
  prop Color BaselineColor { get;set; }
  prop TitlePosition BaselinePosition { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Int32 GraphHeight { get;set; }
  prop Color HighLabelColor { get;set; }
  prop MarkerSide HighLowLabelSide { get;set; }
  prop Boolean InlineTitleWithBaseline { get;set; }
  prop Color LineColor { get;set; }
  prop Color LowLabelColor { get;set; }
  prop Int32 MaxDataPoints { get;set; }
  prop Nullable<Double> MaxValue { get;set; }
  prop Nullable<Double> MinValue { get;set; }
  prop LineGraphMode Mode { get;set; }
  prop Boolean Outline { get;set; }
  prop IReadOnlyList<ReferenceLine> ReferenceLines { get; }
  prop IReadOnlyList<LineGraphSeries> Series { get; }
  prop Boolean ShowBaseline { get;set; }
  prop Boolean ShowHighLowLabels { get;set; }
  prop Boolean ShowLegend { get;set; }
  prop Boolean ShowYAxisLabels { get;set; }
  prop String Title { get;set; }
  prop Nullable<Color> TitleColor { get;set; }
  prop TitlePosition TitlePosition { get;set; }
  prop IReadOnlyList<ValueMarker> ValueMarkers { get; }
  prop Nullable<Int32> Width { get;set; }
  method Void AddDataPoint(Double value)
  method Void AddDataPoint(String seriesName, Double value)
  method Void AddReferenceLine(Double value, Color color, Char lineChar = ..., String label = ..., LabelPosition labelPosition = ...)
  method LineGraphSeries AddSeries(String name, Color lineColor, ColorGradient gradient = ...)
  method Void AddValueMarker(Double value, String label, Color arrowColor, Color labelColor, MarkerSide side = ...)
  method Void ClearAllData()
  method Void ClearReferenceLines()
  method Void ClearValueMarkers()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean RemoveSeries(String name)
  method Void SetDataPoints(String seriesName, IEnumerable<Double> data)
  method Void SetDataPoints(IEnumerable<Double> data)

### enum LineGraphMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Braille, Ascii

### class LineGraphSeries
  ctor(String name, Color lineColor, ColorGradient gradient = ...)
  prop ColorGradient Gradient { get;set; }
  prop Color LineColor { get;set; }
  prop String Name { get;set; }

### class LineNumberGutterRenderer [impl: IGutterRenderer]
  ctor()
  prop Color LineNumberColor { get;set; }
  prop Int32 Padding { get;set; }
  event EventHandler Invalidated
  method Int32 GetWidth(Int32 totalLineCount)
  method Void Render(GutterRenderContext& context, Int32 width)

### class ListControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor(String title, IEnumerable<String> items)
  ctor(IEnumerable<String> items)
  ctor(String title, IEnumerable<ListItem> items)
  ctor(IEnumerable<ListItem> items)
  ctor()
  ctor(String title)
  prop Boolean AutoAdjustWidth { get;set; }
  prop Boolean AutoHighlightOnFocus { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Boolean CheckboxMode { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentHeight { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean DoubleClickActivates { get;set; }
  prop Int32 DoubleClickThresholdMs { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Color HighlightBackgroundColor { get;set; }
  prop Color HighlightForegroundColor { get;set; }
  prop Int32 HoveredIndex { get; }
  prop Boolean HoverHighlightsItems { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsSelectable { get;set; }
  prop ItemFormatterEvent ItemFormatter { get;set; }
  prop List<ListItem> Items { get;set; }
  prop Nullable<Int32> MaxVisibleItems { get;set; }
  prop Int32 MouseWheelScrollSpeed { get;set; }
  prop Boolean Outline { get;set; }
  prop ScrollbarVisibility ScrollbarVisibility { get;set; }
  prop Int32 SelectedIndex { get;set; }
  prop ListItem SelectedItem { get;set; }
  prop String SelectedValue { get;set; }
  prop Boolean SelectOnRightClick { get;set; }
  prop List<String> StringItems { get;set; }
  prop String Title { get;set; }
  prop Boolean TruncationFade { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<EventArgs> CheckedItemsChanged
  event AsyncEventHandler<EventArgs> CheckedItemsChangedAsync
  event EventHandler<ListItem> ItemActivated
  event AsyncEventHandler<ListItem> ItemActivatedAsync
  event EventHandler<Int32> ItemHovered
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Int32> SelectedIndexChanged
  event AsyncEventHandler<Int32> SelectedIndexChangedAsync
  event EventHandler<ListItem> SelectedItemChanged
  event AsyncEventHandler<ListItem> SelectedItemChangedAsync
  event EventHandler<String> SelectedValueChanged
  event AsyncEventHandler<String> SelectedValueChangedAsync
  method Void AddItem(ListItem item)
  method Void AddItem(String text, String icon = ..., Nullable<Color> iconColor = ...)
  method Void AddItem(String text)
  method Void ClearItems()
  method ListBuilder Create()
  method List<ListItem> GetCheckedItems()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetAllChecked(Boolean value)

### class ListItem
  ctor(String text, String icon = ..., Nullable<Color> iconColor = ...)
  prop String Icon { get;set; }
  prop Nullable<Color> IconColor { get;set; }
  prop Boolean IsChecked { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop List<String> Lines { get; }
  prop Object Tag { get;set; }
  prop String Text { get;set; }

### static class LogSeverityColors
  method Color ForLevel(LogLevel level)

### class LogViewerControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IContainer]
  ctor(ILogService logService)
  prop Boolean AutoScroll { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop String FilterCategory { get;set; }
  prop LogLevel FilterLevel { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsPaused { get;set; }
  prop Boolean ShowDetailPane { get;set; }
  prop Boolean ShowToolbar { get;set; }
  prop String Title { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Size GetLogicalContentSize()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo keyInfo)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SelectEntry(Int32 rowIndex)
  method Void SetCaptureLevel(LogLevel level)

### struct Margin : ValueType
  ctor(Int32 left, Int32 top, Int32 right, Int32 bottom)
  prop Int32 Bottom { get;set; }
  prop Int32 Left { get;set; }
  prop Int32 Right { get;set; }
  prop Int32 Top { get;set; }

### enum MarkerSide : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Right

### class MarkupControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IMouseAwareControl, ISelectableControl, ICopyableControl, IFocusableControl, IInteractiveControl, IDragAutoScrollTarget, IColorRoleableControl]
  ctor(List<String> lines)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop BorderStyle Border { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean CopyEnabled { get;set; }
  prop ConsoleKey CopyKey { get;set; }
  prop MarkupCopyMode CopyMode { get;set; }
  prop ConsoleModifiers CopyModifiers { get;set; }
  prop Boolean DoubleClickEnabled { get;set; }
  prop Int32 DoubleClickThresholdMs { get;set; }
  prop Boolean EnableSelection { get;set; }
  prop Nullable<Color> FocusedLinkBackgroundColor { get;set; }
  prop Nullable<Color> FocusedLinkForegroundColor { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean HasSelection { get; }
  prop String Header { get;set; }
  prop TextJustification HeaderAlignment { get;set; }
  prop Boolean IsDragSelecting { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsViewportReady { get; }
  prop Int32 LastDragRelativeY { get; }
  prop MarkdownStyle MarkdownStyle { get;set; }
  prop Boolean Outline { get;set; }
  prop Padding Padding { get;set; }
  prop Nullable<Color> SelectionBackgroundColor { get;set; }
  prop Nullable<Color> SelectionForegroundColor { get;set; }
  prop String Text { get;set; }
  prop Int64 TotalParseCount { get; }
  prop Boolean UseSafeBorder { get;set; }
  prop Int32 ViewportHeightRows { get; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  prop Boolean Wrap { get;set; }
  event EventHandler<LinkClickedEventArgs> LinkClicked
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<String> SelectionChanged
  event EventHandler<TextSelectionChangedEventArgs> TextSelectionChanged
  method Void Append(String text)
  method Void AppendInline(String text)
  method Void AppendLine(String line)
  method Void AppendLines(IEnumerable<String> lines)
  method Void AppendText(String text, Boolean inline = ...)
  method Void AutoScrollStep(Int32 rows)
  method Void ClearSelection()
  method Boolean CopySelectionToClipboard()
  method Boolean CopyToClipboard()
  method MarkupBuilder Create()
  method Void ExtendSelectionToRevealedEdge(Int32 direction)
  method Size GetLogicalContentSize()
  method String GetSelectedText()
  method Void Markdown(String markdown)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetContent(List<String> lines)
  method Void SetMarkdown(String markdown)

### enum MarkupCopyMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Rendered, Source

### class MenuControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IContainer, IColorRoleableControl]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> DropdownBackgroundColor { get;set; }
  prop Nullable<Color> DropdownForegroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightBackgroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Color HighlightColor { get;set; }
  prop Color HighlightForeground { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsSticky { get;set; }
  prop MenuItemCollection Items { get; }
  prop Nullable<Color> MenuBarBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarForegroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightForegroundColor { get;set; }
  prop MenuOrientation Orientation { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MenuItem> ItemHovered
  event EventHandler<MenuItem> ItemSelected
  event AsyncEventHandler<MenuItem> ItemSelectedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void AddItem(MenuItem item)
  method Void ClearItems()
  method Void CloseAllMenus()
  method MenuItem FindItemByPath(String path)
  method Void Focus()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void OpenDropdown(String itemText)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveItem(MenuItem item)
  method Void SetItemEnabled(String path, Boolean enabled)

### class MenuItem [impl: INotifyPropertyChanged]
  ctor()
  ctor(String text)
  prop Action Action { get;set; }
  prop BindingCollection Bindings { get; }
  prop Rectangle Bounds { get;set; }
  prop MenuItemCollection Children { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean HasChildren { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsOpen { get;set; }
  prop Boolean IsSeparator { get;set; }
  prop MenuControl Owner { get;set; }
  prop MenuItem Parent { get;set; }
  prop String Shortcut { get;set; }
  prop Object Tag { get;set; }
  prop String Text { get;set; }
  event PropertyChangedEventHandler PropertyChanged
  method Void AddChild(MenuItem item)
  method Int32 GetDepth()
  method String GetPath()
  method String ToString()

### class MenuItemCollection : ObservableCollection<MenuItem> [impl: IList<MenuItem>, ICollection<MenuItem>, IEnumerable<MenuItem>, IEnumerable, IList, ICollection, IReadOnlyList<MenuItem>, IReadOnlyCollection<MenuItem>, INotifyCollectionChanged, INotifyPropertyChanged]
  ctor()
  ctor(MenuItem ownerItem)
  prop MenuItem OwnerItem { get; }

### enum MenuOrientation : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Horizontal, Vertical

### class MultilineEditControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, ILogicalCursorProvider, ICursorShapeProvider, ISelectableControl, IPasteTarget, IDragAutoScrollTarget, IColorRoleableControl]
  ctor(Int32 viewportHeight = ...)
  ctor(String initialContent, Int32 viewportHeight = ...)
  prop Boolean AutoIndent { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Color BorderColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop String Content { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Int32 CurrentColumn { get; }
  prop Int32 CurrentLine { get; }
  prop Color CurrentLineHighlightColor { get;set; }
  prop Int32 CurrentMatchIndex { get; }
  prop Boolean EscapeExitsEditMode { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop IReadOnlyList<IGutterRenderer> GutterRenderers { get; }
  prop Int32 GutterWidth { get; }
  prop Boolean HasActiveSearch { get; }
  prop Boolean HasFocus { get; }
  prop Boolean HasSelection { get; }
  prop Boolean HighlightCurrentLine { get;set; }
  prop ScrollbarVisibility HorizontalScrollbarVisibility { get;set; }
  prop Int32 HorizontalScrollOffset { get; }
  prop Boolean IsEditing { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsModified { get; }
  prop Int32 LineCount { get; }
  prop Dictionary<Int32, Color> LineHighlights { get;set; }
  prop Color LineNumberColor { get;set; }
  prop Int32 MatchCount { get; }
  prop Nullable<Int32> MaxLength { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean OverwriteMode { get;set; }
  prop String PlaceholderText { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop Boolean ReadOnly { get;set; }
  prop Color ScrollbarColor { get;set; }
  prop Color ScrollbarThumbColor { get;set; }
  prop String SearchTerm { get; }
  prop Color SelectionBackgroundColor { get;set; }
  prop Color SelectionForegroundColor { get;set; }
  prop Boolean ShowEditingHints { get;set; }
  prop Boolean ShowLineNumbers { get;set; }
  prop Boolean ShowWhitespace { get;set; }
  prop ISyntaxHighlighter SyntaxHighlighter { get;set; }
  prop Int32 TabSize { get;set; }
  prop Int32 UndoLimit { get;set; }
  prop ScrollbarVisibility VerticalScrollbarVisibility { get;set; }
  prop Int32 VerticalScrollOffset { get; }
  prop Int32 ViewportHeight { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  prop Nullable<Int32> Width { get;set; }
  prop WrapMode WrapMode { get;set; }
  event EventHandler<String> ContentChanged
  event AsyncEventHandler<String> ContentChangedAsync
  event EventHandler<ValueTuple<Int32, Int32>> CursorPositionChanged
  event EventHandler<Boolean> EditingModeChanged
  event AsyncEventHandler<Boolean> EditingModeChangedAsync
  event EventHandler<GutterClickEventArgs> GutterClick
  event AsyncEventHandler<GutterClickEventArgs> GutterClickAsync
  event EventHandler<Int32> MatchCountChanged
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Boolean> OverwriteModeChanged
  event AsyncEventHandler<Boolean> OverwriteModeChangedAsync
  event EventHandler<String> SelectionChanged
  method Void AddGutterRenderer(IGutterRenderer renderer)
  method Void AppendContent(String content)
  method Void AppendContentLines(List<String> lines)
  method Void ClearFind()
  method Void ClearGutterRenderers()
  method Void ClearLineHighlights()
  method Void ClearSelection()
  method Void DeleteCharsBefore(Int32 count)
  method Void EnsureCursorVisible()
  method Int32 Find(String term, Boolean caseSensitive = ..., Boolean useRegex = ...)
  method Boolean FindNext()
  method Boolean FindPrevious()
  method String GetContent()
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method String GetSelectedText()
  method Void GoToEnd()
  method Void GoToLine(Int32 lineNumber)
  method Void InsertGutterRenderer(Int32 index, IGutterRenderer renderer)
  method Void InsertText(String text)
  method Void MarkAsSaved()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void Paste(String text)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Boolean RemoveGutterRenderer(IGutterRenderer renderer)
  method Boolean Replace(String replacement)
  method Int32 ReplaceAll(String replacement)
  method Void SelectRange(Int32 startLine, Int32 startCol, Int32 endLine, Int32 endCol)
  method Void SetContent(String content)
  method Void SetContentLines(List<String> lines)
  method Void SetLineHighlight(Int32 sourceLineIndex, Nullable<Color> color)
  method Void SetLogicalCursorPosition(Point position)

### class NavigationItem
  ctor(String text, String icon = ..., String subtitle = ...)
  prop Nullable<Color> HeaderColor { get;set; }
  prop String Icon { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsExpanded { get;set; }
  prop NavigationItemType ItemType { get;set; }
  prop NavigationItem ParentHeader { get;set; }
  prop String Subtitle { get;set; }
  prop Object Tag { get;set; }
  prop String Text { get;set; }
  method NavigationItem CreateHeader(String text, Nullable<Color> color = ...)
  method NavigationItem CreateSeparator()

### enum NavigationItemType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Item, Header, Separator

### class NavigationView : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IContainer, IContainerControl, IFocusScope, IColorRoleableControl]
  ctor()
  prop Boolean AnimateTransitions { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Int32 CompactPaneWidth { get;set; }
  prop Int32 CompactThreshold { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Color> ContentBackgroundColor { get;set; }
  prop Nullable<Color> ContentBorderColor { get;set; }
  prop BorderStyle ContentBorderStyle { get;set; }
  prop Padding ContentPadding { get;set; }
  prop ScrollablePanelControl ContentPanel { get; }
  prop ToolbarControl ContentToolbar { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop NavigationViewDisplayMode CurrentDisplayMode { get; }
  prop Int32 ExpandedThreshold { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsPortalOpen { get; }
  prop Color ItemForeground { get;set; }
  prop IReadOnlyList<NavigationItem> Items { get; }
  prop Int32 NavPaneWidth { get;set; }
  prop Boolean Outline { get;set; }
  prop NavigationViewDisplayMode PaneDisplayMode { get;set; }
  prop String PaneHeader { get;set; }
  prop IFocusableControl SavedFocus { get;set; }
  prop Int32 SelectedIndex { get;set; }
  prop NavigationItem SelectedItem { get; }
  prop Color SelectedItemBackground { get;set; }
  prop Color SelectedItemForeground { get;set; }
  prop Char SelectionIndicator { get;set; }
  prop Boolean ShowContentHeader { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<NavigationViewDisplayMode> DisplayModeChanged
  event AsyncEventHandler<NavigationViewDisplayMode> DisplayModeChangedAsync
  event EventHandler<NavigationItemChangedEventArgs> ItemInvoked
  event AsyncEventHandler<NavigationItemChangedEventArgs> ItemInvokedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<NavigationItemChangedEventArgs> SelectedItemChanged
  event AsyncEventHandler<NavigationItemChangedEventArgs> SelectedItemChangedAsync
  event EventHandler<NavigationItemChangingEventArgs> SelectedItemChanging
  method ButtonControl AddContentToolbarButton(String text, EventHandler<ButtonControl> onClick = ...)
  method Void AddContentToolbarItem(IWindowControl item)
  method Void AddContentToolbarSeparator()
  method NavigationItem AddHeader(String text, Nullable<Color> color = ...)
  method Void AddItem(NavigationItem item)
  method NavigationItem AddItem(String text, String icon = ..., String subtitle = ...)
  method NavigationItem AddItemToHeader(NavigationItem header, String text, String icon = ..., String subtitle = ...)
  method Void ClearContentToolbar()
  method Void ClearItems()
  method IReadOnlyList<IWindowControl> GetChildren()
  method IFocusableControl GetInitialFocus(Boolean backward)
  method Size GetLogicalContentSize()
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void InsertItem(Int32 index, NavigationItem item)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method Void Invalidate()
  method Void Invalidate(Boolean redrawAll)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveContentToolbarItem(IWindowControl item)
  method Void RemoveItem(Int32 index)
  method Void RemoveItem(NavigationItem item)
  method Void SetItemContent(NavigationItem item, Action<ScrollablePanelControl> populate)
  method Void SetItemContent(Int32 index, Action<ScrollablePanelControl> populate)
  method Void SetItemContent(NavigationItem item, IWindowControl content)
  method Void SetItemContent(Int32 index, IWindowControl content)
  method Void ToggleHeaderExpanded(NavigationItem header)

### enum NavigationViewDisplayMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Auto, Expanded, Compact, Minimal

### class PanelControl : CollapsiblePanel [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IContainerControl, IControlHost, IMouseAwareControl, IInteractiveControl, IFocusableControl, IFocusableContainerWithHeader, ILogicalCursorProvider, IColorRoleableControl]
  ctor()
  ctor(String text)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop Boolean Collapsible { get;set; }
  prop String Content { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop String Header { get;set; }
  prop TextJustification HeaderAlignment { get;set; }
  prop Boolean IsExpanded { get;set; }
  prop Boolean ShowHeader { get;set; }
  prop Boolean ShowHeaderSeparator { get;set; }
  prop Boolean WordWrap { get;set; }
  method Void Collapse()
  method PanelBuilder Create()
  method Void Expand()
  method Void SetContent(String text)
  method Void Toggle()

### abstract class PortalContentBase [impl: IWindowControl, IDisposable, IContainer, IDOMPaintable, IMouseAwareControl, IHasPortalBounds]
  prop Int32 ActualHeight { get; }
  prop Int32 ActualWidth { get; }
  prop Int32 ActualX { get; }
  prop Int32 ActualY { get; }
  prop Color BackgroundColor { get;set; }
  prop Nullable<Color> BorderBackgroundColor { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop Nullable<BoxChars> BorderStyle { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop IContainer Container { get;set; }
  prop IWindowControl Content { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean DismissOnOutsideClick { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Margin Margin { get;set; }
  prop String Name { get;set; }
  prop IFocusableControl PortalFocusedControl { get;set; }
  prop StickyPosition StickyPosition { get;set; }
  prop Object Tag { get;set; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler DismissRequested
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void Dispose()
  method Size GetLogicalContentSize()
  method Rectangle GetPortalBounds()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void Invalidate(Invalidation work)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### class PortalContentContainer : PortalContentBase [impl: IWindowControl, IDisposable, IContainer, IDOMPaintable, IMouseAwareControl, IHasPortalBounds, IContainerControl]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop IReadOnlyList<IWindowControl> Children { get; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Rectangle PortalBounds { get;set; }
  method Void AddChild(IWindowControl child)
  method Void ClearChildren()
  method IReadOnlyList<IWindowControl> GetChildren()
  method Rectangle GetPortalBounds()
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveChild(IWindowControl child)
  method Void SetFocusOnFirstChild()
  method Void SetFocusOnLastChild()

### class ProgressBarControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Int32 AnimationInterval { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Nullable<Int32> BarWidth { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> FilledColor { get;set; }
  prop String Header { get;set; }
  prop Boolean IsIndeterminate { get;set; }
  prop Double MaxValue { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<Color> PercentageColor { get;set; }
  prop Int32 PulseWidth { get;set; }
  prop Boolean ShowHeader { get;set; }
  prop Boolean ShowPercentage { get;set; }
  prop Nullable<Color> UnfilledColor { get;set; }
  prop Double Value { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)

### class PromptControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, ILogicalCursorProvider, ICursorShapeProvider, IPasteTarget, IColorRoleableControl]
  ctor()
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean HasFocus { get; }
  prop Boolean HasSelection { get; }
  prop Boolean HistoryEnabled { get;set; }
  prop String Input { get;set; }
  prop Nullable<Color> InputBackgroundColor { get;set; }
  prop Nullable<Color> InputFocusedBackgroundColor { get;set; }
  prop Nullable<Color> InputFocusedForegroundColor { get;set; }
  prop Nullable<Color> InputForegroundColor { get;set; }
  prop Nullable<Int32> InputWidth { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Nullable<Char> MaskCharacter { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop String Prompt { get;set; }
  prop String SelectedText { get; }
  prop Func<String, Int32, IEnumerable<String>> TabCompleter { get;set; }
  prop Boolean UnfocusOnEnter { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  event EventHandler<String> Entered
  event AsyncEventHandler<String> EnteredAsync
  event EventHandler<String> InputChanged
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void ClearHistory()
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void Paste(String text)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetInput(String input)
  method Void SetLogicalCursorPosition(Point position)

### class RangeSliderControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  prop ActiveThumb ActiveThumb { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> FilledTrackColor { get;set; }
  prop Nullable<Color> FocusedThumbColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Double HighValue { get;set; }
  prop Boolean IsDragging { get; }
  prop Boolean IsEnabled { get;set; }
  prop Double LargeStep { get;set; }
  prop Double LowValue { get;set; }
  prop Double MaxValue { get;set; }
  prop Double MinRange { get;set; }
  prop Double MinValue { get;set; }
  prop SliderOrientation Orientation { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean ShowMinMaxLabels { get;set; }
  prop Boolean ShowValueLabel { get;set; }
  prop Double Step { get;set; }
  prop Nullable<Color> ThumbColor { get;set; }
  prop Nullable<Color> TrackColor { get;set; }
  prop String ValueLabelFormat { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<Double> HighValueChanged
  event EventHandler<Double> LowValueChanged
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<ValueTuple<Double, Double>> RangeChanged
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### class ReferenceLine
  ctor(Double value, Color color, Char lineChar = ..., String label = ..., LabelPosition labelPosition = ...)
  prop Color Color { get; }
  prop String Label { get; }
  prop LabelPosition LabelPosition { get; }
  prop Char LineChar { get; }
  prop Double Value { get; }

### class RuleControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop BorderStyle BorderStyle { get;set; }
  prop Nullable<Color> Color { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean IsIndeterminate { get; }
  prop Boolean IsProgressActive { get; }
  prop Boolean Outline { get;set; }
  prop Single ProgressRatio { get; }
  prop String Title { get;set; }
  prop TextJustification TitleAlignment { get;set; }
  method Void ClearProgress(Nullable<TimeSpan> fadeDuration = ...)
  method RuleBuilder Create()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void SetIndeterminate(ColorGradient gradient, Nullable<TimeSpan> cycleDuration = ...)
  method Void SetProgress(Single ratio, ColorGradient gradient)

### class ScrollablePanelControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IContainer, IContainerControl, IControlHost, IScrollableContainer, IFocusScope, ILogicalCursorProvider, IColorRoleableControl]
  ctor()
  prop Boolean ArrowKeyScrolling { get;set; }
  prop Boolean AutoScroll { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Boolean CanScrollDown { get; }
  prop Boolean CanScrollLeft { get; }
  prop Boolean CanScrollRight { get; }
  prop Boolean CanScrollUp { get; }
  prop IReadOnlyList<IWindowControl> Children { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentHeight { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean EnableMouseWheel { get;set; }
  prop Boolean ForceReceiveFocus { get;set; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop Boolean HasHorizontalScrollbar { get; }
  prop Boolean HasVerticalScrollbar { get; }
  prop String Header { get;set; }
  prop TextJustification HeaderAlignment { get;set; }
  prop Nullable<Int32> Height { get;set; }
  prop ScrollMode HorizontalScrollMode { get;set; }
  prop Int32 HorizontalScrollOffset { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean Outline { get;set; }
  prop Padding Padding { get;set; }
  prop IFocusableControl SavedFocus { get;set; }
  prop Nullable<Color> ScrollbarColor { get;set; }
  prop Boolean ScrollbarOverlay { get;set; }
  prop ScrollbarPosition ScrollbarPosition { get;set; }
  prop Nullable<Color> ScrollbarThumbColor { get;set; }
  prop Boolean ShowScrollbar { get;set; }
  prop Int32 TotalContentHeight { get; }
  prop Int32 TotalContentWidth { get; }
  prop ScrollMode VerticalScrollMode { get;set; }
  prop Int32 VerticalScrollOffset { get; }
  prop Int32 ViewportHeight { get; }
  prop Int32 ViewportWidth { get; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<ScrollEventArgs> Scrolled
  method Void AddControl(IWindowControl control)
  method Void ClearContents()
  method ScrollablePanelBuilder Create()
  method IReadOnlyList<IWindowControl> GetChildren()
  method IFocusableControl GetInitialFocus(Boolean backward)
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void InsertControl(Int32 index, IWindowControl control)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method Int32 MeasureContentHeight(Int32 viewportWidth)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveControl(IWindowControl control)
  method Void ScrollChildIntoView(IWindowControl child)
  method Void ScrollChildRegionIntoView(IWindowControl child, Int32 childRelativeTop, Int32 regionHeight)
  method Void ScrollHorizontalBy(Int32 chars)
  method Void ScrollToBottom()
  method Void ScrollToPosition(Int32 vertical, Int32 horizontal = ...)
  method Void ScrollToTop()
  method Void ScrollVerticalBy(Int32 lines)
  method Void SetLogicalCursorPosition(Point position)

### enum ScrollbarPosition : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Right

### enum ScrollbarVisibility : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Auto, Always, Never

### enum ScrollDirection : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Vertical, Horizontal

### class ScrollEventArgs : EventArgs
  ctor(ScrollDirection direction, Int32 verticalOffset, Int32 horizontalOffset)
  prop ScrollDirection Direction { get; }
  prop Int32 HorizontalOffset { get; }
  prop Int32 VerticalOffset { get; }

### enum ScrollMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Scroll, Wrap

### class SeparatorControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Char Character { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)

### class SliderControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Nullable<Color> FilledTrackColor { get;set; }
  prop Nullable<Color> FocusedThumbColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsDragging { get; }
  prop Boolean IsEnabled { get;set; }
  prop Double LargeStep { get;set; }
  prop Double MaxValue { get;set; }
  prop Double MinValue { get;set; }
  prop SliderOrientation Orientation { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean ShowMinMaxLabels { get;set; }
  prop Boolean ShowValueLabel { get;set; }
  prop Double Step { get;set; }
  prop Nullable<Color> ThumbColor { get;set; }
  prop Nullable<Color> TrackColor { get;set; }
  prop Double Value { get;set; }
  prop String ValueLabelFormat { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Double> ValueChanged
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### enum SliderOrientation : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Horizontal, Vertical

### enum SortDirection : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Ascending, Descending

### class SparklineControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Boolean AutoFitDataPoints { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Color BarColor { get;set; }
  prop Char BaselineChar { get;set; }
  prop Color BaselineColor { get;set; }
  prop TitlePosition BaselinePosition { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop IReadOnlyList<Double> DataPoints { get; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop ColorGradient Gradient { get;set; }
  prop Int32 GraphHeight { get;set; }
  prop Boolean InlineTitleWithBaseline { get;set; }
  prop Int32 MaxDataPoints { get;set; }
  prop Nullable<Double> MaxValue { get;set; }
  prop Nullable<Double> MinValue { get;set; }
  prop SparklineMode Mode { get;set; }
  prop Boolean Outline { get;set; }
  prop Color SecondaryBarColor { get;set; }
  prop IReadOnlyList<Double> SecondaryDataPoints { get; }
  prop ColorGradient SecondaryGradient { get;set; }
  prop Nullable<Double> SecondaryMaxValue { get;set; }
  prop Boolean ShowBaseline { get;set; }
  prop String Title { get;set; }
  prop Nullable<Color> TitleColor { get;set; }
  prop TitlePosition TitlePosition { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Void AddDataPoint(Double value)
  method Void AddSecondaryDataPoint(Double value)
  method Void ClearDataPoints()
  method Void ClearSecondaryDataPoints()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void SetBidirectionalData(IEnumerable<Double> primaryData, IEnumerable<Double> secondaryData)
  method Void SetDataPoints(IEnumerable<Double> dataPoints)
  method Void SetSecondaryDataPoints(IEnumerable<Double> dataPoints)

### enum SparklineMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Block, Braille, Bidirectional, BidirectionalBraille

### class SpectreRenderableControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IMouseAwareControl]
  ctor()
  ctor(IRenderable renderable)
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop IRenderable Renderable { get;set; }
  prop Boolean WantsMouseEvents { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method SpectreRenderableBuilder Create()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetRenderable(IRenderable renderable)

### class SpinnerControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IColorRoleableControl]
  ctor()
  prop Nullable<Color> Color { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Int32 CurrentFrameIndex { get; }
  prop IReadOnlyList<String> EffectiveFrames { get; }
  prop IReadOnlyList<String> Frames { get;set; }
  prop Int32 IntervalMs { get;set; }
  prop Boolean IsSpinning { get;set; }
  prop Boolean Outline { get;set; }
  prop SpinnerStyle Style { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void Start()
  method Void Stop()

### enum SpinnerStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Braille, Circle, Dots, Line, Arc, Bounce, Star, GrowVertical, GrowHorizontal, Toggle, Arrow, BouncingBar, AestheticBar, BrailleDots, DotsBounce

### static class SpinnerStyleExtensions
  method Int32 FrameWidth(SpinnerStyle style)
  method Int32 FrameWidth(SpinnerStyle style, Int32 requestedWidth)

### class SplitterControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  ctor(ColumnContainer leftColumn, ColumnContainer rightColumn)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Color BorderColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color DraggingBackgroundColor { get;set; }
  prop Color DraggingForegroundColor { get;set; }
  prop Color FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsDragging { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsMouseDragging { get; }
  prop Boolean Outline { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<SplitterMovedEventArgs> SplitterMoved
  event AsyncEventHandler<SplitterMovedEventArgs> SplitterMovedAsync
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetColumns(ColumnContainer leftColumn, ColumnContainer rightColumn, HorizontalGridControl parentGrid = ...)

### class SplitterMovedEventArgs : EventArgs
  ctor(Int32 delta, Int32 leftColumnWidth, Int32 rightColumnWidth)
  prop Int32 Delta { get; }
  prop Int32 LeftColumnWidth { get; }
  prop Int32 RightColumnWidth { get; }

### class StatusBarControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IMouseAwareControl, IColorRoleableControl]
  ctor(Boolean stickyBottom = ...)
  prop Nullable<Color> AboveLineColor { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop IReadOnlyList<StatusBarItem> CenterItems { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop Int32 ItemSpacing { get;set; }
  prop IReadOnlyList<StatusBarItem> LeftItems { get; }
  prop Boolean Outline { get;set; }
  prop IReadOnlyList<StatusBarItem> RightItems { get; }
  prop String SeparatorChar { get;set; }
  prop Color ShortcutForegroundColor { get;set; }
  prop String ShortcutLabelSeparator { get;set; }
  prop Boolean ShowAboveLine { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<StatusBarItemClickedEventArgs> ItemClicked
  event AsyncEventHandler<StatusBarItemClickedEventArgs> ItemClickedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method StatusBarItem AddCenter(String shortcut, String label, Action onClick = ...)
  method Void AddCenter(StatusBarItem item)
  method Void AddCenterSeparator()
  method StatusBarItem AddCenterText(String text, Action onClick = ...)
  method StatusBarItem AddLeft(String shortcut, String label, Action onClick = ...)
  method Void AddLeft(StatusBarItem item)
  method Void AddLeftSeparator()
  method StatusBarItem AddLeftText(String text, Action onClick = ...)
  method StatusBarItem AddRight(String shortcut, String label, Action onClick = ...)
  method Void AddRight(StatusBarItem item)
  method Void AddRightSeparator()
  method StatusBarItem AddRightText(String text, Action onClick = ...)
  method Void BatchUpdate(Action updateAction)
  method Void ClearAll()
  method Void ClearCenter()
  method Void ClearLeft()
  method Void ClearRight()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Boolean RemoveCenter(StatusBarItem item)
  method Boolean RemoveLeft(StatusBarItem item)
  method Boolean RemoveRight(StatusBarItem item)

### class StatusBarItem
  ctor()
  prop Boolean IsSeparator { get;set; }
  prop Boolean IsVisible { get;set; }
  prop String Label { get;set; }
  prop Nullable<Color> LabelBackground { get;set; }
  prop Nullable<Color> LabelForeground { get;set; }
  prop Action OnClick { get;set; }
  prop String Shortcut { get;set; }
  prop Nullable<Color> ShortcutBackground { get;set; }
  prop Nullable<Color> ShortcutForeground { get;set; }

### class StatusBarItemClickedEventArgs : EventArgs
  ctor(StatusBarItem item)
  prop StatusBarItem Item { get; }

### enum StickyPosition : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Top, Bottom

### class SyntaxLineState [impl: IEquatable<SyntaxLineState>]
  ctor()
  method SyntaxLineState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Int32 GetHashCode()
  method String ToString()

### struct SyntaxToken : ValueType [impl: IEquatable<SyntaxToken>]
  ctor(Int32 StartIndex, Int32 Length, Color ForegroundColor)
  prop Color ForegroundColor { get;set; }
  prop Int32 Length { get;set; }
  prop Int32 StartIndex { get;set; }
  method Void Deconstruct(Int32& StartIndex, Int32& Length, Color& ForegroundColor)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxToken other)
  method Int32 GetHashCode()
  method String ToString()

### class TabControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IMouseAwareControl, IInteractiveControl, IContainerControl, IFocusableControl, IFocusableContainerWithHeader, IColorRoleableControl]
  ctor()
  prop Nullable<Color> ActiveFocusedBackgroundColor { get;set; }
  prop Nullable<Color> ActiveFocusedForegroundColor { get;set; }
  prop TabPage ActiveTab { get; }
  prop Int32 ActiveTabIndex { get;set; }
  prop Nullable<Color> ActiveUnfocusedBackgroundColor { get;set; }
  prop Nullable<Color> ActiveUnfocusedForegroundColor { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop Boolean HasTabs { get; }
  prop TabHeaderStyle HeaderStyle { get;set; }
  prop Nullable<Int32> Height { get;set; }
  prop Nullable<Color> InactiveFocusedBackgroundColor { get;set; }
  prop Nullable<Color> InactiveFocusedForegroundColor { get;set; }
  prop Nullable<Color> InactiveUnfocusedBackgroundColor { get;set; }
  prop Nullable<Color> InactiveUnfocusedForegroundColor { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean SelectOnRightClick { get;set; }
  prop Boolean ShowTabHeader { get;set; }
  prop Int32 TabCount { get; }
  prop Int32 TabHeaderHeight { get; }
  prop IReadOnlyList<TabPage> TabPages { get; }
  prop IEnumerable<String> TabTitles { get; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<TabEventArgs> TabAdded
  event AsyncEventHandler<TabEventArgs> TabAddedAsync
  event EventHandler<TabChangedEventArgs> TabChanged
  event AsyncEventHandler<TabChangedEventArgs> TabChangedAsync
  event EventHandler<TabChangingEventArgs> TabChanging
  event EventHandler<TabEventArgs> TabCloseRequested
  event EventHandler<TabEventArgs> TabRemoved
  event AsyncEventHandler<TabEventArgs> TabRemovedAsync
  method Void AddTab(String title, IWindowControl content, Boolean isClosable = ...)
  method Void ClearTabs()
  method IWindowControl ExtractTab(Int32 index)
  method TabPage FindTab(String title)
  method IReadOnlyList<IWindowControl> GetChildren()
  method Size GetLogicalContentSize()
  method TabPage GetTab(Int32 index)
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Boolean HasTab(String title)
  method Void InsertTab(Int32 index, String title, IWindowControl content)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void NextTab()
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void PreviousTab()
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveTab(Int32 index)
  method Boolean RemoveTab(String title)
  method Void RemoveTabAt(Int32 index)
  method Void SetTabContent(Int32 index, IWindowControl newContent)
  method Void SetTabTitle(Int32 index, String newTitle)
  method Boolean SwitchToTab(String title)

### enum TabHeaderStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Classic, Separator, AccentedSeparator

### class TableColumn
  ctor()
  ctor(String header)
  ctor(String header, TextJustification alignment)
  ctor(String header, TextJustification alignment, Nullable<Int32> width)
  prop TextJustification Alignment { get;set; }
  prop IComparer<String> CustomComparer { get;set; }
  prop Comparison<TableRow> CustomRowComparer { get;set; }
  prop String Header { get;set; }
  prop Nullable<Color> HeaderColor { get;set; }
  prop Boolean IsSortable { get;set; }
  prop Boolean NoWrap { get;set; }
  prop Object Tag { get;set; }
  prop Nullable<Int32> Width { get;set; }

### class TableControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IPasteTarget, IColorRoleableControl]
  ctor()
  prop String ActiveFilterText { get; }
  prop Boolean AutoHighlightOnFocus { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Nullable<Color> BorderColor { get;set; }
  prop BorderStyle BorderStyle { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Boolean CellNavigationEnabled { get;set; }
  prop Boolean CheckboxMode { get;set; }
  prop Boolean ClearSelectionOnEmptyClick { get;set; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Int32 ColumnCount { get; }
  prop Boolean ColumnResizeEnabled { get;set; }
  prop IReadOnlyList<TableColumn> Columns { get; }
  prop Nullable<Char> ColumnSeparator { get;set; }
  prop Nullable<Color> ColumnSeparatorColor { get;set; }
  prop Boolean ColumnSeparatorPadded { get;set; }
  prop Nullable<Int32> ContentHeight { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop FilterMode CurrentFilterMode { get; }
  prop SortDirection CurrentSortDirection { get; }
  prop ITableDataSource DataSource { get;set; }
  prop Boolean FilteringEnabled { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean FuzzyFilterEnabled { get;set; }
  prop Boolean HasActiveRowAnimations { get; }
  prop Boolean HasFocus { get; }
  prop Nullable<Color> HeaderBackgroundColor { get;set; }
  prop Nullable<Color> HeaderForegroundColor { get;set; }
  prop Nullable<Int32> Height { get;set; }
  prop ScrollbarVisibility HorizontalScrollbarVisibility { get;set; }
  prop Int32 HorizontalScrollOffset { get;set; }
  prop Boolean HoverEnabled { get;set; }
  prop Boolean InlineEditingEnabled { get;set; }
  prop Boolean IsEditing { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsFiltering { get; }
  prop Boolean MultiSelectEnabled { get;set; }
  prop Boolean Outline { get;set; }
  prop Boolean ReadOnly { get;set; }
  prop Int32 RowCount { get; }
  prop IReadOnlyList<TableRow> Rows { get; }
  prop Boolean ScrollbarGutter { get;set; }
  prop Int32 ScrollOffset { get;set; }
  prop Int32 SelectedColumnIndex { get;set; }
  prop TableRow SelectedRow { get; }
  prop Int32 SelectedRowIndex { get;set; }
  prop Boolean ShowHeader { get;set; }
  prop Boolean ShowRowSeparators { get;set; }
  prop Int32 SortColumnIndex { get; }
  prop Boolean SortingEnabled { get;set; }
  prop String Title { get;set; }
  prop TextJustification TitleAlignment { get;set; }
  prop Boolean TruncationFade { get;set; }
  prop Boolean UseSafeBorder { get;set; }
  prop ScrollbarVisibility VerticalScrollbarVisibility { get;set; }
  prop Boolean WantsMouseEvents { get;set; }
  event EventHandler<ValueTuple<Int32, Int32>> CellActivated
  event AsyncEventHandler<ValueTuple<Int32, Int32>> CellActivatedAsync
  event EventHandler<ValueTuple<Int32, Int32>> CellEditCancelled
  event AsyncEventHandler<ValueTuple<Int32, Int32>> CellEditCancelledAsync
  event EventHandler<ValueTuple<Int32, Int32, String, String>> CellEditCompleted
  event AsyncEventHandler<ValueTuple<Int32, Int32, String, String>> CellEditCompletedAsync
  event EventHandler<String> FilterApplied
  event AsyncEventHandler<String> FilterAppliedAsync
  event EventHandler FilterCleared
  event AsyncEventHandler<EventArgs> FilterClearedAsync
  event EventHandler<String> FilterTextChanged
  event EventHandler<Int32> HeaderClicked
  event AsyncEventHandler<Int32> HeaderClickedAsync
  event EventHandler<Int32> HeaderRightClicked
  event AsyncEventHandler<Int32> HeaderRightClickedAsync
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Int32> MultiSelectionChanged
  event AsyncEventHandler<Int32> MultiSelectionChangedAsync
  event EventHandler<Int32> RowActivated
  event AsyncEventHandler<Int32> RowActivatedAsync
  event EventHandler<Int32> SelectedRowChanged
  event AsyncEventHandler<Int32> SelectedRowChangedAsync
  event EventHandler<TableRow> SelectedRowItemChanged
  event AsyncEventHandler<TableRow> SelectedRowItemChangedAsync
  method Void AddColumn(String header, TextJustification alignment = ..., Nullable<Int32> width = ...)
  method Void AddColumn(TableColumn column)
  method Void AddRow(String[] cells)
  method Void AddRow(TableRow row)
  method Void AddRows(IEnumerable<TableRow> rows)
  method IAnimation AnimateRowRemoval(Int32 rowIndex, TimeSpan duration, EasingFunction easing = ...)
  method IAnimation AnimateRowsRemoval(Int32[] rowIndices, TimeSpan duration, EasingFunction easing = ...)
  method Void ApplyFilter(String filterText)
  method Void ApplyFilter(FilterExpression expression)
  method Void ApplyFilter(CompoundFilterExpression compound)
  method Void ApplyRowAnimationOverlays(CharacterBuffer buffer)
  method Void ClearColumns()
  method Void ClearFilter()
  method Void ClearRows()
  method Void ClearSelection()
  method Void ClearSort()
  method TableControlBuilder Create()
  method Void FilterByColumn(Int32 columnIndex, String value, FilterOperator op = ...)
  method IAnimation FlashCell(Int32 rowIndex, Int32 columnIndex, Color color, TimeSpan duration, EasingFunction easing = ...)
  method IAnimation FlashRow(Int32 rowIndex, Color color, TimeSpan duration, EasingFunction easing = ...)
  method String GetCell(Int32 row, Int32 column)
  method List<TableRow> GetCheckedRows()
  method Int32 GetColumnIndexAt(Int32 x)
  method Size GetLogicalContentSize()
  method TableRow GetRow(Int32 index)
  method List<Int32> GetSelectedIndices()
  method List<TableRow> GetSelectedRows()
  method Int32 GetVisibleRowCount()
  method IAnimation HighlightRow(Int32 rowIndex, Color color, TimeSpan duration, EasingFunction easing = ...)
  method Void InsertRow(Int32 index, String[] cells)
  method Void InsertRow(Int32 index, TableRow row)
  method Void InsertRows(Int32 index, IEnumerable<TableRow> rows)
  method Boolean IsOnHeader(Int32 x, Int32 y)
  method Boolean IsRowSelected(Int32 displayIndex)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Void Paste(String text)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveColumn(Int32 index)
  method Void RemoveRow(Int32 index)
  method Void SelectAll()
  method Void SetColumnAlignment(Int32 index, TextJustification alignment)
  method Void SetColumnWidth(Int32 index, Nullable<Int32> width)
  method Void SetData(IEnumerable<TableRow> rows)
  method Void SortByColumn(Int32 columnIndex)
  method Void ToggleRowSelection(Int32 displayIndex)
  method Void UpdateCell(Int32 row, Int32 column, String value)

### class TableRow
  ctor()
  ctor(String[] cells)
  ctor(IEnumerable<String> cells)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop ObservableCollection<String> Cells { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Boolean IsChecked { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop String Item { get;set; }
  prop Object Tag { get;set; }

### class TabPage
  ctor()
  prop IWindowControl Content { get;set; }
  prop Boolean IsClosable { get;set; }
  prop Object Tag { get;set; }
  prop String Title { get;set; }
  prop String Tooltip { get;set; }

### class TextSelectionChangedEventArgs : EventArgs
  ctor(Boolean hasSelection, String selectedText)
  prop Boolean HasSelection { get; }
  prop String SelectedText { get; }

### class TimePickerControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, ICursorShapeProvider, IColorRoleableControl]
  ctor(String prompt = ...)
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop CultureInfo Culture { get;set; }
  prop Color DisabledForegroundColor { get;set; }
  prop Nullable<Color> FocusedBackgroundColor { get;set; }
  prop Color FocusedForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Nullable<TimeSpan> MaxTime { get;set; }
  prop Nullable<TimeSpan> MinTime { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop String Prompt { get;set; }
  prop Nullable<Color> SegmentBackgroundColor { get;set; }
  prop Color SegmentForegroundColor { get;set; }
  prop Nullable<TimeSpan> SelectedTime { get;set; }
  prop Boolean ShowSeconds { get;set; }
  prop Nullable<Boolean> Use24HourFormat { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<Nullable<TimeSpan>> SelectedTimeChanged
  event AsyncEventHandler<Nullable<TimeSpan>> SelectedTimeChangedAsync
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

### enum TitlePosition : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Top, Bottom

### class ToastContent : PortalContentBase [impl: IWindowControl, IDisposable, IContainer, IDOMPaintable, IMouseAwareControl, IHasPortalBounds, IColorRoleableControl, INotifyPropertyChanged]
  ctor(String message, NotificationSeverity severity, ColorRole role)
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop String Message { get;set; }
  prop Boolean Outline { get;set; }
  prop NotificationSeverity Severity { get;set; }
  prop Boolean Sticky { get;set; }
  event PropertyChangedEventHandler PropertyChanged
  method Rectangle GetPortalBounds()
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void SetBounds(Rectangle bounds)

### class ToolbarControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IInteractiveControl, IFocusableControl, IMouseAwareControl, IContainerControl, ILogicalCursorProvider, ICursorShapeProvider, IFocusScope, IColorRoleableControl]
  ctor()
  prop Nullable<Color> AboveLineColor { get;set; }
  prop Color BackgroundColor { get;set; }
  prop Nullable<Color> BelowLineColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop IContainer Container { get;set; }
  prop Padding ContentPadding { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop ConsoleWindowSystem GetConsoleWindowSystem { get; }
  prop Boolean HasFocus { get; }
  prop Nullable<Int32> Height { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop IReadOnlyList<IWindowControl> Items { get; }
  prop Int32 ItemSpacing { get;set; }
  prop Boolean Outline { get;set; }
  prop Nullable<CursorShape> PreferredCursorShape { get; }
  prop IFocusableControl SavedFocus { get;set; }
  prop Boolean ShowAboveLine { get;set; }
  prop Boolean ShowBelowLine { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean Wrap { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  method Void AddItem(IWindowControl item)
  method Void Clear()
  method ToolbarBuilder Create()
  method IReadOnlyList<IWindowControl> GetChildren()
  method IFocusableControl GetInitialFocus(Boolean backward)
  method Size GetLogicalContentSize()
  method Nullable<Point> GetLogicalCursorPosition()
  method IFocusableControl GetNextFocus(IFocusableControl current, Boolean backward)
  method Nullable<Int32> GetVisibleHeightForControl(IWindowControl control)
  method Void InsertItem(Int32 index, IWindowControl item)
  method Void Invalidate(Invalidation work, IWindowControl callerControl = ...)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RemoveItem(IWindowControl item)
  method Void SetLogicalCursorPosition(Point position)

### class TreeControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl, IColorRoleableControl]
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop ColorRole ColorRole { get;set; }
  prop Nullable<ThemeMode> ColorRoleMode { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Color ForegroundColor { get;set; }
  prop TreeGuide Guide { get;set; }
  prop Boolean HasFocus { get; }
  prop Nullable<Int32> Height { get;set; }
  prop Nullable<Color> HighlightBackgroundColor { get;set; }
  prop Color HighlightForegroundColor { get;set; }
  prop Boolean HoverEnabled { get;set; }
  prop String Indent { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop TreeNode LastRightClickedNode { get; }
  prop Nullable<Int32> MaxVisibleItems { get;set; }
  prop Boolean Outline { get;set; }
  prop ReadOnlyCollection<TreeNode> RootNodes { get; }
  prop ScrollbarVisibility ScrollbarVisibility { get;set; }
  prop Int32 SelectedIndex { get;set; }
  prop TreeNode SelectedNode { get; }
  prop Boolean SelectOnRightClick { get;set; }
  prop Boolean WantsMouseEvents { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler<TreeNodeEventArgs> NodeActivated
  event AsyncEventHandler<TreeNodeEventArgs> NodeActivatedAsync
  event EventHandler<TreeNodeEventArgs> NodeExpandCollapse
  event AsyncEventHandler<TreeNodeEventArgs> NodeExpandCollapseAsync
  event EventHandler<TreeNodeEventArgs> SelectedNodeChanged
  event AsyncEventHandler<TreeNodeEventArgs> SelectedNodeChangedAsync
  method Void AddRootNode(TreeNode node)
  method TreeNode AddRootNode(String text)
  method Void Clear()
  method Void CollapseAll()
  method Boolean EnsureNodeVisible(TreeNode targetNode)
  method Void ExpandAll()
  method TreeNode FindNodeByTag(Object tag)
  method TreeNode FindNodeByText(String text, TreeNode searchRoot = ...)
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method IAnimation PulseNode(TreeNode node, Color color, Int32 pulseCount, TimeSpan pulseDuration)
  method Boolean RemoveRootNode(TreeNode node)
  method Boolean SelectNode(TreeNode node)

### enum TreeGuide : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Line, Ascii, DoubleLine, BoldLine

### class TreeNode [impl: INotifyPropertyChanged]
  ctor(String text)
  prop ReadOnlyCollection<TreeNode> Children { get; }
  prop Boolean IsExpanded { get;set; }
  prop Object Tag { get;set; }
  prop String Text { get;set; }
  prop Nullable<Color> TextColor { get;set; }
  event PropertyChangedEventHandler PropertyChanged
  method TreeNode AddChild(TreeNode node)
  method TreeNode AddChild(String text)
  method Void ClearChildren()
  method Boolean RemoveChild(TreeNode node)

### class ValueMarker
  ctor(Double value, String label, Color arrowColor, Color labelColor, MarkerSide side = ...)
  prop Color ArrowColor { get; }
  prop String Label { get; }
  prop Color LabelColor { get; }
  prop MarkerSide Side { get; }
  prop Double Value { get; }

### class VideoControl : BaseControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IInteractiveControl, IFocusableControl, IMouseAwareControl]
  ctor()
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Double CurrentTime { get; }
  prop Double DurationSeconds { get; }
  prop VideoRenderMode EffectiveRenderMode { get; }
  prop String ErrorMessage { get;set; }
  prop String FilePath { get;set; }
  prop Int64 FrameCount { get; }
  prop Boolean HasFocus { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean Looping { get;set; }
  prop Boolean OverlayEnabled { get;set; }
  prop VideoPlaybackState PlaybackState { get;set; }
  prop VideoRenderMode RenderMode { get;set; }
  prop String Source { get;set; }
  prop Int32 TargetFps { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler PlaybackEnded
  event AsyncEventHandler<EventArgs> PlaybackEndedAsync
  event EventHandler<VideoPlaybackState> PlaybackStateChanged
  event AsyncEventHandler<VideoPlaybackState> PlaybackStateChangedAsync
  method Void CycleRenderMode()
  method Size GetLogicalContentSize()
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)
  method Void Pause()
  method Void Play()
  method Void PlayFile(String filePath)
  method Boolean ProcessKey(ConsoleKeyInfo keyInfo)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void RefreshKittyImage()
  method Void Stop()
  method Void Stream(String url)
  method Void TogglePlayPause()

### class WizardControl : FlowControl [impl: IWindowControl, IDisposable, IDOMPaintable, INotifyPropertyChanged, IContainer, IContainerControl, IControlHost, IColorRoleableControl, IGridSource, IFillReportsMinimumHeight, IInteractiveControl, IFocusableControl, IMouseAwareControl, IFocusScope, ILogicalCursorProvider, ICursorShapeProvider]
  ctor()

### enum WrapMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: NoWrap, Wrap, WrapWords

## namespace SharpConsoleUI.Controls.Terminal
### class TerminalControl [impl: IWindowControl, IDisposable, IDOMPaintable, IInteractiveControl, IFocusableControl, IMouseAwareControl]
  prop Int32 ActualHeight { get; }
  prop Int32 ActualWidth { get; }
  prop Int32 ActualX { get; }
  prop Int32 ActualY { get; }
  prop Boolean CanFocusWithMouse { get; }
  prop Boolean CanReceiveFocus { get; }
  prop IContainer Container { get;set; }
  prop Nullable<Int32> ContentWidth { get; }
  prop Boolean HasFocus { get; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Boolean IsDisposed { get; }
  prop Boolean IsEnabled { get;set; }
  prop Margin Margin { get;set; }
  prop String Name { get;set; }
  prop Int32 ProcessId { get; }
  prop StickyPosition StickyPosition { get;set; }
  prop Object Tag { get;set; }
  prop String Title { get; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Boolean Visible { get;set; }
  prop Boolean WantsMouseEvents { get; }
  prop Boolean WantsTabKey { get; }
  prop Nullable<Int32> Width { get;set; }
  event EventHandler<MouseEventArgs> MouseClick
  event EventHandler<MouseEventArgs> MouseDoubleClick
  event EventHandler<MouseEventArgs> MouseEnter
  event EventHandler<MouseEventArgs> MouseLeave
  event EventHandler<MouseEventArgs> MouseMove
  event EventHandler<MouseEventArgs> MouseRightClick
  event EventHandler ProcessExited
  event AsyncEventHandler<EventArgs> ProcessExitedAsync
  method Void Dispose()
  method Size GetLogicalContentSize()
  method Void Invalidate(Invalidation work)
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void NudgeOnNextResize()
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean ProcessKey(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)

## namespace SharpConsoleUI.Core
### class ActivationBlockedEventArgs : EventArgs
  ctor(Window targetWindow, Window blockingModal)
  prop Window BlockingModal { get; }
  prop Window TargetWindow { get; }

### static class AsyncEvent
  method Void Raise(EventHandler<TArgs> sync, AsyncEventHandler<TArgs> async, Object sender, TArgs args, ILogService log)
  method Void Raise(EventHandler sync, AsyncEventHandler<EventArgs> async, Object sender, EventArgs args, ILogService log)

### class AsyncEventHandler<TArgs> : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Object sender, TArgs args, AsyncCallback callback, Object object)
  method Task EndInvoke(IAsyncResult result)
  method Task Invoke(Object sender, TArgs args)

### class ButtonColorSet [impl: IEquatable<ButtonColorSet>]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsFocused { get;set; }
  method ButtonColorSet <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(ButtonColorSet other)
  method ButtonColorSet FromTheme(ITheme theme, Boolean isFocused, Boolean isEnabled)
  method Int32 GetHashCode()
  method String ToString()

### enum CursorBlink : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Steady, Blinking, TerminalDefault

### enum CursorShape : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Block, Underline, VerticalBar, Hidden

### class CursorState [impl: IEquatable<CursorState>]
  ctor(Boolean isVisible = ..., Nullable<Point> absolutePosition = ..., Nullable<Point> logicalPosition = ..., IWindowControl ownerControl = ..., Window ownerWindow = ..., CursorShape shape = ..., CursorBlink blink = ...)
  prop Point AbsolutePosition { get;set; }
  prop CursorBlink Blink { get;set; }
  prop Boolean IsVisible { get;set; }
  prop Nullable<Point> LogicalPosition { get;set; }
  prop IWindowControl OwnerControl { get;set; }
  prop Window OwnerWindow { get;set; }
  prop CursorShape Shape { get;set; }
  prop DateTime UpdateTime { get;set; }
  method CursorState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(CursorState other)
  method Int32 GetHashCode()
  method Boolean HasOwnerChanged(CursorState other)
  method Boolean HasPositionChanged(CursorState other)
  method Boolean HasVisibilityChanged(CursorState other)
  method String ToString()

### class CursorStateChangedEventArgs : EventArgs
  ctor(CursorState previousState, CursorState newState)
  prop CursorState NewState { get; }
  prop Boolean OwnerChanged { get; }
  prop Boolean PositionChanged { get; }
  prop CursorState PreviousState { get; }
  prop Boolean VisibilityChanged { get; }

### class CursorStateService [impl: IDisposable]
  ctor(IConsoleDriver driver)
  prop CursorState CurrentState { get; }
  event EventHandler OwnerChanged
  event EventHandler PositionChanged
  event EventHandler<CursorStateChangedEventArgs> StateChanged
  event EventHandler VisibilityChanged
  method Boolean ApplyCursorToConsole(Int32 screenWidth, Int32 screenHeight)
  method Void ClearHistory()
  method Void Dispose()
  method String GetDebugInfo()
  method IReadOnlyList<CursorState> GetHistory()
  method Void HideCursor()
  method Void InvalidatePhysicalCursor()
  method Void SetShape(CursorShape shape)
  method Void SetVisible(Boolean visible)
  method Void UpdateFromWindowSystem(Window ownerWindow, Nullable<Point> logicalPosition, Nullable<Point> absolutePosition, IWindowControl ownerControl, CursorShape shape = ..., CursorBlink blink = ...)

### class DesktopBackgroundService [impl: IDisposable]
  ctor(Func<ITheme> getTheme, Action onDesktopDirty)
  prop CharacterBuffer Buffer { get; }
  prop DesktopBackgroundConfig Config { get;set; }
  prop Boolean HasBuffer { get; }
  method Void BlitRegion(CharacterBuffer target, Int32 srcX, Int32 srcY, Int32 width, Int32 height)
  method Void Dispose()
  method Void Invalidate()
  method Void OnThemeChanged()
  method Void Render(Int32 width, Int32 height)

### class DesktopPortal
  prop Rectangle Bounds { get;set; }
  prop Point BufferOrigin { get; }
  prop Size BufferSize { get; }
  prop Boolean ConsumeClickOnDismiss { get; }
  prop IWindowControl Content { get; }
  prop Boolean DimBackground { get; }
  prop Boolean DismissOnClickOutside { get; }
  prop Boolean HasRendered { get; }
  prop String Id { get; }
  prop Action OnDismiss { get; }
  prop IWindowControl Owner { get; }
  prop LayoutNode RootNode { get; }
  prop Int32 ZOrder { get; }

### class DesktopPortalOptions [impl: IEquatable<DesktopPortalOptions>]
  ctor(IWindowControl Content, Rectangle Bounds, Boolean DismissOnClickOutside = ..., Boolean ConsumeClickOnDismiss = ..., Boolean DimBackground = ..., Action OnDismiss = ..., IWindowControl Owner = ..., Nullable<Size> BufferSize = ..., Nullable<Point> BufferOrigin = ...)
  prop Rectangle Bounds { get;set; }
  prop Nullable<Point> BufferOrigin { get;set; }
  prop Nullable<Size> BufferSize { get;set; }
  prop Boolean ConsumeClickOnDismiss { get;set; }
  prop IWindowControl Content { get;set; }
  prop Boolean DimBackground { get;set; }
  prop Boolean DismissOnClickOutside { get;set; }
  prop Action OnDismiss { get;set; }
  prop IWindowControl Owner { get;set; }
  method DesktopPortalOptions <Clone>$()
  method Void Deconstruct(IWindowControl& Content, Rectangle& Bounds, Boolean& DismissOnClickOutside, Boolean& ConsumeClickOnDismiss, Boolean& DimBackground, Action& OnDismiss, IWindowControl& Owner, Nullable`1& BufferSize, Nullable`1& BufferOrigin)
  method Boolean Equals(Object obj)
  method Boolean Equals(DesktopPortalOptions other)
  method Int32 GetHashCode()
  method String ToString()

### class DesktopPortalService
  ctor(ILogService logService, ConsoleWindowSystem windowSystem)
  prop Boolean HasPortals { get; }
  prop IReadOnlyList<DesktopPortal> Portals { get; }
  prop DesktopPortal TopPortal { get; }
  method Boolean AnyPortalDirty()
  method DesktopPortal CreatePortal(DesktopPortalOptions options)
  method Void DismissAllPortals()
  method DesktopPortal HitTest(Point point)
  method Void RemovePortal(DesktopPortal portal)

### class DisposableManager [impl: IDisposable, IAsyncDisposable]
  ctor()
  prop Boolean IsDisposed { get; }
  method DisposalScope CreateScope()
  method Void Dispose()
  method ValueTask DisposeAsync()
  method T Register(T disposable)
  method T RegisterAsync(T asyncDisposable)
  method Void RegisterDisposalAction(Action disposalAction)
  method Void RegisterDisposalTask(Func<Task> disposalTask)

### static class DisposableManagerExtensions
  method T RegisterIfAsyncDisposable(DisposableManager manager, T obj)
  method T RegisterIfDisposable(DisposableManager manager, T obj)

### class DisposalScope [impl: IDisposable, IAsyncDisposable]
  prop Boolean IsDisposed { get; }
  method Void Dispose()
  method ValueTask DisposeAsync()
  method T Register(T disposable)
  method T RegisterAsync(T asyncDisposable)
  method Void RegisterDisposalAction(Action disposalAction)

### class DragState [impl: IEquatable<DragState>]
  ctor(Window Window, Point StartMousePos, Point StartWindowPos)
  prop Point StartMousePos { get;set; }
  prop Point StartWindowPos { get;set; }
  prop Window Window { get;set; }
  method DragState <Clone>$()
  method Void Deconstruct(Window& Window, Point& StartMousePos, Point& StartWindowPos)
  method Boolean Equals(Object obj)
  method Boolean Equals(DragState other)
  method Int32 GetHashCode()
  method String ToString()

### enum EditChangeReason : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Programmatic, Keyboard, Mouse, Paste, UndoRedo

### class EditOperation [impl: IEquatable<EditOperation>]
  ctor()
  prop TextPosition CursorBefore { get;set; }
  prop TextPosition Position { get;set; }
  prop String ReplacedText { get;set; }
  prop TextSelection SelectionBefore { get;set; }
  prop String Text { get;set; }
  prop DateTime Timestamp { get;set; }
  prop EditOperationType Type { get;set; }
  method EditOperation <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(EditOperation other)
  method Int32 GetHashCode()
  method String ToString()

### enum EditOperationType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Insert, Delete, Replace

### class EditState [impl: IEquatable<EditState>]
  ctor()
  prop TextPosition CursorPosition { get;set; }
  prop Boolean HasSelection { get;set; }
  prop Int32 HorizontalScrollOffset { get;set; }
  prop Boolean IsEditing { get;set; }
  prop Boolean IsReadOnly { get;set; }
  prop Int32 LineCount { get;set; }
  prop Point ScrollPosition { get; }
  prop TextSelection Selection { get;set; }
  prop DateTime UpdateTime { get;set; }
  prop Int32 VerticalScrollOffset { get;set; }
  method EditState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(EditState other)
  method Int32 GetHashCode()
  method String ToString()

### class EditStateChangedEventArgs : EventArgs
  ctor(IWindowControl control, EditState previousState, EditState newState, EditChangeReason reason)
  prop IWindowControl Control { get; }
  prop Boolean CursorChanged { get; }
  prop EditState NewState { get; }
  prop EditState PreviousState { get; }
  prop EditChangeReason Reason { get; }
  prop Boolean ScrollChanged { get; }
  prop Boolean SelectionChanged { get; }

### class FocusChangedEventArgs [impl: IEquatable<FocusChangedEventArgs>]
  ctor(IFocusableControl Previous, IFocusableControl Current, FocusReason Reason)
  prop IFocusableControl Current { get;set; }
  prop IFocusableControl Previous { get;set; }
  prop FocusReason Reason { get;set; }
  method FocusChangedEventArgs <Clone>$()
  method Void Deconstruct(IFocusableControl& Previous, IFocusableControl& Current, FocusReason& Reason)
  method Boolean Equals(Object obj)
  method Boolean Equals(FocusChangedEventArgs other)
  method Int32 GetHashCode()
  method String ToString()

### class FocusManager
  ctor(Window window)
  prop IFocusableControl FocusedControl { get;set; }
  prop IReadOnlyList<IWindowControl> FocusPath { get;set; }
  event EventHandler<FocusChangedEventArgs> FocusChanged
  method Void HandleClick(IWindowControl hit)
  method Boolean IsFocused(IFocusableControl control)
  method Boolean IsInFocusPath(IWindowControl control)
  method Void MoveFocus(Boolean backward)
  method Void SetFocus(IFocusableControl control, FocusReason reason)

### interface ICursorBlinkProvider
  prop Nullable<CursorBlink> PreferredCursorBlink { get; }

### interface ICursorShapeProvider
  prop Nullable<CursorShape> PreferredCursorShape { get; }

### class IdleStateEventArgs : EventArgs
  ctor(Boolean isIdle, TimeSpan idleDuration)
  prop TimeSpan IdleDuration { get; }
  prop Boolean IsIdle { get; }

### class InputStateService [impl: IDisposable]
  ctor()
  prop Boolean HasPendingInput { get; }
  prop Boolean IsIdle { get; }
  prop DateTime LastKeyTime { get; }
  prop ConsoleModifiers LastModifiers { get; }
  prop Int32 PendingInputCount { get; }
  prop TimeSpan TimeSinceLastKey { get; }
  prop Action WakeCallback { get;set; }
  prop Boolean WasAltHeld { get; }
  prop Boolean WasControlHeld { get; }
  prop Boolean WasShiftHeld { get; }
  event EventHandler<IdleStateEventArgs> IdleStateChanged
  event EventHandler<KeyPressEventArgs> KeyPressed
  method Void ClearHistory()
  method Void ClearQueue()
  method Nullable<ConsoleKeyInfo> DequeueKey()
  method Void Dispose()
  method Void EnqueueKey(ConsoleKeyInfo key)
  method Void EnqueuePaste(String text)
  method String GetDebugInfo()
  method IReadOnlyList<ValueTuple<ConsoleKeyInfo, DateTime>> GetHistory()
  method IReadOnlyList<ConsoleKeyInfo> GetLastKeys(Int32 count)
  method Int32 GetRecommendedSleepDuration(Int32 minSleep = ..., Int32 maxSleep = ...)
  method Nullable<ConsoleKeyInfo> PeekKey()
  method Int32 ProcessAll(Func<ConsoleKeyInfo, Boolean> handler)
  method Boolean TryDequeuePaste(String& text)
  method Void UpdateIdleState()

### class InteractionState [impl: IEquatable<InteractionState>]
  ctor()
  prop DragState Drag { get;set; }
  prop Boolean IsDragging { get;set; }
  prop Boolean IsResizing { get;set; }
  prop ResizeState Resize { get;set; }
  method InteractionState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(InteractionState other)
  method Int32 GetHashCode()
  method InteractionState StartDrag(Window window, Point mousePos, Point windowPos)
  method InteractionState StartResize(Window window, ResizeDirection direction, Point mousePos, Size windowSize, Point windowPos)
  method String ToString()

### class InteractionStateChangedEventArgs : EventArgs
  ctor(InteractionState previousState, InteractionState newState)
  prop Boolean DragEnded { get; }
  prop Boolean DragStarted { get; }
  prop InteractionState NewState { get; }
  prop InteractionState PreviousState { get; }
  prop Boolean ResizeEnded { get; }
  prop Boolean ResizeStarted { get; }

### interface IToastScheduler
  method Void Schedule(Int32 delayMs, Action callback)

### class KeyPressEventArgs : EventArgs
  ctor(ConsoleKeyInfo keyInfo)
  prop Boolean Handled { get;set; }
  prop ConsoleKeyInfo KeyInfo { get; }
  prop DateTime Timestamp { get; }

### class LayoutAllocation [impl: IEquatable<LayoutAllocation>]
  ctor()
  prop Int32 AllocatedHeight { get;set; }
  prop Int32 AllocatedWidth { get;set; }
  prop Boolean IsBelowMinimum { get;set; }
  prop DateTime UpdateTime { get;set; }
  method LayoutAllocation <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutAllocation other)
  method Int32 GetHashCode()
  method String ToString()

### enum LayoutChangeReason : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Programmatic, WindowResize, ContainerResize, SiblingChange, ContentSizeChange, RequirementsChange, Initial

### class LayoutRequirements [impl: IEquatable<LayoutRequirements>]
  ctor()
  prop Int32 EffectiveMaxHeight { get; }
  prop Int32 EffectiveMaxWidth { get; }
  prop Int32 EffectiveMinHeight { get; }
  prop Int32 EffectiveMinWidth { get; }
  prop Double FlexFactor { get;set; }
  prop Nullable<Int32> Height { get;set; }
  prop HorizontalAlignment HorizontalAlignment { get;set; }
  prop Boolean IsFixed { get; }
  prop Boolean IsStretch { get; }
  prop Nullable<Int32> MaxHeight { get;set; }
  prop Nullable<Int32> MaxWidth { get;set; }
  prop Nullable<Int32> MinHeight { get;set; }
  prop Nullable<Int32> MinWidth { get;set; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  prop Nullable<Int32> Width { get;set; }
  method LayoutRequirements <Clone>$()
  method Int32 ClampHeight(Int32 height)
  method Int32 ClampWidth(Int32 width)
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutRequirements other)
  method LayoutRequirements Fixed(Int32 width, HorizontalAlignment alignment = ...)
  method LayoutRequirements Fixed(Int32 width, Int32 height, HorizontalAlignment horizontalAlignment = ..., VerticalAlignment verticalAlignment = ...)
  method LayoutRequirements Flexible(Nullable<Int32> minWidth = ..., Nullable<Int32> maxWidth = ..., HorizontalAlignment alignment = ...)
  method Int32 GetHashCode()
  method LayoutRequirements Stretch()
  method String ToString()

### class LayoutState [impl: IEquatable<LayoutState>]
  ctor()
  prop Nullable<Int32> ActualHeight { get;set; }
  prop LayoutAllocation Allocation { get;set; }
  prop Nullable<Int32> AvailableHeight { get;set; }
  prop Nullable<Int32> AvailableWidth { get;set; }
  prop Nullable<Int32> ContentWidth { get;set; }
  prop LayoutRequirements Requirements { get;set; }
  prop DateTime UpdateTime { get;set; }
  method LayoutState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutState other)
  method Int32 GetHashCode()
  method Boolean HasSpaceChanged(Nullable<Int32> newWidth, Nullable<Int32> newHeight)
  method Boolean NeedsRerender(Nullable<Int32> newWidth, Nullable<Int32> newHeight)
  method String ToString()

### enum MainLoopPhase : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Unknown, Input, Drain, Render, Idle

### class ModalState [impl: IEquatable<ModalState>]
  ctor()
  prop Boolean HasModals { get; }
  prop Int32 ModalCount { get; }
  prop IReadOnlyDictionary<Window, Window> ModalParents { get;set; }
  prop IReadOnlyList<Window> ModalStack { get;set; }
  prop Window TopmostModal { get; }
  prop DateTime UpdateTime { get;set; }
  method ModalState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(ModalState other)
  method Int32 GetHashCode()
  method String ToString()

### class ModalStateChangedEventArgs : EventArgs
  ctor(ModalState previousState, ModalState newState, Window openedModal = ..., Window closedModal = ...)
  prop Window ClosedModal { get; }
  prop ModalState NewState { get; }
  prop Window OpenedModal { get; }
  prop ModalState PreviousState { get; }

### class ModalStateService [impl: IDisposable]
  ctor(ILogService logService = ...)
  prop ModalState CurrentState { get; }
  prop Boolean HasModals { get; }
  prop Int32 ModalCount { get; }
  prop Window TopmostModal { get; }
  event EventHandler<ActivationBlockedEventArgs> ActivationBlocked
  event EventHandler<ModalStateChangedEventArgs> ModalClosed
  event EventHandler<ModalStateChangedEventArgs> ModalOpened
  event EventHandler<ModalStateChangedEventArgs> StateChanged
  method Void ClearHistory()
  method Void Dispose()
  method Window GetBlockingModal(Window targetWindow)
  method String GetDebugInfo()
  method Window GetDeepestModalChild(Window parent)
  method Window GetEffectiveActivationTarget(Window targetWindow)
  method IReadOnlyList<ModalState> GetHistory()
  method IReadOnlyList<Window> GetModalChildren(Window parent)
  method Window GetModalParent(Window modal)
  method Boolean HasOrphanModals()
  method Boolean IsActivationBlocked(Window targetWindow)
  method Boolean IsModal(Window window)
  method Void PopModal(Window modal)
  method Void PushModal(Window modal, Window parent)

### class NotificationEventArgs : EventArgs
  ctor(NotificationInfo notification, NotificationState previousState, NotificationState currentState)
  prop NotificationState CurrentState { get; }
  prop NotificationInfo Notification { get; }
  prop NotificationState PreviousState { get; }

### class NotificationInfo [impl: IEquatable<NotificationInfo>]
  ctor(String Id, Window Window, String Title, String Message, NotificationSeverity Severity, DateTime CreatedAt, Nullable<Int32> TimeoutMs, Boolean IsModal)
  prop DateTime CreatedAt { get;set; }
  prop String Id { get;set; }
  prop Boolean IsModal { get;set; }
  prop String Message { get;set; }
  prop NotificationSeverity Severity { get;set; }
  prop Nullable<Int32> TimeoutMs { get;set; }
  prop String Title { get;set; }
  prop Window Window { get;set; }
  method NotificationInfo <Clone>$()
  method Void Deconstruct(String& Id, Window& Window, String& Title, String& Message, NotificationSeverity& Severity, DateTime& CreatedAt, Nullable`1& TimeoutMs, Boolean& IsModal)
  method Boolean Equals(Object obj)
  method Boolean Equals(NotificationInfo other)
  method Int32 GetHashCode()
  method String ToString()

### class NotificationSeverity
  prop String Icon { get; }
  prop String Name { get; }
  prop NotificationSeverityEnum Severity { get; }
  method Color ActiveBorderForegroundColor(ConsoleWindowSystem consoleWindowSystem)
  method Color ActiveTitleForegroundColor(ConsoleWindowSystem consoleWindowSystem)
  method NotificationSeverity FromSeverity(NotificationSeverityEnum severity)
  method Color InactiveBorderForegroundColor(ConsoleWindowSystem consoleWindowSystem)
  method Color InactiveTitleForegroundColor(ConsoleWindowSystem consoleWindowSystem)
  method Color WindowBackgroundColor(ConsoleWindowSystem consoleWindowSystem)

### enum NotificationSeverityEnum : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Danger, Info, None, Success, Warning

### class NotificationState [impl: IEquatable<NotificationState>]
  ctor(IReadOnlyList<NotificationInfo> ActiveNotifications, Int32 TotalShown, Int32 TotalDismissed)
  prop Int32 ActiveCount { get; }
  prop IReadOnlyList<NotificationInfo> ActiveNotifications { get;set; }
  prop NotificationState Empty { get; }
  prop Boolean HasNotifications { get; }
  prop Int32 TotalDismissed { get;set; }
  prop Int32 TotalShown { get;set; }
  method NotificationState <Clone>$()
  method Void Deconstruct(IReadOnlyList`1& ActiveNotifications, Int32& TotalShown, Int32& TotalDismissed)
  method Boolean Equals(Object obj)
  method Boolean Equals(NotificationState other)
  method Int32 GetHashCode()
  method String ToString()

### class NotificationStateService [impl: IDisposable]
  ctor(ConsoleWindowSystem windowSystem, ILogService logService = ...)
  prop Int32 ActiveCount { get; }
  prop IReadOnlyList<NotificationInfo> ActiveNotifications { get; }
  prop NotificationState CurrentState { get; }
  prop Boolean HasNotifications { get; }
  event EventHandler AllNotificationsDismissed
  event EventHandler<NotificationEventArgs> NotificationDismissed
  event EventHandler<NotificationEventArgs> NotificationShown
  event EventHandler<NotificationState> StateChanged
  method Void DismissAll()
  method Boolean DismissNotification(String notificationId)
  method Boolean DismissNotification(Window window)
  method Void Dispose()
  method NotificationInfo GetNotification(String notificationId)
  method Boolean NotificationExists(String notificationId)
  method String ShowNotification(String title, String message, NotificationSeverity severity, Boolean blockUi = ..., Nullable<Int32> timeout = ..., Window parentWindow = ...)

### class PanelStateService
  ctor(ILogService logService, Func<ConsoleWindowSystem> getWindowSystem)
  prop Panel BottomPanel { get; }
  prop String BottomStatus { set; }
  prop Boolean IsDirty { get; }
  prop Boolean ShowBottomPanel { get;set; }
  prop Boolean ShowTopPanel { get;set; }
  prop Panel TopPanel { get; }
  prop String TopStatus { set; }
  method Void InitializePanels(ConsoleWindowSystemOptions options)
  method Void MarkDirty()

### class PluginEventArgs : EventArgs
  ctor(IPlugin plugin)
  prop PluginInfo Info { get; }
  prop IPlugin Plugin { get; }

### class PluginState [impl: IEquatable<PluginState>]
  ctor(Int32 LoadedPluginCount, Int32 RegisteredServiceCount, Int32 RegisteredControlCount, Int32 RegisteredWindowCount, IReadOnlyList<String> PluginNames)
  prop Int32 LoadedPluginCount { get;set; }
  prop IReadOnlyList<String> PluginNames { get;set; }
  prop Int32 RegisteredControlCount { get;set; }
  prop Int32 RegisteredServiceCount { get;set; }
  prop Int32 RegisteredWindowCount { get;set; }
  method PluginState <Clone>$()
  method Void Deconstruct(Int32& LoadedPluginCount, Int32& RegisteredServiceCount, Int32& RegisteredControlCount, Int32& RegisteredWindowCount, IReadOnlyList`1& PluginNames)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginState other)
  method Int32 GetHashCode()
  method String ToString()

### class PluginStateChangedEventArgs : EventArgs
  ctor(PluginState previousState, PluginState newState)
  prop PluginState NewState { get; }
  prop PluginState PreviousState { get; }

### class PluginStateService [impl: IDisposable]
  ctor(ConsoleWindowSystem windowSystem, ILogService logService = ...)
  prop PluginState CurrentState { get; }
  prop IReadOnlyList<IPlugin> LoadedPlugins { get; }
  prop IReadOnlyCollection<String> RegisteredActionProviderNames { get; }
  prop IReadOnlyCollection<String> RegisteredControlNames { get; }
  prop IReadOnlyCollection<Type> RegisteredLegacyServiceTypes { get; }
  prop IReadOnlyCollection<String> RegisteredServiceNames { get; }
  prop IReadOnlyCollection<IPluginService> RegisteredServices { get; }
  prop IReadOnlyCollection<String> RegisteredWindowNames { get; }
  event EventHandler<PluginEventArgs> PluginLoaded
  event EventHandler<PluginEventArgs> PluginUnloaded
  event EventHandler<ServiceRegisteredEventArgs> ServiceRegistered
  event EventHandler<ServiceUnregisteredEventArgs> ServiceUnregistered
  event EventHandler<PluginStateChangedEventArgs> StateChanged
  method IWindowControl CreateControl(String name)
  method Window CreateWindow(String name)
  method Void Dispose()
  method Void ExecutePluginAction(String providerName, String actionName, Dictionary<String, Object> context = ...)
  method IPluginActionProvider GetActionProvider(String providerName)
  method IPlugin GetPlugin(String name)
  method T GetService()
  method IPluginService GetService(String serviceName)
  method Boolean HasService(String serviceName)
  method Boolean IsPluginLoaded(String name)
  method Void LoadPlugin(IPlugin plugin)
  method Void LoadPlugin()
  method Void UnloadPlugin(IPlugin plugin)

### class RecoveredEventArgs : EventArgs
  ctor(TimeSpan wasStalledFor, DateTime timestampUtc, Boolean fullRefresh)
  prop Boolean FullRefresh { get;set; }
  prop DateTime TimestampUtc { get; }
  prop TimeSpan WasStalledFor { get; }

### class RegistryStateService [impl: IDisposable]
  ctor(AppRegistry registry)
  method Void Dispose()
  method Void Load()
  method RegistrySection OpenSection(String path)
  method Void Save()

### class ResizeState [impl: IEquatable<ResizeState>]
  ctor(Window Window, ResizeDirection Direction, Point StartMousePos, Size StartWindowSize, Point StartWindowPos)
  prop ResizeDirection Direction { get;set; }
  prop Point StartMousePos { get;set; }
  prop Point StartWindowPos { get;set; }
  prop Size StartWindowSize { get;set; }
  prop Window Window { get;set; }
  method ResizeState <Clone>$()
  method Void Deconstruct(Window& Window, ResizeDirection& Direction, Point& StartMousePos, Size& StartWindowSize, Point& StartWindowPos)
  method Boolean Equals(Object obj)
  method Boolean Equals(ResizeState other)
  method Int32 GetHashCode()
  method String ToString()

### class ScrollChangedEventArgs : EventArgs
  ctor(Object scrollable, ScrollState previousState, ScrollState newState, ScrollChangeReason reason)
  prop Int32 HorizontalDelta { get; }
  prop Boolean HorizontalOffsetChanged { get; }
  prop ScrollState NewState { get; }
  prop ScrollState PreviousState { get; }
  prop ScrollChangeReason Reason { get; }
  prop Object Scrollable { get; }
  prop Int32 VerticalDelta { get; }
  prop Boolean VerticalOffsetChanged { get; }

### enum ScrollChangeReason : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Programmatic, Keyboard, MouseWheel, Scrollbar, ScrollIntoView, ContentChange

### class ScrollState [impl: IEquatable<ScrollState>]
  ctor()
  prop Boolean CanScrollHorizontally { get; }
  prop Boolean CanScrollVertically { get; }
  prop Int32 ContentHeight { get;set; }
  prop Int32 ContentWidth { get;set; }
  prop Int32 HorizontalOffset { get;set; }
  prop Double HorizontalProgress { get; }
  prop Int32 MaxHorizontalOffset { get; }
  prop Int32 MaxVerticalOffset { get; }
  prop Point Position { get; }
  prop DateTime UpdateTime { get;set; }
  prop Int32 VerticalOffset { get;set; }
  prop Double VerticalProgress { get; }
  prop Int32 ViewportHeight { get;set; }
  prop Int32 ViewportWidth { get;set; }
  method ScrollState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(ScrollState other)
  method Int32 GetHashCode()
  method Boolean IsColumnVisible(Int32 column)
  method Boolean IsRowVisible(Int32 row)
  method String ToString()

### class SelectionChangedEventArgs [impl: IEquatable<SelectionChangedEventArgs>]
  ctor(ISelectableControl Active, String SelectedText)
  prop ISelectableControl Active { get;set; }
  prop String SelectedText { get;set; }
  method SelectionChangedEventArgs <Clone>$()
  method Void Deconstruct(ISelectableControl& Active, String& SelectedText)
  method Boolean Equals(Object obj)
  method Boolean Equals(SelectionChangedEventArgs other)
  method Int32 GetHashCode()
  method String ToString()

### class SelectionManager
  ctor(Window window)
  prop ISelectableControl ActiveSelection { get;set; }
  prop Boolean HasSelection { get; }
  event EventHandler<SelectionChangedEventArgs> SelectionChanged
  method Void ClearSelection()
  method String GetSelectedText()
  method Void SetActiveSelection(ISelectableControl control)

### class ServiceRegisteredEventArgs : EventArgs
  ctor(String serviceName, IPluginService service)
  prop IPluginService Service { get; }
  prop String ServiceName { get; }

### class ServiceUnregisteredEventArgs : EventArgs
  ctor(String serviceName)
  prop String ServiceName { get; }

### class SettingsGroupBuilder
  ctor()
  method SettingsGroupBuilder AddPage(String name, String icon = ..., String subtitle = ..., Action<ScrollablePanelControl> content = ...)

### class SettingsGroupRegistration [impl: IEquatable<SettingsGroupRegistration>]
  ctor(String Name, Color AccentColor, List<SettingsPageRegistration> Pages)
  prop Color AccentColor { get;set; }
  prop String Name { get;set; }
  prop List<SettingsPageRegistration> Pages { get;set; }
  method SettingsGroupRegistration <Clone>$()
  method Void Deconstruct(String& Name, Color& AccentColor, List`1& Pages)
  method Boolean Equals(Object obj)
  method Boolean Equals(SettingsGroupRegistration other)
  method Int32 GetHashCode()
  method String ToString()

### class SettingsPageRegistration [impl: IEquatable<SettingsPageRegistration>]
  ctor(String Name, String Icon, String Subtitle, Action<ScrollablePanelControl> ContentFactory)
  prop Action<ScrollablePanelControl> ContentFactory { get;set; }
  prop String Icon { get;set; }
  prop String Name { get;set; }
  prop String Subtitle { get;set; }
  method SettingsPageRegistration <Clone>$()
  method Void Deconstruct(String& Name, String& Icon, String& Subtitle, Action`1& ContentFactory)
  method Boolean Equals(Object obj)
  method Boolean Equals(SettingsPageRegistration other)
  method Int32 GetHashCode()
  method String ToString()

### class SettingsRegistrationService
  ctor()
  prop IReadOnlyList<SettingsGroupRegistration> Groups { get; }
  method Void RegisterGroup(String name, Color accentColor, Action<SettingsGroupBuilder> configure)
  method Void RegisterPage(String name, String icon = ..., String subtitle = ..., Action<ScrollablePanelControl> content = ...)
  method Void UnregisterGroup(String name)

### class TaskToastScheduler [impl: IToastScheduler]
  ctor(Action<Action> postToUiThread)
  method Void Schedule(Int32 delayMs, Action callback)

### class TextChangedEventArgs : EventArgs
  ctor(IWindowControl control, EditOperation operation)
  prop IWindowControl Control { get; }
  prop EditOperation Operation { get; }

### class TextPosition [impl: IEquatable<TextPosition>]
  ctor(Int32 Line, Int32 Column)
  prop Int32 Column { get;set; }
  prop Int32 Line { get;set; }
  method TextPosition <Clone>$()
  method Void Deconstruct(Int32& Line, Int32& Column)
  method Boolean Equals(Object obj)
  method Boolean Equals(TextPosition other)
  method Int32 GetHashCode()
  method Boolean IsAfter(TextPosition other)
  method Boolean IsBefore(TextPosition other)
  method String ToString()

### class TextSelection [impl: IEquatable<TextSelection>]
  ctor(TextPosition Start, TextPosition End)
  prop TextPosition End { get;set; }
  prop Boolean IsEmpty { get; }
  prop TextPosition NormalizedEnd { get; }
  prop TextPosition NormalizedStart { get; }
  prop TextPosition Start { get;set; }
  method TextSelection <Clone>$()
  method Void Deconstruct(TextPosition& Start, TextPosition& End)
  method Boolean Equals(Object obj)
  method Boolean Equals(TextSelection other)
  method Int32 GetHashCode()
  method String ToString()

### class ThemeChangedEventArgs : EventArgs
  ctor(ITheme previousTheme, ITheme newTheme)
  prop ITheme NewTheme { get; }
  prop ITheme PreviousTheme { get; }

### class ThemeRegistryStateService
  ctor()
  prop Int32 Count { get; }
  prop String DefaultThemeName { get;set; }
  method IReadOnlyList<String> GetAvailableThemeNames()
  method IReadOnlyList<ThemeInfo> GetAvailableThemes()
  method ITheme GetDefaultTheme()
  method ITheme GetTheme(String name)
  method ITheme GetThemeOrDefault(String name, ITheme defaultTheme)
  method Boolean IsThemeRegistered(String name)
  method Void RegisterTheme(String name, String description, Func<ITheme> factory)
  method Boolean UnregisterTheme(String name)

### class ThemeStateService [impl: IDisposable]
  ctor()
  ctor(ITheme initialTheme, ILogService logService = ...)
  prop ITheme CurrentTheme { get; }
  event EventHandler<ThemeChangedEventArgs> ThemeChanged
  event EventHandler ThemePropertyChanged
  method Void Dispose()
  method ButtonColorSet GetButtonColors(Boolean isFocused, Boolean isEnabled)
  method String GetDebugInfo()
  method ValueTuple<Color, Color, Char> GetDesktopColors()
  method IReadOnlyList<ITheme> GetHistory()
  method ValueTuple<Color, Color, Color, Color> GetInputColors()
  method ValueTuple<Color, Color, Color, Color, Color> GetNotificationColors()
  method ValueTuple<Color, Color, Color, Color> GetStatusBarColors()
  method WindowColorSet GetWindowColors(Boolean isActive, Boolean isModal)
  method Void NotifyPropertyChanged()
  method Void SetTheme(ITheme newTheme)
  method Void SetWindowSystemContext(Func<ConsoleWindowSystem> getContext)
  method Void ShowThemeSelector()
  method Boolean SwitchTheme(String themeName)

### class ToastEventArgs : EventArgs
  ctor(ToastInfo toast, ToastState previous, ToastState current)
  prop ToastState CurrentState { get; }
  prop ToastState PreviousState { get; }
  prop ToastInfo Toast { get; }

### class ToastInfo [impl: IEquatable<ToastInfo>]
  ctor(String Id, String Message, NotificationSeverity Severity, ToastPosition Position, Boolean Sticky)
  prop String Id { get;set; }
  prop String Message { get;set; }
  prop ToastPosition Position { get;set; }
  prop NotificationSeverity Severity { get;set; }
  prop Boolean Sticky { get;set; }
  method ToastInfo <Clone>$()
  method Void Deconstruct(String& Id, String& Message, NotificationSeverity& Severity, ToastPosition& Position, Boolean& Sticky)
  method Boolean Equals(Object obj)
  method Boolean Equals(ToastInfo other)
  method Int32 GetHashCode()
  method String ToString()

### class ToastOptions [impl: IEquatable<ToastOptions>]
  ctor(Nullable<Int32> Timeout = ..., Boolean Sticky = ..., Nullable<ToastPosition> Position = ...)
  prop Nullable<ToastPosition> Position { get;set; }
  prop Boolean Sticky { get;set; }
  prop Nullable<Int32> Timeout { get;set; }
  method ToastOptions <Clone>$()
  method Void Deconstruct(Nullable`1& Timeout, Boolean& Sticky, Nullable`1& Position)
  method Boolean Equals(Object obj)
  method Boolean Equals(ToastOptions other)
  method Int32 GetHashCode()
  method String ToString()

### enum ToastPosition : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: BottomRight, TopRight, BottomLeft, TopLeft, BottomCenter

### class ToastService [impl: INotifyPropertyChanged, IDisposable]
  ctor(ConsoleWindowSystem windowSystem, ILogService logService = ..., IToastScheduler scheduler = ...)
  prop Int32 ActiveCount { get; }
  prop ObservableCollection<ToastInfo> ActiveToasts { get; }
  prop ToastState CurrentState { get; }
  prop ToastPosition DefaultPosition { get;set; }
  prop Boolean HasToasts { get; }
  event EventHandler AllToastsDismissed
  event PropertyChangedEventHandler PropertyChanged
  event EventHandler<ToastState> StateChanged
  event EventHandler<ToastEventArgs> ToastDismissed
  event EventHandler<ToastEventArgs> ToastShown
  method Boolean Dismiss(String id)
  method Void DismissAll()
  method Void Dispose()
  method String Show(String message, NotificationSeverity severity)
  method String Show(String message, NotificationSeverity severity, ToastOptions options)

### class ToastState [impl: IEquatable<ToastState>]
  ctor(IReadOnlyList<ToastInfo> ActiveToasts, Int32 TotalShown, Int32 TotalDismissed)
  prop Int32 ActiveCount { get; }
  prop IReadOnlyList<ToastInfo> ActiveToasts { get;set; }
  prop ToastState Empty { get; }
  prop Boolean HasToasts { get; }
  prop Int32 TotalDismissed { get;set; }
  prop Int32 TotalShown { get;set; }
  method ToastState <Clone>$()
  method Void Deconstruct(IReadOnlyList`1& ActiveToasts, Int32& TotalShown, Int32& TotalDismissed)
  method Boolean Equals(Object obj)
  method Boolean Equals(ToastState other)
  method Int32 GetHashCode()
  method String ToString()

### class UnresponsiveEventArgs : EventArgs
  ctor(TimeSpan stalledFor, MainLoopPhase phase, String blockedIn, DateTime timestampUtc, Boolean showBanner)
  prop String BlockedIn { get; }
  prop MainLoopPhase Phase { get; }
  prop Boolean ShowBanner { get;set; }
  prop TimeSpan StalledFor { get; }
  prop DateTime TimestampUtc { get; }

### class WindowActivatedEventArgs : EventArgs
  ctor(Window previousWindow, Window newWindow)
  prop Window NewWindow { get; }
  prop Window PreviousWindow { get; }

### class WindowColorSet [impl: IEquatable<WindowColorSet>]
  ctor()
  prop Color BackgroundColor { get;set; }
  prop Color BorderForegroundColor { get;set; }
  prop Color ForegroundColor { get;set; }
  prop Boolean IsActive { get;set; }
  prop Color TitleForegroundColor { get;set; }
  method WindowColorSet <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(WindowColorSet other)
  method WindowColorSet FromTheme(ITheme theme, Boolean isActive, Boolean isModal)
  method Int32 GetHashCode()
  method String ToString()

### class WindowEventArgs : EventArgs
  ctor(Window window, WindowEventType eventType, Object data = ...)
  prop Object Data { get; }
  prop WindowEventType EventType { get; }
  prop Window Window { get; }

### enum WindowEventType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Created, Closed, Activated, Deactivated, Minimized, Maximized, Restored, Moved, Resized, ZOrderChanged

### class WindowStateEventArgs : EventArgs
  ctor(Window window, WindowState previousState, WindowState newState)
  prop WindowState NewState { get; }
  prop WindowState PreviousState { get; }
  prop Window Window { get; }

### class WindowStateService [impl: IDisposable]
  ctor(ILogService logService = ..., Func<ConsoleWindowSystem> getWindowSystem = ..., ModalStateService modalStateService = ..., Renderer renderer = ..., IConsoleDriver consoleDriver = ...)
  prop Window ActiveWindow { get; }
  prop DragState CurrentDrag { get; }
  prop ResizeState CurrentResize { get; }
  prop WindowSystemState CurrentState { get; }
  prop Boolean IsDragging { get; }
  prop Boolean IsResizing { get; }
  prop Int32 WindowCount { get; }
  prop IReadOnlyDictionary<String, Window> Windows { get; }
  event EventHandler<InteractionStateChangedEventArgs> InteractionChanged
  event EventHandler<WindowSystemStateChangedEventArgs> StateChanged
  event EventHandler<WindowActivatedEventArgs> WindowActivated
  event EventHandler<WindowEventArgs> WindowClosed
  event EventHandler<WindowEventArgs> WindowCreated
  event EventHandler<WindowStateEventArgs> WindowStateChanged
  method Void ActivateNextNonMinimizedWindow(Window minimizedWindow)
  method Void ActivateNextWindow()
  method Window ActivateOrCreate(String name, Func<Window> factory)
  method Window ActivateOrCreateByGuid(String guid, Func<Window> factory)
  method Void ActivatePreviousWindow()
  method Void ActivateWindow(Window window)
  method Void ActivateWindowByIndex(Int32 index)
  method Window AddWindow(Window window, Boolean activateWindow = ...)
  method Boolean AnyWindowDirty()
  method Void BringToFront(Window window)
  method Void ClearHistory()
  method Void CloseModalWindow(Window modalWindow)
  method Boolean CloseWindow(Window window, Boolean activateParent = ..., Boolean force = ...)
  method Void CycleActiveWindow()
  method Void DeactivateCurrentWindow()
  method Void Dispose()
  method Void EndDrag()
  method Void EndResize()
  method Window FindWindowByName(String name)
  method Void FlashWindow(Window window, Int32 flashCount = ..., Int32 flashDuration = ..., Nullable<Color> flashBackgroundColor = ...)
  method String GetDebugInfo()
  method IReadOnlyList<WindowSystemState> GetHistory()
  method Int32 GetMaxZIndex()
  method IReadOnlyList<Window> GetVisibleWindows()
  method Window GetWindow(String guid)
  method IReadOnlyList<Window> GetWindowsByZOrder()
  method Void MaximizeWindow(Window window)
  method Void MinimizeWindow(Window window)
  method Void RegisterWindow(Window window, Boolean activate = ...)
  method Void RestoreWindow(Window window)
  method Void SendToBack(Window window)
  method Void SetActiveWindow(Window window)
  method Void SetRenderer(Renderer renderer)
  method Void StartDrag(Window window, Point mousePos)
  method Void StartResize(Window window, ResizeDirection direction, Point mousePos)
  method Window TryActivate(String name)
  method Window TryActivateByGuid(String guid)
  method Void UnregisterWindow(Window window)
  method Boolean WindowExists(String name)

### class WindowSystemState [impl: IEquatable<WindowSystemState>]
  ctor()
  prop Window ActiveWindow { get;set; }
  prop InteractionState Interaction { get;set; }
  prop DateTime UpdateTime { get;set; }
  prop Int32 WindowCount { get; }
  prop IReadOnlyDictionary<String, Window> Windows { get;set; }
  method WindowSystemState <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(WindowSystemState other)
  method Int32 GetHashCode()
  method Int32 GetMaxZIndex()
  method IReadOnlyList<Window> GetVisibleWindows()
  method IReadOnlyList<Window> GetWindowsByZOrder()
  method Boolean HasActiveWindowChanged(WindowSystemState other)
  method Boolean HasInteractionChanged(WindowSystemState other)
  method Boolean HasWindowsChanged(WindowSystemState other)
  method String ToString()

### class WindowSystemStateChangedEventArgs : EventArgs
  ctor(WindowSystemState previousState, WindowSystemState newState)
  prop Boolean ActiveWindowChanged { get; }
  prop Boolean InteractionChanged { get; }
  prop WindowSystemState NewState { get; }
  prop WindowSystemState PreviousState { get; }
  prop Boolean WindowsChanged { get; }

## namespace SharpConsoleUI.DataBinding
### class BindingCollection [impl: IDisposable]
  ctor()
  method Void Add(IDisposable binding)
  method Void Dispose()

### static class BindingExtensions
  method TControl Bind(TControl control, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<TControl, TValue>> targetExpr)
  method TControl Bind(TControl control, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<TControl, TTgt>> targetExpr, Func<TSrc, TTgt> converter)
  method TBuilder Bind(TBuilder builder, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<TControl, TValue>> targetExpr)
  method TBuilder Bind(TBuilder builder, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<TControl, TTgt>> targetExpr, Func<TSrc, TTgt> converter)
  method MenuItem Bind(MenuItem item, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<MenuItem, TValue>> targetExpr)
  method MenuItem Bind(MenuItem item, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<MenuItem, TTgt>> targetExpr, Func<TSrc, TTgt> converter)
  method MenuItemBuilder Bind(MenuItemBuilder builder, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<MenuItem, TValue>> targetExpr)
  method MenuItemBuilder Bind(MenuItemBuilder builder, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<MenuItem, TTgt>> targetExpr, Func<TSrc, TTgt> converter)
  method TControl BindTwoWay(TControl control, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<TControl, TValue>> targetExpr)
  method TControl BindTwoWay(TControl control, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<TControl, TTgt>> targetExpr, Func<TSrc, TTgt> toTarget, Func<TTgt, TSrc> toSource)
  method TBuilder BindTwoWay(TBuilder builder, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<TControl, TValue>> targetExpr)
  method TBuilder BindTwoWay(TBuilder builder, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<TControl, TTgt>> targetExpr, Func<TSrc, TTgt> toTarget, Func<TTgt, TSrc> toSource)
  method MenuItem BindTwoWay(MenuItem item, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<MenuItem, TValue>> targetExpr)
  method MenuItem BindTwoWay(MenuItem item, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<MenuItem, TTgt>> targetExpr, Func<TSrc, TTgt> toTarget, Func<TTgt, TSrc> toSource)
  method MenuItemBuilder BindTwoWay(MenuItemBuilder builder, TSource source, Expression<Func<TSource, TValue>> sourceExpr, Expression<Func<MenuItem, TValue>> targetExpr)
  method MenuItemBuilder BindTwoWay(MenuItemBuilder builder, TSource source, Expression<Func<TSource, TSrc>> sourceExpr, Expression<Func<MenuItem, TTgt>> targetExpr, Func<TSrc, TTgt> toTarget, Func<TTgt, TSrc> toSource)

### static class BindingHelper
  method Void AddDeferredBinding(Object builder, Action<BaseControl> apply)
  method Void ApplyDeferredBindings(Object builder, BaseControl control)
  method Action<TTarget, TValue> CreateSetter(Expression<Func<TTarget, TValue>> expression)
  method String GetPropertyName(Expression<Func<T, TValue>> expression)

### interface IControlBuilder<TControl>

## namespace SharpConsoleUI.Diagnostics
### class RenderingDiagnostics
  ctor(ConsoleWindowSystemOptions options)
  prop Int32 CurrentFrameNumber { get; }
  prop DiagnosticsLayers EnabledLayers { get; }
  prop Boolean IsEnabled { get;set; }
  prop AnsiLinesSnapshot LastAnsiSnapshot { get; }
  prop CharacterBufferSnapshot LastBufferSnapshot { get; }
  prop ConsoleBufferSnapshot LastConsoleSnapshot { get; }
  prop RenderingMetrics LastMetrics { get; }
  prop RenderOutputSnapshot LastOutputSnapshot { get; }
  prop QualityReport LastQualityReport { get; }
  method Void BeginFrame()
  method Void CaptureAnsiLines(List<String> lines)
  method Void CaptureCharacterBuffer(CharacterBuffer buffer)
  method Void CaptureConsoleBufferState(ConsoleCell[,] front, ConsoleCell[,] back, Int32 width, Int32 height)
  method Void CaptureConsoleOutput(String output)
  method Void Clear()
  method IReadOnlyList<RenderingMetrics> GetAllMetrics()
  method RenderingMetrics GetMetrics(Int32 frameNumber)
  method QualityReport GetQualityReport(Int32 frameNumber)
  method T GetSnapshot(Int32 frameNumber)
  method Void RecordMetrics(RenderingMetrics metrics)

### class RenderingMetrics
  ctor()
  prop Int32 AnsiEscapeSequences { get;set; }
  prop Double AnsiGenerationTimeMs { get;set; }
  prop Double AnsiOptimizationRatio { get;set; }
  prop Double BufferComparisonTimeMs { get;set; }
  prop Int32 BytesWritten { get;set; }
  prop Int32 CellsActuallyRendered { get;set; }
  prop Int32 CellsDifferentFromPreviousFrame { get;set; }
  prop Int32 CharactersChanged { get;set; }
  prop Int32 ColorChanges { get;set; }
  prop Double ConsoleOutputTimeMs { get;set; }
  prop Int32 CursorMovements { get;set; }
  prop Int32 DirtyCellsMarked { get;set; }
  prop Double DomLayoutTimeMs { get;set; }
  prop Double EfficiencyRatio { get; }
  prop Int32 FrameNumber { get;set; }
  prop Boolean IsStaticFrame { get; }
  prop Int32 RedundantAnsiSequences { get;set; }
  prop DateTime Timestamp { get;set; }
  prop Double TotalFrameTimeMs { get; }
  prop Int32 UnnecessaryResets { get;set; }
  method String ToString()

## namespace SharpConsoleUI.Diagnostics.Analysis
### class QualityAnalyzer
  ctor()
  method QualityReport Analyze(AnsiLinesSnapshot ansi, ConsoleBufferSnapshot console, RenderingMetrics metrics)

### class QualityIssue [impl: IEquatable<QualityIssue>]
  ctor(String Category, String Description, String Location)
  prop String Category { get;set; }
  prop String Description { get;set; }
  prop String Location { get;set; }
  method QualityIssue <Clone>$()
  method Void Deconstruct(String& Category, String& Description, String& Location)
  method Boolean Equals(Object obj)
  method Boolean Equals(QualityIssue other)
  method Int32 GetHashCode()
  method String ToString()

### class QualityReport
  ctor()
  prop Int32 FrameNumber { get;set; }
  prop Boolean HasIssues { get; }
  prop Int32 InefficientCursorMoves { get;set; }
  prop List<QualityIssue> Issues { get;set; }
  prop Double OptimizationScore { get;set; }
  prop Double OverInvalidationRatio { get;set; }
  prop Int32 RedundantAnsiCount { get;set; }
  method String GetDetailedReport()
  method String GetSummary()

## namespace SharpConsoleUI.Diagnostics.Snapshots
### class AnsiLinesSnapshot
  ctor()
  prop Int32 FrameNumber { get;set; }
  prop List<String> Lines { get;set; }
  prop DateTime Timestamp { get;set; }
  prop Int32 TotalAnsiEscapes { get;set; }
  prop Int32 TotalCharacters { get;set; }
  method Int32 CountEscapeSequences(String pattern)
  method List<String> GetAllEscapeSequences()
  method String GetLine(Int32 y)
  method List<AnsiSegment> ParseLine(Int32 y)

### class AnsiSegment [impl: IEquatable<AnsiSegment>]
  ctor(String Content, AnsiSegmentType Type)
  prop String Content { get;set; }
  prop AnsiSegmentType Type { get;set; }
  method AnsiSegment <Clone>$()
  method Void Deconstruct(String& Content, AnsiSegmentType& Type)
  method Boolean Equals(Object obj)
  method Boolean Equals(AnsiSegment other)
  method Int32 GetHashCode()
  method String ToString()

### enum AnsiSegmentType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Text, AnsiCode

### class CharacterBufferSnapshot
  ctor()
  prop Cell[,] Cells { get;set; }
  prop List<CellChange> DirtyCells { get;set; }
  prop LayoutRect DirtyRegion { get;set; }
  prop Int32 FrameNumber { get;set; }
  prop Int32 Height { get;set; }
  prop DateTime Timestamp { get;set; }
  prop Int32 Width { get;set; }
  method Int32 CountCellsMatching(Func<Cell, Boolean> predicate)
  method Cell GetCell(Int32 x, Int32 y)
  method List<CellChange> GetDifferences(CharacterBufferSnapshot other)
  method String ToAsciiArt()
  method String ToDebugString()
  method Boolean ValidateRegion(LayoutRect region, Func<Cell, Boolean> predicate)

### class ConsoleBufferSnapshot
  ctor()
  prop ConsoleCell[,] BackBuffer { get;set; }
  prop List<ValueTuple<Int32, Int32>> DirtyCells { get;set; }
  prop Int32 FrameNumber { get;set; }
  prop ConsoleCell[,] FrontBuffer { get;set; }
  prop Int32 Height { get;set; }
  prop DateTime Timestamp { get;set; }
  prop Int32 Width { get;set; }
  method ConsoleCell GetBack(Int32 x, Int32 y)
  method List<ValueTuple<Int32, Int32, ConsoleCell, ConsoleCell>> GetDifferences()
  method Int32 GetDirtyCount()
  method ConsoleCell GetFront(Int32 x, Int32 y)
  method Boolean IsCellDirty(Int32 x, Int32 y)

### struct ConsoleCell : ValueType [impl: IEquatable<ConsoleCell>]
  ctor(Rune character, String ansiEscape)
  ctor(Char character, String ansiEscape)
  prop String AnsiEscape { get;set; }
  prop Rune Character { get;set; }
  method Boolean Equals(ConsoleCell other)
  method Boolean Equals(Object obj)
  method Int32 GetHashCode()
  method String ToString()

### class RenderOutputSnapshot
  ctor()
  prop Int32 BytesWritten { get;set; }
  prop Int32 CursorMoves { get;set; }
  prop Int32 FrameNumber { get;set; }
  prop String FullOutput { get;set; }
  prop DateTime Timestamp { get;set; }
  method Int32 CountPattern(String pattern)
  method List<String> GetAnsiSequences()
  method List<ValueTuple<Int32, Int32>> GetCursorPositions()
  method String GetStrippedOutput()

## namespace SharpConsoleUI.Dialogs
### static class AboutDialog
  method Void Show(ConsoleWindowSystem windowSystem, Window parentWindow = ...)

### static class Dialogs
  method Task<Boolean> ConfirmAsync(ConsoleWindowSystem windowSystem, String title, String message, String ok = ..., String cancel = ..., NotificationSeverityEnum severity = ..., Window parent = ...)
  method Task<String> PromptAsync(ConsoleWindowSystem windowSystem, String title, String message, String initial = ..., NotificationSeverityEnum severity = ..., Window parent = ...)
  method Task<T> RunWithProgressAsync(ConsoleWindowSystem windowSystem, String title, String description, Func<CancellationToken, IProgress<String>, Task<T>> work, Window parent = ...)

### static class FileDialogs
  method Task<String> ShowFilePickerAsync(ConsoleWindowSystem windowSystem, String startPath = ..., String filter = ..., Window parentWindow = ...)
  method Task<String> ShowFolderPickerAsync(ConsoleWindowSystem windowSystem, String startPath = ..., Window parentWindow = ...)
  method Task<String> ShowSaveFileAsync(ConsoleWindowSystem windowSystem, String startPath = ..., String filter = ..., String defaultFileName = ..., Window parentWindow = ...)

### static class FolderPickerDialog
  method Task<String> ShowAsync(ConsoleWindowSystem windowSystem, String startPath = ..., String title = ..., Window parentWindow = ...)

### static class PerformanceDialog
  method Void Show(ConsoleWindowSystem windowSystem, Window parentWindow = ...)

### static class SettingsDialog
  method Void Show(ConsoleWindowSystem windowSystem, Window parentWindow = ...)

### static class StartMenuDialog
  method Void Show(ConsoleWindowSystem windowSystem, StartMenuElement element)

### static class ThemeSelectorDialog
  method Void Show(ConsoleWindowSystem windowSystem, Window parentWindow = ...)

## namespace SharpConsoleUI.Drawing
### struct BoxChars : ValueType [impl: IEquatable<BoxChars>]
  ctor(Char TopLeft, Char TopRight, Char BottomLeft, Char BottomRight, Char Horizontal, Char Vertical, Char TopTee, Char BottomTee, Char LeftTee, Char RightTee, Char Cross)
  prop BoxChars Ascii { get; }
  prop Char BottomLeft { get;set; }
  prop Char BottomRight { get;set; }
  prop Char BottomTee { get;set; }
  prop Char Cross { get;set; }
  prop BoxChars Double { get; }
  prop Char Horizontal { get;set; }
  prop Char LeftTee { get;set; }
  prop BoxChars None { get; }
  prop Char RightTee { get;set; }
  prop BoxChars Rounded { get; }
  prop BoxChars Single { get; }
  prop Char TopLeft { get;set; }
  prop Char TopRight { get;set; }
  prop Char TopTee { get;set; }
  prop Char Vertical { get;set; }
  method Void Deconstruct(Char& TopLeft, Char& TopRight, Char& BottomLeft, Char& BottomRight, Char& Horizontal, Char& Vertical, Char& TopTee, Char& BottomTee, Char& LeftTee, Char& RightTee, Char& Cross)
  method Boolean Equals(Object obj)
  method Boolean Equals(BoxChars other)
  method BoxChars FromBorderStyle(BorderStyle style, Boolean isActive = ...)
  method Int32 GetHashCode()
  method String ToString()

### static class BufferGradientExtensions
  method Void CheckerFill(CharacterBuffer buffer, LayoutRect rect, Char ch1, Char ch2, Color fg1, Color fg2, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void GradientFillHorizontal(CharacterBuffer buffer, LayoutRect rect, Char ch, Color fgStart, Color fgEnd, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void GradientFillRect(CharacterBuffer buffer, LayoutRect rect, Color bgStart, Color bgEnd, Boolean horizontal, Nullable<LayoutRect> clipRect = ...)
  method Void GradientFillVertical(CharacterBuffer buffer, LayoutRect rect, Char ch, Color fgStart, Color fgEnd, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void PatternFill(CharacterBuffer buffer, LayoutRect rect, String[] pattern, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void StippleFill(CharacterBuffer buffer, LayoutRect rect, Double density, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)

### static class BufferGraphicsExtensions
  method Void DrawArc(CharacterBuffer buffer, Int32 cx, Int32 cy, Int32 radius, Double startAngle, Double endAngle, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void DrawCircle(CharacterBuffer buffer, Int32 cx, Int32 cy, Int32 radius, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void DrawEllipse(CharacterBuffer buffer, Int32 cx, Int32 cy, Int32 rx, Int32 ry, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void DrawLine(CharacterBuffer buffer, Int32 x0, Int32 y0, Int32 x1, Int32 y1, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void FillCircle(CharacterBuffer buffer, Int32 cx, Int32 cy, Int32 radius, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void FillEllipse(CharacterBuffer buffer, Int32 cx, Int32 cy, Int32 rx, Int32 ry, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)

### static class BufferPolygonExtensions
  method Void DrawPolygon(CharacterBuffer buffer, ReadOnlySpan<ValueTuple<Int32, Int32>> points, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void DrawTriangle(CharacterBuffer buffer, Int32 x0, Int32 y0, Int32 x1, Int32 y1, Int32 x2, Int32 y2, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void FillPolygon(CharacterBuffer buffer, ReadOnlySpan<ValueTuple<Int32, Int32>> points, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void FillTriangle(CharacterBuffer buffer, Int32 x0, Int32 y0, Int32 x1, Int32 y1, Int32 x2, Int32 y2, Char ch, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)

### static class BufferTextExtensions
  method Void WriteStringCentered(CharacterBuffer buffer, Int32 y, String text, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void WriteStringInBox(CharacterBuffer buffer, LayoutRect rect, String text, BoxChars boxChars, Color fg, Color bg, Color boxFg, Color boxBg, Nullable<LayoutRect> clipRect = ...)
  method Void WriteStringRight(CharacterBuffer buffer, Int32 y, String text, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)
  method Void WriteWrappedText(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, String text, Color fg, Color bg, Nullable<LayoutRect> clipRect = ...)

### class CanvasGraphics
  prop Int32 Height { get; }
  prop Int32 Width { get; }
  method Void CheckerFill(Int32 x, Int32 y, Int32 width, Int32 height, Char ch1, Char ch2, Color fg1, Color fg2, Color bg)
  method Void Clear(Color bg)
  method Void Clear(Char ch, Color fg, Color bg)
  method Void DrawArc(Int32 cx, Int32 cy, Int32 radius, Double startAngle, Double endAngle, Char ch, Color fg, Color bg)
  method Void DrawBox(Int32 x, Int32 y, Int32 width, Int32 height, BoxChars boxChars, Color fg, Color bg)
  method Void DrawCircle(Int32 cx, Int32 cy, Int32 radius, Char ch, Color fg, Color bg)
  method Void DrawEllipse(Int32 cx, Int32 cy, Int32 rx, Int32 ry, Char ch, Color fg, Color bg)
  method Void DrawHorizontalLine(Int32 x, Int32 y, Int32 length, Char ch, Color fg, Color bg)
  method Void DrawLine(Int32 x0, Int32 y0, Int32 x1, Int32 y1, Char ch, Color fg, Color bg)
  method Void DrawPolygon(ValueTuple`2[] points, Char ch, Color fg, Color bg)
  method Void DrawTriangle(Int32 x0, Int32 y0, Int32 x1, Int32 y1, Int32 x2, Int32 y2, Char ch, Color fg, Color bg)
  method Void DrawVerticalLine(Int32 x, Int32 y, Int32 length, Char ch, Color fg, Color bg)
  method Void FillCircle(Int32 cx, Int32 cy, Int32 radius, Char ch, Color fg, Color bg)
  method Void FillEllipse(Int32 cx, Int32 cy, Int32 rx, Int32 ry, Char ch, Color fg, Color bg)
  method Void FillPolygon(ValueTuple`2[] points, Char ch, Color fg, Color bg)
  method Void FillRect(Int32 x, Int32 y, Int32 width, Int32 height, Char ch, Color fg, Color bg)
  method Void FillRect(Int32 x, Int32 y, Int32 width, Int32 height, Color bg)
  method Void FillTriangle(Int32 x0, Int32 y0, Int32 x1, Int32 y1, Int32 x2, Int32 y2, Char ch, Color fg, Color bg)
  method Cell GetCell(Int32 x, Int32 y)
  method Void GradientFillHorizontal(Int32 x, Int32 y, Int32 width, Int32 height, Char ch, Color fgStart, Color fgEnd, Color bg)
  method Void GradientFillRect(Int32 x, Int32 y, Int32 width, Int32 height, Color bgStart, Color bgEnd, Boolean horizontal)
  method Void GradientFillVertical(Int32 x, Int32 y, Int32 width, Int32 height, Char ch, Color fgStart, Color fgEnd, Color bg)
  method Void PatternFill(Int32 x, Int32 y, Int32 width, Int32 height, String[] pattern, Color fg, Color bg)
  method Void SetNarrowCell(Int32 x, Int32 y, Char ch, Color fg, Color bg)
  method Void StippleFill(Int32 x, Int32 y, Int32 width, Int32 height, Double density, Color fg, Color bg)
  method Void WriteString(Int32 x, Int32 y, String text, Color fg, Color bg)
  method Void WriteStringCentered(Int32 y, String text, Color fg, Color bg)
  method Void WriteStringInBox(Int32 x, Int32 y, Int32 width, Int32 height, String text, BoxChars boxChars, Color fg, Color bg, Color boxFg, Color boxBg)
  method Void WriteStringRight(Int32 y, String text, Color fg, Color bg)
  method Void WriteWrappedText(Int32 x, Int32 y, Int32 width, String text, Color fg, Color bg)

### static class DrawingConstants

## namespace SharpConsoleUI.Drivers
### class ConsoleBuffer
  ctor(Int32 width, Int32 height, ConsoleWindowSystemOptions options = ..., Object consoleLock = ...)
  prop RenderingDiagnostics Diagnostics { get;set; }
  prop Boolean Lock { get;set; }
  method Void Clear()
  method Void FillCells(Int32 x, Int32 y, Int32 width, Char character, Color fg, Color bg)
  method Void FillCells(Int32 x, Int32 y, Int32 width, Rune character, Color fg, Color bg)
  method Int32 GetDirtyCharacterCount()
  method Void InvalidateFrontBuffer()
  method Boolean IsCellDirty(Int32 x, Int32 y)
  method Void Render()
  method Void SetCellsFromBuffer(Int32 destX, Int32 destY, CharacterBuffer source, Int32 srcX, Int32 srcY, Int32 width, Color fallbackBg)
  method Void SetNarrowCell(Int32 x, Int32 y, Char character, Color fg, Color bg)
  method Void SetNarrowCell(Int32 x, Int32 y, Rune character, Color fg, Color bg)

### class HeadlessConsoleDriver [impl: IConsoleDriver, IDisposable]
  ctor()
  ctor(Int32 width, Int32 height)
  prop Point CursorPosition { get;set; }
  prop Boolean CursorVisible { get;set; }
  prop String FullOutput { get; }
  prop CursorBlink LastCursorBlink { get;set; }
  prop IReadOnlyList<String> OutputHistory { get; }
  prop Size ScreenSize { get; }
  prop Int32 SetCursorPositionCallCount { get;set; }
  prop Int32 SetCursorShapeCallCount { get;set; }
  prop Int32 SetCursorVisibleCallCount { get;set; }
  prop Int32 TotalBytesWritten { get; }
  prop Int32 WriteCallCount { get; }
  event EventHandler<ConsoleKeyInfo> KeyPressed
  event MouseEventHandler MouseEvent
  event EventHandler<String> Paste
  event EventHandler<Size> ScreenResized
  method Void Clear()
  method Void ClearHistory()
  method Void Dispose()
  method Void FillCells(Int32 x, Int32 y, Int32 width, Char character, Color fg, Color bg)
  method Void Flush()
  method Int32 GetDirtyCharacterCount()
  method String GetLastOutput()
  method String GetOutput(Int32 index)
  method Void Initialize(ConsoleWindowSystem windowSystem)
  method Void ResetCursorShape()
  method Void SetCursorPosition(Int32 x, Int32 y)
  method Void SetCursorShape(CursorShape shape)
  method Void SetCursorShape(CursorShape shape, CursorBlink blink)
  method Void SetCursorVisible(Boolean visible)
  method Void SetNarrowCell(Int32 x, Int32 y, Char character, Color fg, Color bg)
  method Void SimulateKeyPress(ConsoleKeyInfo keyInfo)
  method Void SimulateMouseEvent(List<MouseFlags> flags, Point point)
  method Void SimulateScreenResize(Int32 width, Int32 height)
  method Void Start()
  method Void Stop()
  method Void WriteBufferRegion(Int32 destX, Int32 destY, CharacterBuffer source, Int32 srcX, Int32 srcY, Int32 width, Color fallbackBg)

### interface IConsoleDriver
  prop Size ScreenSize { get; }
  event EventHandler<ConsoleKeyInfo> KeyPressed
  event MouseEventHandler MouseEvent
  event EventHandler<String> Paste
  event EventHandler<Size> ScreenResized
  method Void Clear()
  method Void FillCells(Int32 x, Int32 y, Int32 width, Char character, Color fg, Color bg)
  method Void Flush()
  method Int32 GetDirtyCharacterCount()
  method Void Initialize(ConsoleWindowSystem windowSystem)
  method Void InvalidateFrontBuffer()
  method Void ResetCursorShape()
  method Void SetCursorPosition(Int32 x, Int32 y)
  method Void SetCursorShape(CursorShape shape)
  method Void SetCursorShape(CursorShape shape, CursorBlink blink)
  method Void SetCursorVisible(Boolean visible)
  method Void SetNarrowCell(Int32 x, Int32 y, Char character, Color fg, Color bg)
  method Void Start()
  method Void Stop()
  method Void WriteBufferRegion(Int32 destX, Int32 destY, CharacterBuffer source, Int32 srcX, Int32 srcY, Int32 width, Color fallbackBg)
  method Void WriteClipboardOsc52(String sequence)

### interface IGraphicsProtocol
  prop Boolean SupportsKittyGraphics { get; }
  method Void DeleteImage(UInt32 imageId)
  method Void TransmitImage(UInt32 imageId, Byte[] pngData, Int32 columns, Int32 rows)
  method Void TransmitRawRgb(UInt32 imageId, Byte[] rgbData, Int32 pixelWidth, Int32 pixelHeight, Int32 columns, Int32 rows)
  method Void UpdateRawRgbFrame(UInt32 imageId, Byte[] rgbData, Int32 pixelWidth, Int32 pixelHeight)

### class MouseEventHandler : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Object sender, List<MouseFlags> flags, Point point, AsyncCallback callback, Object object)
  method Void EndInvoke(IAsyncResult result)
  method Void Invoke(Object sender, List<MouseFlags> flags, Point point)

### enum MouseFlags : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, Button1Released, Button1Pressed, Button1Clicked, Button1DoubleClicked, Button1TripleClicked, Button1Dragged, Button2Released, Button2Pressed, Button2Clicked, Button2DoubleClicked, Button2TripleClicked, Button2Dragged, Button3Released, Button3Pressed, Button3Clicked, Button3DoubleClicked, Button3TripleClicked, Button3Dragged, Button4Released, Button4Pressed, Button4Clicked, Button4DoubleClicked, Button4TripleClicked, ButtonCtrl, ButtonShift, ButtonAlt, ReportMousePosition, WheeledUp, WheeledLeft, WheeledDown, WheeledRight, MouseEnter, MouseLeave, AllEvents

### class NetConsoleDriver [impl: IConsoleDriver, IGraphicsProtocol]
  ctor(NetConsoleDriverOptions options)
  ctor(RenderMode renderMode = ...)
  prop NetConsoleDriverOptions Options { get; }
  prop RenderMode RenderMode { get; }
  prop Size ScreenSize { get; }
  prop Boolean SupportsKittyGraphics { get; }
  event EventHandler<ConsoleKeyInfo> KeyPressed
  event MouseEventHandler MouseEvent
  event EventHandler<String> Paste
  event EventHandler<Size> ScreenResized
  method Void Cleanup()
  method Void Clear()
  method Void DeleteImage(UInt32 imageId)
  method Void FillCells(Int32 x, Int32 y, Int32 width, Char character, Color fg, Color bg)
  method Void Flush()
  method Int32 GetDirtyCharacterCount()
  method Void Initialize(ConsoleWindowSystem windowSystem)
  method Void InvalidateFrontBuffer()
  method Void ResetCursorShape()
  method Void SetCursorPosition(Int32 x, Int32 y)
  method Void SetCursorShape(CursorShape shape)
  method Void SetCursorShape(CursorShape shape, CursorBlink blink)
  method Void SetCursorVisible(Boolean visible)
  method Void SetNarrowCell(Int32 x, Int32 y, Char character, Color fg, Color bg)
  method Void Start()
  method Void Stop()
  method Void TransmitImage(UInt32 imageId, Byte[] pngData, Int32 columns, Int32 rows)
  method Void TransmitRawRgb(UInt32 imageId, Byte[] rgbData, Int32 pixelWidth, Int32 pixelHeight, Int32 columns, Int32 rows)
  method Void UpdateRawRgbFrame(UInt32 imageId, Byte[] rgbData, Int32 pixelWidth, Int32 pixelHeight)
  method Void WriteBufferRegion(Int32 destX, Int32 destY, CharacterBuffer source, Int32 srcX, Int32 srcY, Int32 width, Color fallbackBg)
  method Void WriteClipboardOsc52(String sequence)

### class NetConsoleDriverOptions
  ctor()
  prop Int32 BufferSize { get;set; }
  prop CursorBlink CursorBlink { get;set; }
  prop Int32 CursorBlinkRate { get;set; }
  prop NetConsoleDriverOptions Default { get; }
  prop RenderMode RenderMode { get;set; }

### enum RenderMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Direct, Buffer

## namespace SharpConsoleUI.Events
### class CanvasMouseEventArgs : EventArgs
  prop Int32 CanvasX { get; }
  prop Int32 CanvasY { get; }
  prop MouseEventArgs OriginalArgs { get; }

### class CanvasPaintEventArgs : EventArgs
  prop Int32 CanvasHeight { get; }
  prop Int32 CanvasWidth { get; }
  prop CanvasGraphics Graphics { get; }

### class LinkClickedEventArgs [impl: IEquatable<LinkClickedEventArgs>]
  ctor(String Url, String Text, MouseEventArgs Mouse = ...)
  prop MouseEventArgs Mouse { get;set; }
  prop String Text { get;set; }
  prop String Url { get;set; }
  method LinkClickedEventArgs <Clone>$()
  method Void Deconstruct(String& Url, String& Text, MouseEventArgs& Mouse)
  method Boolean Equals(Object obj)
  method Boolean Equals(LinkClickedEventArgs other)
  method Int32 GetHashCode()
  method String ToString()

### class LinkHoverEventArgs [impl: IEquatable<LinkHoverEventArgs>]
  ctor(String Url, String Text)
  prop String Text { get;set; }
  prop String Url { get;set; }
  method LinkHoverEventArgs <Clone>$()
  method Void Deconstruct(String& Url, String& Text)
  method Boolean Equals(Object obj)
  method Boolean Equals(LinkHoverEventArgs other)
  method Int32 GetHashCode()
  method String ToString()

### class LoadErrorEventArgs [impl: IEquatable<LoadErrorEventArgs>]
  ctor(String Url, Exception Error)
  prop Exception Error { get;set; }
  prop String Url { get;set; }
  method LoadErrorEventArgs <Clone>$()
  method Void Deconstruct(String& Url, Exception& Error)
  method Boolean Equals(Object obj)
  method Boolean Equals(LoadErrorEventArgs other)
  method Int32 GetHashCode()
  method String ToString()

### class MouseEventArgs
  ctor(List<MouseFlags> flags, Point position, Point absolutePosition, Point windowPosition, Window sourceWindow = ...)
  prop Point AbsolutePosition { get;set; }
  prop List<MouseFlags> Flags { get;set; }
  prop Boolean Handled { get;set; }
  prop Point Position { get;set; }
  prop Window SourceWindow { get;set; }
  prop Point WindowPosition { get;set; }
  method Boolean HasAnyFlag(MouseFlags[] flags)
  method Boolean HasFlag(MouseFlags flag)
  method MouseEventArgs WithFlags(MouseFlags[] additionalFlags)
  method MouseEventArgs WithPosition(Point newPosition)
  method MouseEventArgs WithReplacedFlags(MouseFlags[] replacementFlags)

### class NavigationItemChangedEventArgs : EventArgs
  ctor(Int32 oldIndex, Int32 newIndex, NavigationItem oldItem, NavigationItem newItem)
  prop Int32 NewIndex { get; }
  prop NavigationItem NewItem { get; }
  prop Int32 OldIndex { get; }
  prop NavigationItem OldItem { get; }

### class NavigationItemChangingEventArgs : EventArgs
  ctor(Int32 oldIndex, Int32 newIndex, NavigationItem oldItem, NavigationItem newItem)
  prop Boolean Cancel { get;set; }
  prop Int32 NewIndex { get; }
  prop NavigationItem NewItem { get; }
  prop Int32 OldIndex { get; }
  prop NavigationItem OldItem { get; }

### class TabChangedEventArgs : EventArgs
  ctor(Int32 oldIndex, Int32 newIndex, TabPage oldTab, TabPage newTab)
  prop Int32 NewIndex { get; }
  prop TabPage NewTab { get; }
  prop Int32 OldIndex { get; }
  prop TabPage OldTab { get; }

### class TabChangingEventArgs : EventArgs
  ctor(Int32 oldIndex, Int32 newIndex, TabPage oldTab, TabPage newTab)
  prop Boolean Cancel { get;set; }
  prop Int32 NewIndex { get; }
  prop TabPage NewTab { get; }
  prop Int32 OldIndex { get; }
  prop TabPage OldTab { get; }

### class TabEventArgs : EventArgs
  ctor(TabPage tabPage, Int32 index)
  prop Int32 Index { get; }
  prop TabPage TabPage { get; }

### class TableCellEventArgs : EventArgs
  ctor(Int32 rowIndex, Int32 columnIndex, TableRow row, TableColumn column, String cellValue, MouseEventArgs mouseEvent)
  prop String CellValue { get; }
  prop TableColumn Column { get; }
  prop Int32 ColumnIndex { get; }
  prop MouseEventArgs MouseEvent { get; }
  prop TableRow Row { get; }
  prop Int32 RowIndex { get; }

### class TableRowEventArgs : EventArgs
  ctor(Int32 rowIndex, TableRow row, MouseEventArgs mouseEvent)
  prop MouseEventArgs MouseEvent { get; }
  prop TableRow Row { get; }
  prop Int32 RowIndex { get; }

### class TreeNodeEventArgs : EventArgs
  ctor(TreeNode node)
  prop TreeNode Node { get; }

### class WindowEventHandler<TEventArgs> : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(Object sender, TEventArgs e, Window window, AsyncCallback callback, Object object)
  method Void EndInvoke(IAsyncResult result)
  method Void Invoke(Object sender, TEventArgs e, Window window)

## namespace SharpConsoleUI.Extensions
### static class WindowControlExtensions
  method Window GetParentWindow(IWindowControl control)
  method PortalContentBase GetPortalAncestor(IWindowControl control)
  method Void RequestFocus(IFocusableControl control, FocusReason reason = ...)

## namespace SharpConsoleUI.Flows
### static class Flow
  method Task<FlowResult<T>> Run(ConsoleWindowSystem ws, Window parent, Func<FlowContext, Task<T>> body, IFlowHost host = ..., CancellationToken cancellationToken = ...)
  method Task<FlowResult<Boolean>> Run(ConsoleWindowSystem ws, Window parent, Func<FlowContext, Task> body, IFlowHost host = ..., CancellationToken cancellationToken = ...)
  method FlowWizardBuilder<TState> Wizard()

### struct FlowButton : ValueType [impl: IEquatable<FlowButton>]
  ctor(String Label, FlowVerdict Verdict, Boolean Enabled = ...)
  prop Boolean Enabled { get;set; }
  prop String Label { get;set; }
  prop FlowVerdict Verdict { get;set; }
  method Void Deconstruct(String& Label, FlowVerdict& Verdict, Boolean& Enabled)
  method Boolean Equals(Object obj)
  method Boolean Equals(FlowButton other)
  method Int32 GetHashCode()
  method String ToString()

### enum FlowButtons : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: OkCancel, BackNextCancel, BackFinishCancel, NextCancel, CancelOnly, None

### static class FlowButtonSets
  method IReadOnlyList<FlowButton> For(FlowButtons buttons)

### struct FlowChrome : ValueType
  ctor(String title, Nullable<ValueTuple<Int32, Nullable<Int32>>> stepIndicator = ..., Nullable<Int32> widthHint = ..., Nullable<Int32> heightHint = ..., IReadOnlyList<FlowButton> buttons = ..., Func<IReadOnlyList<FlowButton>> refreshButtons = ..., NotificationSeverityEnum severity = ..., Boolean autoSizeHeight = ..., Boolean resizable = ...)
  prop Boolean AutoSizeHeight { get; }
  prop IReadOnlyList<FlowButton> Buttons { get; }
  prop Nullable<Int32> HeightHint { get; }
  prop Func<IReadOnlyList<FlowButton>> RefreshButtons { get; }
  prop Boolean Resizable { get; }
  prop NotificationSeverityEnum Severity { get; }
  prop Nullable<ValueTuple<Int32, Nullable<Int32>>> StepIndicator { get; }
  prop String Title { get; }
  prop Nullable<Int32> WidthHint { get; }

### class FlowContext
  prop Boolean Committed { get;set; }
  prop Nullable<Int32> StepCount { get;set; }
  prop Int32 StepIndex { get;set; }
  prop CancellationToken Token { get; }
  method Void Commit()
  method Task<Boolean> Confirm(String title, String message, String ok = ..., String cancel = ..., NotificationSeverityEnum severity = ...)
  method Task<String> Prompt(String title, String message, String initial = ..., NotificationSeverityEnum severity = ...)
  method Task<TResult> RunWithProgress(String title, String description, Func<CancellationToken, IProgress<String>, Task<TResult>> work)
  method Task<TResult> Show(IFlowStepContent<TResult> content, String title = ..., FlowButtons buttons = ...)

### struct FlowResult<T> : ValueType
  prop Boolean Cancelled { get; }
  prop Boolean Completed { get; }
  prop Exception Error { get; }
  prop Boolean Faulted { get; }
  prop T Value { get; }
  method FlowResult<T> Cancel()
  method FlowResult<T> Complete(T value)
  method FlowResult<T> Fault(Exception error)

### class FlowStepConfig<TState>
  method FlowStepConfig<TState> BackLabel(String label)
  method FlowStepConfig<TState> CanGoNext(Func<FlowContext, TState, Boolean> predicate)
  method FlowStepConfig<TState> NextLabel(String label)
  method FlowStepConfig<TState> OnBack(Func<FlowContext, TState, Task<FlowVerdict>> callback)
  method FlowStepConfig<TState> OnCancel(Func<FlowContext, TState, Task<FlowVerdict>> callback)
  method FlowStepConfig<TState> OnNext(Func<FlowContext, TState, Task<FlowVerdict>> callback)
  method Task<FlowResult<TState>> Run(ConsoleWindowSystem ws, Window parent, IFlowHost host = ..., CancellationToken cancellationToken = ...)
  method FlowWizardBuilder<TState> Seed(TState state)
  method FlowWizardBuilder<TState> Step(Func<FlowContext, TState, Task<FlowVerdict>> step)
  method FlowStepConfig<TState> Step(Func<TState, IFlowStepContent<Object>> contentFactory)
  method FlowWizardBuilder<TState> WithStepIndicator()
  method FlowStepConfig<TState> WithStepTitle(String title)
  method FlowWizardBuilder<TState> WithTitle(String title)

### struct FlowStepOutcome<TResult> : ValueType
  ctor(TResult value, FlowVerdict verdict)
  prop TResult Value { get; }
  prop FlowVerdict Verdict { get; }

### enum FlowVerdict : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Next, Back, Cancel, Finish, Stay

### class FlowWizardBuilder<TState>
  ctor()
  method Task<FlowResult<TState>> Run(ConsoleWindowSystem ws, Window parent, IFlowHost host = ..., CancellationToken cancellationToken = ...)
  method FlowWizardBuilder<TState> Seed(TState state)
  method FlowWizardBuilder<TState> Step(Func<FlowContext, TState, Task<FlowVerdict>> step)
  method FlowStepConfig<TState> Step(Func<TState, IFlowStepContent<Object>> contentFactory)
  method FlowWizardBuilder<TState> WithSeamlessHost()
  method FlowWizardBuilder<TState> WithStepIndicator()
  method FlowWizardBuilder<TState> WithTitle(String title)

### interface IFlowHost
  method Task<FlowStepOutcome<TResult>> PresentAsync(IFlowStepContent<TResult> content, FlowChrome chrome, CancellationToken ct)

### interface IFlowStepContent<TResult>
  prop Task<TResult> Completion { get; }
  event Action StateChanged
  method IWindowControl BuildContent(FlowChrome chrome)

### class ModalWindowHost [impl: IFlowHost]
  ctor(ConsoleWindowSystem ws, Window parent)
  method Task<FlowStepOutcome<TResult>> PresentAsync(IFlowStepContent<TResult> content, FlowChrome chrome, CancellationToken ct)

### class SwapContentHost [impl: IFlowHost, IDisposable]
  ctor(ConsoleWindowSystem ws, Window parent)
  method Void Dispose()
  method Task<FlowStepOutcome<TResult>> PresentAsync(IFlowStepContent<TResult> content, FlowChrome chrome, CancellationToken ct)

## namespace SharpConsoleUI.Helpers
### static class AllocationGuard
  method Boolean AreDimensionsValid(Int32 width, Int32 height, Int32 maxDimension = ..., Int64 maxElements = ...)
  method Int64 ValidateDimensions(Int32 width, Int32 height, Int64 maxElements = ...)
  method Int64 ValidateDimensions(Int32 width, Int32 height, Int32 depth, Int64 maxElements = ...)

### static class BrailleHelpers
  method Void DrawLinePixels(Boolean[,] pixels, Int32 x0, Int32 y0, Int32 x1, Int32 y1)
  method Char GetBrailleChar(Boolean[,] pixels, Int32 cellCol, Int32 cellRow)

### enum ClipboardBackend : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Unknown, WlClipboard, Xclip, Xsel, Pbcopy, WindowsClip, InternalFallback

### static class ClipboardHelper
  prop ClipboardBackend Backend { get; }
  prop Int32 MaxOsc52Bytes { get;set; }
  prop Osc52Mode Osc52Mode { get;set; }
  method String GetText()
  method String GetTextWithTimeout(Int32 timeoutMs = ...)
  method Void SetText(String text)

### static class ColorBlendHelper
  method Void ApplyColorOverlay(CharacterBuffer buffer, Color overlayColor, Single intensity, Single foregroundBlendRatio = ...)
  method Void ApplyColorOverlay(CharacterBuffer buffer, Color overlayColor, Single intensity, Single foregroundBlendRatio, LayoutRect region)
  method Color BlendColor(Color original, Color target, Single amount)

### class ColorGradient
  method ColorGradient FromColors(Color[] colors)
  method Color Interpolate(Double normalizedValue)
  method ColorGradient Parse(String spec)
  method ColorGradient Reverse()

### static class ColorResolver
  method Nullable<Color> ColorRoleBackground(ColorRole role, IContainer container, Boolean outline, ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)
  method Nullable<Color> ColorRoleBorder(ColorRole role, IContainer container, Boolean outline, ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)
  method Nullable<Color> ColorRoleForeground(ColorRole role, IContainer container, Boolean outline, ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)
  method Nullable<Color> ColorRoleTextOnBackground(ColorRole role, IContainer container, Boolean outline, ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)
  method Color ResolveBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveBarGraphBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveButtonBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveButtonDisabledBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveButtonDisabledForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveButtonFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveButtonFocusedForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveButtonForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveCheckboxBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveCheckboxDisabledBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveCheckboxFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveCollapsibleHeaderFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveCollapsibleHeaderFocusedForeground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveDatePickerBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveDatePickerFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveDatePickerFocusedForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDatePickerForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDatePickerSegmentBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveDatePickerSegmentForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDropdownBackground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDropdownForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDropdownHighlightBackground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveDropdownHighlightForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveLineGraphBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveListBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveMenuBarBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveMenuBarForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveMenuBarHighlightBackground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveMenuBarHighlightForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveMultilineEditBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveMultilineEditFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveSparklineBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStartMenuBackground(Nullable<Color> explicitValue, ITheme theme)
  method Color ResolveStartMenuForeground(Nullable<Color> explicitValue, ITheme theme)
  method Color ResolveStartMenuHeaderBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStartMenuHeaderForeground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStartMenuHighlightBackground(Nullable<Color> explicitValue, ITheme theme)
  method Color ResolveStartMenuHighlightForeground(Nullable<Color> explicitValue, ITheme theme)
  method Color ResolveStartMenuInfoStripForeground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStartMenuSectionHeaderBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStatusBarBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveStatusBarForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveStatusBarShortcutForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTabContentBorder(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTabHeaderActiveBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderActiveFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderActiveFocusedForeground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderActiveForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTabHeaderBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderDisabledBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderDisabledForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTabHeaderFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderFocusedForeground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTabHeaderForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTimePickerBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTimePickerDisabledForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTimePickerFocusedBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTimePickerFocusedForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTimePickerForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTimePickerSegmentBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTimePickerSegmentForeground(Nullable<Color> explicitValue, IContainer container, Color defaultColor = ...)
  method Color ResolveTreeBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTreeSelectionBackground(Nullable<Color> explicitValue, IContainer container)
  method Color ResolveTreeUnfocusedSelectionBackground(Nullable<Color> explicitValue, IContainer container)

### static class ColorRoleResolver
  method ColorRoleSet Resolve(ColorRole role, IContainer container, Boolean outline = ..., ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)
  method ColorRoleSet Resolve(ColorRole role, ITheme theme, Boolean outline = ..., ColorRoleState state = ..., Nullable<ThemeMode> mode = ...)

### static class ContentHelper
  method Int32 GetCenter(Int32 availableWidth, Int32 contentWidth)

### static class ControlRenderingHelpers
  method Void FillBottomMargin(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Int32 endY, Color foreground, Color background)
  method Void FillHorizontalMargins(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Int32 y, Int32 contentStartX, Int32 contentWidth, Color foreground, Color background)
  method Void FillLineCharacter(CharacterBuffer buffer, LayoutRect rect, LayoutRect clipRect, Char lineChar, Color lineColor, Color background)
  method Void FillRect(CharacterBuffer buffer, LayoutRect rect, Color foreground, Color background)
  method Void FillTopMargin(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Int32 startY, Color foreground, Color background)

### static class DragAutoScroll
  method Int32 ComputeStep(Int32 dragRelativeY, Int32 viewportHeightRows, Double elapsedMs, Double& carry)

### static class ExceptionFormatter
  method Void WriteException(Exception ex, TextWriter output = ...)

### static class GeometryHelpers
  method List<Rectangle> CalculateExposedRegions(Rectangle oldBounds, Rectangle newBounds)
  method List<Rectangle> CalculateUncoveredRegions(Rectangle region, List<Window> coveringWindows)
  method Boolean DoesRectangleIntersect(Rectangle rect1, Rectangle rect2)
  method Boolean DoesRectangleOverlapWindow(Rectangle rect, Window window)
  method Rectangle GetRectangleIntersection(Rectangle rect1, Rectangle rect2)
  method List<Rectangle> OptimizeExposedRegions(List<Rectangle> regions)
  method List<Rectangle> SubtractRectangleFromRegions(List<Rectangle> regions, Rectangle subtract)
  method ValueTuple<Int32, Int32> TranslateToAbsolute(Window window, Point point, Int32 desktopTopOffset)
  method Point TranslateToRelative(Window window, Nullable<Point> point, Int32 desktopTopOffset)

### enum KeyCode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Null, Backspace, Tab, Clear, Enter, Esc, Space, D0, D1, D2, D3, D4, D5, D6, D7, D8, D9, A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z, CharMask, MaxCodePoint, PageUp, PageDown, End, Home, CursorLeft, CursorUp, CursorRight, CursorDown, PrintScreen, Insert, Delete, F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12, F13, F14, F15, F16, F17, F18, F19, F20, F21, F22, F23, F24, ShiftMask, CtrlMask, AltMask, SpecialMask

### static class LinkHitTester
  method Nullable<LinkSpan> FindAt(IReadOnlyList<LinkSpan> rowSpans, Int32 originX, Int32 relativeX)

### static class Osc52
  method String BuildSequence(String text, Boolean tmuxWrap, Int32 maxBytes)

### enum Osc52Mode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Auto, Enabled, Disabled

### static class PaletteColors
  method Color ContrastOn(Color background)
  method Color EffectiveSurface(Nullable<Color> controlBackground, Color windowBackground)
  method Color EnsureContrast(Color color, Color background, Double minGap = ...)
  method Boolean IsDark(Color color)
  method Double Luminance(Color color)
  method Color Mix(Color color, Color other, Double amount)
  method Color ReadableOn(Color background)
  method Color Shade(Color color, Double amount)
  method Color Tint(Color color, Double amount)

### static class PanelBorderRenderer
  method Void DrawBorderedRow(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, LayoutRect clipRect, BoxChars box, Color borderColor, Color bgColor, List<Cell> contentCells = ..., Int32 contentOffset = ...)
  method Void DrawBottomBorder(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, LayoutRect clipRect, BoxChars box, Color borderColor, Color bgColor)
  method Void DrawTitledRule(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, LayoutRect clipRect, BoxChars box, Color borderColor, Color bgColor, String header, TextJustification headerAlignment)
  method Void DrawTopBorder(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, LayoutRect clipRect, BoxChars box, Color borderColor, Color bgColor, String header, TextJustification headerAlignment)

### static class PathValidator
  method Boolean IsPathWithinDirectory(String filePath, String allowedDirectory)
  method Boolean IsSensitiveSystemPath(String path)
  method Boolean IsSymlink(String path)
  method Boolean ValidatePath(String filePath, String allowedDirectory, String& reason)

### static class ProcessRunner
  method Boolean CanRun(String executable, IEnumerable<String> arguments, Int32 timeoutMs = ...)
  method String RunAndReadOutput(String executable, IEnumerable<String> arguments, Int32 timeoutMs = ...)
  method Void RunWithInput(String executable, IEnumerable<String> arguments, String stdinInput, Int32 timeoutMs = ...)
  method Process StartProcess(String executable, IEnumerable<String> arguments, Boolean redirectStdin = ..., Boolean redirectStdout = ..., Boolean redirectStderr = ...)

### static class PropertySetterHelper
  method Boolean SetBoolProperty(Boolean& field, Boolean value, IContainer container)
  method Boolean SetColorProperty(Nullable`1& field, Nullable<Color> value, IContainer container)
  method Boolean SetDimensionProperty(Nullable`1& field, Nullable<Int32> value, IContainer container)
  method Boolean SetEnumProperty(TEnum& field, TEnum value, IContainer container)
  method Boolean SetProperty(T& field, T value, IContainer container, Func<T, T> validate = ..., Boolean invalidate = ...)
  method Boolean SetStringProperty(String& field, String value, IContainer container, Boolean nullToEmpty = ...)

### static class ScrollbarHelper
  method Int32 CalculateDragOffset(Int32 dragDeltaY, Int32 dragStartOffset, Int32 contentAreaHeight, Int32 thumbHeight, Int32 totalItems, Int32 visibleItems)
  method Void DrawVerticalScrollbar(CharacterBuffer buffer, Int32 x, Int32 startY, Int32 height, Int32 totalItems, Int32 visibleItems, Int32 scrollOffset, Color thumbColor, Color trackColor, Color bgColor)
  method ValueTuple<Int32, Int32, Int32, Int32> GetVerticalGeometry(Int32 contentAreaHeight, Int32 totalItems, Int32 visibleItems, Int32 scrollOffset)
  method ScrollbarHitZone HitTest(Int32 relativeY, Int32 trackHeight, Int32 thumbY, Int32 thumbHeight)

### enum ScrollbarHitZone : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: None, UpArrow, DownArrow, Thumb, TrackAbove, TrackBelow

### static class ScrollingHelper
  method Void CenterIndexInViewport(Int32 selectedIndex, Int32& scrollOffset, Int32 visibleItems, Int32 totalItems)
  method Void EnsureIndexVisible(Int32 selectedIndex, Int32& scrollOffset, Int32 visibleItems, Int32 totalItems)
  method Int32 GetMaxScrollOffset(Int32 totalItems, Int32 visibleItems)
  method Boolean IsIndexVisible(Int32 index, Int32 scrollOffset, Int32 visibleItems)
  method Void ScrollByDelta(Int32& scrollOffset, Int32 delta, Int32 totalItems, Int32 visibleItems)

### static class SelectionStateHelper
  method Boolean UpdateSelection(Int32& currentIndex, Int32 newIndex, Int32 maxIndex, Action<Int32> onChanged = ...)
  method Boolean UpdateSelectionByOffset(Int32& currentIndex, Int32 offset, Int32 maxIndex, Action<Int32> onChanged = ...)
  method Boolean UpdateSelectionByPage(Int32& currentIndex, Int32 pageSize, Int32 direction, Int32 maxIndex, Action<Int32> onChanged = ...)
  method Boolean UpdateSelectionWithScroll(Int32& currentIndex, Int32 newIndex, Int32 maxIndex, Int32& scrollOffset, Int32 visibleItems, Action<Int32> onChanged = ...)

### static class SequenceHelper
  method String GetC1ControlChar(Char& c)
  method ValueTuple<String, String, String[], String> GetEscapeResult(Char[] kChar)
  method Char[] GetKeyCharArray(ConsoleKeyInfo[] cki)
  method Void GetMouse(ConsoleKeyInfo[] cki, List`1& mouseFlags, Point& pos, Action<MouseFlags, Point> continuousButtonPressedHandler)

### class Size
  ctor(Int32 width, Int32 height)
  prop Int32 Height { get;set; }
  prop Int32 Width { get;set; }

### static class SliderRenderingHelper
  method Void PaintHorizontalTrackSegment(CharacterBuffer buffer, LayoutRect clipRect, LayoutRect bounds, Int32 x, Int32 y, Int32 length, Char trackChar, Color color, Color bgColor)
  method Void PaintVerticalTrackSegment(CharacterBuffer buffer, LayoutRect clipRect, LayoutRect bounds, Int32 x, Int32 y, Int32 length, Char trackChar, Color color, Color bgColor)
  method Double PositionToValue(Int32 position, Double min, Double max, Int32 trackLength)
  method Double SnapToStep(Double value, Double min, Double max, Double step)
  method Int32 ValueToPosition(Double value, Double min, Double max, Int32 trackLength)

### class SpinnerTextAnimator [impl: IDisposable]
  ctor(ConsoleWindowSystem system, SpinnerStyle style, Action<String> setter, Nullable<Int32> intervalMs = ...)
  ctor(ConsoleWindowSystem system, IReadOnlyList<String> frames, Action<String> setter, Nullable<Int32> intervalMs = ...)
  prop Int32 FrameWidth { get; }
  prop Int32 IntervalMs { get; }
  prop Boolean Visible { get;set; }
  method Void Dispose()
  method Void Start()
  method Void Stop()

### static class StringBuilderExtensions
  method StringBuilder AppendRune(StringBuilder sb, Rune rune)

### static class StringHelper
  method String TrimWithEllipsis(String input, Int32 maxLength, Int32 ellipsisPosition)

### static class TerminalCapabilities
  prop Boolean IsRemoteSession { get; }
  prop Boolean IsScreen { get; }
  prop Boolean IsTmux { get; }
  prop Boolean SupportsKittyGraphics { get; }
  prop Boolean SupportsOsc52 { get; }
  prop Boolean SupportsUnicode16Widths { get; }
  prop Boolean SupportsVS16Widening { get; }
  prop Boolean SupportsZwjLigation { get; }
  method Void Probe(Action<String> write, Func<Int32> readByte)
  method Void SetKittyGraphics(Boolean supported)
  method Void SetOsc52Override(Nullable<Boolean> value)
  method Void SetUnicode16Widths(Boolean supported)
  method Void SetVS16Widening(Boolean supported)

### class TextMeasurementCache
  ctor(Func<String, Int32> measurementFunc)
  prop Int32 CachedCount { get; }
  method Int32 GetCachedLength(String text)
  method Int32 GetCachedTotalLength(String[] texts)
  method Void InvalidateCache()
  method Void InvalidateCachedEntry(String text)

### static class TextSanitizer
  method Boolean IsSafeCombiner(Rune r)
  method Boolean IsUnsafeRune(Rune r)
  method Rune SanitizeRune(Rune r)

### static class TextTruncationHelper
  method String Truncate(String text, Int32 maxWidth, String ellipsis = ..., TextMeasurementCache cache = ...)
  method String TruncateWithFixedParts(String prefix, String content, String suffix, Int32 totalMaxWidth, TextMeasurementCache cache, String ellipsis = ...)
  method String TruncateWithPrefix(String prefix, String content, Int32 totalMaxWidth, TextMeasurementCache cache, String ellipsis = ...)
  method String TruncateWithSuffix(String content, String suffix, Int32 totalMaxWidth, TextMeasurementCache cache, String ellipsis = ...)

### class ThreadSafeStringBuilder
  ctor()
  method Void Append(String value)
  method Void AppendLine(String value)
  method String ToString()

### static class UnicodeWidth
  method Int32 CharOffsetToColumn(String s, Int32 charOffset)
  method Int32 ColumnToCharOffset(String s, Int32 column)
  method Int32 GetCharWidth(Char c)
  method Int32 GetRuneWidth(Rune r)
  method Int32 GetStringWidth(String s)
  method Boolean IsVS16(Rune r)
  method Boolean IsVs16Widened(Rune baseRune)
  method Boolean IsWide(Char c)
  method Boolean IsWideRune(Rune r)
  method Boolean IsZeroWidth(Rune r)
  method ValueTuple<Int32, Int32> TakeColumns(String s, Int32 startChar, Int32 maxColumns)

### static class WordBoundaryHelper
  method Int32 FindNextWordBoundary(String line, Int32 position)
  method Int32 FindPreviousWordBoundary(String line, Int32 position)
  method ValueTuple<Int32, Int32> FindWordAt(String line, Int32 position)

## namespace SharpConsoleUI.Highlighting
### class BashSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class CSharpLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<CSharpLineState>]
  ctor(Boolean InBlockComment = ...)
  prop Boolean InBlockComment { get;set; }
  method CSharpLineState <Clone>$()
  method Void Deconstruct(Boolean& InBlockComment)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(CSharpLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class CSharpSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class CssLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<CssLineState>]
  ctor(Boolean InBlockComment = ...)
  prop Boolean InBlockComment { get;set; }
  method CssLineState <Clone>$()
  method Void Deconstruct(Boolean& InBlockComment)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(CssLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class CssSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class DiffSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class DockerfileSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class HtmlLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<HtmlLineState>]
  ctor(Boolean InComment = ..., Boolean InScript = ..., Boolean InStyle = ...)
  prop Boolean InComment { get;set; }
  prop Boolean InScript { get;set; }
  prop Boolean InStyle { get;set; }
  method HtmlLineState <Clone>$()
  method Void Deconstruct(Boolean& InComment, Boolean& InScript, Boolean& InStyle)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(HtmlLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class HtmlSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class JsLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<JsLineState>]
  ctor(Boolean InBlockComment = ..., Boolean InTemplateLiteral = ...)
  prop Boolean InBlockComment { get;set; }
  prop Boolean InTemplateLiteral { get;set; }
  method JsLineState <Clone>$()
  method Void Deconstruct(Boolean& InBlockComment, Boolean& InTemplateLiteral)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(JsLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class JsonLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<JsonLineState>]
  ctor(Boolean InBlockComment = ...)
  prop Boolean InBlockComment { get;set; }
  method JsonLineState <Clone>$()
  method Void Deconstruct(Boolean& InBlockComment)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(JsonLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class JsonSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class JsSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class MarkdownLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<MarkdownLineState>]
  ctor(Boolean InFencedBlock = ...)
  prop Boolean InFencedBlock { get;set; }
  method MarkdownLineState <Clone>$()
  method Void Deconstruct(Boolean& InFencedBlock)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(MarkdownLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class MarkdownSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class RazorLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<RazorLineState>]
  ctor(Boolean InHtmlComment = ..., Boolean InCodeBlock = ..., Boolean InBlockComment = ..., Int32 BraceDepth = ...)
  prop Int32 BraceDepth { get;set; }
  prop Boolean InBlockComment { get;set; }
  prop Boolean InCodeBlock { get;set; }
  prop Boolean InHtmlComment { get;set; }
  method RazorLineState <Clone>$()
  method Void Deconstruct(Boolean& InHtmlComment, Boolean& InCodeBlock, Boolean& InBlockComment, Int32& BraceDepth)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(RazorLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class RazorSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class SlnSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### static class SyntaxHighlighters
  method ISyntaxHighlighter For(String language)
  method Boolean Has(String language)
  method Void Register(String language, ISyntaxHighlighter highlighter)

### class XmlLineState : SyntaxLineState [impl: IEquatable<SyntaxLineState>, IEquatable<XmlLineState>]
  ctor(Boolean InComment = ..., Boolean InCData = ...)
  prop Boolean InCData { get;set; }
  prop Boolean InComment { get;set; }
  method XmlLineState <Clone>$()
  method Void Deconstruct(Boolean& InComment, Boolean& InCData)
  method Boolean Equals(Object obj)
  method Boolean Equals(SyntaxLineState other)
  method Boolean Equals(XmlLineState other)
  method Int32 GetHashCode()
  method String ToString()

### class XmlSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

### class YamlSyntaxHighlighter [impl: ISyntaxHighlighter]
  ctor()
  method ValueTuple<IReadOnlyList<SyntaxToken>, SyntaxLineState> Tokenize(String line, Int32 lineIndex, SyntaxLineState startState)

## namespace SharpConsoleUI.Html
### struct ColumnDef : ValueType

### enum ColumnType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Fr, Fixed

### static class HtmlBlockFlow
  method LayoutLine[] FlowBlocks(IElement root, Int32 maxWidth, Color defaultFg, Color defaultBg, Int32 blockSpacing = ..., Nullable<Color> linkColor = ..., Nullable<Color> visitedLinkColor = ..., Boolean showImages = ..., Dictionary<String, PixelBuffer> imageCache = ..., IDocument cssDocument = ..., IGraphicsProtocol graphicsProtocol = ...)

### static class HtmlConstants

### static class HtmlGridLayout
  method LayoutLine[] LayoutGrid(IElement gridElement, Int32 maxWidth, String gridTemplateColumns, Int32 gap, Color defaultFg, Color defaultBg, Nullable<Color> linkColor = ...)
  method List<ColumnDef> ParseColumnDefs(String templateColumns)

### static class HtmlImageLoader
  method Cell[][] LoadAndRender(String url, Int32 maxWidthChars, Color background, IGraphicsProtocol graphicsProtocol = ...)
  method Task<Cell[][]> LoadAndRenderAsync(String url, Int32 maxWidthChars, Color background, IGraphicsProtocol graphicsProtocol = ...)
  method Cell[][] RenderFromBuffer(PixelBuffer buffer, Int32 maxWidthChars, Color background, IGraphicsProtocol graphicsProtocol = ...)

### static class HtmlInlineFlow
  method List<LayoutLine> FlowInline(INodeList nodes, Int32 maxWidth, Color defaultFg, Color defaultBg, TextDecoration inheritedDecorations = ..., TextAlignment alignment = ..., Nullable<Color> linkColor = ..., Nullable<Color> visitedLinkColor = ...)

### class HtmlLayoutEngine
  ctor()
  event Action CssLoaded
  method List<String> GetImageUrls(String html, String baseUrl = ...)
  method LayoutResult Layout(String html, Int32 maxWidth, Color defaultFg, Color defaultBg, Int32 blockSpacing = ..., Nullable<Color> linkColor = ..., Nullable<Color> visitedLinkColor = ..., String baseUrl = ..., Boolean showImages = ..., Dictionary<String, PixelBuffer> imageCache = ..., IGraphicsProtocol graphicsProtocol = ...)
  method LayoutResult LayoutDocument(IDocument document, Int32 maxWidth, Color defaultFg, Color defaultBg, Int32 blockSpacing = ..., Nullable<Color> linkColor = ..., Nullable<Color> visitedLinkColor = ..., Boolean showImages = ..., Dictionary<String, PixelBuffer> imageCache = ..., IGraphicsProtocol graphicsProtocol = ...)
  method Task LoadCssAsync(String html, String baseUrl)

### static class HtmlStyleResolver
  method Nullable<Color> ParseCssColor(String cssColor)
  method Int32 ParsePxToChars(String value)
  method Int32 ParsePxToLines(String value)
  method ResolvedStyle Resolve(IElement element, Color defaultFg, Color defaultBg)

### static class HtmlTableLayout
  method LayoutLine[] LayoutTable(IElement tableElement, Int32 maxWidth, Color defaultFg, Color defaultBg, Nullable<Color> linkColor = ...)

### struct LayoutLine : ValueType
  ctor(Int32 y, Int32 x, Int32 width, Cell[] cells, TextAlignment alignment, LinkRegion[] links = ...)

### struct LayoutResult : ValueType
  ctor(LayoutLine[] lines, Int32 totalHeight)

### struct LinkRegion : ValueType
  ctor(Int32 startX, Int32 endX, String url, String text, Int32 linkId = ...)

### struct ResolvedStyle : ValueType

### enum TextAlignment : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Center, Right

## namespace SharpConsoleUI.Imaging
### static class HalfBlockRenderer
  method Cell[,] Render(PixelBuffer image, Color windowBackground)
  method Cell[,] RenderScaled(PixelBuffer image, Int32 cols, Int32 rows, Color windowBackground)

### struct ImagePixel : ValueType [impl: IEquatable<ImagePixel>]
  ctor(Byte R, Byte G, Byte B)
  prop Byte B { get;set; }
  prop Byte G { get;set; }
  prop Byte R { get;set; }
  method Void Deconstruct(Byte& R, Byte& G, Byte& B)
  method Boolean Equals(Object obj)
  method Boolean Equals(ImagePixel other)
  method Int32 GetHashCode()
  method String ToString()

### enum ImageScaleMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Fit, Fill, Stretch, None

### class PixelBuffer
  ctor(Int32 width, Int32 height)
  prop Int32 Height { get;set; }
  prop Int32 Width { get;set; }
  method PixelBuffer FromArgbArray(Int32[] argbPixels, Int32 width, Int32 height)
  method PixelBuffer FromFile(String filePath)
  method PixelBuffer FromImageSharp(Image<Rgb24> image)
  method PixelBuffer FromPixelArray(ImagePixel[] pixels, Int32 width, Int32 height)
  method PixelBuffer FromStream(Stream stream)
  method ImagePixel GetPixel(Int32 x, Int32 y)
  method PixelBuffer Resize(Int32 targetWidth, Int32 targetHeight)
  method Void SetPixel(Int32 x, Int32 y, ImagePixel pixel)

## namespace SharpConsoleUI.Input
### class InputCoordinator
  ctor(IConsoleDriver consoleDriver, InputStateService inputStateService, WindowStateService windowStateService, ILogService logService, ConsoleWindowSystem context)
  method Void ProcessInput()
  method Void RegisterEventHandlers(EventHandler<ConsoleKeyInfo> keyPressedHandler)
  method Void UnregisterEventHandlers(EventHandler<ConsoleKeyInfo> keyPressedHandler)

## namespace SharpConsoleUI.Layout
### struct BufferSnapshot : ValueType [impl: IEquatable<BufferSnapshot>]
  ctor(Int32 Width, Int32 Height, Cell[,] Cells)
  prop Cell[,] Cells { get;set; }
  prop Int32 Height { get;set; }
  prop Int32 Width { get;set; }
  method Void Deconstruct(Int32& Width, Int32& Height, Cell[,]& Cells)
  method Boolean Equals(Object obj)
  method Boolean Equals(BufferSnapshot other)
  method Cell GetCell(Int32 x, Int32 y)
  method Int32 GetHashCode()
  method String ToString()

### struct Cell : ValueType [impl: IEquatable<Cell>]
  ctor(Rune character, Color foreground, Color background)
  ctor(Char character, Color foreground, Color background)
  ctor(Rune character, Color foreground, Color background, TextDecoration decorations)
  ctor(Char character, Color foreground, Color background, TextDecoration decorations)
  prop Cell Blank { get; }
  method Void AppendCombiner(Rune r)
  method Cell AsClean()
  method Cell AsDirty()
  method Cell BlankWithBackground(Color background)
  method Cell Create(Char character, Color foreground, Color background)
  method Cell Create(Rune character, Color foreground, Color background)
  method Boolean Equals(Cell other)
  method Boolean Equals(Object obj)
  method Int32 GetHashCode()
  method String ToString()
  method Boolean VisuallyEquals(Cell other)

### struct CellChange : ValueType [impl: IEquatable<CellChange>]
  ctor(Int32 X, Int32 Y, Cell Cell)
  prop Cell Cell { get;set; }
  prop Int32 X { get;set; }
  prop Int32 Y { get;set; }
  method Void Deconstruct(Int32& X, Int32& Y, Cell& Cell)
  method Boolean Equals(Object obj)
  method Boolean Equals(CellChange other)
  method Int32 GetHashCode()
  method String ToString()

### class CharacterBuffer
  ctor(Int32 width, Int32 height, Nullable<Color> defaultBackground = ...)
  prop LayoutRect Bounds { get; }
  prop RenderingDiagnostics Diagnostics { get;set; }
  prop Int32 Height { get;set; }
  prop LayoutSize Size { get; }
  prop Int32 Width { get;set; }
  method Void Clear(Color background)
  method Void ClearRect(LayoutRect rect, Color background)
  method Void Commit()
  method Void CopyFrom(CharacterBuffer source, LayoutRect sourceRect, Int32 destX, Int32 destY)
  method BufferSnapshot CreateSnapshot()
  method Void DrawBox(LayoutRect rect, BoxChars chars, Color foreground, Color background)
  method Void DrawHorizontalLine(Int32 x, Int32 y, Int32 length, Char character, Color foreground, Color background)
  method Void DrawVerticalLine(Int32 x, Int32 y, Int32 length, Char character, Color foreground, Color background)
  method Void FillGradient(LayoutRect rect, ColorGradient gradient, GradientDirection direction)
  method Void FillRect(LayoutRect rect, Char character, Color foreground, Color background)
  method Void FillRect(LayoutRect rect, Rune character, Color foreground, Color background)
  method Void FillRect(LayoutRect rect, Color background)
  method Cell GetCell(Int32 x, Int32 y)
  method IEnumerable<CellChange> GetChanges()
  method IEnumerable<CellChange> GetDirtyCells()
  method Void InvalidateAll()
  method Void InvalidateRect(LayoutRect rect)
  method Void Resize(Int32 newWidth, Int32 newHeight)
  method Void SetCell(Int32 x, Int32 y, Cell cell)
  method Void SetCellColors(Int32 x, Int32 y, Color foreground, Color background)
  method Void SetCellDirect(Int32 x, Int32 y, Cell cell)
  method Void SetNarrowCell(Int32 x, Int32 y, Char character, Color foreground, Color background)
  method Void SetNarrowCell(Int32 x, Int32 y, Rune character, Color foreground, Color background)
  method List<String> ToLines(Color defaultForeground, Color defaultBackground)
  method Void WriteCells(Int32 x, Int32 y, IEnumerable<Cell> cells)
  method Void WriteCellsClipped(Int32 x, Int32 y, IEnumerable<Cell> cells, LayoutRect clipRect)
  method Void WriteString(Int32 x, Int32 y, String text, Color foreground, Color background, Boolean sanitize = ...)
  method Void WriteStringClipped(Int32 x, Int32 y, String text, Color foreground, Color background, LayoutRect clipRect, Boolean sanitize = ...)

### class CollapsibleLayout [impl: ILayoutContainer]
  ctor()
  method Void ArrangeChildren(LayoutNode node, LayoutRect bounds)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### class ControlBounds
  ctor(IWindowControl control, Window parentWindow)
  prop IWindowControl Control { get; }
  prop Rectangle ControlContentBounds { get;set; }
  prop Boolean HasInternalScrolling { get;set; }
  prop Boolean IsVisible { get;set; }
  prop Window ParentWindow { get; }
  prop Point ScrollOffset { get;set; }
  prop Size ViewportSize { get;set; }
  prop Rectangle WindowContentBounds { get;set; }
  method Point ControlToViewport(Point controlPosition)
  method Point ControlToWindow(Point controlPosition)
  method Point ControlToWindowContent(Point controlPosition)
  method Rectangle GetVisibleContentBounds()
  method Boolean IsPositionVisible(Point controlPosition)
  method Point WindowContentToControl(Point windowContentPosition)
  method Point WindowToControl(Point windowPosition)

### class GridLayout [impl: ILayoutContainer, IRegionClippingLayout]
  ctor(IGridSource source)
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method LayoutRect GetPaintClipRect(LayoutNode child, LayoutRect parentClipRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### struct GridLength : ValueType
  prop Nullable<Int32> Max { get; }
  prop Nullable<Int32> Min { get; }
  prop GridUnitType Type { get; }
  prop Int32 Value { get; }
  prop Double Weight { get; }
  method GridLength Auto(Nullable<Int32> min = ..., Nullable<Int32> max = ...)
  method GridLength Cells(Int32 n, Nullable<Int32> min = ..., Nullable<Int32> max = ...)
  method GridLength Star(Double weight = ..., Nullable<Int32> min = ..., Nullable<Int32> max = ...)

### struct GridPlacement : ValueType [impl: IEquatable<GridPlacement>]
  ctor(Int32 Row, Int32 Col, Int32 RowSpan = ..., Int32 ColSpan = ...)
  prop Nullable<Color> Background { get;set; }
  prop BorderStyle Border { get;set; }
  prop Padding CellPadding { get;set; }
  prop Int32 Col { get;set; }
  prop Int32 ColSpan { get;set; }
  prop Int32 Row { get;set; }
  prop Int32 RowSpan { get;set; }
  method Void Deconstruct(Int32& Row, Int32& Col, Int32& RowSpan, Int32& ColSpan)
  method Boolean Equals(Object obj)
  method Boolean Equals(GridPlacement other)
  method Int32 GetHashCode()
  method String ToString()

### static class GridTrackSizer
  method Int32[] Size(IReadOnlyList<GridLength> defs, Int32[] autoContentSizes, Int32 available, Int32 gap)

### enum GridUnitType : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Fixed, Auto, Star

### enum HorizontalAlignment : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Center, Right, Stretch

### class HorizontalLayout [impl: ILayoutContainer]
  ctor()
  prop Int32 Spacing { get;set; }
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### interface IDOMMeasurable
  method LayoutSize MeasureDOM(LayoutConstraints constraints)

### interface IDOMPaintable
  method LayoutSize MeasureDOM(LayoutConstraints constraints)
  method Void PaintDOM(CharacterBuffer buffer, LayoutRect bounds, LayoutRect clipRect, Color defaultForeground, Color defaultBackground)

### interface IFillReportsMinimumHeight

### interface IGridSource
  prop IReadOnlyList<GridLength> ColumnDefinitions { get; }
  prop Int32 ColumnGap { get; }
  prop Margin Margin { get; }
  prop IReadOnlyList<ValueTuple<IWindowControl, GridPlacement>> OrderedCells { get; }
  prop Padding Padding { get; }
  prop IReadOnlyList<GridLength> RowDefinitions { get; }
  prop Int32 RowGap { get; }

### interface IHasPortalBounds
  prop Boolean DismissOnOutsideClick { get; }
  method Rectangle GetPortalBounds()

### interface ILayoutContainer
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### interface IRegionClippingLayout
  method LayoutRect GetPaintClipRect(LayoutNode child, LayoutRect parentClipRect)

### struct LayoutConstraints : ValueType [impl: IEquatable<LayoutConstraints>]
  ctor(Int32 MinWidth, Int32 MaxWidth, Int32 MinHeight, Int32 MaxHeight)
  prop Boolean HasTightHeight { get; }
  prop Boolean HasTightWidth { get; }
  prop Boolean IsHeightEffectivelyUnbounded { get; }
  prop Boolean IsTight { get; }
  prop Boolean IsWidthEffectivelyUnbounded { get; }
  prop Int32 MaxHeight { get;set; }
  prop LayoutSize MaxSize { get; }
  prop Int32 MaxWidth { get;set; }
  prop Int32 MinHeight { get;set; }
  prop LayoutSize MinSize { get; }
  prop Int32 MinWidth { get;set; }
  prop LayoutConstraints Unbounded { get; }
  prop LayoutConstraints Zero { get; }
  method LayoutSize Constrain(LayoutSize size)
  method LayoutSize Constrain(Int32 width, Int32 height)
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutConstraints other)
  method LayoutConstraints Fixed(Int32 width, Int32 height)
  method LayoutConstraints Fixed(LayoutSize size)
  method Int32 GetHashCode()
  method LayoutConstraints Intersect(LayoutConstraints other)
  method Boolean IsSatisfiedBy(LayoutSize size)
  method LayoutConstraints Loose(Int32 maxWidth, Int32 maxHeight)
  method LayoutConstraints Loose(LayoutSize maxSize)
  method LayoutConstraints SubtractHeight(Int32 height)
  method LayoutConstraints SubtractWidth(Int32 width)
  method LayoutConstraints Tight(Int32 width, Int32 height)
  method LayoutConstraints Tight(LayoutSize size)
  method String ToString()
  method LayoutConstraints WithMaxHeight(Int32 maxHeight)
  method LayoutConstraints WithMaxWidth(Int32 maxWidth)
  method LayoutConstraints WithMinHeight(Int32 minHeight)
  method LayoutConstraints WithMinWidth(Int32 minWidth)

### class LayoutNode
  ctor(IWindowControl control, ILayoutContainer layout = ...)
  ctor(ILayoutContainer layout)
  prop LayoutRect AbsoluteBounds { get;set; }
  prop LayoutRect Bounds { get;set; }
  prop IReadOnlyList<LayoutNode> Children { get; }
  prop IWindowControl Control { get; }
  prop LayoutSize DesiredSize { get;set; }
  prop Nullable<Int32> ExplicitHeight { get;set; }
  prop Nullable<Int32> ExplicitWidth { get;set; }
  prop Double FlexFactor { get;set; }
  prop Guid Id { get; }
  prop Boolean IsVisible { get;set; }
  prop ILayoutContainer Layout { get;set; }
  prop Boolean NeedsArrange { get;set; }
  prop Boolean NeedsMeasure { get;set; }
  prop Boolean NeedsPaint { get;set; }
  prop LayoutNode Parent { get;set; }
  prop IReadOnlyList<LayoutNode> PortalChildren { get; }
  prop VerticalAlignment VerticalAlignment { get;set; }
  method Void AddChild(LayoutNode child)
  method Void AddPortalChild(LayoutNode child)
  method Void Arrange(LayoutRect finalRect)
  method Void ClearChildren()
  method LayoutNode FindByControl(IWindowControl control)
  method Int32 GetDepth()
  method LayoutNode GetRoot()
  method LayoutNode HitTest(Int32 x, Int32 y)
  method LayoutNode HitTest(Int32 x, Int32 y, LayoutRect clipRect)
  method Void InsertChild(Int32 index, LayoutNode child)
  method Void InvalidateArrange()
  method Void InvalidateMeasure()
  method Void InvalidatePaint()
  method LayoutSize Measure(LayoutConstraints constraints)
  method Void Paint(CharacterBuffer buffer, LayoutRect clipRect)
  method Void Paint(CharacterBuffer buffer, LayoutRect clipRect, Color defaultFg, Color defaultBg)
  method Boolean RemoveChild(LayoutNode child)
  method Boolean RemovePortalChild(LayoutNode child)
  method String ToDebugString(Int32 indent = ...)
  method Void Visit(Action<LayoutNode> action)

### static class LayoutNodeFactory
  method LayoutNode CreateSubtree(IWindowControl control)
  method ValueTuple<ILayoutContainer, IEnumerable<IWindowControl>> ResolveLayout(IWindowControl control)

### struct LayoutRect : ValueType [impl: IEquatable<LayoutRect>]
  ctor(Int32 X, Int32 Y, Int32 Width, Int32 Height)
  prop Int32 Bottom { get; }
  prop ValueTuple<Int32, Int32> Center { get; }
  prop LayoutRect Empty { get; }
  prop Int32 Height { get;set; }
  prop LayoutRect Infinite { get; }
  prop Boolean IsEmpty { get; }
  prop ValueTuple<Int32, Int32> Location { get; }
  prop Int32 Right { get; }
  prop LayoutSize Size { get; }
  prop Int32 Width { get;set; }
  prop Int32 X { get;set; }
  prop Int32 Y { get;set; }
  method Boolean Contains(Int32 x, Int32 y)
  method Boolean Contains(Point point)
  method Boolean Contains(LayoutRect other)
  method Void Deconstruct(Int32& X, Int32& Y, Int32& Width, Int32& Height)
  method LayoutRect Deflate(Int32 horizontal, Int32 vertical)
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutRect other)
  method LayoutRect FromPositionAndSize(Int32 x, Int32 y, LayoutSize size)
  method LayoutRect FromRectangle(Rectangle rect)
  method Int32 GetHashCode()
  method LayoutRect Inflate(Int32 horizontal, Int32 vertical)
  method LayoutRect Intersect(LayoutRect other)
  method Boolean IntersectsWith(LayoutRect other)
  method LayoutRect Offset(Int32 dx, Int32 dy)
  method Rectangle ToRectangle()
  method String ToString()
  method LayoutRect Union(LayoutRect other)
  method LayoutRect WithPosition(Int32 x, Int32 y)
  method LayoutRect WithSize(Int32 width, Int32 height)
  method LayoutRect WithSize(LayoutSize size)

### struct LayoutSize : ValueType [impl: IEquatable<LayoutSize>]
  ctor(Int32 Width, Int32 Height)
  prop Int32 Height { get;set; }
  prop LayoutSize Infinite { get; }
  prop Boolean IsEmpty { get; }
  prop Int32 Width { get;set; }
  prop LayoutSize Zero { get; }
  method LayoutSize Clamp(LayoutSize min, LayoutSize max)
  method LayoutSize Constrain(Int32 maxWidth, Int32 maxHeight)
  method LayoutSize Constrain(LayoutSize max)
  method Void Deconstruct(Int32& Width, Int32& Height)
  method Boolean Equals(Object obj)
  method Boolean Equals(LayoutSize other)
  method LayoutSize Expand(Int32 minWidth, Int32 minHeight)
  method LayoutSize Expand(LayoutSize min)
  method LayoutSize FromDrawingSize(Size size)
  method Int32 GetHashCode()
  method Size ToDrawingSize()
  method String ToString()
  method LayoutSize WithMaxHeight(Int32 maxHeight)
  method LayoutSize WithMaxWidth(Int32 maxWidth)

### struct Padding : ValueType [impl: IEquatable<Padding>]
  ctor(Int32 Left, Int32 Top, Int32 Right, Int32 Bottom)
  ctor(Int32 all)
  ctor(Int32 horizontal, Int32 vertical)
  prop Int32 Bottom { get;set; }
  prop Int32 Left { get;set; }
  prop Padding None { get; }
  prop Int32 Right { get;set; }
  prop Int32 Top { get;set; }
  method Void Deconstruct(Int32& Left, Int32& Top, Int32& Right, Int32& Bottom)
  method Boolean Equals(Object obj)
  method Boolean Equals(Padding other)
  method Int32 GetHashCode()
  method String ToString()

### enum PortalPlacement : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Below, Above, Right, Left, BelowOrAbove, AboveOrBelow, RightOrLeft, LeftOrRight

### static class PortalPositioner
  method PortalPositionResult Calculate(PortalPositionRequest request)
  method PortalPositionResult CalculateFromPoint(Point anchor, Size contentSize, Rectangle screenBounds, PortalPlacement placement = ..., Size minSize = ...)

### struct PortalPositionRequest : ValueType [impl: IEquatable<PortalPositionRequest>]
  ctor(Rectangle Anchor, Size ContentSize, Rectangle ScreenBounds, PortalPlacement Placement, Int32 AlignmentOffset = ...)
  prop Int32 AlignmentOffset { get;set; }
  prop Rectangle Anchor { get;set; }
  prop Size ContentSize { get;set; }
  prop PortalPlacement Placement { get;set; }
  prop Rectangle ScreenBounds { get;set; }
  method Void Deconstruct(Rectangle& Anchor, Size& ContentSize, Rectangle& ScreenBounds, PortalPlacement& Placement, Int32& AlignmentOffset)
  method Boolean Equals(Object obj)
  method Boolean Equals(PortalPositionRequest other)
  method Int32 GetHashCode()
  method String ToString()

### struct PortalPositionResult : ValueType [impl: IEquatable<PortalPositionResult>]
  ctor(Rectangle Bounds, PortalPlacement ActualPlacement, Boolean WasClamped)
  prop PortalPlacement ActualPlacement { get;set; }
  prop Rectangle Bounds { get;set; }
  prop Boolean WasClamped { get;set; }
  method Void Deconstruct(Rectangle& Bounds, PortalPlacement& ActualPlacement, Boolean& WasClamped)
  method Boolean Equals(Object obj)
  method Boolean Equals(PortalPositionResult other)
  method Int32 GetHashCode()
  method String ToString()

### class ScrollableLayoutNode : LayoutNode
  ctor(IWindowControl control = ..., ILayoutContainer layout = ...)
  prop Boolean CanScrollHorizontally { get; }
  prop Boolean CanScrollVertically { get; }
  prop LayoutSize ContentSize { get;set; }
  prop Int32 MaxScrollX { get; }
  prop Int32 MaxScrollY { get; }
  prop Int32 ScrollX { get;set; }
  prop Int32 ScrollY { get;set; }
  prop LayoutSize ViewportSize { get;set; }
  method Void EnsureVisible(Int32 y)
  method Void EnsureVisible(LayoutRect rect)
  method ValueTuple<Int32, Int32> GetVisibleChildRange()
  method LayoutNode HitTest(Int32 x, Int32 y)
  method LayoutNode HitTest(Int32 x, Int32 y, LayoutRect clipRect)
  method LayoutSize Measure(LayoutConstraints constraints)
  method Void PageDown()
  method Void PageUp()
  method Void Paint(CharacterBuffer buffer, LayoutRect clipRect)
  method Void ScrollBy(Int32 deltaX, Int32 deltaY)
  method Void ScrollTo(Int32 x, Int32 y)
  method Void ScrollToBottom()
  method Void ScrollToTop()

### class ScrollLayout [impl: ILayoutContainer, IRegionClippingLayout]
  ctor()
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method LayoutRect GetPaintClipRect(LayoutNode child, LayoutRect parentClipRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### class TabLayout [impl: ILayoutContainer]
  ctor()
  method Void ArrangeChildren(LayoutNode node, LayoutRect bounds)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### enum TextJustification : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Left, Center, Right

### enum VerticalAlignment : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Top, Center, Bottom, Fill

### class VerticalStackLayout [impl: ILayoutContainer]
  ctor()
  prop Int32 Spacing { get;set; }
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)

### class WindowContentLayout [impl: ILayoutContainer, IRegionClippingLayout]
  ctor()
  prop Boolean CanScroll { get; }
  prop Int32 MaxScrollOffset { get; }
  prop Int32 ScrollableBottom { get;set; }
  prop Int32 ScrollableContentHeight { get;set; }
  prop Int32 ScrollableTop { get;set; }
  prop Int32 ScrollOffset { get;set; }
  prop Int32 StickyBottomHeight { get;set; }
  prop Int32 StickyTopHeight { get;set; }
  prop Int32 ViewportHeight { get;set; }
  method Void ArrangeChildren(LayoutNode node, LayoutRect finalRect)
  method Void EnsureVisible(Int32 y)
  method LayoutRect GetPaintClipRect(LayoutNode child, LayoutRect parentClipRect)
  method LayoutSize MeasureChildren(LayoutNode node, LayoutConstraints constraints)
  method Void PageDown()
  method Void PageUp()
  method Void ScrollBy(Int32 delta)
  method Void ScrollToBottom()
  method Void ScrollToTop()

### class WindowLayoutManager
  ctor(Window window)
  method ValueTuple<IWindowControl, Point> GetControlAtWindowPosition(Point windowPosition)
  method ControlBounds GetControlBounds(IWindowControl control)
  method ControlBounds GetOrCreateControlBounds(IWindowControl control)
  method Nullable<Point> TranslateLogicalCursorToContent(IWindowControl control)
  method Nullable<Point> TranslateLogicalCursorToWindow(IWindowControl control)
  method Void UpdateLayout(Int32 availableWidth, Int32 availableHeight)

## namespace SharpConsoleUI.Logging
### interface ILogService
  prop Int32 Count { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsFileLoggingEnabled { get; }
  prop Int32 MaxBufferSize { get;set; }
  prop LogLevel MinimumLevel { get;set; }
  event EventHandler<LogEntry> LogAdded
  event EventHandler LogsCleared
  method Void ClearLogs()
  method Void DisableFileLogging()
  method Void EnableFileLogging(String filePath, Boolean append = ...)
  method IReadOnlyList<LogEntry> GetAllLogs()
  method IReadOnlyList<LogEntry> GetRecentLogs(Int32 count = ...)
  method Void Log(LogLevel level, String message, String category = ...)
  method Void LogCritical(String message, Exception exception = ..., String category = ...)
  method Void LogDebug(String message, String category = ...)
  method Void LogError(String message, Exception exception = ..., String category = ...)
  method Void LogInfo(String message, String category = ...)
  method Void LogTrace(String message, String category = ...)
  method Void LogWarning(String message, String category = ...)

### class LogEntry [impl: IEquatable<LogEntry>]
  ctor(DateTime Timestamp, LogLevel Level, String Message, String Category = ..., Exception Exception = ...)
  prop String Category { get;set; }
  prop Exception Exception { get;set; }
  prop LogLevel Level { get;set; }
  prop String Message { get;set; }
  prop DateTime Timestamp { get;set; }
  method LogEntry <Clone>$()
  method Void Deconstruct(DateTime& Timestamp, LogLevel& Level, String& Message, String& Category, Exception& Exception)
  method Boolean Equals(Object obj)
  method Boolean Equals(LogEntry other)
  method Int32 GetHashCode()
  method String ToMarkup()
  method String ToString()

### enum LogLevel : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Trace, Debug, Information, Warning, Error, Critical, None

### class LogService [impl: ILogService, IDisposable]
  ctor()
  prop Int32 Count { get; }
  prop Boolean IsEnabled { get;set; }
  prop Boolean IsFileLoggingEnabled { get; }
  prop Int32 MaxBufferSize { get;set; }
  prop LogLevel MinimumLevel { get;set; }
  event EventHandler<LogEntry> LogAdded
  event EventHandler LogsCleared
  method Void ClearLogs()
  method Void DisableFileLogging()
  method Void Dispose()
  method Void EnableFileLogging(String filePath, Boolean append = ...)
  method IReadOnlyList<LogEntry> GetAllLogs()
  method IReadOnlyList<LogEntry> GetRecentLogs(Int32 count = ...)
  method Void Log(LogLevel level, String message, String category = ...)
  method Void LogCritical(String message, Exception exception = ..., String category = ...)
  method Void LogDebug(String message, String category = ...)
  method Void LogError(String message, Exception exception = ..., String category = ...)
  method Void LogInfo(String message, String category = ...)
  method Void LogTrace(String message, String category = ...)
  method Void LogWarning(String message, String category = ...)

## namespace SharpConsoleUI.Models
### class StartMenuAction [impl: IEquatable<StartMenuAction>]
  ctor(String Name, Action Callback, String Category = ..., Int32 Order = ...)
  prop Action Callback { get;set; }
  prop String Category { get;set; }
  prop String Name { get;set; }
  prop Int32 Order { get;set; }
  method StartMenuAction <Clone>$()
  method Void Deconstruct(String& Name, Action& Callback, String& Category, Int32& Order)
  method Boolean Equals(Object obj)
  method Boolean Equals(StartMenuAction other)
  method Int32 GetHashCode()
  method String ToString()

## namespace SharpConsoleUI.NerdFont
### static class Devicons

### static class Fallbacks
  prop String ArrowDown { get; }
  prop String ArrowLeft { get; }
  prop String ArrowRight { get; }
  prop String ArrowUp { get; }
  prop String Bug { get; }
  prop String Check { get; }
  prop String Cloud { get; }
  prop String Copy { get; }
  prop String Database { get; }
  prop String Edit { get; }
  prop String File { get; }
  prop String FileCode { get; }
  prop String Folder { get; }
  prop String FolderOpen { get; }
  prop String Gear { get; }
  prop String GitBranch { get; }
  prop String GitCommit { get; }
  prop String GitMerge { get; }
  prop String GitPullRequest { get; }
  prop String Home { get; }
  prop String Info { get; }
  prop String Lock { get; }
  prop String Minus { get; }
  prop String Pause { get; }
  prop String Play { get; }
  prop String Plus { get; }
  prop String PowerlineBranch { get; }
  prop String PowerlineLeft { get; }
  prop String PowerlineRight { get; }
  prop String Rocket { get; }
  prop String Save { get; }
  prop String Search { get; }
  prop String Shield { get; }
  prop String Star { get; }
  prop String Stop { get; }
  prop String Terminal { get; }
  prop String Times { get; }
  prop String Trash { get; }
  prop String Unlock { get; }
  prop String Warning { get; }

### static class FontAwesome

### static class Icons

### static class Material

### static class NerdFontHelper
  prop Boolean IsSupported { get;set; }
  method String Icon(String nerdFontIcon, String asciiFallback)

### static class Octicons

### static class Powerline

### static class Weather

## namespace SharpConsoleUI.Panel
### class ClockElement : PanelElement [impl: IPanelElement, IDisposable]
  ctor(String name = ...)
  prop Nullable<Int32> FixedWidth { get; }
  prop String Format { get;set; }
  prop Nullable<Color> TextColor { get;set; }
  prop Int32 UpdateIntervalMs { get;set; }
  method Void Dispose()
  method Int32 MeasureWidth()
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### class CustomElement : PanelElement [impl: IPanelElement]
  ctor(String name, Nullable<Int32> fixedWidth = ..., Int32 flexGrow = ...)
  prop Action ClickHandler { get;set; }
  prop Nullable<Int32> FixedWidth { get; }
  prop Int32 FlexGrow { get; }
  prop Action<CharacterBuffer, Int32, Int32, Int32, Color, Color> RenderCallback { get;set; }
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### static class Elements
  method ClockElementBuilder Clock()
  method CustomElementBuilder Custom(String name)
  method PerformanceElementBuilder Performance()
  method SeparatorElementBuilder Separator()
  method StartMenuElementBuilder StartMenu()
  method StatusTextElementBuilder StatusText(String text)
  method TaskBarElementBuilder TaskBar()

### interface IPanelElement
  prop Nullable<Int32> FixedWidth { get; }
  prop Int32 FlexGrow { get; }
  prop Nullable<Int32> MaxWidth { get; }
  prop Nullable<Int32> MinWidth { get; }
  prop String Name { get; }
  prop Boolean Visible { get;set; }
  method Int32 MeasureWidth()
  method Void OnAttached(Panel panel)
  method Void OnDetached()
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### interface IPanelElementBuilder
  method IPanelElement Build()

### class Panel
  ctor()
  prop Nullable<Color> BackgroundColor { get;set; }
  prop Nullable<Color> ForegroundColor { get;set; }
  prop Int32 Height { get; }
  prop Boolean IsDirty { get;set; }
  prop Boolean Visible { get;set; }
  method Void AddCenter(IPanelElement[] elements)
  method Void AddLeft(IPanelElement[] elements)
  method Void AddRight(IPanelElement[] elements)
  method PanelBuilder Builder()
  method Void ClearAll()
  method Void ClearCenter()
  method Void ClearLeft()
  method Void ClearRight()
  method IEnumerable<T> FindAllElements()
  method T FindElement(String name)
  method Nullable<ValueTuple<Int32, Int32>> GetElementBounds()
  method Boolean HasElement()
  method Void MarkDirty()
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Boolean Remove(String name)
  method Boolean Remove(IPanelElement element)
  method Void Render(CharacterBuffer buffer, Int32 y, Int32 panelWidth, Color themeFg, Color themeBg)

### class PanelBuilder
  ctor()
  method Panel Build()
  method PanelBuilder Center(IPanelElement element)
  method PanelBuilder Center(IPanelElementBuilder builder)
  method PanelBuilder Center(Object[] items)
  method PanelBuilder Left(IPanelElement element)
  method PanelBuilder Left(IPanelElementBuilder builder)
  method PanelBuilder Left(Object[] items)
  method PanelBuilder Right(IPanelElement element)
  method PanelBuilder Right(IPanelElementBuilder builder)
  method PanelBuilder Right(Object[] items)
  method PanelBuilder Visible(Boolean visible = ...)
  method PanelBuilder WithBackgroundColor(Color color)
  method PanelBuilder WithForegroundColor(Color color)

### abstract class PanelElement [impl: IPanelElement]
  prop Nullable<Int32> FixedWidth { get; }
  prop Int32 FlexGrow { get; }
  prop Nullable<Int32> MaxWidth { get; }
  prop Nullable<Int32> MinWidth { get; }
  prop String Name { get; }
  prop Boolean Visible { get;set; }
  method Int32 MeasureWidth()
  method Void OnAttached(Panel panel)
  method Void OnDetached()
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### class PerformanceElement : PanelElement [impl: IPanelElement, IDisposable]
  ctor(String name = ...)
  prop Nullable<Int32> FixedWidth { get; }
  prop Boolean ShowDirtyChars { get;set; }
  prop Boolean ShowFPS { get;set; }
  prop Int32 UpdateIntervalMs { get;set; }
  method Void Dispose()
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### class SeparatorElement : PanelElement [impl: IPanelElement]
  ctor(String name = ...)
  prop Nullable<Int32> FixedWidth { get; }
  prop Char SeparatorChar { get;set; }
  prop Nullable<Color> SeparatorColor { get;set; }
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### class StartMenuElement : PanelElement [impl: IPanelElement]
  ctor(String name = ...)
  prop Nullable<Color> ButtonBackground { get;set; }
  prop Nullable<Color> ButtonForeground { get;set; }
  prop Nullable<Int32> FixedWidth { get; }
  prop Boolean IsInBottomPanel { get; }
  prop StartMenuOptions Options { get;set; }
  prop ConsoleKey ShortcutKey { get;set; }
  prop ConsoleModifiers ShortcutModifiers { get;set; }
  prop String Text { get;set; }
  method IReadOnlyList<StartMenuAction> GetActions()
  method Nullable<ValueTuple<Int32, Int32>> GetBounds()
  method Int32 MeasureWidth()
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void RegisterAction(String name, Action callback, String category = ..., Int32 order = ...)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)
  method Void Show()
  method Void UnregisterAction(String name)

### class StatusTextElement : PanelElement [impl: IPanelElement]
  ctor(String text, String name = ...)
  prop Action ClickHandler { get;set; }
  prop String Text { get;set; }
  prop Nullable<Color> TextColor { get;set; }
  method Int32 MeasureWidth()
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

### class TaskBarElement : PanelElement [impl: IPanelElement]
  ctor(String name = ...)
  prop Nullable<Color> ActiveColor { get;set; }
  prop Int32 FlexGrow { get; }
  prop Nullable<Color> InactiveColor { get;set; }
  prop Boolean MinimizedDim { get;set; }
  prop Boolean ShowShortcutLabels { get;set; }
  method Boolean ProcessMouseEvent(MouseEventArgs args, Int32 elementX, Int32 elementWidth)
  method Void Render(CharacterBuffer buffer, Int32 x, Int32 y, Int32 width, Color fg, Color bg)

## namespace SharpConsoleUI.Panel.Builders
### class ClockElementBuilder [impl: IPanelElementBuilder]
  ctor()
  method IPanelElement Build()
  method ClockElementBuilder WithColor(Color color)
  method ClockElementBuilder WithFormat(String format)
  method ClockElementBuilder WithName(String name)
  method ClockElementBuilder WithUpdateInterval(Int32 ms)

### class CustomElementBuilder [impl: IPanelElementBuilder]
  ctor(String name)
  method IPanelElement Build()
  method CustomElementBuilder WithClickHandler(Action handler)
  method CustomElementBuilder WithFixedWidth(Int32 width)
  method CustomElementBuilder WithFlexGrow(Int32 grow)
  method CustomElementBuilder WithRenderCallback(Action<CharacterBuffer, Int32, Int32, Int32, Color, Color> callback)

### class PerformanceElementBuilder [impl: IPanelElementBuilder]
  ctor()
  method IPanelElement Build()
  method PerformanceElementBuilder ShowDirtyChars(Boolean show)
  method PerformanceElementBuilder ShowFPS(Boolean show)
  method PerformanceElementBuilder WithName(String name)

### class SeparatorElementBuilder [impl: IPanelElementBuilder]
  ctor()
  method IPanelElement Build()
  method SeparatorElementBuilder WithChar(Char c)
  method SeparatorElementBuilder WithColor(Color color)
  method SeparatorElementBuilder WithName(String name)

### class StartMenuElementBuilder [impl: IPanelElementBuilder]
  ctor()
  method IPanelElement Build()
  method StartMenuElementBuilder WithColors(Color fg, Color bg)
  method StartMenuElementBuilder WithName(String name)
  method StartMenuElementBuilder WithOptions(StartMenuOptions options)
  method StartMenuElementBuilder WithShortcutKey(ConsoleKey key, ConsoleModifiers modifiers = ...)
  method StartMenuElementBuilder WithText(String text)

### class StatusTextElementBuilder [impl: IPanelElementBuilder]
  ctor(String text)
  method IPanelElement Build()
  method StatusTextElementBuilder OnClick(Action handler)
  method StatusTextElementBuilder WithColor(Color color)
  method StatusTextElementBuilder WithName(String name)

### class TaskBarElementBuilder [impl: IPanelElementBuilder]
  ctor()
  method IPanelElement Build()
  method TaskBarElementBuilder WithActiveColor(Color color)
  method TaskBarElementBuilder WithInactiveColor(Color color)
  method TaskBarElementBuilder WithMinimizedDim(Boolean dim)
  method TaskBarElementBuilder WithName(String name)

## namespace SharpConsoleUI.Parsing
### class FigletFont
  ctor()
  prop Char HardBlank { get;set; }
  prop Int32 Height { get;set; }
  method String[] GetCharacter(Char c)
  method FigletFont Load(Stream stream)

### static class FigletRenderer
  method List<String> Render(String text, FigletFont font, Int32 maxWidth = ...)
  method List<String> RenderJustified(String text, FigletFont font, Int32 maxWidth, TextJustification justification)
  method List<String> RenderWrapped(String text, FigletFont font, Int32 maxWidth, WrapMode wrapMode)
  method List<String> RenderWrappedJustified(String text, FigletFont font, Int32 maxWidth, WrapMode wrapMode, TextJustification justification)

### struct LinkSpan : ValueType
  ctor(Int32 startCol, Int32 endCol, String url, String text)
  method Boolean Contains(Int32 col)

### static class LinkUrl
  method String Escape(String url)
  method String Unescape(String escaped)

### static class MarkdownToMarkup
  method String Convert(String markdown, MarkdownStyle style = ..., Int32 availableWidth = ...)

### static class MarkupParser
  method Int32 CountLinks(String markup)
  method String Escape(String text)
  method List<Cell> Parse(String markup, Color defaultFg, Color defaultBg)
  method List<Cell> Parse(String markup, Color defaultFg, Color defaultBg, MarkdownStyle markdownStyle)
  method List<Cell> Parse(String markup, Color defaultFg, Color defaultBg, List`1& links, MarkdownStyle markdownStyle = ...)
  method List<List<Cell>> ParseLines(String markup, Int32 width, Color defaultFg, Color defaultBg)
  method List<List<Cell>> ParseLines(String markup, Int32 width, Color defaultFg, Color defaultBg, MarkdownStyle markdownStyle)
  method List<List<Cell>> ParseLines(String markup, Int32 width, Color defaultFg, Color defaultBg, List`1& linksPerLine, MarkdownStyle markdownStyle = ...)
  method List<List<Cell>> ParseLines(String markup, Int32 width, Color defaultFg, Color defaultBg, List`1& linksPerLine, List`1& softWrapContinuation, MarkdownStyle markdownStyle = ...)
  method String Remove(String markup)
  method Int32 StripLength(String markup)
  method String Truncate(String markup, Int32 maxLength)
  method Boolean TryParseSpinnerTagForTests(String tagContent, SpinnerStyle& style, Int32& intervalMs)
  method Boolean TryParseSpinnerTagForTests(String tagContent, SpinnerStyle& style, Int32& intervalMs, Int32& width)

### static class MarkupSpinnerClock
  prop Boolean IsActive { get; }
  method Int32 CurrentFrame(SpinnerStyle style, Int32 intervalMs)
  method Int32 CurrentFrame(SpinnerStyle style)
  method String CurrentGlyph(SpinnerStyle style, Int32 intervalMs)
  method String CurrentGlyph(SpinnerStyle style, Int32 intervalMs, Int32 requestedWidth)
  method String CurrentGlyph(SpinnerStyle style)
  method Void MarkParsedForTests()
  method Int32 ReservedWidth(SpinnerStyle style)
  method Int32 ReservedWidth(SpinnerStyle style, Int32 requestedWidth)
  method Void ResetForTests()
  method Void ResetTimeProviderForTests()
  method Void SetTimeProviderForTests(Func<Int64> now)
  method Boolean ShouldKeepRendering(Boolean animationsEnabled)

## namespace SharpConsoleUI.Performance
### class PerformanceTracker
  ctor(Func<ConsoleWindowSystemOptions> getOptions, Action<ConsoleWindowSystemOptions> setOptions, ILogService logService = ..., Action onStatusCacheInvalidate = ...)
  prop Int32 CurrentDirtyChars { get; }
  prop Int32 CurrentDirtyCount { get; }
  prop Double CurrentFPS { get; }
  prop Double CurrentFrameTimeMs { get; }
  prop Int32 CurrentWindowCount { get; }
  prop Boolean IsFrameRateLimitingEnabled { get; }
  prop Boolean IsPerformanceMetricsEnabled { get; }
  prop Double MinFrameTime { get; }
  prop Int32 TargetFPS { get; }
  method Boolean BeginFrame()
  method String FormatMetrics()
  method Void SetDirtyChars(Int32 dirtyChars)
  method Void SetFrameRateLimiting(Boolean enabled)
  method Void SetPerformanceMetrics(Boolean enabled)
  method Void SetTargetFPS(Int32 fps)
  method Void UpdateMetrics(Int32 windowCount, Int32 dirtyCount)

## namespace SharpConsoleUI.Plugins
### class ActionDescriptor [impl: IEquatable<ActionDescriptor>]
  ctor(String Name, String Description, IReadOnlyList<ActionParameter> Parameters = ...)
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop IReadOnlyList<ActionParameter> Parameters { get;set; }
  method ActionDescriptor <Clone>$()
  method Void Deconstruct(String& Name, String& Description, IReadOnlyList`1& Parameters)
  method Boolean Equals(Object obj)
  method Boolean Equals(ActionDescriptor other)
  method Int32 GetHashCode()
  method String ToString()

### class ActionParameter [impl: IEquatable<ActionParameter>]
  ctor(String Name, Type Type, Boolean Required, Object DefaultValue = ..., String Description = ...)
  prop Object DefaultValue { get;set; }
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop Boolean Required { get;set; }
  prop Type Type { get;set; }
  method ActionParameter <Clone>$()
  method Void Deconstruct(String& Name, Type& Type, Boolean& Required, Object& DefaultValue, String& Description)
  method Boolean Equals(Object obj)
  method Boolean Equals(ActionParameter other)
  method Int32 GetHashCode()
  method String ToString()

### interface IPlugin [impl: IDisposable]
  prop PluginInfo Info { get; }
  method IReadOnlyList<IPluginActionProvider> GetActionProviders()
  method IReadOnlyList<PluginControl> GetControls()
  method IReadOnlyList<IPluginService> GetServicePlugins()
  method IReadOnlyList<PluginService> GetServices()
  method IReadOnlyList<PluginTheme> GetThemes()
  method IReadOnlyList<PluginWindow> GetWindows()
  method Void Initialize(ConsoleWindowSystem windowSystem)

### interface IPluginActionProvider
  prop String ProviderName { get; }
  method Void ExecuteAction(String actionName, Dictionary<String, Object> context = ...)
  method IReadOnlyList<ActionDescriptor> GetAvailableActions()

### interface IPluginService
  prop String Description { get; }
  prop String ServiceName { get; }
  method Object Execute(String operationName, Dictionary<String, Object> parameters = ...)
  method IReadOnlyList<ServiceOperation> GetAvailableOperations()

### abstract class PluginBase [impl: IPlugin, IDisposable]
  prop PluginInfo Info { get; }
  method Void Dispose()
  method IReadOnlyList<IPluginActionProvider> GetActionProviders()
  method IReadOnlyList<PluginControl> GetControls()
  method IReadOnlyList<IPluginService> GetServicePlugins()
  method IReadOnlyList<PluginService> GetServices()
  method IReadOnlyList<PluginTheme> GetThemes()
  method IReadOnlyList<PluginWindow> GetWindows()
  method Void Initialize(ConsoleWindowSystem windowSystem)

### class PluginControl [impl: IEquatable<PluginControl>]
  ctor(String Name, Func<IWindowControl> Factory)
  prop Func<IWindowControl> Factory { get;set; }
  prop String Name { get;set; }
  method PluginControl <Clone>$()
  method Void Deconstruct(String& Name, Func`1& Factory)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginControl other)
  method Int32 GetHashCode()
  method String ToString()

### class PluginInfo [impl: IEquatable<PluginInfo>]
  ctor(String Name, String Version, String Author, String Description)
  prop String Author { get;set; }
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop String Version { get;set; }
  method PluginInfo <Clone>$()
  method Void Deconstruct(String& Name, String& Version, String& Author, String& Description)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginInfo other)
  method Int32 GetHashCode()
  method String ToString()

### class PluginService [impl: IEquatable<PluginService>]
  ctor(Type ServiceType, Object Instance)
  prop Object Instance { get;set; }
  prop Type ServiceType { get;set; }
  method PluginService <Clone>$()
  method Void Deconstruct(Type& ServiceType, Object& Instance)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginService other)
  method Int32 GetHashCode()
  method String ToString()

### abstract class PluginServiceBase [impl: IPluginService]
  prop String Description { get; }
  prop String ServiceName { get; }
  method Object Execute(String operationName, Dictionary<String, Object> parameters = ...)
  method IReadOnlyList<ServiceOperation> GetAvailableOperations()

### class PluginTheme [impl: IEquatable<PluginTheme>]
  ctor(String Name, String Description, ITheme Theme)
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop ITheme Theme { get;set; }
  method PluginTheme <Clone>$()
  method Void Deconstruct(String& Name, String& Description, ITheme& Theme)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginTheme other)
  method Int32 GetHashCode()
  method String ToString()

### class PluginWindow [impl: IEquatable<PluginWindow>]
  ctor(String Name, Func<ConsoleWindowSystem, Window> Factory)
  prop Func<ConsoleWindowSystem, Window> Factory { get;set; }
  prop String Name { get;set; }
  method PluginWindow <Clone>$()
  method Void Deconstruct(String& Name, Func`2& Factory)
  method Boolean Equals(Object obj)
  method Boolean Equals(PluginWindow other)
  method Int32 GetHashCode()
  method String ToString()

### class ServiceOperation [impl: IEquatable<ServiceOperation>]
  ctor(String Name, String Description, IReadOnlyList<ServiceParameter> Parameters, Type ReturnType = ...)
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop IReadOnlyList<ServiceParameter> Parameters { get;set; }
  prop Type ReturnType { get;set; }
  method ServiceOperation <Clone>$()
  method Void Deconstruct(String& Name, String& Description, IReadOnlyList`1& Parameters, Type& ReturnType)
  method Boolean Equals(Object obj)
  method Boolean Equals(ServiceOperation other)
  method Int32 GetHashCode()
  method String ToString()

### class ServiceParameter [impl: IEquatable<ServiceParameter>]
  ctor(String Name, Type Type, Boolean Required, Object DefaultValue = ..., String Description = ...)
  prop Object DefaultValue { get;set; }
  prop String Description { get;set; }
  prop String Name { get;set; }
  prop Boolean Required { get;set; }
  prop Type Type { get;set; }
  method ServiceParameter <Clone>$()
  method Void Deconstruct(String& Name, Type& Type, Boolean& Required, Object& DefaultValue, String& Description)
  method Boolean Equals(Object obj)
  method Boolean Equals(ServiceParameter other)
  method Int32 GetHashCode()
  method String ToString()

## namespace SharpConsoleUI.Registry
### class AppRegistry [impl: IDisposable]
  ctor(RegistryConfiguration config)
  method Void Dispose()
  method Void Load()
  method RegistrySection OpenSection(String path)
  method Void Save()

### interface IRegistryStorage
  method JsonNode Load()
  method Void Save(JsonNode root)

### class JsonFileStorage [impl: IRegistryStorage]
  ctor(String filePath)
  method JsonNode Load()
  method Void Save(JsonNode root)

### class MemoryStorage [impl: IRegistryStorage]
  ctor()
  method JsonNode Load()
  method Void Save(JsonNode root)

### class RegistrySection
  method Void DeleteKey(String key)
  method Void DeleteSection(String path)
  method T Get(String key, T defaultValue, JsonTypeInfo<T> typeInfo)
  method Boolean GetBool(String key, Boolean defaultValue = ...)
  method DateTime GetDateTime(String key, DateTime defaultValue = ...)
  method Double GetDouble(String key, Double defaultValue = ...)
  method Int32 GetInt(String key, Int32 defaultValue = ...)
  method IReadOnlyList<String> GetKeys()
  method String GetString(String key, String defaultValue = ...)
  method IReadOnlyList<String> GetSubSectionNames()
  method Boolean HasKey(String key)
  method RegistrySection OpenSection(String path)
  method Void Set(String key, T value, JsonTypeInfo<T> typeInfo)
  method Void SetBool(String key, Boolean value)
  method Void SetDateTime(String key, DateTime value)
  method Void SetDouble(String key, Double value)
  method Void SetInt(String key, Int32 value)
  method Void SetString(String key, String value)

## namespace SharpConsoleUI.Rendering
### class DesktopBackgroundConfig [impl: IEquatable<DesktopBackgroundConfig>]
  ctor()
  prop Int32 AnimationIntervalMs { get;set; }
  prop Nullable<Color> BackgroundColor { get;set; }
  prop DesktopBackgroundConfig Default { get; }
  prop GradientBackground Gradient { get;set; }
  prop Action<CharacterBuffer, Int32, Int32, TimeSpan> PaintCallback { get;set; }
  prop DesktopPattern Pattern { get;set; }
  method DesktopBackgroundConfig <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(DesktopBackgroundConfig other)
  method DesktopBackgroundConfig FromColor(Color color)
  method DesktopBackgroundConfig FromGradient(ColorGradient gradient, GradientDirection direction)
  method DesktopBackgroundConfig FromPattern(DesktopPattern pattern)
  method Int32 GetHashCode()
  method String ToString()

### static class DesktopEffects
  method DesktopBackgroundConfig ColorCycling(Double cycleDurationSeconds = ..., GradientDirection direction = ..., Int32 intervalMs = ...)
  method DesktopBackgroundConfig DriftingGradient(Color color1, Color color2, Double cycleDurationSeconds = ..., Int32 intervalMs = ...)
  method DesktopBackgroundConfig Pulse(Color baseColor, Double pulseRange = ..., Double pulseDurationSeconds = ..., Int32 intervalMs = ...)

### class DesktopPattern
  ctor(Char[,] characters)
  prop Nullable`1[,] BackgroundColors { get;set; }
  prop Char[,] Characters { get; }
  prop Nullable`1[,] ForegroundColors { get;set; }
  prop Int32 Height { get; }
  prop Int32 Width { get; }

### static class DesktopPatterns
  prop DesktopPattern Checkerboard { get; }
  prop DesktopPattern Crosshatch { get; }
  prop DesktopPattern DenseShade { get; }
  prop DesktopPattern Dots { get; }
  prop DesktopPattern Grid { get; }
  prop DesktopPattern HatchDown { get; }
  prop DesktopPattern HatchUp { get; }
  prop DesktopPattern HorizontalLines { get; }
  prop DesktopPattern LightShade { get; }
  prop DesktopPattern MediumShade { get; }
  prop DesktopPattern VerticalLines { get; }

### class GradientBackground [impl: IEquatable<GradientBackground>]
  ctor(ColorGradient Gradient, GradientDirection Direction)
  prop GradientDirection Direction { get;set; }
  prop ColorGradient Gradient { get;set; }
  method GradientBackground <Clone>$()
  method Void Deconstruct(ColorGradient& Gradient, GradientDirection& Direction)
  method Boolean Equals(Object obj)
  method Boolean Equals(GradientBackground other)
  method Int32 GetHashCode()
  method String ToString()

### enum GradientDirection : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Horizontal, Vertical, DiagonalDown, DiagonalUp

### static class GradientRenderer
  method Void FillGradientBackground(CharacterBuffer buffer, LayoutRect rect, ColorGradient gradient, GradientDirection direction)
  method Void FillGradientForeground(CharacterBuffer buffer, LayoutRect rect, ColorGradient gradient, GradientDirection direction)

### class RenderCoordinator
  ctor(IConsoleDriver consoleDriver, Renderer renderer, WindowStateService windowStateService, ILogService logService, ConsoleWindowSystem windowSystemContext, Func<ConsoleWindowSystemOptions> getOptions, PerformanceTracker performanceTracker)
  prop Rectangle BottomStatusBarBounds { get; }
  prop Boolean DesktopNeedsRender { get;set; }
  prop Rectangle StartButtonBounds { get; }
  prop Rectangle TopStatusBarBounds { get; }
  method Void AddPendingDesktopClear(Rectangle rect)
  method Void AddWindowNeedingRegionUpdate(Window window)
  method Int32 GetBottomStatusHeight()
  method Int32 GetTopStatusHeight()
  method Void InvalidateAllWindows()
  method Void InvalidateStatusCache()
  method Boolean IsStatusBarDirty()
  method Void RestorePortalRegions(DesktopPortal portal)
  method Void UpdateDisplay()
  method Void UpdateStatusBarBounds()

### class TransparencyBrush [impl: IEquatable<TransparencyBrush>]
  ctor()
  prop Func<Cell, Cell, Byte, Cell> CompositeFunc { get;set; }
  prop Single FadeExponent { get;set; }
  prop TransparencyStyle Style { get;set; }
  prop Byte TextCoverage { get;set; }
  method TransparencyBrush <Clone>$()
  method TransparencyBrush Acrylic(Single fadeExponent = ..., Byte textCoverage = ...)
  method Boolean Equals(Object obj)
  method Boolean Equals(TransparencyBrush other)
  method Int32 GetHashCode()
  method TransparencyBrush Mica(Byte textCoverage = ...)
  method TransparencyBrush Tinted()
  method String ToString()
  method TransparencyBrush WithCustom(Func<Cell, Cell, Byte, Cell> compositeFunc)

### enum TransparencyStyle : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Acrylic, Mica, Tinted, Custom

## namespace SharpConsoleUI.Themes
### enum ColorRole : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Default, Primary, Secondary, Tertiary, Info, Success, Warning, Danger

### struct ColorRoleSet : ValueType [impl: IEquatable<ColorRoleSet>]
  ctor(Color Text, Color Background, Color TextOnBackground, Color Border)
  prop Color Background { get;set; }
  prop Color Border { get;set; }
  prop Color Text { get;set; }
  prop Color TextOnBackground { get;set; }
  method Void Deconstruct(Color& Text, Color& Background, Color& TextOnBackground, Color& Border)
  method Boolean Equals(Object obj)
  method Boolean Equals(ColorRoleSet other)
  method Int32 GetHashCode()
  method String ToString()

### enum ColorRoleState : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Normal, Focused, Disabled

### interface ITheme
  prop Nullable<Color> ActiveBorderForegroundColor { get; }
  prop Nullable<Color> ActiveTitleForegroundColor { get; }
  prop Nullable<Color> BarGraphBackgroundColor { get; }
  prop Nullable<Color> BottomBarBackgroundColor { get; }
  prop Nullable<Color> BottomBarForegroundColor { get; }
  prop Nullable<Color> ButtonBackgroundColor { get; }
  prop Nullable<Color> ButtonDisabledBackgroundColor { get; }
  prop Nullable<Color> ButtonDisabledForegroundColor { get; }
  prop Nullable<Color> ButtonFocusedBackgroundColor { get; }
  prop Nullable<Color> ButtonFocusedForegroundColor { get; }
  prop Nullable<Color> ButtonForegroundColor { get; }
  prop Nullable<Color> ButtonSelectedBackgroundColor { get; }
  prop Nullable<Color> ButtonSelectedForegroundColor { get; }
  prop Nullable<Color> CheckboxBackgroundColor { get; }
  prop Nullable<Color> CheckboxCheckmarkColor { get; }
  prop Nullable<Color> CheckboxDisabledBackgroundColor { get; }
  prop Nullable<Color> CheckboxDisabledForegroundColor { get; }
  prop Nullable<Color> CheckboxFocusedBackgroundColor { get; }
  prop Nullable<Color> CheckboxFocusedForegroundColor { get; }
  prop Nullable<Color> CheckboxForegroundColor { get; }
  prop Nullable<Color> CollapsibleHeaderFocusedBackgroundColor { get; }
  prop Nullable<Color> CollapsibleHeaderFocusedForegroundColor { get; }
  prop Nullable<Color> DangerColor { get; }
  prop Nullable<Color> DatePickerBackgroundColor { get; }
  prop Nullable<Color> DatePickerCalendarHeaderColor { get; }
  prop Nullable<Color> DatePickerCalendarSelectedColor { get; }
  prop Nullable<Color> DatePickerCalendarTodayColor { get; }
  prop Nullable<Color> DatePickerDisabledBackgroundColor { get; }
  prop Nullable<Color> DatePickerDisabledForegroundColor { get; }
  prop Nullable<Color> DatePickerFocusedBackgroundColor { get; }
  prop Nullable<Color> DatePickerFocusedForegroundColor { get; }
  prop Nullable<Color> DatePickerForegroundColor { get; }
  prop Nullable<Color> DatePickerSegmentBackgroundColor { get; }
  prop Nullable<Color> DatePickerSegmentForegroundColor { get; }
  prop String Description { get; }
  prop Char DesktopBackgroundChar { get; }
  prop Nullable<Color> DesktopBackgroundColor { get; }
  prop GradientBackground DesktopBackgroundGradient { get; }
  prop Nullable<Color> DesktopForegroundColor { get; }
  prop Nullable<Color> DropdownBackgroundColor { get; }
  prop Nullable<Color> DropdownDisabledBackgroundColor { get; }
  prop Nullable<Color> DropdownDisabledForegroundColor { get; }
  prop Nullable<Color> DropdownFocusedBackgroundColor { get; }
  prop Nullable<Color> DropdownFocusedForegroundColor { get; }
  prop Nullable<Color> DropdownForegroundColor { get; }
  prop Nullable<Color> DropdownHighlightBackgroundColor { get; }
  prop Nullable<Color> DropdownHighlightForegroundColor { get; }
  prop Nullable<Color> HtmlForegroundColor { get; }
  prop Nullable<Color> InactiveBorderForegroundColor { get; }
  prop Nullable<Color> InactiveTitleForegroundColor { get; }
  prop Nullable<Color> InfoColor { get; }
  prop Nullable<Color> LineGraphBackgroundColor { get; }
  prop Nullable<Color> ListBackgroundColor { get; }
  prop Nullable<Color> ListDisabledBackgroundColor { get; }
  prop Nullable<Color> ListDisabledForegroundColor { get; }
  prop Nullable<Color> ListFocusedForegroundColor { get; }
  prop Nullable<Color> ListForegroundColor { get; }
  prop Nullable<Color> ListHoverBackgroundColor { get; }
  prop Nullable<Color> ListHoverForegroundColor { get; }
  prop Nullable<Color> ListSelectedBackgroundColor { get; }
  prop Nullable<Color> ListSelectedForegroundColor { get; }
  prop Nullable<Color> ListUnfocusedHighlightBackgroundColor { get; }
  prop Nullable<Color> ListUnfocusedHighlightForegroundColor { get; }
  prop Nullable<Color> MenuBarBackgroundColor { get; }
  prop Nullable<Color> MenuBarForegroundColor { get; }
  prop Nullable<Color> MenuBarHighlightBackgroundColor { get; }
  prop Nullable<Color> MenuBarHighlightForegroundColor { get; }
  prop Nullable<Color> MenuDropdownBackgroundColor { get; }
  prop Nullable<Color> MenuDropdownForegroundColor { get; }
  prop Nullable<Color> MenuDropdownHighlightBackgroundColor { get; }
  prop Nullable<Color> MenuDropdownHighlightForegroundColor { get; }
  prop Nullable<Color> ModalBackgroundColor { get; }
  prop Nullable<Color> ModalBorderForegroundColor { get; }
  prop Nullable<Color> ModalFlashColor { get; }
  prop Nullable<Color> ModalTitleForegroundColor { get; }
  prop ThemeMode Mode { get; }
  prop String Name { get; }
  prop Nullable<Color> NotificationDangerWindowBackgroundColor { get; }
  prop Nullable<Color> NotificationInfoWindowBackgroundColor { get; }
  prop Nullable<Color> NotificationSuccessWindowBackgroundColor { get; }
  prop Nullable<Color> NotificationWarningWindowBackgroundColor { get; }
  prop Nullable<Color> NotificationWindowBackgroundColor { get; }
  prop Nullable<Color> PrimaryColor { get; }
  prop Nullable<Color> ProgressBarFilledColor { get; }
  prop Nullable<Color> ProgressBarPercentageColor { get; }
  prop Nullable<Color> ProgressBarUnfilledColor { get; }
  prop Nullable<Color> PromptInputBackgroundColor { get; }
  prop Nullable<Color> PromptInputFocusedBackgroundColor { get; }
  prop Nullable<Color> PromptInputFocusedForegroundColor { get; }
  prop Nullable<Color> PromptInputForegroundColor { get; }
  prop Nullable<Color> ScrollbarThumbColor { get; }
  prop Nullable<Color> ScrollbarThumbUnfocusedColor { get; }
  prop Nullable<Color> ScrollbarTrackColor { get; }
  prop Nullable<Color> ScrollbarTrackUnfocusedColor { get; }
  prop Nullable<Color> SecondaryColor { get; }
  prop Nullable<Color> SeparatorForegroundColor { get; }
  prop Boolean ShowModalShadow { get; }
  prop Nullable<Color> SliderFilledTrackColor { get; }
  prop Nullable<Color> SliderFocusedThumbColor { get; }
  prop Nullable<Color> SliderThumbColor { get; }
  prop Nullable<Color> SliderTrackColor { get; }
  prop Nullable<Color> SparklineBackgroundColor { get; }
  prop Nullable<Color> StartMenuHeaderBackgroundColor { get; }
  prop Nullable<Color> StartMenuHeaderForegroundColor { get; }
  prop Nullable<Color> StartMenuInfoStripForegroundColor { get; }
  prop Nullable<Color> StartMenuSectionHeaderBackgroundColor { get; }
  prop Nullable<Color> StatusBarBackgroundColor { get; }
  prop Nullable<Color> StatusBarForegroundColor { get; }
  prop Nullable<Color> StatusBarShortcutForegroundColor { get; }
  prop Nullable<Color> SuccessColor { get; }
  prop Nullable<Color> TabContentBackgroundColor { get; }
  prop Nullable<Color> TabContentBorderColor { get; }
  prop Nullable<Color> TabHeaderActiveBackgroundColor { get; }
  prop Nullable<Color> TabHeaderActiveFocusedBackgroundColor { get; }
  prop Nullable<Color> TabHeaderActiveFocusedForegroundColor { get; }
  prop Nullable<Color> TabHeaderActiveForegroundColor { get; }
  prop Nullable<Color> TabHeaderBackgroundColor { get; }
  prop Nullable<Color> TabHeaderDisabledBackgroundColor { get; }
  prop Nullable<Color> TabHeaderDisabledForegroundColor { get; }
  prop Nullable<Color> TabHeaderFocusedBackgroundColor { get; }
  prop Nullable<Color> TabHeaderFocusedForegroundColor { get; }
  prop Nullable<Color> TabHeaderForegroundColor { get; }
  prop Nullable<Color> TableBackgroundColor { get; }
  prop Nullable<Color> TableBorderColor { get; }
  prop Nullable<Color> TableForegroundColor { get; }
  prop Nullable<Color> TableHeaderBackgroundColor { get; }
  prop Nullable<Color> TableHeaderForegroundColor { get; }
  prop Nullable<Color> TableHoverBackgroundColor { get; }
  prop Nullable<Color> TableHoverForegroundColor { get; }
  prop Nullable<Color> TableScrollbarThumbColor { get; }
  prop Nullable<Color> TableScrollbarTrackColor { get; }
  prop Nullable<Color> TableSelectionBackgroundColor { get; }
  prop Nullable<Color> TableSelectionForegroundColor { get; }
  prop Nullable<Color> TableUnfocusedSelectionBackgroundColor { get; }
  prop Nullable<Color> TableUnfocusedSelectionForegroundColor { get; }
  prop Nullable<Color> TertiaryColor { get; }
  prop Nullable<Color> TextEditFocusedNotEditing { get; }
  prop Nullable<Color> TimePickerBackgroundColor { get; }
  prop Nullable<Color> TimePickerDisabledForegroundColor { get; }
  prop Nullable<Color> TimePickerFocusedBackgroundColor { get; }
  prop Nullable<Color> TimePickerFocusedForegroundColor { get; }
  prop Nullable<Color> TimePickerForegroundColor { get; }
  prop Nullable<Color> TimePickerSegmentBackgroundColor { get; }
  prop Nullable<Color> TimePickerSegmentForegroundColor { get; }
  prop Nullable<Color> ToolbarBackgroundColor { get; }
  prop Nullable<Color> ToolbarForegroundColor { get; }
  prop Nullable<Color> TopBarBackgroundColor { get; }
  prop Nullable<Color> TopBarForegroundColor { get; }
  prop Nullable<Color> TreeBackgroundColor { get; }
  prop Nullable<Color> TreeSelectionBackgroundColor { get; }
  prop Nullable<Color> TreeUnfocusedSelectionBackgroundColor { get; }
  prop Boolean UseDoubleLineBorderForModal { get; }
  prop Nullable<Color> WarningColor { get; }
  prop Color WindowBackgroundColor { get; }
  prop Color WindowForegroundColor { get; }

### class ModernGrayTheme : ThemeBase [impl: ITheme]
  ctor()
  prop Nullable<Color> ActiveBorderForegroundColor { get;set; }
  prop Nullable<Color> ActiveTitleForegroundColor { get;set; }
  prop Nullable<Color> BarGraphBackgroundColor { get;set; }
  prop Nullable<Color> BottomBarBackgroundColor { get;set; }
  prop Nullable<Color> BottomBarForegroundColor { get;set; }
  prop Nullable<Color> ButtonBackgroundColor { get;set; }
  prop Nullable<Color> ButtonDisabledBackgroundColor { get;set; }
  prop Nullable<Color> ButtonDisabledForegroundColor { get;set; }
  prop Nullable<Color> ButtonFocusedBackgroundColor { get;set; }
  prop Nullable<Color> ButtonFocusedForegroundColor { get;set; }
  prop Nullable<Color> ButtonForegroundColor { get;set; }
  prop Nullable<Color> ButtonSelectedBackgroundColor { get;set; }
  prop Nullable<Color> ButtonSelectedForegroundColor { get;set; }
  prop Nullable<Color> CheckboxBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxCheckmarkColor { get;set; }
  prop Nullable<Color> CheckboxDisabledBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxDisabledForegroundColor { get;set; }
  prop Nullable<Color> CheckboxFocusedBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxFocusedForegroundColor { get;set; }
  prop Nullable<Color> CheckboxForegroundColor { get;set; }
  prop Nullable<Color> CollapsibleHeaderFocusedBackgroundColor { get;set; }
  prop Nullable<Color> CollapsibleHeaderFocusedForegroundColor { get;set; }
  prop Nullable<Color> DangerColor { get;set; }
  prop Nullable<Color> DatePickerBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerCalendarHeaderColor { get;set; }
  prop Nullable<Color> DatePickerCalendarSelectedColor { get;set; }
  prop Nullable<Color> DatePickerCalendarTodayColor { get;set; }
  prop Nullable<Color> DatePickerDisabledBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerDisabledForegroundColor { get;set; }
  prop Nullable<Color> DatePickerFocusedBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerFocusedForegroundColor { get;set; }
  prop Nullable<Color> DatePickerForegroundColor { get;set; }
  prop Nullable<Color> DatePickerSegmentBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerSegmentForegroundColor { get;set; }
  prop String Description { get;set; }
  prop Char DesktopBackgroundChar { get;set; }
  prop Nullable<Color> DesktopBackgroundColor { get;set; }
  prop GradientBackground DesktopBackgroundGradient { get;set; }
  prop Nullable<Color> DesktopForegroundColor { get;set; }
  prop Nullable<Color> DropdownBackgroundColor { get;set; }
  prop Nullable<Color> DropdownDisabledBackgroundColor { get;set; }
  prop Nullable<Color> DropdownDisabledForegroundColor { get;set; }
  prop Nullable<Color> DropdownFocusedBackgroundColor { get;set; }
  prop Nullable<Color> DropdownFocusedForegroundColor { get;set; }
  prop Nullable<Color> DropdownForegroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightBackgroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightForegroundColor { get;set; }
  prop Nullable<Color> HtmlForegroundColor { get;set; }
  prop Nullable<Color> InactiveBorderForegroundColor { get;set; }
  prop Nullable<Color> InactiveTitleForegroundColor { get;set; }
  prop Nullable<Color> InfoColor { get;set; }
  prop Nullable<Color> LineGraphBackgroundColor { get;set; }
  prop Nullable<Color> ListBackgroundColor { get;set; }
  prop Nullable<Color> ListDisabledBackgroundColor { get;set; }
  prop Nullable<Color> ListDisabledForegroundColor { get;set; }
  prop Nullable<Color> ListFocusedForegroundColor { get;set; }
  prop Nullable<Color> ListForegroundColor { get;set; }
  prop Nullable<Color> ListHoverBackgroundColor { get;set; }
  prop Nullable<Color> ListHoverForegroundColor { get;set; }
  prop Nullable<Color> ListSelectedBackgroundColor { get;set; }
  prop Nullable<Color> ListSelectedForegroundColor { get;set; }
  prop Nullable<Color> ListUnfocusedHighlightBackgroundColor { get;set; }
  prop Nullable<Color> ListUnfocusedHighlightForegroundColor { get;set; }
  prop Nullable<Color> MenuBarBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarForegroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightForegroundColor { get;set; }
  prop Nullable<Color> MenuDropdownBackgroundColor { get;set; }
  prop Nullable<Color> MenuDropdownForegroundColor { get;set; }
  prop Nullable<Color> MenuDropdownHighlightBackgroundColor { get;set; }
  prop Nullable<Color> MenuDropdownHighlightForegroundColor { get;set; }
  prop Nullable<Color> ModalBackgroundColor { get;set; }
  prop Nullable<Color> ModalBorderForegroundColor { get;set; }
  prop Nullable<Color> ModalFlashColor { get;set; }
  prop Nullable<Color> ModalTitleForegroundColor { get;set; }
  prop ThemeMode Mode { get;set; }
  prop String Name { get;set; }
  prop Nullable<Color> NotificationDangerWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationInfoWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationSuccessWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationWarningWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationWindowBackgroundColor { get;set; }
  prop Nullable<Color> PrimaryColor { get;set; }
  prop Nullable<Color> ProgressBarFilledColor { get;set; }
  prop Nullable<Color> ProgressBarPercentageColor { get;set; }
  prop Nullable<Color> ProgressBarUnfilledColor { get;set; }
  prop Nullable<Color> PromptInputBackgroundColor { get;set; }
  prop Nullable<Color> PromptInputFocusedBackgroundColor { get;set; }
  prop Nullable<Color> PromptInputFocusedForegroundColor { get;set; }
  prop Nullable<Color> PromptInputForegroundColor { get;set; }
  prop Nullable<Color> ScrollbarThumbColor { get;set; }
  prop Nullable<Color> ScrollbarThumbUnfocusedColor { get;set; }
  prop Nullable<Color> ScrollbarTrackColor { get;set; }
  prop Nullable<Color> ScrollbarTrackUnfocusedColor { get;set; }
  prop Nullable<Color> SecondaryColor { get;set; }
  prop Nullable<Color> SeparatorForegroundColor { get;set; }
  prop Boolean ShowModalShadow { get;set; }
  prop Nullable<Color> SliderFilledTrackColor { get;set; }
  prop Nullable<Color> SliderFocusedThumbColor { get;set; }
  prop Nullable<Color> SliderThumbColor { get;set; }
  prop Nullable<Color> SliderTrackColor { get;set; }
  prop Nullable<Color> SparklineBackgroundColor { get;set; }
  prop Nullable<Color> StartMenuHeaderBackgroundColor { get;set; }
  prop Nullable<Color> StartMenuHeaderForegroundColor { get;set; }
  prop Nullable<Color> StartMenuInfoStripForegroundColor { get;set; }
  prop Nullable<Color> StartMenuSectionHeaderBackgroundColor { get;set; }
  prop Nullable<Color> StatusBarBackgroundColor { get;set; }
  prop Nullable<Color> StatusBarForegroundColor { get;set; }
  prop Nullable<Color> StatusBarShortcutForegroundColor { get;set; }
  prop Nullable<Color> SuccessColor { get;set; }
  prop Nullable<Color> TabContentBackgroundColor { get;set; }
  prop Nullable<Color> TabContentBorderColor { get;set; }
  prop Nullable<Color> TabHeaderActiveBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveFocusedForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderDisabledBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderDisabledForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderFocusedForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderForegroundColor { get;set; }
  prop Nullable<Color> TableBackgroundColor { get;set; }
  prop Nullable<Color> TableBorderColor { get;set; }
  prop Nullable<Color> TableForegroundColor { get;set; }
  prop Nullable<Color> TableHeaderBackgroundColor { get;set; }
  prop Nullable<Color> TableHeaderForegroundColor { get;set; }
  prop Nullable<Color> TableHoverBackgroundColor { get;set; }
  prop Nullable<Color> TableHoverForegroundColor { get;set; }
  prop Nullable<Color> TableScrollbarThumbColor { get;set; }
  prop Nullable<Color> TableScrollbarTrackColor { get;set; }
  prop Nullable<Color> TableSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TableSelectionForegroundColor { get;set; }
  prop Nullable<Color> TableUnfocusedSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TableUnfocusedSelectionForegroundColor { get;set; }
  prop Nullable<Color> TertiaryColor { get;set; }
  prop Nullable<Color> TextEditFocusedNotEditing { get;set; }
  prop Nullable<Color> TimePickerBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerDisabledForegroundColor { get;set; }
  prop Nullable<Color> TimePickerFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerFocusedForegroundColor { get;set; }
  prop Nullable<Color> TimePickerForegroundColor { get;set; }
  prop Nullable<Color> TimePickerSegmentBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerSegmentForegroundColor { get;set; }
  prop Nullable<Color> ToolbarBackgroundColor { get;set; }
  prop Nullable<Color> ToolbarForegroundColor { get;set; }
  prop Nullable<Color> TopBarBackgroundColor { get;set; }
  prop Nullable<Color> TopBarForegroundColor { get;set; }
  prop Nullable<Color> TreeBackgroundColor { get;set; }
  prop Nullable<Color> TreeSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TreeUnfocusedSelectionBackgroundColor { get;set; }
  prop Boolean UseDoubleLineBorderForModal { get;set; }
  prop Nullable<Color> WarningColor { get;set; }
  prop Color WindowBackgroundColor { get;set; }
  prop Color WindowForegroundColor { get;set; }

### class MutableTheme : ThemeBase [impl: ITheme]
  ctor()
  prop String DescriptionValue { get;set; }
  prop String NameValue { get;set; }
  method MutableTheme CopyFrom(ITheme source)

### class Palette [impl: IEquatable<Palette>]
  ctor()
  prop Nullable<Color> Background { get;set; }
  prop Nullable<Color> Danger { get;set; }
  prop Nullable<Color> Foreground { get;set; }
  prop Nullable<Color> Info { get;set; }
  prop Nullable<ThemeMode> Mode { get;set; }
  prop Nullable<Color> Primary { get;set; }
  prop Nullable<Color> Secondary { get;set; }
  prop Nullable<Color> Success { get;set; }
  prop Nullable<Color> Tertiary { get;set; }
  prop Nullable<Color> Warning { get;set; }
  method Palette <Clone>$()
  method Boolean Equals(Object obj)
  method Boolean Equals(Palette other)
  method Int32 GetHashCode()
  method String ToString()

### static class Theme
  method ThemeBuilder From(ITheme baseTheme)
  method MutableTheme FromPalette(Palette palette)

### abstract class ThemeBase [impl: ITheme]
  prop Nullable<Color> ActiveBorderForegroundColor { get;set; }
  prop Nullable<Color> ActiveTitleForegroundColor { get;set; }
  prop Nullable<Color> BarGraphBackgroundColor { get;set; }
  prop Nullable<Color> BottomBarBackgroundColor { get;set; }
  prop Nullable<Color> BottomBarForegroundColor { get;set; }
  prop Nullable<Color> ButtonBackgroundColor { get;set; }
  prop Nullable<Color> ButtonDisabledBackgroundColor { get;set; }
  prop Nullable<Color> ButtonDisabledForegroundColor { get;set; }
  prop Nullable<Color> ButtonFocusedBackgroundColor { get;set; }
  prop Nullable<Color> ButtonFocusedForegroundColor { get;set; }
  prop Nullable<Color> ButtonForegroundColor { get;set; }
  prop Nullable<Color> ButtonSelectedBackgroundColor { get;set; }
  prop Nullable<Color> ButtonSelectedForegroundColor { get;set; }
  prop Nullable<Color> CheckboxBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxCheckmarkColor { get;set; }
  prop Nullable<Color> CheckboxDisabledBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxDisabledForegroundColor { get;set; }
  prop Nullable<Color> CheckboxFocusedBackgroundColor { get;set; }
  prop Nullable<Color> CheckboxFocusedForegroundColor { get;set; }
  prop Nullable<Color> CheckboxForegroundColor { get;set; }
  prop Nullable<Color> CollapsibleHeaderFocusedBackgroundColor { get;set; }
  prop Nullable<Color> CollapsibleHeaderFocusedForegroundColor { get;set; }
  prop Nullable<Color> DangerColor { get;set; }
  prop Nullable<Color> DatePickerBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerCalendarHeaderColor { get;set; }
  prop Nullable<Color> DatePickerCalendarSelectedColor { get;set; }
  prop Nullable<Color> DatePickerCalendarTodayColor { get;set; }
  prop Nullable<Color> DatePickerDisabledBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerDisabledForegroundColor { get;set; }
  prop Nullable<Color> DatePickerFocusedBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerFocusedForegroundColor { get;set; }
  prop Nullable<Color> DatePickerForegroundColor { get;set; }
  prop Nullable<Color> DatePickerSegmentBackgroundColor { get;set; }
  prop Nullable<Color> DatePickerSegmentForegroundColor { get;set; }
  prop String Description { get;set; }
  prop Char DesktopBackgroundChar { get;set; }
  prop Nullable<Color> DesktopBackgroundColor { get;set; }
  prop GradientBackground DesktopBackgroundGradient { get;set; }
  prop Nullable<Color> DesktopForegroundColor { get;set; }
  prop Nullable<Color> DropdownBackgroundColor { get;set; }
  prop Nullable<Color> DropdownDisabledBackgroundColor { get;set; }
  prop Nullable<Color> DropdownDisabledForegroundColor { get;set; }
  prop Nullable<Color> DropdownFocusedBackgroundColor { get;set; }
  prop Nullable<Color> DropdownFocusedForegroundColor { get;set; }
  prop Nullable<Color> DropdownForegroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightBackgroundColor { get;set; }
  prop Nullable<Color> DropdownHighlightForegroundColor { get;set; }
  prop Nullable<Color> HtmlForegroundColor { get;set; }
  prop Nullable<Color> InactiveBorderForegroundColor { get;set; }
  prop Nullable<Color> InactiveTitleForegroundColor { get;set; }
  prop Nullable<Color> InfoColor { get;set; }
  prop Nullable<Color> LineGraphBackgroundColor { get;set; }
  prop Nullable<Color> ListBackgroundColor { get;set; }
  prop Nullable<Color> ListDisabledBackgroundColor { get;set; }
  prop Nullable<Color> ListDisabledForegroundColor { get;set; }
  prop Nullable<Color> ListFocusedForegroundColor { get;set; }
  prop Nullable<Color> ListForegroundColor { get;set; }
  prop Nullable<Color> ListHoverBackgroundColor { get;set; }
  prop Nullable<Color> ListHoverForegroundColor { get;set; }
  prop Nullable<Color> ListSelectedBackgroundColor { get;set; }
  prop Nullable<Color> ListSelectedForegroundColor { get;set; }
  prop Nullable<Color> ListUnfocusedHighlightBackgroundColor { get;set; }
  prop Nullable<Color> ListUnfocusedHighlightForegroundColor { get;set; }
  prop Nullable<Color> MenuBarBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarForegroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightBackgroundColor { get;set; }
  prop Nullable<Color> MenuBarHighlightForegroundColor { get;set; }
  prop Nullable<Color> MenuDropdownBackgroundColor { get;set; }
  prop Nullable<Color> MenuDropdownForegroundColor { get;set; }
  prop Nullable<Color> MenuDropdownHighlightBackgroundColor { get;set; }
  prop Nullable<Color> MenuDropdownHighlightForegroundColor { get;set; }
  prop Nullable<Color> ModalBackgroundColor { get;set; }
  prop Nullable<Color> ModalBorderForegroundColor { get;set; }
  prop Nullable<Color> ModalFlashColor { get;set; }
  prop Nullable<Color> ModalTitleForegroundColor { get;set; }
  prop ThemeMode Mode { get;set; }
  prop String Name { get;set; }
  prop Nullable<Color> NotificationDangerWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationInfoWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationSuccessWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationWarningWindowBackgroundColor { get;set; }
  prop Nullable<Color> NotificationWindowBackgroundColor { get;set; }
  prop Nullable<Color> PrimaryColor { get;set; }
  prop Nullable<Color> ProgressBarFilledColor { get;set; }
  prop Nullable<Color> ProgressBarPercentageColor { get;set; }
  prop Nullable<Color> ProgressBarUnfilledColor { get;set; }
  prop Nullable<Color> PromptInputBackgroundColor { get;set; }
  prop Nullable<Color> PromptInputFocusedBackgroundColor { get;set; }
  prop Nullable<Color> PromptInputFocusedForegroundColor { get;set; }
  prop Nullable<Color> PromptInputForegroundColor { get;set; }
  prop Nullable<Color> ScrollbarThumbColor { get;set; }
  prop Nullable<Color> ScrollbarThumbUnfocusedColor { get;set; }
  prop Nullable<Color> ScrollbarTrackColor { get;set; }
  prop Nullable<Color> ScrollbarTrackUnfocusedColor { get;set; }
  prop Nullable<Color> SecondaryColor { get;set; }
  prop Nullable<Color> SeparatorForegroundColor { get;set; }
  prop Boolean ShowModalShadow { get;set; }
  prop Nullable<Color> SliderFilledTrackColor { get;set; }
  prop Nullable<Color> SliderFocusedThumbColor { get;set; }
  prop Nullable<Color> SliderThumbColor { get;set; }
  prop Nullable<Color> SliderTrackColor { get;set; }
  prop Nullable<Color> SparklineBackgroundColor { get;set; }
  prop Nullable<Color> StartMenuHeaderBackgroundColor { get;set; }
  prop Nullable<Color> StartMenuHeaderForegroundColor { get;set; }
  prop Nullable<Color> StartMenuInfoStripForegroundColor { get;set; }
  prop Nullable<Color> StartMenuSectionHeaderBackgroundColor { get;set; }
  prop Nullable<Color> StatusBarBackgroundColor { get;set; }
  prop Nullable<Color> StatusBarForegroundColor { get;set; }
  prop Nullable<Color> StatusBarShortcutForegroundColor { get;set; }
  prop Nullable<Color> SuccessColor { get;set; }
  prop Nullable<Color> TabContentBackgroundColor { get;set; }
  prop Nullable<Color> TabContentBorderColor { get;set; }
  prop Nullable<Color> TabHeaderActiveBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveFocusedForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderActiveForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderDisabledBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderDisabledForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TabHeaderFocusedForegroundColor { get;set; }
  prop Nullable<Color> TabHeaderForegroundColor { get;set; }
  prop Nullable<Color> TableBackgroundColor { get;set; }
  prop Nullable<Color> TableBorderColor { get;set; }
  prop Nullable<Color> TableForegroundColor { get;set; }
  prop Nullable<Color> TableHeaderBackgroundColor { get;set; }
  prop Nullable<Color> TableHeaderForegroundColor { get;set; }
  prop Nullable<Color> TableHoverBackgroundColor { get;set; }
  prop Nullable<Color> TableHoverForegroundColor { get;set; }
  prop Nullable<Color> TableScrollbarThumbColor { get;set; }
  prop Nullable<Color> TableScrollbarTrackColor { get;set; }
  prop Nullable<Color> TableSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TableSelectionForegroundColor { get;set; }
  prop Nullable<Color> TableUnfocusedSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TableUnfocusedSelectionForegroundColor { get;set; }
  prop Nullable<Color> TertiaryColor { get;set; }
  prop Nullable<Color> TextEditFocusedNotEditing { get;set; }
  prop Nullable<Color> TimePickerBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerDisabledForegroundColor { get;set; }
  prop Nullable<Color> TimePickerFocusedBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerFocusedForegroundColor { get;set; }
  prop Nullable<Color> TimePickerForegroundColor { get;set; }
  prop Nullable<Color> TimePickerSegmentBackgroundColor { get;set; }
  prop Nullable<Color> TimePickerSegmentForegroundColor { get;set; }
  prop Nullable<Color> ToolbarBackgroundColor { get;set; }
  prop Nullable<Color> ToolbarForegroundColor { get;set; }
  prop Nullable<Color> TopBarBackgroundColor { get;set; }
  prop Nullable<Color> TopBarForegroundColor { get;set; }
  prop Nullable<Color> TreeBackgroundColor { get;set; }
  prop Nullable<Color> TreeSelectionBackgroundColor { get;set; }
  prop Nullable<Color> TreeUnfocusedSelectionBackgroundColor { get;set; }
  prop Boolean UseDoubleLineBorderForModal { get;set; }
  prop Nullable<Color> WarningColor { get;set; }
  prop Color WindowBackgroundColor { get;set; }
  prop Color WindowForegroundColor { get;set; }

### class ThemeBuilder
  method MutableTheme Build()
  method ThemeBuilder With(Action<MutableTheme> mutate)
  method ThemeBuilder WithDescription(String description)
  method ThemeBuilder WithName(String name)

### class ThemeInfo [impl: IEquatable<ThemeInfo>]
  ctor(String Name, String Description, Func<ITheme> Factory)
  prop String Description { get;set; }
  prop Func<ITheme> Factory { get;set; }
  prop String Name { get;set; }
  method ThemeInfo <Clone>$()
  method Void Deconstruct(String& Name, String& Description, Func`1& Factory)
  method Boolean Equals(Object obj)
  method Boolean Equals(ThemeInfo other)
  method Int32 GetHashCode()
  method String ToString()

### enum ThemeMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Light, Dark

## namespace SharpConsoleUI.Video
### interface IVideoFrameSink [impl: IDisposable]
  method Void ForceRefresh()
  method ValueTuple<Int32, Int32> GetPreferredPixelSize(Int32 cellCols, Int32 cellRows)
  method Void IngestFrame(Byte[] rgb24, Int32 pixelWidth, Int32 pixelHeight, Int32 targetCols, Int32 targetRows, Color windowBackground)
  method Void OnStopped()
  method Void Paint(CharacterBuffer buffer, LayoutRect contentRect, LayoutRect clipRect, Color windowForeground, Color windowBackground)

### class VideoFrameReader [impl: IDisposable]
  prop Double DurationSeconds { get; }
  prop Double Fps { get; }
  prop Int32 FrameSize { get; }
  prop Int32 Height { get; }
  prop Int32 Width { get; }
  method Void Dispose()
  method Boolean IsFfmpegAvailable()
  method VideoFrameReader Open(String source, Int32 targetWidth, Int32 targetHeight, Double startTime = ...)
  method Boolean ReadFrame(Byte[] buffer)
  method Task<Boolean> ReadFrameAsync(Byte[] buffer, CancellationToken ct = ...)

### static class VideoFrameRenderer
  method ValueTuple<Int32, Int32> GetCellDimensions(Int32 frameWidth, Int32 frameHeight, VideoRenderMode mode)
  method ValueTuple<Int32, Int32> GetRequiredPixelSize(Int32 cellCols, Int32 cellRows, VideoRenderMode mode)
  method Void RenderFrameInto(Cell[,] target, Byte[] rgb24, Int32 frameWidth, Int32 frameHeight, VideoRenderMode mode, Color background, Int32& cellWidth, Int32& cellHeight)

### enum VideoPlaybackState : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Stopped, Playing, Paused

### enum VideoRenderMode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: HalfBlock, Ascii, Braille, Kitty, Auto

## namespace SharpConsoleUI.Windows
### class BorderRenderer
  ctor(Window window, Func<IConsoleDriver> getDriver, Func<Point> getDesktopUpperLeft, Func<Point> getDesktopBottomRight)
  method Void InvalidateCache()
  method Void RenderBorders(List<Rectangle> visibleRegions)

### class BufferPaintDelegate : MulticastDelegate [impl: ICloneable, ISerializable]
  ctor(Object object, IntPtr method)
  method IAsyncResult BeginInvoke(CharacterBuffer buffer, LayoutRect dirtyRegion, LayoutRect clipRect, AsyncCallback callback, Object object)
  method Void EndInvoke(IAsyncResult result)
  method Void Invoke(CharacterBuffer buffer, LayoutRect dirtyRegion, LayoutRect clipRect)

### class WindowContentManager
  ctor(Func<String> getWindowTitle, ILogService logService, Action invalidateCallback, Action invalidateLayoutCallback)
  method Void AddControl(List<IWindowControl> controls, List<IInteractiveControl> interactiveControls, IWindowControl control, IContainer container)
  method Void ClearControls(List<IWindowControl> controls, List<IInteractiveControl> interactiveControls)
  method Void InsertControl(List<IWindowControl> controls, List<IInteractiveControl> interactiveControls, Int32 index, IWindowControl control, IContainer container)
  method Boolean RemoveControl(List<IWindowControl> controls, List<IInteractiveControl> interactiveControls, IWindowControl control)

### class WindowEventDispatcher
  ctor(Window window)
  prop Boolean HasMouseCapture { get; }
  method IWindowControl GetControlAtPosition(Nullable<Point> point)
  method Boolean HasActiveInteractiveContent(IInteractiveControl& interactiveContent)
  method Boolean HasInteractiveContent(Point& cursorPosition)
  method Boolean ProcessInput(ConsoleKeyInfo key)
  method Boolean ProcessMouseEvent(MouseEventArgs args)
  method Void ProcessPaste(String text)
  method Void SwitchFocus(Boolean backward = ...)

### class WindowPositioningManager
  ctor(Renderer renderer, RenderCoordinator renderCoordinator, Func<ConsoleWindowSystem> getWindowSystem)
  method Void MoveOrResizeOperation(Window window, WindowTopologyAction windowTopologyAction, Direction direction)
  method Void MoveWindowBy(Window window, Int32 deltaX, Int32 deltaY)
  method Void MoveWindowTo(Window window, Int32 newLeft, Int32 newTop)
  method Void ResizeWindowBy(Window window, Int32 deltaWidth, Int32 deltaHeight)
  method Void ResizeWindowTo(Window window, Int32 newLeft, Int32 newTop, Int32 newWidth, Int32 newHeight)

### static class WindowQueryHelper
  method Window FindDeepestModalChild(Window window, ConsoleWindowSystem context)
  method Window FindWindowToActivate(Window targetWindow, ConsoleWindowSystem context, Action<Window> flashWindow)
  method Window GetWindowAtPoint(Point point, ConsoleWindowSystem context)
  method Boolean IsChildWindow(Window potentialChild, Window potentialParent)

### class WindowRenderer
  ctor(Window window, ILogService logService)
  prop CharacterBuffer Buffer { get; }
  prop Int32 MaxScrollOffset { get; }
  prop LayoutNode RootLayoutNode { get; }
  prop Int32 ScrollableContentHeight { get; }
  prop Int32 ScrollOffset { get;set; }
  event BufferPaintDelegate PostBufferPaint
  event BufferPaintDelegate PreBufferPaint
  method LayoutRect ConvertVisibleRegionsToClipRect(List<Rectangle> visibleRegions, Int32 windowLeft, Int32 windowTop, Int32 windowWidth, Int32 windowHeight, Boolean showTitle)
  method LayoutNode CreatePortal(IWindowControl ownerControl, IWindowControl portalContent)
  method LayoutNode GetLayoutNode(IWindowControl control)
  method IWindowControl HitTestDOM(Int32 x, Int32 y)
  method Void InvalidateDOM()
  method Void InvalidateDOMLayout()
  method Void PageDown()
  method Void PageUp()
  method Void PaintDOM(LayoutRect clipRect, Color backgroundColor)
  method Void PerformDOMLayout(Int32 contentWidth, Int32 contentHeight)
  method Void PerformDOMLayout(Int32 contentWidth, Int32 contentHeight, FrameWork work)
  method Boolean RebuildContentBuffer(IReadOnlyList<IWindowControl> controls, Int32 availableWidth, Int32 availableHeight, List<Rectangle> visibleRegions, Int32 windowLeft, Int32 windowTop, Boolean showTitle, Color backgroundColor, FrameWork work = ...)
  method Void RebuildDOMTree(IReadOnlyList<IWindowControl> controls, Int32 contentWidth, Int32 contentHeight)
  method Void RemovePortal(IWindowControl ownerControl, LayoutNode portalNode)
  method Void ScrollBy(Int32 delta)
  method Void ScrollToBottom()
  method Void ScrollToTop()

## namespace Wcwidth
### enum Unicode : Enum [impl: IComparable, ISpanFormattable, IFormattable, IConvertible]
  values: Version_4_1_0, Version_5_0_0, Version_5_1_0, Version_5_2_0, Version_6_0_0, Version_6_1_0, Version_6_2_0, Version_6_3_0, Version_7_0_0, Version_8_0_0, Version_9_0_0, Version_10_0_0, Version_11_0_0, Version_12_0_0, Version_12_1_0, Version_13_0_0, Version_14_0_0, Version_15_0_0, Version_15_1_0, Version_16_0_0, Version_17_0_0

### static class UnicodeCalculator
  method Int32 GetWidth(Int32 value, Nullable<Unicode> version = ...)
  method Int32 GetWidth(Rune value, Nullable<Unicode> version = ...)
  method Int32 GetWidth(Char value, Nullable<Unicode> version = ...)
  method Int32 GetWidth(String value, Nullable<Unicode> version = ...)

