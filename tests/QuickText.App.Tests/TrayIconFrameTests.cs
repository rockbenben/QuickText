using System.IO;
using System.Resources;

namespace QuickText.App.Tests;

public class TrayIconFrameTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(20)]
    [InlineData(24)]
    [InlineData(32)]
    [InlineData(40)]
    [InlineData(48)]
    [InlineData(64)]
    [InlineData(128)]
    public void Embedded_icon_has_native_frame_at_requested_size(int size)
    {
        var resources = new ResourceManager("QuickText.g", typeof(App).Assembly);
        using var stream = resources.GetStream("assets/quicktext.ico");
        Assert.NotNull(stream);
        using var icon = App.LoadTrayIcon(stream, size, size);
        Assert.Equal(size, icon.Width);
        Assert.Equal(size, icon.Height);
        using var decoded = icon.ToBitmap();
        Assert.Equal(size, decoded.Width);
        Assert.Equal(size, decoded.Height);
    }

    [Fact]
    public void Original_large_icon_frame_is_decodable()
    {
        // System.Drawing.Icon's chooser is meant for small shell icons and can
        // select 128 instead of 256; WPF uses the full-resolution image.
        var resources = new ResourceManager("QuickText.g", typeof(App).Assembly);
        using var stream = resources.GetStream("assets/quicktext.ico");
        Assert.NotNull(stream);
        var decoder = new System.Windows.Media.Imaging.IconBitmapDecoder(stream,
            System.Windows.Media.Imaging.BitmapCreateOptions.PreservePixelFormat,
            System.Windows.Media.Imaging.BitmapCacheOption.OnLoad);
        Assert.Contains(decoder.Frames, frame => frame.PixelWidth == 256 && frame.PixelHeight == 256);
    }
}
