namespace QairtTui.App.Screens;


/// <summary>Where a chat session points: the resolved endpoint + model.</summary>
public sealed record ChatTarget
{
    #region Properties

    public required string BaseUrl { get; init; }

    public required string Model { get; init; }

    public bool IsLocal { get; init; }

    public string? ApiKey { get; init; }

    public string? EndpointName { get; init; }

    #endregion
}


/// <summary>
/// The in-console streaming chat. Mirrors Start-TuiChat: live SSE, slash commands, prompt history,
/// markdown rendering, Esc-to-menu / Esc-to-cancel, and transcript saving.
/// </summary>
public sealed class ChatScreen(
    ChatTarget target,
    IChatService chat,
    IServerService server,
    IChatHistoryRepository historyRepository,
    ISettingsService settings,
    ITranscriptWriter transcripts) : IScreen
{
    #region Private Fields

    private readonly List<ChatMessage> messages = [];
    private readonly ChatOptions options = new();

    private Navigator? navigator;
    private MarkupControl transcript = new([" "]);
    private MultilineEditControl draft = new(4);
    private MarkupControl statusLine = new([" "]);

    private List<string> history = [];
    private int historyIndex;

    private string currentModel = target.Model;
    private CancellationTokenSource? streamCancellation;
    private bool streaming;
    private int lastPromptTokens;

    #endregion

    #region Properties

    public string Crumb => "Chat";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        SeedOptions();
        history = [.. await historyRepository.Load()];
        historyIndex = history.Count;

        if (!string.IsNullOrWhiteSpace(settings.Current.SystemPrompt))
        {
            messages.Add(new ChatMessage { Role = ChatRole.System, Content = settings.Current.SystemPrompt });
        }

        statusLine = Controls.Markup(BuildStatus()).Build();

        transcript = new MarkupControl([" "]);
        var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll).WithAutoScroll().AddControl(transcript).Build();

        draft = new MultilineEditControl(4)
        {
            PlaceholderText = $"{Styles.Ic.Chat} Type a message…  Enter send · Shift+Enter newline · /help",
            EscapeExitsEditMode = false,
            WrapMode = WrapMode.WrapWords
        };

        nav.Window.AddControl(statusLine);
        nav.Window.AddControl(panel);
        nav.Window.AddControl(draft);
        nav.Window.FocusControl(draft);

        RenderTranscript();
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        if (key.Key == ConsoleKey.Escape)
        {
            if (streaming)
            {
                streamCancellation?.Cancel();
            }
            else
            {
                navigator.RunGuarded(ShowChatMenu, Crumb);
            }

            return true;
        }

        if (streaming)
        {
            return false;
        }

        if (key.Key == ConsoleKey.Enter && (key.Modifiers & ConsoleModifiers.Shift) == 0)
        {
            navigator.RunGuarded(() => Send(draft.GetContent()), Crumb);
            return true;
        }

        if (key.Key is ConsoleKey.UpArrow or ConsoleKey.DownArrow && !draft.GetContent().Contains('\n'))
        {
            RecallHistory(key.Key == ConsoleKey.UpArrow ? -1 : 1);
            return true;
        }

        return false;
    }

    #endregion

    #region Private Methods

    private void SeedOptions()
    {
        var current = settings.Current;
        options.MaxTokens = current.MaxTokens;
        options.Temperature = current.Temperature;
        options.Nctx = current.Nctx;
        options.Think = current.Think;
    }

    private async Task Send(string raw)
    {
        var text = raw.Trim();
        if (text.Length == 0 || streaming)
        {
            return;
        }

        if (text.StartsWith('/'))
        {
            draft.SetContent(string.Empty);
            await HandleSlash(text);
            return;
        }

        await historyRepository.Add(text);
        history = [.. await historyRepository.Load()];
        historyIndex = history.Count;

        messages.Add(new ChatMessage { Role = ChatRole.User, Content = text });
        draft.SetContent(string.Empty);
        await Complete();
    }

    private async Task Complete()
    {
        streaming = true;
        streamCancellation = new CancellationTokenSource();

        var assistant = new StringBuilder();
        var stopwatch = Stopwatch.StartNew();
        var lastRender = 0L;

        RenderTranscript(assistant.ToString());

        var request = new ChatRequest
        {
            BaseUrl = target.BaseUrl,
            Model = currentModel,
            Messages = [.. messages],
            Options = options,
            IsLocal = target.IsLocal,
            ApiKey = target.ApiKey
        };

        var result = await chat.Stream(request, delta =>
        {
            assistant.Append(delta);
            if (stopwatch.ElapsedMilliseconds - lastRender > 80)
            {
                lastRender = stopwatch.ElapsedMilliseconds;
                RenderTranscript(assistant.ToString());
            }
        }, streamCancellation.Token);

        streaming = false;

        if (result.Error is not null)
        {
            navigator!.System.ToastService.Show(result.Error, NotificationSeverity.Danger);
        }

        var content = assistant.ToString();
        if (result.Cancelled)
        {
            content += "\n\n_(stopped)_";
        }

        messages.Add(new ChatMessage { Role = ChatRole.Assistant, Content = content });
        if (result.Usage is { PromptTokens: > 0 } usage)
        {
            lastPromptTokens = usage.PromptTokens;
        }

        statusLine.SetContent([BuildStatus(result)]);
        RenderTranscript();
    }

    private void RecallHistory(int direction)
    {
        if (history.Count == 0)
        {
            return;
        }

        historyIndex = Math.Clamp(historyIndex + direction, 0, history.Count);
        var entry = historyIndex < history.Count ? history[historyIndex] : string.Empty;
        draft.SetContent(entry);
        draft.GoToEnd();
    }

    private async Task HandleSlash(string command)
    {
        var parts = command.Split(' ', 2, StringSplitOptions.TrimEntries);
        var verb = parts[0].ToLowerInvariant();
        var argument = parts.Length > 1 ? parts[1] : string.Empty;

        switch (verb)
        {
            case "/help":
                await TextViewer.Show(navigator!.System, "Chat commands", SlashHelp, markup: true);
                break;
            case "/new":
            case "/clear":
                NewConversation();
                break;
            case "/model":
                await SwitchModel();
                break;
            case "/system":
                await SetSystemPrompt(argument);
                break;
            case "/params":
                await EditParameters();
                break;
            case "/temp":
                await SetTemperature(argument);
                break;
            case "/max":
                await SetMaxTokens(argument);
                break;
            case "/ctx":
                await SetNctx(argument);
                break;
            case "/think":
                await ToggleThink(argument);
                break;
            case "/retry":
                await Retry();
                break;
            case "/copy":
                CopyLast();
                break;
            case "/save":
                await SaveTranscript();
                break;
            case "/repl":
                await Ui.Message(navigator!.System, "REPL",
                    target.IsLocal
                        ? "Use My models → Compute shootout to force npu/gpu/cpu/hybrid on a one-shot prompt."
                        : "The raw REPL is only for the local geniex runtime.");
                break;
            case "/quit":
            case "/exit":
                await navigator!.Pop();
                break;
            default:
                navigator!.System.ToastService.Show($"Unknown command {verb} — /help lists everything", NotificationSeverity.Warning);
                break;
        }
    }

    private void NewConversation()
    {
        messages.RemoveAll(m => m.Role != ChatRole.System);
        lastPromptTokens = 0;
        statusLine.SetContent([BuildStatus()]);
        RenderTranscript();
    }

    private async Task SwitchModel()
    {
        if (target.IsLocal)
        {
            var status = await server.GetStatus();
            var models = status.Models ?? [];
            if (models.Count == 0)
            {
                await Ui.Message(navigator!.System, "Switch model", "No served models are loaded yet.");
                return;
            }

            var index = await SelectDialog.Show(navigator!.System, "Switch model", models);
            if (index is int i)
            {
                currentModel = models[i];
            }
        }
        else
        {
            var entered = await Ui.Prompt(navigator!.System, "Switch model", "Model id:", currentModel);
            if (!string.IsNullOrWhiteSpace(entered))
            {
                currentModel = entered.Trim();
            }
        }

        statusLine.SetContent([BuildStatus()]);
    }

    private async Task SetSystemPrompt(string argument)
    {
        string? value = argument.Equals("off", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : string.IsNullOrWhiteSpace(argument)
                ? await Ui.Prompt(navigator!.System, "System prompt", "Set the system prompt (blank to clear):", settings.Current.SystemPrompt)
                : argument;

        if (value is null)
        {
            return;
        }

        await settings.Update(s => s.SystemPrompt = value);
        messages.RemoveAll(m => m.Role == ChatRole.System);
        if (!string.IsNullOrWhiteSpace(value))
        {
            messages.Insert(0, new ChatMessage { Role = ChatRole.System, Content = value });
        }

        RenderTranscript();
    }

    private async Task EditParameters()
    {
        var choice = await SelectDialog.Show(navigator!.System, "Parameters",
            [$"Max tokens ({(options.MaxTokens == 0 ? "default" : options.MaxTokens)})",
             $"Temperature ({(string.IsNullOrEmpty(options.Temperature) ? "default" : options.Temperature)})",
             $"Context size ({(options.Nctx == 0 ? "default" : options.Nctx)})",
             $"Thinking ({(options.Think ? "on" : "off")})"]);

        switch (choice)
        {
            case 0:
                await SetMaxTokens(await Ui.Prompt(navigator.System, "Max tokens", "0 = default:", options.MaxTokens.ToString()) ?? string.Empty);
                break;
            case 1:
                await SetTemperature(await Ui.Prompt(navigator.System, "Temperature", "0–2 (blank default):", options.Temperature) ?? string.Empty);
                break;
            case 2:
                await SetNctx(await Ui.Prompt(navigator.System, "Context size", "0 = default:", options.Nctx.ToString()) ?? string.Empty);
                break;
            case 3:
                await ToggleThink(string.Empty);
                break;
        }
    }

    private async Task SetTemperature(string argument)
    {
        options.Temperature = double.TryParse(argument, System.Globalization.CultureInfo.InvariantCulture, out var value) && value >= 0
            ? value.ToString(System.Globalization.CultureInfo.InvariantCulture)
            : string.Empty;
        await settings.Update(s => s.Temperature = options.Temperature);
        statusLine.SetContent([BuildStatus()]);
    }

    private async Task SetMaxTokens(string argument)
    {
        options.MaxTokens = int.TryParse(argument, out var value) && value > 0 ? value : 0;
        await settings.Update(s => s.MaxTokens = options.MaxTokens);
        statusLine.SetContent([BuildStatus()]);
    }

    private async Task SetNctx(string argument)
    {
        options.Nctx = int.TryParse(argument, out var value) && value > 0 ? value : 0;
        await settings.Update(s => s.Nctx = options.Nctx);
        statusLine.SetContent([BuildStatus()]);
    }

    private async Task ToggleThink(string argument)
    {
        options.Think = argument.ToLowerInvariant() switch
        {
            "on" => true,
            "off" => false,
            _ => !options.Think
        };
        await settings.Update(s => s.Think = options.Think);
        statusLine.SetContent([BuildStatus()]);
    }

    private async Task Retry()
    {
        var lastAssistant = messages.FindLastIndex(m => m.Role == ChatRole.Assistant);
        if (lastAssistant < 0)
        {
            return;
        }

        messages.RemoveAt(lastAssistant);
        await Complete();
    }

    private void CopyLast()
    {
        var last = messages.LastOrDefault(m => m.Role == ChatRole.Assistant);
        if (last is null)
        {
            return;
        }

        SharpConsoleUI.Helpers.ClipboardHelper.SetText(StripThink(last.Content));
        navigator!.System.ToastService.Show("Copied last reply", NotificationSeverity.Success);
    }

    private async Task SaveTranscript()
    {
        var markdown = new StringBuilder($"# gqt chat transcript\n\nModel: {currentModel}\n\n");
        foreach (var message in messages)
        {
            markdown.Append($"## {message.Role.ToString().ToLowerInvariant()}\n\n{message.Content}\n\n");
        }

        var path = await transcripts.Save(markdown.ToString());
        navigator!.System.ToastService.Show($"Saved to {path}", NotificationSeverity.Success);
    }

    private async Task ShowChatMenu()
    {
        List<string> actions =
        [
            "Resume", "Switch model", "New conversation", "Regenerate last", "Copy last",
            "System prompt", "Parameters", "Save transcript", "Help", "Leave chat"
        ];

        var choice = await SelectDialog.Show(navigator!.System, "Chat", actions);
        switch (choice)
        {
            case 1:
                await SwitchModel();
                break;
            case 2:
                NewConversation();
                break;
            case 3:
                await Retry();
                break;
            case 4:
                CopyLast();
                break;
            case 5:
                await SetSystemPrompt(string.Empty);
                break;
            case 6:
                await EditParameters();
                break;
            case 7:
                await SaveTranscript();
                break;
            case 8:
                await TextViewer.Show(navigator.System, "Chat commands", SlashHelp, markup: true);
                break;
            case 9:
                await navigator.Pop();
                break;
        }
    }

    private void RenderTranscript(string? partialAssistant = null)
    {
        var markdown = new StringBuilder();
        foreach (var message in messages.Where(m => m.Role != ChatRole.System))
        {
            AppendTurn(markdown, message.Role, message.Content);
        }

        if (partialAssistant is not null)
        {
            AppendTurn(markdown, ChatRole.Assistant, partialAssistant + " ▍");
        }
        else if (messages.All(m => m.Role == ChatRole.System))
        {
            markdown.Append("_Say hello to get started._");
        }

        transcript.SetMarkdown(markdown.ToString());
    }

    private static void AppendTurn(StringBuilder markdown, ChatRole role, string content)
    {
        var label = role == ChatRole.User ? "**you**" : "**assistant**";
        markdown.Append($"{label}\n\n{content}\n\n---\n\n");
    }

    private string BuildStatus(ChatStreamResult? result = null)
    {
        var endpoint = target.EndpointName is null ? string.Empty : $" {Styles.Warn($"@ {target.EndpointName}")}";
        var context = options.Nctx > 0 ? options.Nctx : 4096;
        var tokensPart = lastPromptTokens > 0 ? $"   {Styles.Dim($"ctx {lastPromptTokens}/{context}")}" : string.Empty;
        var speed = result is { Usage.CompletionTokens: > 1, TtftMs: not null }
            ? $"   {Styles.Dim($"{BenchmarkMath.DecodeTps(result.Usage.CompletionTokens, result.TotalMs - result.TtftMs.Value):0.#} tok/s")}"
            : string.Empty;

        return $"{Styles.Accent(Styles.Ic.Model)} {Styles.Heading(Ui.EscapeMarkup(currentModel))}{endpoint}{tokensPart}{speed}";
    }

    private static string StripThink(string content)
    {
        var start = content.IndexOf("<think>", StringComparison.OrdinalIgnoreCase);
        var end = content.IndexOf("</think>", StringComparison.OrdinalIgnoreCase);
        return start >= 0 && end > start ? content.Remove(start, end - start + "</think>".Length).Trim() : content;
    }

    private static readonly string SlashHelp =
        $"""
        {Styles.Section("Chat commands")}

        {Styles.Key("/help")}              this list
        {Styles.Key("/new")} {Styles.Dim("(/clear)")}     clear the conversation
        {Styles.Key("/model")}             switch the served model
        {Styles.Key("/system")} {Styles.Dim("[text|off]")} set or clear the system prompt
        {Styles.Key("/params")}            max tokens / temperature / context / thinking
        {Styles.Key("/temp")} {Styles.Dim("<0..2|off>")}  set temperature
        {Styles.Key("/max")} {Styles.Dim("<n|off>")}      set max tokens
        {Styles.Key("/ctx")} {Styles.Dim("<n|off>")}      set context size (applies on reload)
        {Styles.Key("/think")} {Styles.Dim("[on|off]")}   toggle thinking
        {Styles.Key("/retry")}             regenerate the last reply
        {Styles.Key("/copy")}              copy the last reply
        {Styles.Key("/save")}              save the transcript to markdown
        {Styles.Key("/quit")} {Styles.Dim("(/exit)")}     leave chat

        {Styles.Dim("Enter sends · Shift+Enter newline · ↑/↓ recall prompts · Esc opens this menu (or stops a reply)")}
        """;

    #endregion
}
