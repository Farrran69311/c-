using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace DesktopPet.Wpf.MiniGames;

internal sealed class SnackCatchWindow : Window
{
    private readonly Canvas _canvas;
    private readonly TextBlock _scoreText;
    private readonly TextBlock _timeText;
    private readonly DispatcherTimer _timer;
    private readonly List<Ellipse> _snacks = [];
    private readonly Random _random = new();
    private int _score;
    private int _ticksRemaining = 180;

    public SnackCatchWindow(string title, string hint)
    {
        Title = title;
        Width = 680;
        Height = 560;
        MinWidth = 680;
        MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(255, 243, 235));

        var root = new Grid
        {
            Margin = new Thickness(24)
        };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var titleText = new TextBlock
        {
            Text = title,
            FontSize = 26,
            FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Color.FromRgb(32, 42, 57))
        };

        var subtitle = new TextBlock
        {
            Text = hint,
            Margin = new Thickness(0, 8, 0, 16),
            Foreground = new SolidColorBrush(Color.FromRgb(105, 116, 136))
        };

        var meta = new Grid
        {
            Margin = new Thickness(0, 0, 0, 14)
        };
        meta.ColumnDefinitions.Add(new ColumnDefinition());
        meta.ColumnDefinitions.Add(new ColumnDefinition());

        _scoreText = new TextBlock
        {
            Text = "得分：0",
            FontSize = 18,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 170, 158))
        };
        _timeText = new TextBlock
        {
            Text = "剩余：22秒",
            FontSize = 18,
            HorizontalAlignment = HorizontalAlignment.Right,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Color.FromRgb(240, 138, 93))
        };

        meta.Children.Add(_scoreText);
        meta.Children.Add(_timeText);
        Grid.SetColumn(_timeText, 1);

        var playfield = new Border
        {
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(240, 217, 200)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(26),
            Padding = new Thickness(12)
        };

        _canvas = new Canvas
        {
            ClipToBounds = true,
            Background = new SolidColorBrush(Color.FromRgb(255, 251, 247))
        };
        _canvas.MouseLeftButtonDown += OnMouseLeftButtonDown;
        playfield.Child = _canvas;

        root.Children.Add(titleText);
        root.Children.Add(subtitle);
        root.Children.Add(meta);
        root.Children.Add(playfield);
        Grid.SetRow(subtitle, 1);
        Grid.SetRow(meta, 1);
        Grid.SetRow(playfield, 2);
        meta.Margin = new Thickness(0, 48, 0, 14);

        Content = root;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(120)
        };
        _timer.Tick += (_, _) => TickGame();
        Loaded += (_, _) => _timer.Start();
        Closed += (_, _) => _timer.Stop();
    }

    public int FinalScore { get; private set; }

    private void TickGame()
    {
        _ticksRemaining--;
        _timeText.Text = $"剩余：{Math.Max(0, _ticksRemaining / 8)}秒";

        if (_random.NextDouble() < 0.46d)
        {
            SpawnSnack();
        }

        for (var index = _snacks.Count - 1; index >= 0; index--)
        {
            var snack = _snacks[index];
            var currentTop = Canvas.GetTop(snack);
            Canvas.SetTop(snack, currentTop + 8);

            if (currentTop > _canvas.ActualHeight - 20)
            {
                _canvas.Children.Remove(snack);
                _snacks.RemoveAt(index);
            }
        }

        if (_ticksRemaining > 0)
        {
            return;
        }

        _timer.Stop();
        FinalScore = _score;
        DialogResult = true;
        Close();
    }

    private void SpawnSnack()
    {
        var snack = new Ellipse
        {
            Width = 28,
            Height = 28,
            Fill = new SolidColorBrush(Color.FromRgb(240, 138, 93)),
            Stroke = Brushes.White,
            StrokeThickness = 3
        };

        var maxWidth = Math.Max(60, _canvas.ActualWidth - 60);
        var left = 20 + _random.Next((int)Math.Max(40, maxWidth));
        Canvas.SetLeft(snack, left);
        Canvas.SetTop(snack, 10);
        _snacks.Add(snack);
        _canvas.Children.Add(snack);
    }

    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var point = e.GetPosition(_canvas);

        for (var index = _snacks.Count - 1; index >= 0; index--)
        {
            var snack = _snacks[index];
            var left = Canvas.GetLeft(snack);
            var top = Canvas.GetTop(snack);
            var bounds = new Rect(left, top, snack.Width, snack.Height);

            if (!bounds.Contains(point))
            {
                continue;
            }

            _canvas.Children.Remove(snack);
            _snacks.RemoveAt(index);
            _score += 10;
            _scoreText.Text = $"得分：{_score}";
            break;
        }
    }
}
