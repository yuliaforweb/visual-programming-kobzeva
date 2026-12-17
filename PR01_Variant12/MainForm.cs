using System.Globalization;

namespace Lab01_Variant12;

public class MainForm : Form
{
    TextBox tbX = new TextBox();
    TextBox tbY = new TextBox();
    TextBox tbZ = new TextBox();
    Label lblResult = new Label();

    public MainForm()
    {
        Text = "ПР1, варіант 12";
        ClientSize = new Size(520, 315);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10f);

        var formula = new Label();
        formula.Text = "s = 2^(y^x) + (3^x)^y − y·(arctg z − 1/3) / (|x| + 1/(y²+1))";
        formula.SetBounds(15, 12, 490, 24);
        Controls.Add(formula);

        AddRow("x =", tbX, 50);
        AddRow("y =", tbY, 88);
        AddRow("z =", tbZ, 126);

        var btnCalc = new Button { Text = "Обчислити" };
        btnCalc.SetBounds(15, 175, 120, 32);
        btnCalc.Click += BtnCalc_Click;
        Controls.Add(btnCalc);

        var btnExample = new Button { Text = "Дані з умови" };
        btnExample.SetBounds(145, 175, 120, 32);
        btnExample.Click += BtnExample_Click;
        Controls.Add(btnExample);

        // завдання 1: кнопка «Приклад1» з першим повідомленням
        var btnFirst = new Button { Text = "Приклад1" };
        btnFirst.SetBounds(15, 265, 120, 32);
        btnFirst.Click += (s, e) => MessageBox.Show("Моя перша програма!!!");
        Controls.Add(btnFirst);

        var btnExit = new Button { Text = "ВИХІД" };
        btnExit.SetBounds(275, 175, 120, 32);
        btnExit.Click += BtnExit_Click;
        Controls.Add(btnExit);

        lblResult.Text = "s = ";
        lblResult.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        lblResult.SetBounds(15, 230, 490, 30);
        Controls.Add(lblResult);
    }

    void AddRow(string caption, TextBox box, int top)
    {
        var l = new Label { Text = caption, AutoSize = true, Left = 15, Top = top + 4 };
        box.SetBounds(60, top, 180, 27);
        Controls.Add(l);
        Controls.Add(box);
    }

    static bool TryNum(string text, out double value)
    {
        return double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out value);
    }

    void BtnCalc_Click(object? sender, EventArgs e)
    {
        if (!TryNum(tbX.Text, out double x) || !TryNum(tbY.Text, out double y) || !TryNum(tbZ.Text, out double z))
        {
            MessageBox.Show("Одне з чисел введено неправильно", "Помилка");
            return;
        }
        double s = Formula.Calc(x, y, z);
        if (double.IsNaN(s) || double.IsInfinity(s))
        {
            lblResult.Text = "s = не вийшло порахувати";
            return;
        }
        string text = s.ToString("0.#####", CultureInfo.InvariantCulture);
        lblResult.Text = "s = " + text;
        // за завданням результат виводимо в окремому вікні
        string msg = "s = " + text;
        if (Math.Abs(x - 3.251) < 1e-9 && Math.Abs(y - 0.325) < 1e-9 && Math.Abs(z - 0.466e-4) < 1e-12)
            msg += "\nПравильний результат з умови: 4.23655" +
                (Math.Abs(s - 4.23655) < 0.000005 ? " (збігається)" : " (не збігається)");
        MessageBox.Show(msg, "Результат");
    }

    void BtnExample_Click(object? sender, EventArgs e)
    {
        tbX.Text = "3.251";
        tbY.Text = "0.325";
        tbZ.Text = "0.0000466";
        BtnCalc_Click(sender, e);
    }

    void BtnExit_Click(object? sender, EventArgs e)
    {
        var answer = MessageBox.Show("Закрити програму?", "Вихід", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer == DialogResult.Yes)
            Close();
    }
}
