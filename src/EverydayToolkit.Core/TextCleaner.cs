namespace EverydayToolkit.Core;
public static class TextCleaner
{
    private static string Dedent(string text)
    {
        var lines = text.Split('\n');
        string? prefix = null;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            int i = 0;
            while (i < line.Length && line[i] is ' ' or '\t' &&
                   (prefix is null || (i < prefix.Length && prefix[i] == line[i]))) i++;
            if (i == 0) return text;
            prefix = line[..i];
        }
        if (prefix is null) return text;
        return string.Join('\n', lines.Select(line =>
            line.StartsWith(prefix, StringComparison.Ordinal) ? line[prefix.Length..] : line));
    }

    private static string UnwrapParagraphs(string text)
    {
        var output = new System.Text.StringBuilder();
        var previous = "";
        bool first = true;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (!first)
            {
                if (previous.Length == 0 || line.Length == 0) output.Append('\n');
                else if (!IsCjk(previous[^1]) && !IsCjk(line[0])) output.Append(' ');
            }
            first = false;
            output.Append(line);
            previous = line;
        }
        return output.ToString();

        static bool IsCjk(char c) => c is >= '\u3000' and <= '\u30ff' or >= '\u3400' and <= '\u9fff'
            or '，' or '！' or '？' or '：' or '；' or '（' or '）';
    }

    private static string SortUniqueLines(string text)
    {
        var lines = text.Split('\n').Distinct(StringComparer.Ordinal).ToArray();
        Array.Sort(lines, StringComparer.Ordinal);
        return string.Join('\n', lines);
    }

    public static string Apply(string text, TextRule rule)
    {
        ArgumentNullException.ThrowIfNull(text);
        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        return rule switch
        {
            TextRule.UnwrapParagraphs => UnwrapParagraphs(text),
            TextRule.Dedent => Dedent(text),
            TextRule.TrimLineEnds => string.Join('\n', text.Split('\n').Select(line => line.TrimEnd())),
            TextRule.Trim => text.Trim(),
            TextRule.RemoveBlankLines => string.Join('\n', text.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line))),
            TextRule.DeduplicateLines => string.Join('\n', text.Split('\n').Distinct(StringComparer.Ordinal)),
            TextRule.SortUniqueLines => SortUniqueLines(text),
            TextRule.SortLines => string.Join('\n', text.Split('\n').OrderBy(line => line, StringComparer.Ordinal)),
            TextRule.JoinLines => text.Replace("\n", ""),
            TextRule.JoinWithSpaces => text.Replace('\n', ' '),
            TextRule.ToHalfWidth => string.Concat(text.Select(c => c == '\u3000' ? ' ' : c is >= '\uff01' and <= '\uff5e' ? (char)(c - 0xfee0) : c)),
            TextRule.ToFullWidth => string.Concat(text.Select(c => c == ' ' ? '\u3000' : c is >= '!' and <= '~' ? (char)(c + 0xfee0) : c)),
            _ => throw new ArgumentOutOfRangeException(nameof(rule))
        };
    }
}
