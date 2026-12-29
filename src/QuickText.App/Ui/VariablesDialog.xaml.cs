using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using QuickText.Core.Localization;

namespace QuickText.App.Ui;

public sealed class VariableChoiceConverter : IMultiValueConverter
{
    public object Convert(object[] values, System.Type targetType, object parameter, CultureInfo culture) =>
        values is [string choice, string value] && choice == value;

    public object[] ConvertBack(object value, System.Type[] types, object parameter, CultureInfo culture) =>
        throw new System.NotSupportedException();
}

public partial class VariablesDialog : Window
{
    public sealed class Field : INotifyPropertyChanged
    {
        public string Name { get; init; } = "";
        public string Default { get; init; } = "";
        public string? Previous { get; init; }
        public IReadOnlyList<string> Options { get; init; } = [];
        private string _value = "";
        public string Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SourceLabel)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ResetVisibility)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public bool Empty => string.IsNullOrWhiteSpace(Value);
        public string SourceLabel => Value == Default && Default.Length != 0
            ? LocalizationService.Instance["Variables.Default"]
            : Value == Previous && !Empty ? LocalizationService.Instance["Variables.Last"] : "";
        public Visibility ResetVisibility => Default.Length != 0 && Value != Default ? Visibility.Visible : Visibility.Collapsed;
        public Visibility TextBoxVis => Options.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ComboVis => Options.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        // Limit shortcuts to a single compact set. The dropdown always contains every option.
        public IReadOnlyList<string> Shortcuts => Options.Count is >= 2 and <= 4 && Options.All(s => s.Length <= 10)
            ? Options : [];
    }

    private readonly List<Field> _fields = new();

    // Remember the last value entered per variable name (this session) so a repeated
    // expansion pre-fills instead of asking from scratch; the field is selected on focus,
    // so Enter accepts it and typing replaces it.
    private static readonly Dictionary<string, string> LastValues = new();

    public VariablesDialog()
    {
        InitializeComponent();
        WindowTheming.UseDarkChrome(this);
        WindowTheming.CapHeightToMonitor(this);   // SizeToContent=Height + NoResize: bound it or the OK button leaves the screen
        WindowTheming.ApplyFlowDirection(this);
        var loc = LocalizationService.Instance;
        Title = loc["App.Name"];
        TitleText.Text = loc["Dialog.FillVariables"];
        OkButton.Content = loc["Dialog.Send"];   // its own key: a button label is not the footer hint
        CancelButton.Content = loc["Dialog.Cancel"];
        Loaded += (_, _) => Dispatcher.BeginInvoke(new System.Action(FocusFirstField), DispatcherPriority.Loaded);
    }

    private void OnOk(object sender, RoutedEventArgs e) => DialogResult = true;
    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;

    public void Populate(IReadOnlyList<QuickText.Core.Snippets.Placeholders.VariableSpec> variables)
    {
        foreach (var v in variables)
        {
            LastValues.TryGetValue(v.Name, out var last);
            var field = new Field
            {
                Name = v.Name, Default = v.Default, Previous = last,
                Value = last ?? v.Default, Options = v.Options,
            };
            field.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(Field.Value)) UpdateProgress();
            };
            _fields.Add(field);
        }
        TabHint.Visibility = _fields.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        Fields.ItemsSource = _fields;
        UpdateProgress();
    }

    private void UpdateProgress()
    {
        int filled = _fields.Count(f => !f.Empty);
        Progress.Text = $"{filled} / {_fields.Count}";
        NextEmpty.Visibility = _fields.Count > 1 && filled < _fields.Count ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnNextEmpty(object sender, RoutedEventArgs e)
    {
        for (int i = 1; i <= _fields.Count; i++)
        {
            int index = (_current + i) % _fields.Count;
            if (_fields[index].Empty) { FocusField(index); return; }
        }
    }

    private int _current;

    private void OnFieldFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: Field field }) _current = _fields.IndexOf(field);
    }

    private void OnReset(object sender, RoutedEventArgs e)
    {
        var field = (Field)((Button)sender).DataContext;
        field.Value = field.Default;
        FocusField(_fields.IndexOf(field));
    }

    private void OnChoose(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var field = (Field)button.Tag;
        field.Value = (string)button.DataContext;
        FocusField(_fields.IndexOf(field));
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key != Key.D || Keyboard.Modifiers != ModifierKeys.Control || !Fields.IsKeyboardFocusWithin) return;
        var field = _fields[_current];
        if (field.Default.Length == 0) return;
        field.Value = field.Default;
        FocusField(_current);
        e.Handled = true;
    }

    /// <summary>Prompt for the given variables. Returns name->value, or null if cancelled.</summary>
    public static Dictionary<string, string>? Fill(IReadOnlyList<QuickText.Core.Snippets.Placeholders.VariableSpec> variables)
    {
        var d = new VariablesDialog();
        d.Populate(variables);
        if (d.ShowDialog() != true) return null;
        var result = d._fields.ToDictionary(f => f.Name, f => f.Value ?? "");
        foreach (var kv in result) LastValues[kv.Key] = kv.Value;   // remember for next time
        return result;
    }

    private void FocusFirstField() => FocusField(System.Math.Max(0, _fields.FindIndex(f => f.Empty)));

    private void FocusField(int index)
    {
        Fields.UpdateLayout();
        if (Fields.ItemContainerGenerator.ContainerFromIndex(index) is FrameworkElement c
            && FindDescendant<TextBox>(c) is { } tb)
        {
            _current = index;
            tb.Focus();
            c.BringIntoView();
            tb.SelectAll();
        }
    }

    private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
    {
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is UIElement { IsVisible: false }) continue;
            if (child is T t) return t;
            if (FindDescendant<T>(child) is { } r) return r;
        }
        return null;
    }
}
