namespace Lab02_Variant7;

public class ThreeNumbersForm : Form
{
    TextBox[] tb = { new TextBox(), new TextBox(), new TextBox() };
    Label lblAnswer = new Label();

    public ThreeNumbersForm()
    {
        Text = "Три числа";
        ClientSize = new Size(330, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        string[] names = { "a:", "b:", "c:" };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = names[i], AutoSize = true, Left = 15, Top = 20 + i * 35 });
            tb[i].SetBounds(45, 16 + i * 35, 100, 27);
            Controls.Add(tb[i]);
        }

        var btn = new Button { Text = "Визначити" };
        btn.SetBounds(15, 125, 110, 30);
        btn.Click += (s, e) =>
        {
            double[] v = new double[3];
            for (int i = 0; i < 3; i++)
            {
                if (!Tasks.TryNum(tb[i].Text, out v[i]))
                {
                    MessageBox.Show("Поле " + names[i].TrimEnd(':') + " не є числом");
                    tb[i].Focus();
                    return;
                }
            }
            if (v[0] == v[1] || v[1] == v[2] || v[0] == v[2])
            {
                MessageBox.Show("Числа мають бути різними");
                return;
            }
            Tasks.Sort3(v[0], v[1], v[2], out double max, out double mid, out double min);
            lblAnswer.Text = "Найбільше: " + max + "\nСереднє: " + mid + "\nНайменше: " + min;
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 165, 300, 75);
        Controls.Add(lblAnswer);
    }
}
