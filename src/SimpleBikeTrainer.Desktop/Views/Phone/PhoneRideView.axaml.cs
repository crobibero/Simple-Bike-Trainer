using Avalonia;
using Avalonia.Controls;

namespace SimpleBikeTrainer.Desktop.Views.Phone;

public partial class PhoneRideView : UserControl
{
    /// <summary>The height the page is laid out for: a short phone's screen, less Android's bars.</summary>
    private const double BaseHeight = 440;

    private const double MaxScale = 1.8;

    private const double RowWidth = 600;

    public PhoneRideView()
    {
        InitializeComponent();
        SizeChanged += (_, e) => Fit(e.NewSize);
    }

    private void Fit(Size size)
    {
        Tiles.Columns = size.Width >= RowWidth ? 4 : 2;
        var scale = Math.Clamp(size.Height / BaseHeight, 1, MaxScale);
        Resources["TileFontSize"] = 38 * scale;
        Resources["TileLineHeight"] = 42 * scale;
        Resources["CountdownFontSize"] = 36 * scale;
        Resources["StepFontSize"] = 17 * Math.Min(scale, 1.3);
        Resources["RowFontSize"] = 14 * Math.Min(scale, 1.2);
    }
}
