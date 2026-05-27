using DesktopPet.Core.Enums;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Forms;

internal sealed class MiniGameForm : Form
{
    private readonly Label _titleLabel;
    private readonly Label _scoreLabel;
    private readonly Label _hintLabel;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly List<Rectangle> _snacks = [];
    private readonly Random _random = new();
    private int _score;
    private int _ticksRemaining;

    public MiniGameForm(MiniGameType gameType)
    {
        GameType = gameType;

        DoubleBuffered = true;
        KeyPreview = true;
        Width = 620;
        Height = 520;
        MinimumSize = new Size(620, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Text = $"小游戏 / {GetTitle(gameType)}";
        BackColor = AppTheme.PageBottom;

        _titleLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.CreateTitleFont(18f, FontStyle.Bold),
            ForeColor = AppTheme.Ink,
            Text = GetTitle(gameType)
        };

        _scoreLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.CreateDisplayFont(16f),
            ForeColor = AppTheme.AccentTeal,
            Text = "得分：0"
        };

        _hintLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.CreateBodyFont(8.8f),
            ForeColor = AppTheme.MutedInk,
            Text = "在时间结束前尽量点中更多掉落零食。"
        };

        Controls.Add(_hintLabel);
        Controls.Add(_scoreLabel);
        Controls.Add(_titleLabel);

        _timer = new System.Windows.Forms.Timer { Interval = 120 };
        _timer.Tick += (_, _) => UpdateGame();

        Shown += (_, _) =>
        {
            _ticksRemaining = 180;
            _timer.Start();
            Focus();
        };

        MouseDown += OnGameMouseDown;
    }

    public MiniGameType GameType { get; }

    public int FinalScore { get; private set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.Clear(AppTheme.PageBottom);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var fieldBrush = new SolidBrush(Color.FromArgb(245, AppTheme.Card));
        using var borderPen = new Pen(AppTheme.CardBorder, 1.2f);
        var field = new Rectangle(40, 110, ClientSize.Width - 80, ClientSize.Height - 160);
        using var fieldPath = AppTheme.CreateRoundedPath(field, 28);
        e.Graphics.FillPath(fieldBrush, fieldPath);
        e.Graphics.DrawPath(borderPen, fieldPath);

        using var scoreBrush = new SolidBrush(AppTheme.AccentCoral);
        foreach (var snack in _snacks)
        {
            e.Graphics.FillEllipse(scoreBrush, snack);
            e.Graphics.FillEllipse(Brushes.White, snack.X + 10, snack.Y + 8, 6, 6);
        }

        var timeText = $"剩余：{Math.Max(0, _ticksRemaining / 8)}秒";
        TextRenderer.DrawText(e.Graphics, timeText, AppTheme.CreateBodyFont(10f, FontStyle.Bold), new Rectangle(field.Right - 120, 80, 110, 24), AppTheme.Ink);
    }

    private void OnGameMouseDown(object? sender, MouseEventArgs e)
    {
        for (var index = _snacks.Count - 1; index >= 0; index--)
        {
            if (!_snacks[index].Contains(e.Location))
            {
                continue;
            }

            _snacks.RemoveAt(index);
            _score += 10;
            _scoreLabel.Text = $"得分：{_score}";
            Invalidate();
            return;
        }
    }

    private void UpdateGame()
    {
        _ticksRemaining--;

        if (_random.NextDouble() < 0.45d)
        {
            var x = 60 + _random.Next(Math.Max(40, ClientSize.Width - 140));
            _snacks.Add(new Rectangle(x, 118, 28, 28));
        }

        for (var index = 0; index < _snacks.Count; index++)
        {
            var snack = _snacks[index];
            snack.Y += 8;
            _snacks[index] = snack;
        }

        _snacks.RemoveAll(x => x.Y > ClientSize.Height - 50);
        Invalidate();

        if (_ticksRemaining > 0)
        {
            return;
        }

        _timer.Stop();
        FinalScore = _score;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static string GetTitle(MiniGameType gameType)
    {
        return gameType switch
        {
            MiniGameType.SnackCatch => "接零食",
            MiniGameType.RhythmTap => "节奏点点",
            _ => "记忆翻翻"
        };
    }
}
