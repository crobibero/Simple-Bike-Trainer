using Avalonia.Controls;
using Avalonia.LogicalTree;

namespace SimpleBikeTrainer.Desktop.Views;

public partial class HelpView : UserControl
{
    private const double NarrowWidth = 500;

    private const double NarrowTerm = 110;

    private readonly List<(ColumnDefinition Column, GridLength Declared)> _terms;

    public HelpView()
    {
        InitializeComponent();
        _terms = [.. this.GetLogicalDescendants().OfType<Grid>().Where(g => g.Classes.Contains("term"))
            .Select(g => (g.ColumnDefinitions[0], g.ColumnDefinitions[0].Width))];
        SizeChanged += (_, e) => FitTerms(e.NewSize.Width);
    }

    private void FitTerms(double width)
    {
        foreach (var (column, declared) in _terms)
        {
            column.Width = width < NarrowWidth ? new GridLength(Math.Min(NarrowTerm, declared.Value)) : declared;
        }
    }
}
