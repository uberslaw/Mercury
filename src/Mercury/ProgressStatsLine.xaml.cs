using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Mercury;

public partial class ProgressStatsLine : UserControl
{
    public ProgressStatsLine()
    {
        InitializeComponent();
        StatsGrid.SizeChanged += (_, e) => AnchorCopyModeChecks(e.NewSize.Width, e.WidthChanged);
    }

    /// <summary>
    /// Park the copy-mode row on the Speed column (one quarter of the stats width).
    /// Only the stats-line width moves it. Stat text does not.
    /// </summary>
    private void AnchorCopyModeChecks(double width, bool widthChanged)
    {
        if (!widthChanged || width <= 0)
        {
            return;
        }

        var left = Math.Round(width / ProgressStats.TableColumnCount);
        if (Math.Abs(CopyModeChecks.Margin.Left - left) < 0.5
            && CopyModeChecks.Margin.Top == 2
            && CopyModeChecks.Margin.Right == 0
            && CopyModeChecks.Margin.Bottom == 2)
        {
            return;
        }

        var next = new Thickness(left, 2, 0, 2);

        CopyModeChecks.Margin = next;
    }

    private void FilesAtOnceBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || sender is not TextBox box)
        {
            return;
        }

        BindingOperations.GetBindingExpression(box, TextBox.TextProperty)?.UpdateSource();
        e.Handled = true;
    }
}
