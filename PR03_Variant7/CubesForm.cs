namespace Lab03_Variant7;

public class CubesForm : Form
{
    public CubesForm()
    {
        Text = "Куби";
        ClientSize = new Size(420, 170);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10f);

        Controls.Add(new Label { Text = "Числа з відрізка [1; 9], крок 2", AutoSize = true, Left = 15, Top = 15 });

        var output = new TextBox { Multiline = true, ReadOnly = true };
        output.SetBounds(15, 95, 390, 60);
        Controls.Add(output);

        var btn = new Button { Text = "Показати куби" };
        btn.SetBounds(15, 48, 140, 30);
        btn.Click += (s, e) => output.Text = Tasks.Cubes(1, 9, 2);
        Controls.Add(btn);
    }
}
