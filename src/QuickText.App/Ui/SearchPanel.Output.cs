using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using QuickText.Core.Localization;
using QuickText.Core.Models;
using QuickText.Core.Snippets;

namespace QuickText.App.Ui;

public sealed class OutputPreviewConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values is [Snippet snippet, bool target] ? SearchPanel.PreviewOutput(snippet, target) : DependencyProperty.UnsetValue;

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public partial class SearchPanel
{
    public static readonly DependencyProperty HasPasteTargetProperty =
        DependencyProperty.Register(nameof(HasPasteTarget), typeof(bool), typeof(SearchPanel), new PropertyMetadata(false));

    public bool HasPasteTarget
    {
        get => (bool)GetValue(HasPasteTargetProperty);
        private set => SetValue(HasPasteTargetProperty, value);
    }

    internal static OutputPolicy PreviewOutput(Snippet snippet, bool hasTarget)
    {
        if (!hasTarget) return new(true, false);
        var settings = AppState.Current.Settings;
        var policy = OutputPolicy.Resolve(snippet.OutputMode, settings.CopyToClipboardOnly, settings.AutoSend, false);
        if (!policy.AutoSend || snippet.IsImage || !snippet.UseVariables || !snippet.Body.Contains('{')) return policy;

        // Use the same nesting and verbatim protection as BodyResolver without opening
        // prompts or reading the clipboard while the user is still choosing a row.
        string body = Placeholders.ExpandSnippets(snippet.Body, AppState.Current.SnippetForNesting);
        return Placeholders.HasCursor(body) ? new(false, false) : policy;
    }

    private void UpdateOutputAction()
    {
        if (ActiveList.SelectedItem is not Core.Search.SearchHit hit) return;
        OutputAction.Tag = PreviewOutput(hit.Snippet, HasPasteTarget);
        if (HasPasteTarget) OutputAction.ClearValue(ToolTipProperty);
        else OutputAction.ToolTip = LocalizationService.Instance["Search.NoPasteTarget"];
    }

    private readonly DispatcherTimer _feedbackTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private int _feedbackRequest;

    private void ClearOutputFeedback()
    {
        _feedbackTimer.Stop();
        Feedback.Visibility = Visibility.Collapsed;
    }

    internal void ShowOutputFeedback(string key, bool warning = false)
    {
        FeedbackText.Text = LocalizationService.Instance[key];
        FeedbackIcon.Text = warning ? "\uE7BA" : "\uE73E";
        FeedbackText.SetResourceReference(TextBlock.ForegroundProperty, warning ? "Brush.Amber" : "Brush.Accent");
        Feedback.Visibility = Visibility.Visible;
        _feedbackTimer.Stop();
        _feedbackTimer.Start();
    }

    internal void ShotsOutput(string mode, string? feedback = null)
    {
        HasPasteTarget = true;
        var rows = new[] { ("copy", "联系邮箱"), ("paste", "会议地址"), ("paste-enter", "确认收到") }
            .Select(x => new Core.Search.SearchHit(new Snippet
            {
                Name = x.Item2, OutputMode = x.Item1,
                Body = x.Item1 switch { "copy" => "team@example.com", "paste" => "三楼 302 会议室", _ => "收到，谢谢！" }
            }, "常用", 0)).ToList();
        BrowseView.Visibility = Visibility.Collapsed;
        HintCat.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Visible;
        Results.ItemsSource = rows;
        Results.SelectedIndex = rows.FindIndex(x => x.Snippet.OutputMode == mode);
        SetHints(true, false);
        CountText.Text = string.Format(LocalizationService.Instance["Search.Count.Hits"], rows.Count);
        if (feedback != null)
        {
            ShotsPin();
            ShowOutputFeedback(feedback);
            _feedbackTimer.Stop();
        }
    }
}
