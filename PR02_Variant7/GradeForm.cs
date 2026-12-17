namespace Lab02_Variant7;

public class GradeForm : Form
{
    TextBox tbGrade = new TextBox();
    Label lblAnswer = new Label();

    public GradeForm()
    {
        Text = "Оцінка";
        ClientSize = new Size(330, 140);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "Оцінка (2–5):", AutoSize = true, Left = 15, Top = 20 });
        tbGrade.SetBounds(130, 16, 60, 27);
        Controls.Add(tbGrade);

        var btn = new Button { Text = "Показати" };
        btn.SetBounds(15, 60, 110, 30);
        btn.Click += (s, e) =>
        {
            if (!int.TryParse(tbGrade.Text.Trim(), out int g))
            {
                MessageBox.Show("Потрібне ціле число");
                tbGrade.Focus();
                return;
            }
            lblAnswer.Text = Tasks.GradeText(g);
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 100, 300, 25);
        Controls.Add(lblAnswer);
    }
}
