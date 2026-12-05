using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;

namespace Reaction
{
    public sealed class HistoryChart : FrameworkElement
    {
        private static readonly Brush LineBrush = CreateLineBrush();
        private static readonly Typeface LabelTypeface = new("Segoe UI");
        private TestResult[] _results = [];

        internal void ShowHistory(IReadOnlyList<TestResult> results)
        {
            _results = results.OrderBy(result => result.CompletedAtUtc).ToArray();
            InvalidateVisual();
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new ChartAutomationPeer(this);

        protected override void OnRender(DrawingContext drawing)
        {
            base.OnRender(drawing);
            if (_results.Length == 0 || ActualWidth < 160 || ActualHeight < 80)
            {
                return;
            }

            var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var culture = CultureInfo.CurrentCulture;
            var foreground = SystemColors.WindowTextBrush;
            var lineBrush = SystemParameters.HighContrast ? SystemColors.HighlightBrush : LineBrush;
            var gridPen = new Pen(SystemColors.ControlDarkBrush, 1);
            var plot = new Rect(62, 21, ActualWidth - 73, ActualHeight - 52);

            FormattedText Label(string text) => new(text, culture, FlowDirection, LabelTypeface, 12, foreground, dpi);

            var lowest = _results.Min(result => result.MedianMilliseconds);
            var highest = _results.Max(result => result.MedianMilliseconds);
            var padding = Math.Max(5, (highest - lowest) * 0.12);
            var minimum = Math.Max(0, lowest - padding);
            var maximum = highest + padding;
            var interval = TickInterval((maximum - minimum) / 2);
            var lowerBound = Math.Floor(minimum / interval) * interval;
            var upperBound = Math.Ceiling(maximum / interval) * interval;
            var valueRange = upperBound - lowerBound;
            var tickCount = (int)Math.Round(valueRange / interval);

            drawing.DrawText(Label("ms"), new Point(4, 0));
            for (var tick = 0; tick <= tickCount; tick++)
            {
                var y = plot.Bottom - plot.Height * tick / tickCount;
                var value = lowerBound + interval * tick;
                var label = Label(value.ToString("0.#", culture));
                drawing.DrawText(label, new Point(plot.Left - 9 - label.Width, y - label.Height / 2));
                drawing.DrawLine(gridPen, new Point(plot.Left, y), new Point(plot.Right, y));
            }

            var points = new Point[_results.Length];
            var firstX = points.Length == 1 ? plot.Left + plot.Width / 2 : plot.Left;
            var spacing = points.Length == 1 ? 0 : plot.Width / (points.Length - 1);
            for (var i = 0; i < _results.Length; i++)
            {
                var result = _results[i];
                points[i] = new Point(firstX + i * spacing,
                    plot.Bottom - (result.MedianMilliseconds - lowerBound) / valueRange * plot.Height);
            }

            if (points.Length > 1)
            {
                var line = new StreamGeometry();
                using (var path = line.Open())
                {
                    path.BeginFigure(points[0], isFilled: false, isClosed: false);
                    path.PolyLineTo(new ArraySegment<Point>(points, 1, points.Length - 1), isStroked: true, isSmoothJoin: true);
                }

                drawing.DrawGeometry(null, new Pen(lineBrush, 2), line);
            }

            if (points.Length <= plot.Width / 8)
            {
                foreach (var point in points)
                {
                    drawing.DrawEllipse(lineBrush, null, point, 3, 3);
                }
            }

            var firstLabel = Label("Test 1");
            var labelsY = plot.Bottom + 8;
            if (points.Length == 1)
            {
                drawing.DrawText(firstLabel, new Point(firstX - firstLabel.Width / 2, labelsY));
            }
            else
            {
                var lastLabel = Label($"Test {points.Length}");
                drawing.DrawText(firstLabel, new Point(plot.Left, labelsY));
                drawing.DrawText(lastLabel, new Point(plot.Right - lastLabel.Width, labelsY));
            }
        }

        private static double TickInterval(double target)
        {
            var magnitude = Math.Pow(10, Math.Floor(Math.Log10(target)));
            return (target / magnitude) switch
            {
                <= 1 => magnitude,
                <= 2 => 2 * magnitude,
                <= 5 => 5 * magnitude,
                _ => 10 * magnitude,
            };
        }

        private static Brush CreateLineBrush()
        {
            var brush = new SolidColorBrush(Color.FromRgb(25, 107, 190));
            brush.Freeze();
            return brush;
        }

        private sealed class ChartAutomationPeer(HistoryChart owner) : FrameworkElementAutomationPeer(owner)
        {
            protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Image;

            protected override string GetNameCore() =>
                $"Reaction times in milliseconds. {owner._results.Length} saved tests.";
        }
    }
}
