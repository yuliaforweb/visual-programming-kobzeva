namespace Lab02_Variant7;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "ПР2, варіант 7";
        ClientSize = new Size(360, 440);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10f);

        AddButton("1. Скільки мені років", 20, (s, e) => new AgeForm().ShowDialog());
        AddButton("2. Два менших числа", 75, (s, e) => new MinProductForm().ShowDialog());
        AddButton("3. Оцінка словами", 130, (s, e) => new GradeForm().ShowDialog());
        AddButton("4. Точка в області", 185, (s, e) => new AreaForm().ShowDialog());
        AddButton("5. Найбільше, середнє, найменше", 240, (s, e) => new ThreeNumbersForm().ShowDialog());
        AddButton("6. Хто старший", 295, (s, e) => new OlderForm().ShowDialog());
        AddButton("7. Вид трикутника", 350, (s, e) => new TriangleForm().ShowDialog());
    }

    void AddButton(string text, int top, EventHandler click)
    {
        var b = new Button { Text = text };
        b.SetBounds(30, top, 300, 42);
        b.Click += click;
        Controls.Add(b);
    }
}
