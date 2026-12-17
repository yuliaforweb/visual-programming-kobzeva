namespace Lab02_Variant7;

public class OlderForm : Form
{
    DateTimePicker dt1 = new DateTimePicker();
    DateTimePicker dt2 = new DateTimePicker();
    Label lblAnswer = new Label();

    public OlderForm()
    {
        Text = "Хто старший";
        ClientSize = new Size(360, 200);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "Перша людина:", AutoSize = true, Left = 15, Top = 20 });
        dt1.SetBounds(150, 16, 190, 27);
        dt1.Format = DateTimePickerFormat.Short;
        dt1.MaxDate = DateTime.Today;
        Controls.Add(dt1);

        Controls.Add(new Label { Text = "Друга людина:", AutoSize = true, Left = 15, Top = 60 });
        dt2.SetBounds(150, 56, 190, 27);
        dt2.Format = DateTimePickerFormat.Short;
        dt2.MaxDate = DateTime.Today;
        Controls.Add(dt2);

        var btn = new Button { Text = "Порівняти" };
        btn.SetBounds(15, 105, 110, 30);
        btn.Click += (s, e) =>
        {
            int r = Tasks.Older(dt1.Value.Date, dt2.Value.Date);
            if (r == 1) lblAnswer.Text = "Старша перша людина";
            else if (r == 2) lblAnswer.Text = "Старша друга людина";
            else lblAnswer.Text = "Вони народились в один день";
        };
        Controls.Add(btn);

        lblAnswer.SetBounds(15, 150, 330, 30);
        Controls.Add(lblAnswer);
    }
}
