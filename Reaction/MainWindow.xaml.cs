using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Reaction
{
    public partial class MainWindow : Window
    {
        private readonly HistoryStore _historyStore;
        private readonly Dashboard _dashboard = new();

        public MainWindow() : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Reaction"))
        {
        }

        internal MainWindow(string historyDirectory)
        {
            _historyStore = new HistoryStore(historyDirectory);
            InitializeComponent();
            _dashboard.NewTestRequested += StartTest;
            Screen.Content = _dashboard;
            Loaded += LoadHistory;
        }

        private async void LoadHistory(object sender, RoutedEventArgs e)
        {
            Loaded -= LoadHistory;
            try
            {
                _dashboard.ShowHistory(await Task.Run(_historyStore.Read));
            }
            catch (Exception ex) when (IsHistoryError(ex))
            {
                _dashboard.ShowLoadError();
            }
        }

        private void StartTest(object? sender, EventArgs e)
        {
            var game = new GamePage();
            game.ExitRequested += (_, _) => ShowDashboard();
            game.SaveRequested += SaveResult;
            Screen.Content = game;
        }

        private async void SaveResult(object? sender, TestResult result)
        {
            var game = (GamePage)sender!;
            try
            {
                var history = await Task.Run(() => _historyStore.Save(result));
                _dashboard.ShowHistory(history);
                ShowDashboard();
            }
            catch (Exception ex) when (IsHistoryError(ex))
            {
                game.ShowSaveError();
            }
        }

        private void ShowDashboard()
        {
            Screen.Content = _dashboard;
            _dashboard.FocusNewTest();
        }

        protected override void OnDeactivated(EventArgs e)
        {
            (Screen.Content as GamePage)?.PauseAttempt();
            base.OnDeactivated(e);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (Screen.Content is GamePage { IsSaving: true })
            {
                e.Cancel = true;
            }
        }

        private static bool IsHistoryError(Exception ex) =>
            ex is IOException or UnauthorizedAccessException or JsonException;
    }
}
