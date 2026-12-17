using System.Data;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab12_Mdb;

public class MainForm : Form
{
    readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    readonly TabPage pageDb = new("База даних");
    readonly TabPage pageChart = new("Діаграма");
    readonly DataGridView grid = new() { Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    readonly Label status = new() { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleLeft };

    // вибірки
    readonly ComboBox cbCat = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly NumericUpDown nudPrice = new() { Width = 70, Maximum = 10000, DecimalPlaces = 2, Value = 40 };
    readonly TextBox tbSearch = new() { Width = 110 };
    readonly NumericUpDown nudQty = new() { Width = 60, Maximum = 100000, Value = 50 };

    // новий запис
    readonly TextBox tbName = new() { Width = 120 }, tbCat = new() { Width = 80 }, tbCountry = new() { Width = 80 };
    readonly NumericUpDown nudNewQty = new() { Width = 60, Maximum = 100000 };
    readonly NumericUpDown nudNewDays = new() { Width = 60, Maximum = 5000 };
    readonly NumericUpDown nudNewPrice = new() { Width = 70, Maximum = 100000, DecimalPlaces = 2 };
    readonly NumericUpDown nudNewKg = new() { Width = 60, Maximum = 1000, DecimalPlaces = 3 };

    // діаграма
    readonly Chart chart = new() { Dock = DockStyle.Fill };
    readonly ComboBox cbMetric = new() { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

    bool editable; // чи можна правити поточну вибірку (є поле Код)

    public MainForm()
    {
        Text = "ПР12. Склад: база даних і діаграма";
        ClientSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;

        try { Db.Create(); }
        catch (Exception ex) { MessageBox.Show("Не вдалося створити базу: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        BuildDbPage();
        BuildChartPage();
        tabs.TabPages.Add(pageDb);
        tabs.TabPages.Add(pageChart);
        Controls.Add(tabs);

        tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedTab == pageChart) DrawChart(); };
        grid.CellEndEdit += SaveEdit;
        grid.DataError += (s, e) => { MessageBox.Show("Некоректне значення в клітинці", "Редагування"); e.ThrowException = false; };

        LoadCategories();
        ShowAll(null, EventArgs.Empty);
    }

    static Button Btn(string text, int w, EventHandler h)
    {
        var b = new Button { Text = text, Width = w, Height = 26, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(w, 26) };
        b.Click += h;
        return b;
    }

    static Label Lbl(string t) => new() { Text = t, AutoSize = true, Margin = new Padding(6, 7, 2, 0) };

    void BuildDbPage()
    {
        var sel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
        sel.Controls.AddRange(new Control[]
        {
            Btn("Усі записи", 90, ShowAll),
            Lbl("Категорія:"), cbCat, Lbl("ціна більша за"), nudPrice, Btn("Відбір", 70, Filter),
            Lbl("Назва містить:"), tbSearch, Btn("Пошук", 70, Search),
            Btn("Підсумки по категоріях", 170, Totals),
            Btn("Топ-5 найдорожчих", 130, Top5),
            Lbl("Видалити, де кількість менша за"), nudQty, Btn("Видалити", 80, DeleteByQty),
        });

        var add = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
        add.Controls.AddRange(new Control[]
        {
            Lbl("Новий запис. Назва:"), tbName, Lbl("Категорія:"), tbCat, Lbl("Країна:"), tbCountry,
            Lbl("К-сть:"), nudNewQty, Lbl("Термін, днів:"), nudNewDays, Lbl("Ціна:"), nudNewPrice,
            Lbl("Вага, кг:"), nudNewKg, Btn("Додати", 70, AddRow),
        });
        add.SetFlowBreak(add.Controls[9], true);

        pageDb.Controls.Add(grid);
        pageDb.Controls.Add(status);
        pageDb.Controls.Add(add);
        pageDb.Controls.Add(sel);
    }

    void BuildChartPage()
    {
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36 };
        cbMetric.Items.AddRange(new object[] { "Сума кількості", "Середня ціна", "Кількість позицій" });
        cbMetric.SelectedIndex = 0;
        cbMetric.SelectedIndexChanged += (s, e) => DrawChart();
        top.Controls.Add(Lbl("Показник:"));
        top.Controls.Add(cbMetric);
        top.Controls.Add(Btn("Оновити", 80, (s, e) => DrawChart()));

        chart.ChartAreas.Add(new ChartArea("main"));
        chart.Legends.Add(new Legend("leg"));
        pageChart.Controls.Add(chart);
        pageChart.Controls.Add(top);
    }

    void LoadCategories()
    {
        cbCat.Items.Clear();
        foreach (DataRow r in Db.Select("SELECT DISTINCT [Категорія] FROM [Товари] ORDER BY [Категорія]").Rows)
            cbCat.Items.Add(r[0]);
        if (cbCat.Items.Count > 0) cbCat.SelectedIndex = 0;
    }

    void Show(DataTable dt, bool canEdit, string msg)
    {
        editable = false;
        grid.DataSource = null;
        grid.Columns.Clear();
        grid.DataSource = dt;
        grid.ReadOnly = !canEdit;
        if (grid.Columns.Contains("Код")) grid.Columns["Код"]!.ReadOnly = true;
        editable = canEdit;
        status.Text = msg + ". Записів: " + dt.Rows.Count;
    }

    void ShowAll(object? s, EventArgs e) =>
        Show(Db.Select("SELECT * FROM [Товари] ORDER BY [Код]"), true, "Усі записи");

    // вибірка 1: за умовою
    void Filter(object? s, EventArgs e)
    {
        if (cbCat.SelectedItem == null) return;
        var dt = Db.Select("SELECT * FROM [Товари] WHERE [Категорія]=? AND [Ціна]>? ORDER BY [Ціна] DESC",
            cbCat.SelectedItem.ToString()!, (double)nudPrice.Value);
        Show(dt, true, $"Відбір: {cbCat.SelectedItem}, ціна > {nudPrice.Value}");
    }

    // вибірка 2: пошук за фрагментом назви
    void Search(object? s, EventArgs e)
    {
        var dt = Db.Select("SELECT * FROM [Товари] WHERE [Назва] LIKE ? ORDER BY [Назва]", "%" + tbSearch.Text.Trim() + "%");
        Show(dt, true, "Пошук за назвою");
    }

    // вибірка 3: групування
    void Totals(object? s, EventArgs e)
    {
        var dt = Db.Select("SELECT [Категорія], COUNT(*) AS [Позицій], SUM([Кількість]) AS [Сума_кількості], " +
            "AVG([Ціна]) AS [Середня_ціна], MAX([Ціна]) AS [Макс_ціна] FROM [Товари] GROUP BY [Категорія]");
        Show(dt, false, "Підсумки по категоріях");
    }

    // вибірка 4: топ за ціною
    void Top5(object? s, EventArgs e) =>
        Show(Db.Select("SELECT TOP 5 * FROM [Товари] ORDER BY [Ціна] DESC"), true, "Топ-5 за ціною");

    void DeleteByQty(object? s, EventArgs e)
    {
        int n = (int)nudQty.Value;
        var ask = MessageBox.Show($"Видалити всі записи, де кількість менша за {n}?", "Видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (ask != DialogResult.Yes) return;
        int k = Db.Run("DELETE FROM [Товари] WHERE [Кількість]<?", n);
        MessageBox.Show(k > 0 ? $"Видалено записів: {k}" : "Таких записів немає", "Видалення");
        LoadCategories();
        ShowAll(null, EventArgs.Empty);
    }

    void AddRow(object? s, EventArgs e)
    {
        if (tbName.Text.Trim() == "" || tbCat.Text.Trim() == "")
        {
            MessageBox.Show("Заповніть назву і категорію", "Додавання");
            return;
        }
        Db.Add(tbName.Text.Trim(), tbCat.Text.Trim(), tbCountry.Text.Trim(), (int)nudNewQty.Value,
            (int)nudNewDays.Value, (double)nudNewPrice.Value, (double)nudNewKg.Value);
        tbName.Clear();
        LoadCategories();
        ShowAll(null, EventArgs.Empty);
    }

    // правка клітинки одразу пишеться в базу
    void SaveEdit(object? s, DataGridViewCellEventArgs e)
    {
        if (!editable || e.RowIndex < 0) return;
        string col = grid.Columns[e.ColumnIndex].DataPropertyName;
        var id = grid.Rows[e.RowIndex].Cells["Код"].Value;
        var val = grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
        try
        {
            Db.Run($"UPDATE [Товари] SET [{col}]=? WHERE [Код]=?", val, id);
            status.Text = $"Запис {id} оновлено ({col})";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Редагування", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void DrawChart()
    {
        string expr = cbMetric.SelectedIndex switch { 0 => "SUM([Кількість])", 1 => "AVG([Ціна])", _ => "COUNT(*)" };
        var dt = Db.Select($"SELECT [Категорія], {expr} AS V FROM [Товари] GROUP BY [Категорія] ORDER BY [Категорія]");

        chart.Series.Clear();
        chart.Titles.Clear();
        chart.Titles.Add(cbMetric.Text + " по категоріях");
        var ser = new Series("Склад") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, LabelFormat = "0.##" };
        foreach (DataRow r in dt.Rows)
            ser.Points.AddXY(r[0].ToString(), Convert.ToDouble(r[1]));
        chart.Series.Add(ser);
        chart.ChartAreas[0].AxisX.Interval = 1;
        chart.ChartAreas[0].AxisY.Maximum = double.NaN;
        chart.ChartAreas[0].AxisY.Minimum = double.NaN;
        chart.ChartAreas[0].RecalculateAxesScale();
    }
}
