using System.Data.OleDb;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Lab11_Mdb;

public class Form1 : Form
{
    const string Provider = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=";
    readonly string dbPath = Path.Combine(AppContext.BaseDirectory, "sklad.mdb");
    readonly TextBox log = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
    readonly Button btnDb = new() { Text = "Створити базу даних", Width = 170, Height = 32, Left = 10, Top = 10 };
    readonly Button btnTable = new() { Text = "Записати структуру таблиці", Width = 200, Height = 32, Left = 190, Top = 10 };

    public Form1()
    {
        Text = "ПР11. Створення бази даних MS Access";
        ClientSize = new Size(560, 330);
        StartPosition = FormStartPosition.CenterScreen;

        var top = new Panel { Dock = DockStyle.Top, Height = 52 };
        top.Controls.Add(btnDb);
        top.Controls.Add(btnTable);
        Controls.Add(log);
        Controls.Add(top);

        btnDb.Click += CreateDb;
        btnTable.Click += CreateTable;
        btnTable.Enabled = false;
    }

    void Say(string s) => log.AppendText(s + Environment.NewLine);

    // створення порожнього *.mdb через ADOX
    void CreateDb(object? sender, EventArgs e)
    {
        if (File.Exists(dbPath))
        {
            Say("Файл уже є: " + dbPath);
            btnTable.Enabled = true;
            return;
        }
        object? cat = null;
        try
        {
            var t = Type.GetTypeFromProgID("ADOX.Catalog")!;
            cat = Activator.CreateInstance(t);
            t.InvokeMember("Create", BindingFlags.InvokeMethod, null, cat, new object[] { Provider + dbPath });
            Say("База створена: " + dbPath);
            btnTable.Enabled = true;
        }
        catch (Exception ex)
        {
            Say("Помилка створення БД: " + ex.Message);
        }
        finally
        {
            if (cat != null) Marshal.ReleaseComObject(cat);
        }
    }

    // структура таблиці: 3 текстових, 2 цілих, 2 дробових поля + лічильник
    void CreateTable(object? sender, EventArgs e)
    {
        string sql = "CREATE TABLE [Товари] (" +
            "[Код] COUNTER PRIMARY KEY, " +
            "[Назва] TEXT(50), " +
            "[Категорія] TEXT(30), " +
            "[Країна] TEXT(30), " +
            "[Кількість] LONG, " +
            "[Термін_днів] LONG, " +
            "[Ціна] DOUBLE, " +
            "[Вага_кг] DOUBLE)";
        try
        {
            using var conn = new OleDbConnection(Provider + dbPath);
            conn.Open();
            new OleDbCommand(sql, conn).ExecuteNonQuery();
            Say("Таблицю 'Товари' створено, полів: 8");

            // перевірка: читаємо схему назад
            using var cmd = new OleDbCommand("SELECT * FROM [Товари]", conn);
            using var rd = cmd.ExecuteReader();
            for (int i = 0; i < rd.FieldCount; i++)
                Say($"  {rd.GetName(i)} : {rd.GetFieldType(i).Name}");
            btnTable.Enabled = false;
        }
        catch (Exception ex)
        {
            Say("Помилка: " + ex.Message);
        }
    }
}
