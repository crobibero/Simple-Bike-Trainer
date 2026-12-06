using Avalonia;
using Avalonia.Controls;

namespace SimpleBikeTrainer.Desktop.Controls;

/// <summary>
/// Its children side by side in equal columns when each gets <see cref="MinColumnWidth"/>, and one above the other
/// otherwise, as on a phone.
/// </summary>
public sealed class Columns : Panel
{
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<Columns, double>(nameof(Spacing), 24);

    public static readonly StyledProperty<double> MinColumnWidthProperty =
        AvaloniaProperty.Register<Columns, double>(nameof(MinColumnWidth), 400);

    static Columns()
    {
        AffectsMeasure<Columns>(SpacingProperty, MinColumnWidthProperty);
    }

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    public double MinColumnWidth
    {
        get => GetValue(MinColumnWidthProperty);
        set => SetValue(MinColumnWidthProperty, value);
    }

    private IEnumerable<Control> Shown => Children.Where(c => c.IsVisible);

    private bool SideBySide(double width, int count) =>
        count > 1 && !double.IsInfinity(width) && (width - (Spacing * (count - 1))) / count >= MinColumnWidth;

    protected override Size MeasureOverride(Size availableSize)
    {
        var children = Shown.ToList();
        if (SideBySide(availableSize.Width, children.Count))
        {
            var column = ColumnWidth(availableSize.Width, children.Count);
            var height = 0.0;
            foreach (var child in children)
            {
                child.Measure(new Size(column, availableSize.Height));
                height = Math.Max(height, child.DesiredSize.Height);
            }

            return new Size(availableSize.Width, height);
        }

        double total = 0, widest = 0;
        foreach (var child in children)
        {
            child.Measure(new Size(availableSize.Width, double.PositiveInfinity));
            total += child.DesiredSize.Height;
            widest = Math.Max(widest, child.DesiredSize.Width);
        }

        return new Size(widest, total + (Spacing * Math.Max(0, children.Count - 1)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var children = Shown.ToList();
        if (SideBySide(finalSize.Width, children.Count))
        {
            var column = ColumnWidth(finalSize.Width, children.Count);
            for (var i = 0; i < children.Count; i++)
            {
                children[i].Arrange(new Rect(i * (column + Spacing), 0, column, finalSize.Height));
            }

            return finalSize;
        }

        var y = 0.0;
        foreach (var child in children)
        {
            child.Arrange(new Rect(0, y, finalSize.Width, child.DesiredSize.Height));
            y += child.DesiredSize.Height + Spacing;
        }

        return finalSize;
    }

    private double ColumnWidth(double width, int count) => (width - (Spacing * (count - 1))) / count;
}
