using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QuickText.App.Ui;

public partial class ImageViewer : Window
{
    private readonly BitmapSource _source;
    private bool _actual;

    public ImageViewer(BitmapSource source)
    {
        InitializeComponent();
        WindowTheming.UseDarkChrome(this);
        WindowTheming.ApplyFlowDirection(this);
        WindowTheming.PlaceOnActiveMonitor(this);
        Picture.Source = _source = source;
        Dimensions.Text = $"{source.PixelWidth} × {source.PixelHeight} px";
        UpdateMode(false);
        DpiChanged += (_, e) => { if (_actual) ShowPixels(e.NewDpi); };
    }

    private void OnFit(object sender, RoutedEventArgs e)
    {
        UpdateMode(false);
        Viewport.HorizontalScrollBarVisibility = Viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Picture.Width = Picture.Height = double.NaN;
    }

    private void OnActual(object sender, RoutedEventArgs e) => ShowPixels(VisualTreeHelper.GetDpi(this));

    private void ShowPixels(DpiScale dpi)
    {
        UpdateMode(true);
        Viewport.HorizontalScrollBarVisibility = Viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        Picture.Width = _source.PixelWidth / dpi.DpiScaleX;
        Picture.Height = _source.PixelHeight / dpi.DpiScaleY;
        Viewport.Focus();
    }

    private void UpdateMode(bool actual)
    {
        _actual = actual;
        Fit.SetResourceReference(ForegroundProperty, actual ? "Brush.TextPrimary" : "Brush.Accent");
        Actual.SetResourceReference(ForegroundProperty, actual ? "Brush.Accent" : "Brush.TextPrimary");
    }
}
