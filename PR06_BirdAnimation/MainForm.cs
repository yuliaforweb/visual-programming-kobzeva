namespace Lab06_BirdAnimation;

public class MainForm : Form
{
    // початок руху пташки (базова точка) у глобальних змінних
    private int x = 200, y = 220;
    private int dx = 3, dy = 2;
    private float scale = 1f;
    private int frame = 0;   // лічильник для змаху крила

    private readonly System.Windows.Forms.Timer timer = new() { Interval = 20 };
    private readonly Panel canvas = new();
    private readonly Button btnStart = new() { Text = "Старт" };
    private readonly TrackBar trkSpeed = new();
    private readonly Label lblSpeed = new();
    private readonly CheckBox chkFlap = new() { Text = "Махати крилом", Checked = true };

    public MainForm()
    {
        Text = "Анімація пташки";
        ClientSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;

        var panel = new Panel { Dock = DockStyle.Right, Width = 200, BackColor = Color.FromArgb(238, 240, 244) };
        btnStart.SetBounds(12, 14, 176, 32);
        panel.Controls.Add(btnStart);

        panel.Controls.Add(new Label { Text = "Швидкість:", Location = new Point(12, 66), AutoSize = true });
        trkSpeed.SetBounds(8, 88, 180, 40);
        trkSpeed.Minimum = 1; trkSpeed.Maximum = 10; trkSpeed.Value = 3;
        panel.Controls.Add(trkSpeed);
        lblSpeed.SetBounds(12, 152, 176, 20);
        panel.Controls.Add(lblSpeed);
        chkFlap.SetBounds(12, 182, 176, 24);
        panel.Controls.Add(chkFlap);

        canvas.Dock = DockStyle.Fill;
        canvas.BackColor = Color.FromArgb(214, 226, 240);
        typeof(Panel).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(canvas, true);

        Controls.Add(canvas);
        Controls.Add(panel);

        canvas.Paint += Canvas_Paint;
        timer.Tick += Timer_Tick;
        btnStart.Click += (_, _) => ToggleTimer();
        trkSpeed.ValueChanged += (_, _) => SetSpeed();
        SetSpeed();
    }

    private void ToggleTimer()
    {
        timer.Enabled = !timer.Enabled;
        btnStart.Text = timer.Enabled ? "Стоп" : "Старт";
    }

    private void SetSpeed()
    {
        // напрямок зберігаємо, міняємо тільки величину кроку
        int s = trkSpeed.Value;
        dx = Math.Sign(dx) * s;
        dy = Math.Sign(dy) * Math.Max(1, s * 2 / 3);
        lblSpeed.Text = "Крок: " + s + " px";
    }

    private float Flap()
    {
        return chkFlap.Checked ? (float)Math.Sin(frame * 0.25) : 0f;
    }

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Bird.DrawBird(e.Graphics, x, y, scale, Flap());
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        x += dx;
        y += dy;
        frame++;

        // межі обчислюємо за повною шириною й висотою пташки (з крилом, хвостом, дзьобом, лапками)
        float left = -Bird.Left * scale;
        float right = canvas.Width - Bird.Right * scale;
        float top = -Bird.Top * scale;
        float bottom = canvas.Height - Bird.Bottom * scale;

        if (x < left) { x = (int)left; dx = Math.Abs(dx); }
        if (x > right) { x = (int)right; dx = -Math.Abs(dx); }
        if (y < top) { y = (int)top; dy = Math.Abs(dy); }
        if (y > bottom) { y = (int)bottom; dy = -Math.Abs(dy); }

        canvas.Invalidate();
    }
}
