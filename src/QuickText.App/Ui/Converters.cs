using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using QuickText.App;
using QuickText.Core.Search;

namespace QuickText.App.Ui;

public sealed class SettingsSummaryVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double height && height >= 310 ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Snippet-relative image path -> a loaded, file-unlocked, frozen BitmapImage (null if
/// missing or outside the library). Decoded images are cached by path, file stamp and decode width;
/// callers that run on the UI thread should use <see cref="LoadAsync"/>.</summary>
public static class ImageLoader
{
    private sealed record Entry(DateTime LastWriteUtc, long Length, BitmapImage Image);
    private static readonly Dictionary<string, Entry> Cache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly List<string> Lru = new();
    private static readonly object Gate = new();
    private static readonly ConcurrentDictionary<string, Task<BitmapImage?>> InFlight =
        new(StringComparer.OrdinalIgnoreCase);
    private const int MaxCachedImages = 128;

    /// <param name="decodeWidth">0 = full resolution (send/copy); a positive value decodes a
    /// display thumbnail, so rows and previews do not hold multi-megapixel bitmaps.</param>
    public static BitmapImage? Load(string relativePath, int decodeWidth = 0)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;
        try
        {
            var abs = AppState.Current.ResolveImagePath(relativePath);
            if (string.IsNullOrEmpty(abs)) return null;
            var info = new System.IO.FileInfo(abs);
            if (!info.Exists) return null;
            var stamp = info.LastWriteTimeUtc;
            long length = info.Length;
            var key = Key(abs, decodeWidth);
            lock (Gate)
            {
                if (Cache.TryGetValue(key, out var hit))
                {
                    if (hit.LastWriteUtc == stamp && hit.Length == length)
                    {
                        Touch(key);
                        return hit.Image;
                    }
                    Cache.Remove(key);
                    Lru.Remove(key);
                }
            }

            var bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;   // load fully so the file isn't locked
            if (decodeWidth > 0) bi.DecodePixelWidth = decodeWidth;
            bi.UriSource = new Uri(abs);
            bi.EndInit();
            bi.Freeze();

            lock (Gate) Add(key, new Entry(stamp, length, bi));
            return bi;
        }
        catch { return null; }
    }

    public static Task<BitmapImage?> LoadAsync(string relativePath, int decodeWidth = 0)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return Task.FromResult<BitmapImage?>(null);
        // Best-effort dedupe: concurrent first asks usually share one decode; correctness never
        // depends on it.
        var inflightKey = relativePath + "|" + decodeWidth.ToString(CultureInfo.InvariantCulture);
        return InFlight.GetOrAdd(inflightKey, k => Task.Run(() =>
        {
            try { return Load(relativePath, decodeWidth); }
            finally { InFlight.TryRemove(k, out _); }
        }));
    }

    private static string Key(string abs, int decodeWidth) =>
        abs + "|" + decodeWidth.ToString(CultureInfo.InvariantCulture);

    private static void Touch(string key)
    {
        Lru.Remove(key);
        Lru.Add(key);
    }

    private static void Add(string key, Entry entry)
    {
        if (Cache.ContainsKey(key)) { Cache[key] = entry; Touch(key); return; }
        while (Cache.Count >= MaxCachedImages && Lru.Count > 0)
        {
            var oldest = Lru[0];
            Lru.RemoveAt(0);
            Cache.Remove(oldest);
        }
        Cache[key] = entry;
        Lru.Add(key);
    }
}

/// <summary>Attached behavior: decode the image path off the UI thread and assign it when ready.
/// A bound converter would run the full disk decode inside layout, which is how selecting a
/// OneDrive placeholder froze the window.</summary>
public static class AsyncImage
{
    public static readonly DependencyProperty PathProperty = DependencyProperty.RegisterAttached(
        "Path", typeof(string), typeof(AsyncImage), new PropertyMetadata("", OnPathChanged));

    public static readonly DependencyProperty DecodeWidthProperty = DependencyProperty.RegisterAttached(
        "DecodeWidth", typeof(int), typeof(AsyncImage), new PropertyMetadata(0, OnDecodeWidthChanged));

    public static void SetPath(DependencyObject o, string v) => o.SetValue(PathProperty, v);
    public static string GetPath(DependencyObject o) => (string)o.GetValue(PathProperty);
    public static void SetDecodeWidth(DependencyObject o, int v) => o.SetValue(DecodeWidthProperty, v);
    public static int GetDecodeWidth(DependencyObject o) => (int)o.GetValue(DecodeWidthProperty);

    private static void OnPathChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        if (o is Image image) _ = ReloadAsync(image);
    }

    private static void OnDecodeWidthChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        if (o is Image image) _ = ReloadAsync(image);
    }

    private static async Task ReloadAsync(Image image)
    {
        var path = GetPath(image);
        var decodeWidth = GetDecodeWidth(image);
        image.Source = null;
        if (string.IsNullOrWhiteSpace(path)) return;

        try
        {
            var bitmap = await ImageLoader.LoadAsync(path, decodeWidth);
            if (!string.Equals(GetPath(image), path, StringComparison.Ordinal)
                || GetDecodeWidth(image) != decodeWidth) return;   // a newer path/width won
            image.Source = bitmap;
        }
        catch { /* a missing/locked image is already represented by a null source */ }
    }
}

/// <summary>Display the abbreviation as the user actually types it: the configured trigger
/// prefix plus the stored bare abbreviation. The Manager edits the bare value beside its prefix;
/// the search row should not show a different trigger.</summary>
public sealed class AbbrTriggerConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var abbr = value as string ?? "";
        if (abbr.Length == 0) return "";
        var prefix = AppState.Current.Settings.AbbrPrefix ?? "";
        return prefix + abbr;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Non-empty string -> Collapsed, empty -> Visible (inverse of EmptyToCollapsed).</summary>
public sealed class NonEmptyToCollapsedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => string.IsNullOrWhiteSpace(value as string) ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>#RRGGBB string -> brush; empty/invalid -> a neutral dot color.</summary>
public sealed class HexToBrushConverter : IValueConverter
{
    // Resolved from the palette rather than frozen at first use, so the light theme reaches it.
    // The literal stays as the fallback for contexts with no Application (unit tests, --smoke).
    private static Brush Neutral =>
        Application.Current?.TryFindResource("Brush.Neutral") as Brush ?? Fallback;
    private static readonly Brush Fallback = Freeze(new SolidColorBrush(Color.FromRgb(0x55, 0x5C, 0x68)));
    private static Brush Freeze(SolidColorBrush b) { b.Freeze(); return b; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && !string.IsNullOrWhiteSpace(s))
        {
            try { return Freeze(new SolidColorBrush((Color)ColorConverter.ConvertFromString(s))); }
            catch { }
        }
        return Neutral;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Snippet id -> Visible when it is a favorite, else Collapsed.</summary>
public sealed class FavoriteVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        => values is [string id, HashSet<string> favorites] && favorites.Contains(id)
            ? Visibility.Visible : Visibility.Collapsed;

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Body text -> first line, trimmed, for a single-line preview.</summary>
public sealed class FirstLineConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => FirstLine(value as string);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();

    /// <summary>The single-line preview shared with the result row's body subtitle.</summary>
    internal static string FirstLine(string? value)
    {
        var s = value ?? "";
        int nl = s.IndexOfAny(new[] { '\r', '\n' });
        if (nl >= 0) s = s.Substring(0, nl);
        return s.Trim();
    }
}

/// <summary>Result row + live query -> the single body line its subtitle previews. A body-only hit
/// has no other explanation on the row, so show the first line that contains the query — the line
/// <see cref="Highlight"/> accents. Browsing (no query) and hits already explained by the name,
/// abbreviation or pinyin keep the first line: their preview must not drift to a line that merely
/// happens to contain the same letters.</summary>
public sealed class BodyLineConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length > 0 && values[0] is string text)
        {
            var term = values.Length > 1 ? values[1] as string : null;
            return Excerpt(text, string.IsNullOrEmpty(term) ? -1 : text.IndexOf(term, StringComparison.OrdinalIgnoreCase), false);
        }
        if (values.Length == 0 || values[0] is not SearchHit hit) return "";
        var body = hit.Snippet.Body;
        if (string.IsNullOrEmpty(body)) return "";
        return Excerpt(hit, values.Length > 1 ? values[1] as string : null);
    }

    internal static int MatchOffset(SearchHit hit, string? query) =>
        hit.Kind == MatchKind.Body && !string.IsNullOrWhiteSpace(query)
            ? hit.Snippet.Body.IndexOf(query.Trim(), StringComparison.OrdinalIgnoreCase) : -1;

    // Keep a late match visible even in a narrow row. Bound the number of WPF runs
    // created for repeated matches in a single very long line.
    internal static string Excerpt(SearchHit hit, string? query, bool continuation = false)
        => Excerpt(hit.Snippet.Body, MatchOffset(hit, query), continuation);

    private static string Excerpt(string body, int match, bool continuation)
    {
        int start = match < 0 ? 0 : body.LastIndexOfAny(LineBreaks, match) + 1;
        while (start < body.Length && char.IsWhiteSpace(body[start])) start++;
        if (continuation && match < 0)
        {
            int next = body.IndexOfAny(LineBreaks, start);
            if (next >= 0)
            {
                while (next < body.Length && char.IsWhiteSpace(body[next])) next++;
                if (next < body.Length) start = next;
            }
        }
        bool clipped = match - start > 30 ||
            (match > start && Core.SnippetNaming.DisplayWidth(body[start..match]) > 30);
        if (clipped)
        {
            start = match - 6;
            if (char.IsLowSurrogate(body[start])) start--;
        }
        int end = body.IndexOfAny(LineBreaks, start, Math.Min(240, body.Length - start));
        if (end < 0) end = Math.Min(body.Length, start + 240);
        if (end < body.Length && char.IsLowSurrogate(body[end]) && end > start) end--;
        return (clipped ? "… " : "") + body[start..end].TrimEnd();
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();

    private static readonly char[] LineBreaks = { '\r', '\n' };
}

/// <summary>Quick-send badge for an item in the current browse or search results.</summary>
public sealed class IndexBadgeConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        // Recycled rows have a viewport-relative alternation index. Alt+1..9 always
        // addresses the first nine items in the current result set.
        if (values is not [SearchHit hit, IReadOnlyList<SearchHit> hits]) return "";
        for (int i = 0; i < Math.Min(9, hits.Count); i++)
        {
            if (ReferenceEquals(hits[i], hit)) return (i + 1).ToString(culture);
        }
        return "";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Empty/whitespace string -> Collapsed, otherwise Visible.</summary>
public sealed class EmptyToCollapsedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Resolves a piece of user text to the <see cref="FlowDirection"/> it should be rendered in, so an
/// RTL layout does not re-order LTR content (and vice versa) — see <see cref="QuickText.Core.BidiText"/>.
/// Bound to a TextBlock's FlowDirection; the element's POSITION still follows the surrounding
/// layout, only the text inside it reads in its own direction.
/// </summary>
public sealed class ContentFlowDirectionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => QuickText.Core.BidiText.IsRightToLeft(value as string)
            ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
