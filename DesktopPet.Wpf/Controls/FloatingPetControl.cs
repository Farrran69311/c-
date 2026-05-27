using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using DesktopPet.Presentation.Abstractions.Scenes;

namespace DesktopPet.Wpf.Controls;

internal sealed class FloatingPetControl : Grid
{
    private readonly DispatcherTimer _animationTimer;
    private readonly TranslateTransform _bodyTransform = new();
    private readonly ScaleTransform _bodyScale = new(1, 1);
    private readonly Ellipse _body;
    private readonly Ellipse _face;
    private readonly Ellipse _leftEye;
    private readonly Ellipse _rightEye;
    private readonly Path _mouth;
    private readonly Ellipse _leftCheek;
    private readonly Ellipse _rightCheek;
    private readonly Ellipse _shadow;
    private readonly Border _speechBubble;
    private readonly TextBlock _bubbleText;
    private readonly List<Ellipse> _sparkles = [];
    private float _phase;
    private bool _pressedPulse;
    private int _sparklePulseTicks;
    private int _blinkTicks;
    private int _blinkCooldown;
    private int _attentionPulseTicks;
    private int _menuPulseTicks;
    private DesktopPetSceneFrame _scene = new("bob", "soft", "#F08A5D", string.Empty, true, false, 0.3f);

    public FloatingPetControl()
    {
        Width = 220;
        Height = 220;
        ClipToBounds = false;

        var root = new Grid();
        Children.Add(root);

        _speechBubble = new Border
        {
            Width = 132,
            CornerRadius = new CornerRadius(18),
            Background = new SolidColorBrush(Color.FromArgb(238, 255, 252, 247)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(255, 240, 217, 200)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(12, 10, 12, 10),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, -4, 0, 0),
            Visibility = Visibility.Collapsed
        };

        _bubbleText = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            FontSize = 11,
            Foreground = new SolidColorBrush(Color.FromRgb(91, 102, 120))
        };
        _speechBubble.Child = _bubbleText;
        root.Children.Add(_speechBubble);

        var petCanvas = new Canvas
        {
            Width = 220,
            Height = 220
        };
        root.Children.Add(petCanvas);

        for (var index = 0; index < 3; index++)
        {
            var sparkle = new Ellipse
            {
                Width = 10,
                Height = 10,
                Fill = new SolidColorBrush(Color.FromArgb(120, 255, 214, 153)),
                Visibility = Visibility.Collapsed
            };
            _sparkles.Add(sparkle);
            petCanvas.Children.Add(sparkle);
        }
        Canvas.SetLeft(_sparkles[0], 34);
        Canvas.SetTop(_sparkles[0], 46);
        Canvas.SetLeft(_sparkles[1], 170);
        Canvas.SetTop(_sparkles[1], 60);
        Canvas.SetLeft(_sparkles[2], 184);
        Canvas.SetTop(_sparkles[2], 118);

        _shadow = new Ellipse
        {
            Width = 108,
            Height = 18,
            Fill = new SolidColorBrush(Color.FromArgb(44, 74, 79, 89))
        };
        Canvas.SetLeft(_shadow, 56);
        Canvas.SetTop(_shadow, 177);
        petCanvas.Children.Add(_shadow);

        var bodyGroup = new Grid
        {
            Width = 150,
            Height = 164,
            RenderTransformOrigin = new Point(0.5, 0.5)
        };
        var bodyTransforms = new TransformGroup();
        bodyTransforms.Children.Add(_bodyScale);
        bodyTransforms.Children.Add(_bodyTransform);
        bodyGroup.RenderTransform = bodyTransforms;

        Canvas.SetLeft(bodyGroup, 35);
        Canvas.SetTop(bodyGroup, 32);
        petCanvas.Children.Add(bodyGroup);

        var bodyCanvas = new Canvas();
        bodyGroup.Children.Add(bodyCanvas);

        var leftEar = new Ellipse { Width = 34, Height = 48 };
        var rightEar = new Ellipse { Width = 34, Height = 48 };
        Canvas.SetLeft(leftEar, 16);
        Canvas.SetTop(leftEar, 0);
        Canvas.SetLeft(rightEar, 100);
        Canvas.SetTop(rightEar, 0);
        bodyCanvas.Children.Add(leftEar);
        bodyCanvas.Children.Add(rightEar);

        _body = new Ellipse
        {
            Width = 140,
            Height = 138
        };
        Canvas.SetLeft(_body, 5);
        Canvas.SetTop(_body, 24);
        bodyCanvas.Children.Add(_body);

        _face = new Ellipse
        {
            Width = 98,
            Height = 94,
            Fill = new SolidColorBrush(Color.FromArgb(210, 255, 255, 255))
        };
        Canvas.SetLeft(_face, 26);
        Canvas.SetTop(_face, 55);
        bodyCanvas.Children.Add(_face);

        _leftCheek = new Ellipse { Width = 14, Height = 8, Fill = new SolidColorBrush(Color.FromArgb(110, 255, 167, 167)) };
        _rightCheek = new Ellipse { Width = 14, Height = 8, Fill = new SolidColorBrush(Color.FromArgb(110, 255, 167, 167)) };
        Canvas.SetLeft(_leftCheek, 34);
        Canvas.SetTop(_leftCheek, 101);
        Canvas.SetLeft(_rightCheek, 102);
        Canvas.SetTop(_rightCheek, 101);
        bodyCanvas.Children.Add(_leftCheek);
        bodyCanvas.Children.Add(_rightCheek);

        _leftEye = new Ellipse { Width = 9, Height = 12, Fill = new SolidColorBrush(Color.FromRgb(52, 58, 70)) };
        _rightEye = new Ellipse { Width = 9, Height = 12, Fill = new SolidColorBrush(Color.FromRgb(52, 58, 70)) };
        Canvas.SetLeft(_leftEye, 49);
        Canvas.SetTop(_leftEye, 94);
        Canvas.SetLeft(_rightEye, 92);
        Canvas.SetTop(_rightEye, 94);
        bodyCanvas.Children.Add(_leftEye);
        bodyCanvas.Children.Add(_rightEye);

        _mouth = new Path
        {
            StrokeThickness = 3,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Stroke = new SolidColorBrush(Color.FromRgb(70, 77, 90))
        };
        Canvas.SetLeft(_mouth, 58);
        Canvas.SetTop(_mouth, 114);
        bodyCanvas.Children.Add(_mouth);

        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(90)
        };
        _animationTimer.Tick += (_, _) => Animate();
        _animationTimer.Start();

        MouseLeftButtonDown += (_, _) =>
        {
            _pressedPulse = true;
            _bodyScale.ScaleX = 0.94;
            _bodyScale.ScaleY = 0.94;
            _sparklePulseTicks = 6;
        };

        MouseLeftButtonUp += (_, _) =>
        {
            _pressedPulse = false;
            _bodyScale.ScaleX = 1;
            _bodyScale.ScaleY = 1;
        };

        UpdateVisuals();
    }

    public DesktopPetSceneFrame Scene
    {
        get => _scene;
        set
        {
            _scene = value;
            UpdateVisuals();
        }
    }

    private void Animate()
    {
        _phase += 0.22f;
        var bounceAmplitude = _scene.ExpressionKey switch
        {
            "happy" => 13f,
            "curious" => 11f,
            "sad" => 7f,
            "sleepy" => 5f,
            _ => 10f
        };
        var bounce = Math.Sin(_phase) * (_scene.BounceStrength * bounceAmplitude);
        _bodyTransform.Y = bounce;
        _shadow.Opacity = 0.35 + Math.Max(0, 0.16 - Math.Abs(bounce) / 30);

        if (!_pressedPulse)
        {
            _bodyScale.ScaleX = 1.0 + (Math.Sin(_phase * 0.5f) * 0.01);
            _bodyScale.ScaleY = 1.0 + (Math.Sin(_phase * 0.5f) * 0.01);
        }

        if (_attentionPulseTicks > 0)
        {
            _attentionPulseTicks--;
            var pulse = 1.0 + (_attentionPulseTicks % 2 == 0 ? 0.04 : 0.02);
            _bodyScale.ScaleX = pulse;
            _bodyScale.ScaleY = pulse;
        }

        if (_menuPulseTicks > 0)
        {
            _menuPulseTicks--;
            var sway = _scene.ExpressionKey switch
            {
                "happy" => 3.1f,
                "curious" => 2.6f,
                "sad" => 1.4f,
                _ => 2.2f
            };
            _bodyTransform.X = Math.Sin(_phase * 1.8f) * sway;
        }
        else
        {
            _bodyTransform.X = 0;
        }

        if (_sparklePulseTicks > 0)
        {
            _sparklePulseTicks--;
            _speechBubble.Visibility = Visibility.Visible;
            if (string.IsNullOrWhiteSpace(_bubbleText.Text))
            {
                _bubbleText.Text = "啵";
            }
            foreach (var sparkle in _sparkles)
            {
                sparkle.Visibility = Visibility.Visible;
                sparkle.Opacity = 0.45 + (_sparklePulseTicks * 0.08);
            }
        }
        else if (string.IsNullOrWhiteSpace(_scene.BubbleText))
        {
            _speechBubble.Visibility = Visibility.Collapsed;
            foreach (var sparkle in _sparkles)
            {
                sparkle.Visibility = Visibility.Collapsed;
            }
        }

        if (_blinkCooldown > 0)
        {
            _blinkCooldown--;
        }
        else
        {
            _blinkTicks = _scene.ExpressionKey switch
            {
                "curious" => 5,
                "happy" => 3,
                "sad" => 6,
                _ => 4
            };
            _blinkCooldown = _scene.ExpressionKey switch
            {
                "curious" => 32,
                "happy" => 56,
                "sad" => 72,
                "sleepy" => 24,
                _ => 48
            };
        }

        if (_blinkTicks > 0 && _scene.ExpressionKey is not "sleepy" and not "panic")
        {
            _blinkTicks--;
            _leftEye.Height = 4;
            _rightEye.Height = 4;
            Canvas.SetTop(_leftEye, 98);
            Canvas.SetTop(_rightEye, 98);
        }
        else if (_scene.ExpressionKey is not "sleepy")
        {
            _leftEye.Height = _scene.ExpressionKey == "panic" ? 16 : 12;
            _rightEye.Height = _scene.ExpressionKey == "panic" ? 16 : 12;
            Canvas.SetTop(_leftEye, 94);
            Canvas.SetTop(_rightEye, 94);
        }
    }

    private void UpdateVisuals()
    {
        var accent = (Color)ColorConverter.ConvertFromString(_scene.AccentHex)!;
        var earBrush = new SolidColorBrush(Tint(accent, 0.18));
        var bodyBrush = new SolidColorBrush(accent);
        _body.Fill = bodyBrush;

        foreach (var element in Children.OfType<Grid>().SelectMany(x => x.Children.OfType<Canvas>()).SelectMany(x => x.Children.OfType<Ellipse>()))
        {
            if (element != _body && element != _face && element != _leftEye && element != _rightEye && element != _leftCheek && element != _rightCheek && element != _shadow)
            {
                element.Fill = earBrush;
            }
        }

        _speechBubble.Visibility = string.IsNullOrWhiteSpace(_scene.BubbleText) ? Visibility.Collapsed : Visibility.Visible;
        _bubbleText.Text = _scene.BubbleText;

        _mouth.Data = _scene.ExpressionKey switch
        {
            "sad" => Geometry.Parse("M 0 10 C 8 1, 22 1, 30 10"),
            "panic" => Geometry.Parse("M 10 2 A 7 9 0 1 1 9.9 2"),
            "sleepy" => Geometry.Parse("M 0 3 C 8 10, 22 10, 30 3"),
            _ => Geometry.Parse("M 0 2 C 8 11, 22 11, 30 2")
        };

        if (_scene.ExpressionKey == "sleepy")
        {
            _leftEye.Height = 4;
            _rightEye.Height = 4;
            Canvas.SetTop(_leftEye, 98);
            Canvas.SetTop(_rightEye, 98);
        }
        else
        {
            _leftEye.Height = _scene.ExpressionKey == "panic" ? 16 : 12;
            _rightEye.Height = _scene.ExpressionKey == "panic" ? 16 : 12;
            Canvas.SetTop(_leftEye, 94);
            Canvas.SetTop(_rightEye, 94);
        }
    }

    public void ReactToMenu()
    {
        _menuPulseTicks = 10;
        _sparklePulseTicks = 8;
        _bubbleText.Text = "选我";
        _speechBubble.Visibility = Visibility.Visible;
    }

    public void ReactToUpdate(string shortText)
    {
        _attentionPulseTicks = 8;
        _sparklePulseTicks = 6;
        _bubbleText.Text = shortText;
        _speechBubble.Visibility = Visibility.Visible;
    }

    private static Color Tint(Color color, double amount)
    {
        var r = (byte)Math.Round(color.R + ((255 - color.R) * amount));
        var g = (byte)Math.Round(color.G + ((255 - color.G) * amount));
        var b = (byte)Math.Round(color.B + ((255 - color.B) * amount));
        return Color.FromArgb(255, r, g, b);
    }
}
