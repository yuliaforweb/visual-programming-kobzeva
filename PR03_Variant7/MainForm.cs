namespace Lab03_Variant7;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "ПР3, варіант 7";
        ClientSize = new Size(320, 210);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10f);

        AddButton("1. Метри в сантиметри", 20, (s, e) => new MetersForm().ShowDialog());
        AddButton("2. Сума парних", 75, (s, e) => new EvenSumForm().ShowDialog());
        AddButton("3. Куби з кроком 2", 130, (s, e) => new CubesForm().ShowDialog());
    }

    void AddButton(string text, int top, EventHandler click)
    {
        var b = new Button { Text = text };
        b.SetBounds(30, top, 260, 42);
        b.Click += click;
        Controls.Add(b);
    }
}
