using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Reaction
{
    public partial class GamePage : UserControl
    {
        private static readonly Brush ReadyBrush = CreateBrush(43, 135, 209);
        private static readonly Brush WaitingBrush = CreateBrush(206, 38, 54);
        private static readonly Brush SignalBrush = CreateBrush(75, 219, 106);

        private enum State { Ready, Waiting, Signal, Complete }

        private readonly ReactionTest _test = new();
        private readonly DispatcherTimer _delay = new(DispatcherPriority.Input);
        private State _state;
        private long _signalTimestamp;
        private TestResult? _result;

        internal event EventHandler? ExitRequested;
        internal event EventHandler<TestResult>? SaveRequested;

        internal bool IsSaving { get; private set; }

        public GamePage()
        {
            InitializeComponent();
            _delay.Tick += Delay_Tick;
            Unloaded += (_, _) => CancelSignal();
            ShowReady("Click to start", "Click as soon as the background turns green.");
        }

        private void TestSurface_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var clickTimestamp = Stopwatch.GetTimestamp();
            if (e.ChangedButton != MouseButton.Left)
            {
                return;
            }

            e.Handled = true;
            switch (_state)
            {
                case State.Ready:
                    _state = State.Waiting;
                    TestSurface.Background = WaitingBrush;
                    Prompt.Text = "Click when green";
                    Instruction.Text = string.Empty;
                    _delay.Interval = TimeSpan.FromMilliseconds(Random.Shared.Next(2000, 5000));
                    _delay.Start();
                    break;
                case State.Waiting:
                    CancelSignal();
                    ShowReady("Too soon", "Click to retry this attempt.");
                    break;
                case State.Signal:
                    RecordAttempt(clickTimestamp);
                    break;
            }
        }

        private void Delay_Tick(object? sender, EventArgs e)
        {
            _delay.Stop();
            CompositionTarget.Rendering += ShowSignal;
        }

        private void ShowSignal(object? sender, EventArgs e)
        {
            CompositionTarget.Rendering -= ShowSignal;
            _state = State.Signal;

            // Change only the brush on the signal frame, keeping the laid-out text in place.
            TestSurface.Background = SignalBrush;
            _signalTimestamp = Stopwatch.GetTimestamp();
        }

        private void RecordAttempt(long clickTimestamp)
        {
            var milliseconds = (clickTimestamp - _signalTimestamp) * (1000.0 / Stopwatch.Frequency);
            _result = _test.Record(milliseconds);
            if (_result is null)
            {
                ShowReady($"{milliseconds:0.0} ms", "Click to start the next attempt.");
                return;
            }

            _state = State.Complete;
            BackButton.Visibility = Visibility.Hidden;
            ProgressText.Text = $"{_test.Count} of {ReactionTest.RequiredAttempts} complete";
            TestSurface.Visibility = Visibility.Collapsed;
            ResultText.Text = $"{_result.MedianMilliseconds:0.0} ms";
            ResultPanel.Visibility = Visibility.Visible;
            SaveButton.Focus();
        }

        private void ShowReady(string prompt, string instruction)
        {
            _state = State.Ready;
            TestSurface.Background = ReadyBrush;
            ProgressText.Text = $"Attempt {_test.Count + 1} of {ReactionTest.RequiredAttempts}";
            Prompt.Text = prompt;
            Instruction.Text = instruction;
        }

        internal void PauseAttempt()
        {
            if (_state is State.Waiting or State.Signal)
            {
                CancelSignal();
                ShowReady("Attempt paused", "Click to retry this attempt.");
            }
        }

        private void CancelSignal()
        {
            _delay.Stop();
            CompositionTarget.Rendering -= ShowSignal;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            CancelSignal();
            ExitRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null || IsSaving)
            {
                return;
            }

            IsSaving = true;
            SaveButton.IsEnabled = false;
            DiscardButton.IsEnabled = false;
            SaveStatus.Text = "Saving result…";
            SaveRequested?.Invoke(this, _result);
        }

        internal void ShowSaveError()
        {
            IsSaving = false;
            SaveStatus.Text = "Couldn’t save the result. Try again or discard it.";
            SaveButton.IsEnabled = true;
            DiscardButton.IsEnabled = true;
            SaveButton.Focus();
        }

        private static Brush CreateBrush(byte red, byte green, byte blue)
        {
            var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
            brush.Freeze();
            return brush;
        }
    }
}
