using System.Data;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab08_Variant27;

public class MainForm : Form
{
    private readonly MenuStrip menu = new();
    private readonly ToolStrip tools = new();
    private readonly ContextMenuStrip gridMenu = new();
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Готово" };

    private readonly TextBox txtX = new() { Width = 200 };
    private readonly TextBox txtA = new() { Width = 300 };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly Chart chart = new() { Dock = DockStyle.Fill };
    private readonly ToolStripComboBox cmbType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly ToolStripMenuItem miByX = new("Лінія для кожного x") { Checked = true };
    private readonly ToolStripMenuItem miByA = new("Лінія для кожного a");

    private DataTable table = new();
    private string? currentFile;

    // назви типів діаграм і відповідні типи Chart
    private static readonly (string Name, SeriesChartType Type)[] Types =
    {
        ("Лінія", SeriesChartType.Line),
        ("Крива", SeriesChartType.Spline),
        ("Точки", SeriesChartType.Point),
        ("Стовпці", SeriesChartType.Column),
        ("Область", SeriesChartType.Area),
        ("Східці", SeriesChartType.StepLine),
    };

    public MainForm()
    {
        Text = "Таблиця yij, XML та діаграма (варіант 27)";
        ClientSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        BuildMenu();
        BuildTools();
        BuildContextMenu();

        // верхня панель з вхідними даними
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6, 6, 0, 0) };
        top.Controls.Add(new Label { Text = "x:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
        top.Controls.Add(txtX);
        top.Controls.Add(new Label { Text = "a:", AutoSize = true, Margin = new Padding(12, 6, 0, 0) });
        top.Controls.Add(txtA);
        top.Controls.Add(new Label { Text = "(через « ; »)", AutoSize = true, ForeColor = Color.Gray, Margin = new Padding(8, 6, 0, 0) });

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(grid);
        split.Panel2.Controls.Add(chart);
        split.SplitterDistance = 170;

        status.Items.Add(lblStatus);

        // порядок додавання важливий: спочатку те, що притискається до країв
        Controls.Add(split);
        Controls.Add(top);
        Controls.Add(tools);
        Controls.Add(menu);
        Controls.Add(status);
        MainMenuStrip = menu;

        grid.ContextMenuStrip = gridMenu;
        grid.DefaultCellStyle.Format = "0.0000";
        grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        foreach (var t in Types) cmbType.Items.Add(t.Name);
        cmbType.SelectedIndex = 1;
        cmbType.SelectedIndexChanged += (_, _) => ApplyChartType();

        txtX.Text = string.Join("; ", Formula.DefaultX.Select(Fmt));
        txtA.Text = string.Join("; ", Formula.DefaultA.Select(Fmt));

        Shown += (_, _) => { split.SplitterDistance = 130; Calculate(); };
    }

    private static string Fmt(double v)
    {
        return v.ToString(CultureInfo.InvariantCulture);
    }

    private static ToolStripMenuItem Item(string text, EventHandler click, Keys keys)
    {
        return new ToolStripMenuItem(text, null, click) { ShortcutKeys = keys };
    }

    private void BuildMenu()
    {
        var file = new ToolStripMenuItem("Файл");
        file.DropDownItems.Add("Розрахувати", null, (_, _) => Calculate());
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(Item("Відкрити XML...", (_, _) => OpenXml(), Keys.Control | Keys.O));
        file.DropDownItems.Add(Item("Зберегти XML...", (_, _) => SaveXml(), Keys.Control | Keys.S));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add("Вихід", null, (_, _) => Close());

        var chartMenu = new ToolStripMenuItem("Діаграма");
        chartMenu.DropDownItems.Add(Item("Побудувати", (_, _) => BuildChart(), Keys.F5));
        chartMenu.DropDownItems.Add(new ToolStripSeparator());
        miByX.Click += (_, _) => { miByX.Checked = true; miByA.Checked = false; BuildChart(); };
        miByA.Click += (_, _) => { miByA.Checked = true; miByX.Checked = false; BuildChart(); };
        chartMenu.DropDownItems.Add(miByX);
        chartMenu.DropDownItems.Add(miByA);
        chartMenu.DropDownItems.Add(new ToolStripSeparator());
        chartMenu.DropDownItems.Add("Зберегти як PNG...", null, (_, _) => SavePng());

        var help = new ToolStripMenuItem("Довідка");
        help.DropDownItems.Add("Про програму", null, (_, _) =>
            MessageBox.Show("Практична робота 8, варіант 27.\r\n\r\nyij = zi·cos²(aj) + ∛(zi³ + aj·zi),\r\nzi = cos(xi + 1)",
                "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information));

        menu.Items.AddRange(new ToolStripItem[] { file, chartMenu, help });
    }

    private void BuildTools()
    {
        tools.Items.Add(new ToolStripButton("Розрахувати", null, (_, _) => Calculate()));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(new ToolStripButton("Відкрити", null, (_, _) => OpenXml()));
        tools.Items.Add(new ToolStripButton("Зберегти", null, (_, _) => SaveXml()));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(new ToolStripLabel("Тип діаграми:"));
        tools.Items.Add(cmbType);
        tools.Items.Add(new ToolStripButton("Побудувати", null, (_, _) => BuildChart()));
    }

    private void BuildContextMenu()
    {
        gridMenu.Items.Add("Копіювати клітинку", null, (_, _) =>
        {
            if (grid.CurrentCell?.Value != null) Clipboard.SetText(grid.CurrentCell.FormattedValue?.ToString() ?? "");
        });
        gridMenu.Items.Add("Копіювати всю таблицю", null, (_, _) => CopyTable());
        gridMenu.Items.Add(new ToolStripSeparator());
        gridMenu.Items.Add("Побудувати діаграму", null, (_, _) => BuildChart());
    }

    // розбір рядка з числами через « ; »
    private static double[] ParseList(string s, string what)
    {
        var res = new List<double>();
        foreach (var part in s.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!double.TryParse(part.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                throw new FormatException($"«{part}» не схоже на число ({what})");
            res.Add(v);
        }
        if (res.Count == 0) throw new FormatException($"Не введено жодного значення ({what})");
        return res.ToArray();
    }

    private void Calculate()
    {
        try
        {
            double[] xs = ParseList(txtX.Text, "x");
            double[] arr = ParseList(txtA.Text, "a");
            table = Formula.BuildTable(xs, arr);
            ShowTable();
            BuildChart();
            lblStatus.Text = $"Пораховано: {xs.Length} x {arr.Length} = {xs.Length * arr.Length} значень";
        }
        catch (FormatException ex)
        {
            MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // заголовки показуємо у вигляді "a = 1.1"
    private void ShowTable()
    {
        grid.DataSource = null;
        grid.DataSource = table;
        foreach (DataGridViewColumn c in grid.Columns)
        {
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (c.Index == 0) c.HeaderText = "x \\ a";
            else if (Formula.TryColValue(c.DataPropertyName, out double a)) c.HeaderText = "a = " + Fmt(a);
        }
        grid.Columns[0].DefaultCellStyle.Format = "0.0";
        grid.Columns[0].DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
    }

    private void BuildChart()
    {
        chart.Series.Clear();
        chart.Titles.Clear();
        chart.ChartAreas.Clear();
        chart.Legends.Clear();
        if (table.Rows.Count == 0 || table.Columns.Count < 2) return;

        var area = new ChartArea("main");
        area.AxisX.MajorGrid.LineColor = Color.Gainsboro;
        area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
        area.AxisY.LabelStyle.Format = "0.0";
        chart.ChartAreas.Add(area);
        chart.Legends.Add(new Legend("leg") { Docking = Docking.Right });
        var type = Types[Math.Max(cmbType.SelectedIndex, 0)].Type;

        if (miByX.Checked)
        {
            // на осі X значення a, окрема лінія для кожного x
            area.AxisX.Title = "a";
            area.AxisY.Title = "y";
            chart.Titles.Add("Залежність y від a при різних x");
            foreach (DataRow r in table.Rows)
            {
                var s = new Series("x = " + Fmt((double)r[0])) { ChartType = type, BorderWidth = 2, MarkerStyle = MarkerStyle.Circle, MarkerSize = 7 };
                for (int j = 1; j < table.Columns.Count; j++)
                {
                    Formula.TryColValue(table.Columns[j].ColumnName, out double a);
                    s.Points.AddXY(a, (double)r[j]);
                }
                chart.Series.Add(s);
            }
        }
        else
        {
            // навпаки: на осі X значення x, лінія для кожного a
            area.AxisX.Title = "x";
            area.AxisY.Title = "y";
            chart.Titles.Add("Залежність y від x при різних a");
            for (int j = 1; j < table.Columns.Count; j++)
            {
                Formula.TryColValue(table.Columns[j].ColumnName, out double a);
                var s = new Series("a = " + Fmt(a)) { ChartType = type, BorderWidth = 2, MarkerStyle = MarkerStyle.Circle, MarkerSize = 7 };
                foreach (DataRow r in table.Rows)
                    s.Points.AddXY((double)r[0], (double)r[j]);
                chart.Series.Add(s);
            }
        }
        ApplyChartType();
    }

    private void ApplyChartType()
    {
        if (chart.Series.Count == 0) return;
        var type = Types[Math.Max(cmbType.SelectedIndex, 0)].Type;
        foreach (var s in chart.Series)
        {
            s.ChartType = type;
            // для стовпців і областей маркери не потрібні
            s.MarkerStyle = type == SeriesChartType.Column || type == SeriesChartType.Area ? MarkerStyle.None : MarkerStyle.Circle;
        }
    }

    private void SaveXml()
    {
        if (table.Rows.Count == 0)
        {
            MessageBox.Show("Таблиця порожня, спочатку розрахуйте.", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new SaveFileDialog { Filter = "XML файли (*.xml)|*.xml", FileName = "table27.xml" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            table.WriteXml(dlg.FileName, XmlWriteMode.WriteSchema);
            currentFile = dlg.FileName;
            Text = "Таблиця yij, XML та діаграма (варіант 27) - " + Path.GetFileName(currentFile);
            lblStatus.Text = "Збережено: " + dlg.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося зберегти файл:\r\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenXml()
    {
        using var dlg = new OpenFileDialog { Filter = "XML файли (*.xml)|*.xml" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var t = new DataTable();
            t.ReadXml(dlg.FileName);
            // перевіряємо, що файл схожий на нашу таблицю
            if (t.Columns.Count < 2 || t.Columns[0].ColumnName != "x" || !Formula.TryColValue(t.Columns[1].ColumnName, out _))
                throw new InvalidDataException("це не таблиця з цієї програми (немає стовпців x та a_...)");
            table = t;
            currentFile = dlg.FileName;
            Text = "Таблиця yij, XML та діаграма (варіант 27) - " + Path.GetFileName(currentFile);
            // вхідні списки теж оновлюємо, щоб збігалися з таблицею
            txtX.Text = string.Join("; ", table.Rows.Cast<DataRow>().Select(r => Fmt((double)r[0])));
            txtA.Text = string.Join("; ", table.Columns.Cast<DataColumn>().Skip(1).Select(c => { Formula.TryColValue(c.ColumnName, out double a); return Fmt(a); }));
            ShowTable();
            BuildChart();
            lblStatus.Text = "Відкрито: " + dlg.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося відкрити файл:\r\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CopyTable()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(string.Join("\t", grid.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText)));
        foreach (DataGridViewRow r in grid.Rows)
            sb.AppendLine(string.Join("\t", r.Cells.Cast<DataGridViewCell>().Select(c => c.FormattedValue)));
        Clipboard.SetText(sb.ToString());
        lblStatus.Text = "Таблицю скопійовано";
    }

    private void SavePng()
    {
        using var dlg = new SaveFileDialog { Filter = "PNG (*.png)|*.png", FileName = "chart27.png" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        chart.SaveImage(dlg.FileName, ChartImageFormat.Png);
        lblStatus.Text = "Діаграму збережено: " + dlg.FileName;
    }
}
