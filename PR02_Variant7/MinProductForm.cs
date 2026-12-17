using System.Globalization;

namespace Lab02_Variant7;

public class MinProductForm : Form
{
    TextBox[] boxes = { new TextBox(), new TextBox(), new TextBox() };
    Label lblAnswer = new Label();

    public MinProductForm()
    {
        Text = "Добуток двох менших";
        ClientSize = new Size(340, 190);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        string[] names = { "a", "b", "c" };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = names[i] + " =", AutoSize = true, Left = 15, Top = 18 + i * 34 });
            boxes[i].SetBounds(55, 14 + i * 34, 120, 27);
            Controls.Add(boxes[i]);
        }

        var btn = new Button { Text = "Порахувати" };
        btn.SetBounds(200, 14, 120, 30);
        btn.Click += BtnClick;
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 125, 310, 50);
        Controls.Add(lblAnswer);
    }

    void BtnClick(object? sender, EventArgs e)
    {
        double[] v = new double[3];
        for (int i = 0; i < 3; i++)
        {
            string t = boxes[i].Text.Trim().Replace(',', '.');
            if (!double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]))
            {
                MessageBox.Show("Поле " + (i + 1) + " — не число");
                boxes[i].Focus();
                return;
            }
        }
        if (v[0] == v[1] || v[0] == v[2] || v[1] == v[2])
        {
            MessageBox.Show("Числа мають бути різні");
            return;
        }
        double p = Tasks.ProductOfTwoSmallest(v[0], v[1], v[2]);
        lblAnswer.Text = "Добуток двох менших: " + p.ToString(CultureInfo.InvariantCulture);
    }
}
