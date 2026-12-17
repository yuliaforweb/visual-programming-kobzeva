using System.Globalization;

namespace Lab03_Variant7;

public class MetersForm : Form
{
    TextBox tbMeters = new TextBox();
    Label lblAnswer = new Label();

    public MetersForm()
    {
        Text = "Метри в сантиметри";
        ClientSize = new Size(340, 140);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "Метрів:", AutoSize = true, Left = 15, Top = 20 });
        tbMeters.SetBounds(80, 16, 110, 27);
        Controls.Add(tbMeters);

        var btn = new Button { Text = "У сантиметри" };
        btn.SetBounds(15, 60, 130, 30);
        btn.Click += (s, e) =>
        {
            string t = tbMeters.Text.Trim();
            if (t == "")
            {
                MessageBox.Show("Ви нічого не ввели. Впишіть кількість метрів.");
                tbMeters.Focus();
                return;
            }
            if (!double.TryParse(t.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double m))
            {
                MessageBox.Show("Це не схоже на число");
                tbMeters.Focus();
                return;
            }
            lblAnswer.Text = t + " м = " + Tasks.MetersToCm(m).ToString(CultureInfo.InvariantCulture) + " см";
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 100, 310, 25);
        Controls.Add(lblAnswer);
    }
}
