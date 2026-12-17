namespace Lab02_Variant7;

public class AgeForm : Form
{
    TextBox tbYear = new TextBox();
    Label lblAnswer = new Label();

    public AgeForm()
    {
        Text = "Вік";
        ClientSize = new Size(330, 140);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "Рік народження:", AutoSize = true, Left = 15, Top = 20 });
        tbYear.SetBounds(150, 16, 80, 27);
        Controls.Add(tbYear);

        var btn = new Button { Text = "Дізнатись" };
        btn.SetBounds(15, 60, 110, 30);
        btn.Click += (s, e) =>
        {
            if (!int.TryParse(tbYear.Text.Trim(), out int year))
            {
                MessageBox.Show("Треба ввести рік цифрами, наприклад 2004");
                tbYear.Focus();
                return;
            }
            int now = DateTime.Now.Year;
            if (year > now || year < 1900)
            {
                MessageBox.Show("Такий рік не підходить");
                return;
            }
            lblAnswer.Text = "Років: " + Tasks.Age(year, now);
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 100, 300, 25);
        Controls.Add(lblAnswer);
    }
}
