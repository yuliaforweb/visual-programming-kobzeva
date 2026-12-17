namespace Lab02_Variant7;

public class AreaForm : Form
{
    TextBox tbX = new TextBox();
    TextBox tbY = new TextBox();
    RadioButton rb1 = new RadioButton();
    RadioButton rb2 = new RadioButton();
    Label lblAnswer = new Label();

    public AreaForm()
    {
        Text = "Точка в області";
        ClientSize = new Size(430, 230);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        rb1.Text = "Рисунок 1: квадрат без круга";
        rb1.AutoSize = true;
        rb1.Location = new Point(15, 15);
        rb1.Checked = true;
        rb2.Text = "Рисунок 2: квадрат і трикутник";
        rb2.AutoSize = true;
        rb2.Location = new Point(15, 42);
        Controls.Add(rb1);
        Controls.Add(rb2);

        Controls.Add(new Label { Text = "x:", AutoSize = true, Left = 15, Top = 85 });
        tbX.SetBounds(40, 82, 70, 27);
        Controls.Add(tbX);
        Controls.Add(new Label { Text = "y:", AutoSize = true, Left = 130, Top = 85 });
        tbY.SetBounds(155, 82, 70, 27);
        Controls.Add(tbY);

        var btn = new Button { Text = "Перевірити" };
        btn.SetBounds(15, 130, 120, 32);
        btn.Click += Check;
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 175, 400, 40);
        Controls.Add(lblAnswer);
    }

    void Check(object? sender, EventArgs e)
    {
        if (!Tasks.TryNum(tbX.Text, out double x) || !Tasks.TryNum(tbY.Text, out double y))
        {
            MessageBox.Show("x і y мають бути числами");
            return;
        }
        bool inside = rb1.Checked ? Tasks.InArea1(x, y) : Tasks.InArea2(x, y);
        lblAnswer.Text = inside ? "Точка потрапляє в зафарбовану область" : "Точка не потрапляє в область";
    }
}
