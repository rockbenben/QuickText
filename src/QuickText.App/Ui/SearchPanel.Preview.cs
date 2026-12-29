using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using QuickText.Core.Localization;
using QuickText.Core.Search;

namespace QuickText.App.Ui;

public partial class SearchPanel
{
    private string _previewExcerpt = "", _previewStats = "";
    private readonly List<int> _pageStarts = [];
    private int _page;

    // Keep WPF layout bounded even for large imports. Never split a CRLF, a surrogate
    // pair or the first search match between two pages.
    private void PreparePages(SearchHit hit)
    {
        string body = hit.Snippet.Body;
        int match = BodyLineConverter.MatchOffset(hit, HighlightQuery);
        int matchEnd = match + HighlightQuery.Trim().Length;
        int selected = 0;
        for (int i = 0; i < body.Length;)
        {
            if (i <= match) selected = _pageStarts.Count;
            _pageStarts.Add(i);
            int end = i + Math.Min(body.Length - i, 1800);
            if (end == body.Length) break;
            int newline = body.LastIndexOf('\n', end - 1, 400);
            if (newline >= 0) end = newline + 1;
            if (match >= i && match < end && matchEnd > end)
                end = match > i ? match : matchEnd;
            if (end < body.Length && (char.IsLowSurrogate(body[end]) || (body[end] == '\n' && body[end - 1] == '\r'))) end++;
            i = end;
        }
        ShowPage(selected);
    }

    private void OnPreviousPage(object sender, RoutedEventArgs e) => ShowPage(_page - 1);
    private void OnNextPage(object sender, RoutedEventArgs e) => ShowPage(_page + 1);

    private void ShowPage(int index, bool fromEnd = false)
    {
        if (index < 0 || index >= _pageStarts.Count || _previewHit == null) return;
        _page = index;
        var body = _previewHit.Snippet.Body;
        int end = index + 1 < _pageStarts.Count ? _pageStarts[index + 1] : body.Length;
        string text = body[_pageStarts[index]..end];
        Highlight.SetStart(PreviewText, -1);
        Highlight.SetText(PreviewText, text);
        var query = HighlightQuery.Trim();
        if (query.Length > 0)
        {
            Highlight.SetLength(PreviewText, query.Length);
            Highlight.SetStart(PreviewText, text.IndexOf(query, StringComparison.OrdinalIgnoreCase));
        }
        PreviousPage.IsEnabled = index > 0;
        NextPage.IsEnabled = index + 1 < _pageStarts.Count;
        PageNumber.Text = $"{index + 1} / {_pageStarts.Count}";
        if (fromEnd) PreviewScroll.ScrollToBottom();
        else PreviewScroll.ScrollToTop();
    }

    private void RevealMatch()
    {
        if (_previewHit?.Kind != MatchKind.Body) return;
        int generation = _previewImageGen;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
        {
            if (generation != _previewImageGen || !_previewExpanded) return;
            PreviewText.Inlines.OfType<Run>().FirstOrDefault(r => r.FontWeight == FontWeights.Bold)?.BringIntoView();
        }));
    }

    private void SetPicture(BitmapSource image)
    {
        PreviewImage.Source = image;
        PreviewImage.Visibility = ViewPicture.Visibility = Visibility.Visible;
        ViewPicture.IsEnabled = true;
        _previewExcerpt = LocalizationService.Instance["Manager.ImageSection"];
    }

    private async void OnViewPicture(object sender, RoutedEventArgs e)
    {
        if (_previewHit?.Snippet is not { IsImage: true } sn) return;
        int generation = _previewImageGen, summon = _summonId;
        ViewPicture.IsEnabled = false;
        var image = await ImageLoader.LoadAsync(sn.ImagePath);
        if (generation != _previewImageGen) return;
        ViewPicture.IsEnabled = true;
        if (!IsVisible || summon != _summonId || !ViewPicture.IsVisible) return;
        if (image == null) { ShowOutputFeedback("Image.Error", warning: true); return; }
        new ImageViewer(image) { Owner = this }.ShowDialog();
        if (IsVisible) Query.Focus();
    }

    internal void ShotsDetails(bool picture)
    {
        BrowseView.Visibility = Visibility.Collapsed;
        HintCat.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Visible;
        HasPasteTarget = true;
        Query.Text = HighlightQuery = picture ? "" : "交付";
        ++_queryRevision;
        var hits = new[] { ("设计稿", "二", "设计"), ("测试包", "三", "研发"), ("源文件", "五", "归档") }.Select((item, i) =>
            new SearchHit(new Core.Models.Snippet
            {
                Name = picture ? item.Item1 : "项目进度通知",
                Body = picture ? $"{item.Item1}已归档，请查收。" : string.Concat(Enumerable.Repeat("项目记录已更新。\n", 200)) +
                    $"您好，以下是本周的项目进展。\n{item.Item1}预计于周{item.Item2}交付，请确认接收人。\n如需调整时间，请在今天下班前回复。\n谢谢！",
                Abbr = $"jd{i + 1}"
            }, item.Item3, 0, picture ? MatchKind.None : MatchKind.Body)).ToList();
        if (picture) hits.Insert(0, new SearchHit(new Core.Models.Snippet
            { Name = "QuickText", ImagePath = "images/demo.png" }, "品牌", 0));
        Results.ItemsSource = hits;
        Results.SelectedIndex = picture ? 0 : 1;
        SetHints(true, false);
        CountText.Text = string.Format(LocalizationService.Instance["Search.Count.Hits"], hits.Count);
        if (picture)
        {
            _previewImageGen++;
            _previewWanted = true;
            // Use the bundled artwork in both views without writing a fixture to the library.
            var source = ManagerWindow.ShotsPicture();
            SetPicture(source);
            UpdateLayout();
            var row = (ListBoxItem)Results.ItemContainerGenerator.ContainerFromIndex(0);
            var thumb = FindThumbnail(row);
            if (thumb != null)
            {
                AsyncImage.SetPath(thumb, "");
                thumb.Source = source;
            }
            CapPreview();
        }
        ShotsPreviewToggle();

        static Image? FindThumbnail(DependencyObject parent)
        {
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is Image image) return image;
                if (FindThumbnail(child) is { } nested) return nested;
            }
            return null;
        }
    }
}
