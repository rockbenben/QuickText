using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace QuickText.App.Ui;

/// <summary>
/// Attached behavior: render <c>Text</c> on a TextBlock with the matched run accented.
/// <para>Two modes. When <c>Start</c> is non-negative the search layer has told us exactly which
/// characters matched, and that range is accented verbatim — the only way to explain a pinyin hit,
/// where the query ("qj") appears nowhere in the text ("请假条"). Otherwise it falls back to
/// accenting literal occurrences of <c>Query</c>, which is still right for fields the matcher does
/// not report spans for, such as the body line.</para>
/// </summary>
public static class Highlight
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.RegisterAttached(
        "Text", typeof(string), typeof(Highlight), new PropertyMetadata("", OnChanged));

    public static readonly DependencyProperty QueryProperty = DependencyProperty.RegisterAttached(
        "Query", typeof(string), typeof(Highlight), new PropertyMetadata("", OnChanged));

    /// <summary>Start of the matched run, or -1 when the matcher could not pin one down.</summary>
    public static readonly DependencyProperty StartProperty = DependencyProperty.RegisterAttached(
        "Start", typeof(int), typeof(Highlight), new PropertyMetadata(-1, OnChanged));

    public static readonly DependencyProperty LengthProperty = DependencyProperty.RegisterAttached(
        "Length", typeof(int), typeof(Highlight), new PropertyMetadata(0, OnChanged));

    public static void SetText(DependencyObject o, string v) => o.SetValue(TextProperty, v);
    public static string GetText(DependencyObject o) => (string)o.GetValue(TextProperty);
    public static void SetQuery(DependencyObject o, string v) => o.SetValue(QueryProperty, v);
    public static string GetQuery(DependencyObject o) => (string)o.GetValue(QueryProperty);
    public static void SetStart(DependencyObject o, int v) => o.SetValue(StartProperty, v);
    public static int GetStart(DependencyObject o) => (int)o.GetValue(StartProperty);
    public static void SetLength(DependencyObject o, int v) => o.SetValue(LengthProperty, v);
    public static int GetLength(DependencyObject o) => (int)o.GetValue(LengthProperty);

    private static void OnChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        if (o is not TextBlock tb) return;
        var text = GetText(tb) ?? "";
        var query = (GetQuery(tb) ?? "").Trim();

        // The window query changes while old rows are still bound. A matcher-provided
        // span is independent of that query, so its runs are already correct.
        int start = GetStart(tb), length = GetLength(tb);
        bool hasSpan = start >= 0 && length > 0 && start + length <= text.Length;
        if (e.Property == QueryProperty && hasSpan) return;

        // Render the value in ITS OWN direction so an RTL layout can't re-order the user's text
        // (see Core.BidiText). Set on the TextBlock rather than injected into the string: the
        // directional control characters are ignored by WPF, and padding `text` would also shift
        // Start/Length — those come from the search layer indexed against the RAW string, so an
        // extra leading character would accent the wrong run.
        tb.FlowDirection = Core.BidiText.IsRightToLeft(text)
            ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        // Keep plain previews on TextBlock's simple text path.
        int idx = hasSpan || query.Length == 0 ? -1 : text.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        if (!hasSpan && idx < 0)
        {
            tb.Text = text;
            return;
        }

        tb.Inlines.Clear();
        var accent = tb.TryFindResource("Brush.Accent") as Brush;
        if (hasSpan)
        {
            if (start > 0) tb.Inlines.Add(new Run(text.Substring(0, start)));
            tb.Inlines.Add(Accented(text.Substring(start, length), accent));
            if (start + length < text.Length) tb.Inlines.Add(new Run(text.Substring(start + length)));
            return;
        }

        int i = 0;
        while (idx >= 0)
        {
            if (idx > i) tb.Inlines.Add(new Run(text.Substring(i, idx - i)));
            tb.Inlines.Add(Accented(text.Substring(idx, query.Length), accent));
            i = idx + query.Length;
            idx = text.IndexOf(query, i, StringComparison.OrdinalIgnoreCase);
        }
        if (i < text.Length) tb.Inlines.Add(new Run(text.Substring(i)));
    }

    private static Run Accented(string s, Brush? accent)
    {
        var run = new Run(s) { FontWeight = FontWeights.Bold };
        if (accent != null) run.Foreground = accent;
        return run;
    }
}
