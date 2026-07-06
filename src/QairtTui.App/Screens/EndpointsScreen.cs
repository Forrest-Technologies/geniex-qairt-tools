namespace QairtTui.App.Screens;


/// <summary>
/// Manage external OpenAI-compatible endpoints. Mirrors Show-EndpointsScreen: add / test / chat /
/// rename / change URL / change key / remove.
/// </summary>
public sealed class EndpointsScreen(ISettingsService settings, IHttpClientFactory httpClientFactory, ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "Endpoints";

    #endregion

    #region Public Methods

    public Task Build(Navigator nav)
    {
        navigator = nav;
        var endpoints = settings.Current.Endpoints;

        if (endpoints.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(Styles.Empty("No external endpoints yet.", $"Press {Styles.Key("a")} to add one.")));
        }
        else
        {
            var items = endpoints
                .Select((e, i) => new ListItem($"{Styles.Info(Styles.Ic.Server)} {e.Name}   {Styles.Dim(e.BaseUrl)}{(string.IsNullOrEmpty(e.ApiKey) ? "" : $"  {Styles.Warn("key")}")}") { Tag = i })
                .ToList();

            var list = new ListControl(Styles.Section("External OpenAI-compatible endpoints"), items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
            list.ItemActivated += (_, item) =>
            {
                if (item.Tag is int index)
                {
                    Manage(index);
                }
            };
            nav.Window.AddControl(list);
            nav.Window.FocusControl(list);
        }

        nav.Window.AddControl(Controls.Markup(Styles.Hints(("a", "add"), ("Enter", "manage"))).Build());
        return Task.CompletedTask;
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is not null && char.ToLowerInvariant(key.KeyChar) == 'a')
        {
            Add();
            return true;
        }

        return false;
    }

    #endregion

    #region Private Methods

    private void Add()
    {
        navigator!.RunGuarded(async () =>
        {
            var name = await Ui.Prompt(navigator.System, "Add endpoint", "Name:");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            var url = await Ui.Prompt(navigator.System, "Add endpoint", "Base URL (ending in /v1):");
            if (string.IsNullOrWhiteSpace(url) || !(url.StartsWith("http://") || url.StartsWith("https://")))
            {
                await Ui.Message(navigator.System, "Add endpoint", "The base URL must start with http:// or https://");
                return;
            }

            var baseUrl = url.Trim();

            // The Add prompt promises a /v1 base. If the user entered only a host (no path), offer to
            // append /v1 for them; otherwise accept whatever path they typed as-is.
            if (!HasPath(baseUrl)
                && await Ui.Confirm(navigator.System, "Add endpoint",
                    $"'{Ui.EscapeMarkup(baseUrl)}' has no path. OpenAI endpoints usually end in /v1 — append it?"))
            {
                baseUrl = $"{baseUrl.TrimEnd('/')}/v1";
            }

            var apiKey = await Ui.Prompt(navigator.System, "Add endpoint", "API key (optional):") ?? string.Empty;
            await settings.Update(s => s.Endpoints.Add(new ExternalEndpoint { Name = name.Trim(), BaseUrl = baseUrl, ApiKey = apiKey.Trim() }));
            await navigator.Refresh();
        }, Crumb);
    }

    private void Manage(int index)
    {
        navigator!.RunGuarded(async () =>
        {
            if (index >= settings.Current.Endpoints.Count)
            {
                return;
            }

            // Snapshot the endpoint at action time. ExternalEndpoint has no persisted id, so its live
            // position is re-found by identity (name + URL) before every mutation — a concurrent add or
            // remove must never make us edit the wrong row.
            var endpoint = settings.Current.Endpoints[index];
            var choice = await SelectDialog.Show(navigator.System, endpoint.Name,
                ["Test connection", "Chat now", "Rename", "Change URL", "Change API key", "Remove"]);

            switch (choice)
            {
                case 0:
                    await TestConnection(endpoint);
                    break;
                case 1:
                    await ChatNow(endpoint);
                    break;
                case 2:
                    await EditField("Rename", "New name:", endpoint.Name, (e, v) => e.Name = v, endpoint);
                    break;
                case 3:
                    await EditField("Change URL", "Base URL (ending /v1):", endpoint.BaseUrl, (e, v) => e.BaseUrl = v, endpoint);
                    break;
                case 4:
                    await EditApiKey(endpoint);
                    break;
                case 5:
                    await Remove(endpoint);
                    break;
            }
        }, Crumb);
    }

    private async Task TestConnection(ExternalEndpoint endpoint)
    {
        var report = await Dialogs.RunWithProgressAsync(navigator!.System, "Testing", $"Contacting {endpoint.Name}…",
            async (cancellationToken, _) =>
            {
                try
                {
                    var client = httpClientFactory.CreateClient("openai");
                    client.Timeout = TimeSpan.FromSeconds(15);
                    using var request = new HttpRequestMessage(HttpMethod.Get, $"{endpoint.BaseUrl}/models");
                    if (!string.IsNullOrEmpty(endpoint.ApiKey))
                    {
                        request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {endpoint.ApiKey}");
                    }

                    using var response = await client.SendAsync(request, cancellationToken);
                    if (!response.IsSuccessStatusCode)
                    {
                        return $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}";
                    }

                    var payload = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
                    if (payload.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
                    {
                        var ids = data.EnumerateArray()
                            .Select(e => e.TryGetProperty("id", out var id) ? id.GetString() : null)
                            .Where(id => id is not null)
                            .Take(8);
                        return $"OK. Models:\n\n{string.Join('\n', ids)}";
                    }

                    return "OK, but the endpoint did not list any models.";
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
                {
                    return $"Failed: {ex.Message}";
                }
            });

        await Ui.Message(navigator.System, endpoint.Name, report ?? "No response.");
    }

    private async Task ChatNow(ExternalEndpoint endpoint)
    {
        var model = await Ui.Prompt(navigator!.System, "Model", $"Model id on {endpoint.Name}:");
        if (string.IsNullOrWhiteSpace(model))
        {
            return;
        }

        var target = new ChatTarget
        {
            BaseUrl = endpoint.BaseUrl,
            Model = model.Trim(),
            IsLocal = false,
            ApiKey = string.IsNullOrEmpty(endpoint.ApiKey) ? null : endpoint.ApiKey,
            EndpointName = endpoint.Name
        };

        await navigator.Push(screens.Create(typeof(ChatScreen), target));
    }

    private async Task EditField(string title, string message, string current, Action<ExternalEndpoint, string> apply, ExternalEndpoint target, bool allowBlank = false)
    {
        var entered = await Ui.Prompt(navigator!.System, title, message, current);
        if (entered is null || (!allowBlank && string.IsNullOrWhiteSpace(entered)))
        {
            return;
        }

        var value = entered.Trim();
        await settings.Update(s =>
        {
            var live = FindLive(s, target);
            if (live is not null)
            {
                apply(live, value);
            }
        });
        await navigator.Refresh();
    }

    private async Task EditApiKey(ExternalEndpoint target)
    {
        // Never prefill the existing key into the prompt — blank keeps it unchanged; 'clear' removes it.
        var entered = await Ui.Prompt(navigator!.System, "Change API key", "New API key (blank keeps the current one, 'clear' removes it):");
        if (string.IsNullOrEmpty(entered))
        {
            return;
        }

        var value = string.Equals(entered.Trim(), "clear", StringComparison.OrdinalIgnoreCase) ? string.Empty : entered.Trim();
        await settings.Update(s =>
        {
            var live = FindLive(s, target);
            if (live is not null)
            {
                live.ApiKey = value;
            }
        });
        await navigator.Refresh();
    }

    private async Task Remove(ExternalEndpoint target)
    {
        if (await Ui.Confirm(navigator!.System, "Remove endpoint", $"Remove '{target.Name}'?"))
        {
            await settings.Update(s =>
            {
                var live = FindLive(s, target);
                if (live is not null)
                {
                    s.Endpoints.Remove(live);
                }
            });
            await navigator.Refresh();
        }
    }

    /// <summary>
    /// Re-finds the snapshotted endpoint in the current settings by reference first, then by identity
    /// (name + URL) so a mutation always targets the intended row even if the list shifted.
    /// </summary>
    private static ExternalEndpoint? FindLive(AppSettings settings, ExternalEndpoint target) =>
        settings.Endpoints.Contains(target)
            ? target
            : settings.Endpoints.FirstOrDefault(e =>
                string.Equals(e.Name, target.Name, StringComparison.Ordinal)
                && string.Equals(e.BaseUrl, target.BaseUrl, StringComparison.Ordinal));

    /// <summary>True when the URL carries a non-root path (e.g. .../v1), false for a bare host.</summary>
    private static bool HasPath(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.AbsolutePath.Trim('/').Length > 0;

    #endregion
}
