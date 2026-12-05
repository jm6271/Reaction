using System.Windows;
using System.Windows.Controls;

namespace Reaction
{
    public partial class Dashboard : UserControl
    {
        internal event EventHandler? NewTestRequested;

        public Dashboard()
        {
            InitializeComponent();
        }

        internal void ShowHistory(IReadOnlyList<TestResult> history)
        {
            Chart.ShowHistory(history);
            if (history.Count > 0)
            {
                FastestText.Text = $"{history.Min(result => result.MedianMilliseconds):0.0} ms";
                AverageText.Text = $"{history.Average(result => result.MedianMilliseconds):0.0} ms";
            }

            HistoryStatus.Text = "No saved tests yet.";
            HistoryStatus.Visibility = history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            NewTestButton.IsEnabled = true;
        }

        internal void ShowLoadError()
        {
            HistoryStatus.Text = "Couldn’t load your saved history.";
            NewTestButton.IsEnabled = true;
        }

        internal void FocusNewTest() => NewTestButton.Focus();

        private void NewTest_Click(object sender, RoutedEventArgs e) =>
            NewTestRequested?.Invoke(this, EventArgs.Empty);
    }
}
