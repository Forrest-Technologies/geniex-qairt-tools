namespace QairtTui.Domain;


/// <summary>
/// Splits a freeform command-argument string into tokens, respecting double quotes so a quoted value
/// with spaces (e.g. a path) stays a single argument. Mirrors the minimal shell-style splitting the
/// freeform geniex prompt needs — not a full shell parser, just quote-aware whitespace splitting.
/// </summary>
public static class CommandLineSplitter
{
    #region Public Methods

    /// <summary>
    /// Tokenizes <paramref name="input"/> on whitespace, treating double-quoted spans as single tokens.
    /// A doubled quote inside a quoted span ("") is an escaped literal quote. Unbalanced quotes are
    /// tolerated: the trailing token is emitted as-is. Empty and whitespace-only input yields no tokens.
    /// </summary>
    public static IReadOnlyList<string> Split(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return [];
        }

        List<string> tokens = [];
        var current = new System.Text.StringBuilder();
        var inQuotes = false;
        var hasToken = false;

        for (var i = 0; i < input.Length; i++)
        {
            var ch = input[i];

            if (ch == '"')
            {
                // A doubled quote inside a quoted span is an escaped literal quote.
                if (inQuotes && i + 1 < input.Length && input[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                    continue;
                }

                inQuotes = !inQuotes;
                hasToken = true;
                continue;
            }

            if (!inQuotes && char.IsWhiteSpace(ch))
            {
                if (hasToken)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    hasToken = false;
                }

                continue;
            }

            current.Append(ch);
            hasToken = true;
        }

        if (hasToken)
        {
            tokens.Add(current.ToString());
        }

        return tokens;
    }

    #endregion
}
