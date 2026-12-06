using Avalonia;
using Avalonia.Controls;

namespace SimpleBikeTrainer.Desktop.Controls;

/// <summary>Its children one above the other, as many as fit whole; the rest are hidden, not cut off.</summary>
public sealed class WholeRows : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        double height = 0, width = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(availableSize.Width, double.PositiveInfinity));
            if (height + child.DesiredSize.Height > availableSize.Height)
            {
                break;
            }

            height += child.DesiredSize.Height;
            width = Math.Max(width, child.DesiredSize.Width);
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var y = 0.0;
        var fits = true;
        foreach (var child in Children)
        {
            fits &= y + child.DesiredSize.Height <= finalSize.Height;
            child.Arrange(fits ? new Rect(0, y, finalSize.Width, child.DesiredSize.Height) : default);
            child.Opacity = fits ? 1 : 0;
            y += child.DesiredSize.Height;
        }

        return finalSize;
    }
}
