using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private enum ResultView { Closed, Preview, Edit }
    private ResultView _resultView;
    private Snippet? _quickItem;
    private int _previewVersion;

    private void SetResultView(ResultView view)
    {
        _resultView = view;
        _quickItem = view == ResultView.Edit ? _editing : null;
        bool preview = view == ResultView.Preview;
        ResultBar.Visibility = view == ResultView.Closed ? Visibility.Collapsed : Visibility.Visible;
        ResultPreview.Visibility = QuickEdit.Visibility = preview ? Visibility.Visible : Visibility.Collapsed;
        EditorPane.Visibility = preview ? Visibility.Collapsed : Visibility.Visible;
        EditorSteps.Visibility = view == ResultView.Edit ? Visibility.Collapsed : Visibility.Visible;
        if (!preview)
        {
            _previewVersion++;
            ResultImage.Source = null;
            ResultText.Clear();
        }
        UpdateResultView();
    }

    private int ResultIndex => _quickItem == null ? ShortcutRows.SelectedIndex :
        ShortcutRows.Items.Cast<ShortcutRow>().ToList().FindIndex(row => row.Item == _quickItem);

    private void OnResultSelected(object sender, SelectionChangedEventArgs e)
    {
        if (_resultView == ResultView.Preview && ShortcutRows.SelectedItem != null) UpdateResultView();
    }

    private void UpdateResultView()
    {
        if (_resultView == ResultView.Closed) return;
        int index = ResultIndex;
        int count = ShortcutRows.Items.Count;
        ResultPosition.Text = index < 0 ? "—" : $"{index + 1} / {count}";
        PreviousResult.IsEnabled = index > 0;
        NextResult.IsEnabled = index >= 0 && index + 1 < count;
        if (_resultView != ResultView.Preview) return;
        if (ShortcutRows.SelectedItem is ShortcutRow row) ShowResultPreview(row);
        else SetResultView(ResultView.Closed);
    }

    private async void ShowResultPreview(ShortcutRow row)
    {
        int version = ++_previewVersion;
        ResultTitle.Text = row.Title;
        ResultDetail.Text = $"{row.Category.Name}  ·  {UsageText(row.Id)}";
        ResultImage.Source = null;
        ResultImage.Visibility = row.Item.IsImage ? Visibility.Visible : Visibility.Collapsed;
        ResultText.Visibility = row.Item.IsImage ? Visibility.Collapsed : Visibility.Visible;
        if (row.Item.IsImage)
        {
            var image = await ImageLoader.LoadAsync(row.Item.ImagePath, 1280);
            if (version != _previewVersion) return;
            ResultImage.Source = image;
            if (image != null) return;
            ResultImage.Visibility = Visibility.Collapsed;
            ResultText.Visibility = Visibility.Visible;
            ResultText.Text = L("Image.Error");
            return;
        }
        ResultText.Text = row.Item.Body;
        ResultText.ScrollToHome();
        var term = ShortcutQuery.Text.Trim();
        int match = term.Length == 0 ? -1 : ResultText.Text.IndexOf(term, StringComparison.OrdinalIgnoreCase);
        ResultText.Select(Math.Max(0, match), match < 0 ? 0 : term.Length);
        if (match < 0) return;
        await Dispatcher.InvokeAsync(() =>
        {
            if (version != _previewVersion || !ResultText.IsVisible) return;
            int line = ResultText.GetLineIndexFromCharacterIndex(match);
            if (line >= 0) ResultText.ScrollToLine(Math.Max(0, line - 2));
        }, DispatcherPriority.Loaded);
    }

    private void OnPreviewResult(object sender, RoutedEventArgs e) =>
        PreviewResult((ShortcutRow)((Button)sender).DataContext);

    private void PreviewResult(ShortcutRow row)
    {
        if (_resultView == ResultView.Edit && !TryLeaveEditor()) return;
        var current = ShortcutRows.Items.Cast<ShortcutRow>().FirstOrDefault(r => r.Item == row.Item);
        if (current == null || _shortcutTab != GlobalTab) return;
        ShortcutRows.SelectedItem = current;
        ShortcutRows.ScrollIntoView(current);
        if (_resultView != ResultView.Preview) SetResultView(ResultView.Preview);
    }

    private void OnQuickEdit(object sender, RoutedEventArgs e)
    {
        if (ShortcutRows.SelectedItem is ShortcutRow row) OpenShortcut(row, quick: true);
    }

    private void OnBackToResults(object sender, RoutedEventArgs e)
    {
        if (_resultView == ResultView.Edit && !TryLeaveEditor()) return;
        SetResultView(ResultView.Closed);
        ShortcutQuery.Focus();
        if (ShortcutRows.SelectedItem is { } current) ShortcutRows.ScrollIntoView(current);
    }

    private void StepResult(int delta)
    {
        int index = ResultIndex;
        if (index < 0 || index + delta < 0 || index + delta >= ShortcutRows.Items.Count) return;
        var row = (ShortcutRow)ShortcutRows.Items[index + delta];
        if (_resultView == ResultView.Edit) OpenShortcut(row, quick: true);
        else PreviewResult(row);
    }

    internal void ShotsQuickEdit(bool edit)
    {
        ShotsGlobal();
        var row = (ShortcutRow)ShortcutRows.Items[0];
        row.Item.Body = "你好，感谢你的来信。\n\n我已收到你的消息，会在今天下班前回复。\n如果需要补充资料，可以直接发给我。\n\n谢谢你的耐心等待！";
        PreviewResult(row);
        if (edit)
        {
            OpenShortcut(row, quick: true);
            SnippetName.Text = "稍后回复 · 工作日";
        }
    }
}
