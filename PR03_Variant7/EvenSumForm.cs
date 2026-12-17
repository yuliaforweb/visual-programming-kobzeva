namespace Lab03_Variant7;

public class EvenSumForm : Form
{
    TextBox tbA = new TextBox();
    TextBox tbB = new TextBox();
    Label lblAnswer = new Label();

    public EvenSumForm()
    {
        Text = "Сума парних";
        ClientSize = new Size(330, 170);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "A =", AutoSize = true, Left = 15, Top = 20 });
        tbA.SetBounds(50, 16, 80, 27);
        Controls.Add(tbA);
        Controls.Add(new Label { Text = "B =", AutoSize = true, Left = 150, Top = 20 });
        tbB.SetBounds(185, 16, 80, 27);
        Controls.Add(tbB);

        var btn = new Button { Text = "Скласти" };
        btn.SetBounds(15, 60, 100, 30);
        btn.Click += (s, e) =>
        {
            if (!int.TryParse(tbA.Text.Trim(), out int a) || !int.TryParse(tbB.Text.Trim(), out int b))
            {
                MessageBox.Show("A і B мають бути цілими числами");
                return;
            }
            lblAnswer.Text = "Сума парних від " + a + " до " + b + ": " + Tasks.SumEven(a, b);
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 105, 300, 50);
        Controls.Add(lblAnswer);
    }
}
