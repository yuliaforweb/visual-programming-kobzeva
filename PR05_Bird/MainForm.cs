namespace Lab05_Bird;

public class MainForm : Form
{
    private int x0 = 250, y0 = 250;
    private float scale = 1f;
    private readonly Panel canvas = new();
    private readonly NumericUpDown numX = new();
    private readonly NumericUpDown numY = new();
    private readonly TrackBar trkScale = new();

    public MainForm()
    {
        Text = "Пташка: метод базової точки";
        ClientSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;

        var panel = new Panel { Dock = DockStyle.Right, Width = 200, BackColor = Color.FromArgb(238, 240, 244) };
        panel.Controls.Add(new Label { Text = "Базова точка", Location = new Point(12, 14), AutoSize = true });
        panel.Controls.Add(new Label { Text = "x0:", Location = new Point(12, 46), AutoSize = true });
        panel.Controls.Add(new Label { Text = "y0:", Location = new Point(12, 80), AutoSize = true });
        numX.SetBounds(50, 42, 80, 26);
        numY.SetBounds(50, 76, 80, 26);
        numX.Minimum = 0; numX.Maximum = 2000; numX.Value = x0;
        numY.Minimum = 0; numY.Maximum = 2000; numY.Value = y0;
        panel.Controls.Add(numX);
        panel.Controls.Add(numY);

        panel.Controls.Add(new Label { Text = "Масштаб:", Location = new Point(12, 126), AutoSize = true });
        trkScale.SetBounds(8, 148, 180, 40);
        trkScale.Minimum = 5; trkScale.Maximum = 25; trkScale.Value = 10;
        panel.Controls.Add(trkScale);

        panel.Controls.Add(new Label
        {
            Text = "Базову точку можна задати числами або клікнути мишкою по полю.",
            Location = new Point(12, 210), Size = new Size(176, 90)
        });

        canvas.Dock = DockStyle.Fill;
        canvas.BackColor = Color.FromArgb(214, 226, 240);
        typeof(Panel).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(canvas, true);

        Controls.Add(canvas);
        Controls.Add(panel);

        canvas.Paint += Canvas_Paint;
        canvas.MouseDown += Canvas_MouseDown;
        numX.ValueChanged += (_, _) => UpdateBird();
        numY.ValueChanged += (_, _) => UpdateBird();
        trkScale.ValueChanged += (_, _) => UpdateBird();
    }

    private void UpdateBird()
    {
        x0 = (int)numX.Value;
        y0 = (int)numY.Value;
        scale = trkScale.Value / 10f;
        canvas.Invalidate();
    }

    private void Canvas_MouseDown(object? sender, MouseEventArgs e)
    {
        // клік переносить базову точку в це місце
        numX.Value = Math.Clamp(e.X, (int)numX.Minimum, (int)numX.Maximum);
        numY.Value = Math.Clamp(e.Y, (int)numY.Minimum, (int)numY.Maximum);
    }

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Bird.DrawBird(g, x0, y0, scale);

        // позначка базової точки
        g.FillEllipse(Brushes.Blue, x0 - 4, y0 - 4, 8, 8);
        g.DrawString($"({x0}; {y0})", Font, Brushes.Blue, x0 - 30 * scale, y0 + (Bird.Bottom + 6) * scale);
    }
}
