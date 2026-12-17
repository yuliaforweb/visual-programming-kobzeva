namespace Lab02_Variant7;

public class TriangleForm : Form
{
    TextBox[] tb = { new TextBox(), new TextBox(), new TextBox() };
    Label lblAnswer = new Label();

    public TriangleForm()
    {
        Text = "Вид трикутника";
        ClientSize = new Size(330, 220);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        string[] names = { "Сторона a:", "Сторона b:", "Сторона c:" };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = names[i], AutoSize = true, Left = 15, Top = 20 + i * 35 });
            tb[i].SetBounds(120, 16 + i * 35, 100, 27);
            Controls.Add(tb[i]);
        }

        var btn = new Button { Text = "Визначити" };
        btn.SetBounds(15, 125, 110, 30);
        btn.Click += (s, e) =>
        {
            double[] v = new double[3];
            for (int i = 0; i < 3; i++)
            {
                if (!Tasks.TryNum(tb[i].Text, out v[i]) || v[i] <= 0)
                {
                    MessageBox.Show("Сторона має бути додатним числом");
                    tb[i].Focus();
                    return;
                }
            }
            if (!Tasks.TriangleExists(v[0], v[1], v[2]))
                lblAnswer.Text = "Такого трикутника не існує";
            else
                lblAnswer.Text = "Трикутник " + Tasks.TriangleType(v[0], v[1], v[2]);
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 170, 300, 30);
        Controls.Add(lblAnswer);
    }
}
