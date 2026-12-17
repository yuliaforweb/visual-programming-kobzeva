using System.Data;
using System.Data.OleDb;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Lab12_Mdb;

// робота з файлом sklad.mdb (без форм, щоб можна було перевірити з консолі)
public static class Db
{
    public static string Path = System.IO.Path.Combine(AppContext.BaseDirectory, "sklad.mdb");
    static string Conn => "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Path;

    public static void Create()
    {
        if (File.Exists(Path)) return;
        var t = Type.GetTypeFromProgID("ADOX.Catalog")!;
        object cat = Activator.CreateInstance(t)!;
        try { t.InvokeMember("Create", BindingFlags.InvokeMethod, null, cat, new object[] { Conn }); }
        finally { Marshal.ReleaseComObject(cat); }
        Run("CREATE TABLE [Товари] ([Код] COUNTER PRIMARY KEY, [Назва] TEXT(50), [Категорія] TEXT(30), " +
            "[Країна] TEXT(30), [Кількість] LONG, [Термін_днів] LONG, [Ціна] DOUBLE, [Вага_кг] DOUBLE)");
        Fill();
    }

    public static int Run(string sql, params object[] args)
    {
        using var c = new OleDbConnection(Conn);
        c.Open();
        using var cmd = new OleDbCommand(sql, c);
        foreach (var a in args) cmd.Parameters.AddWithValue("?", a);
        return cmd.ExecuteNonQuery();
    }

    public static DataTable Select(string sql, params object[] args)
    {
        using var c = new OleDbConnection(Conn);
        using var ad = new OleDbDataAdapter(sql, c);
        foreach (var a in args) ad.SelectCommand!.Parameters.AddWithValue("?", a);
        var dt = new DataTable();
        ad.Fill(dt);
        return dt;
    }

    public static int Count() => Convert.ToInt32(Select("SELECT COUNT(*) FROM [Товари]").Rows[0][0]);

    public static void Add(string name, string cat, string country, int qty, int days, double price, double kg) =>
        Run("INSERT INTO [Товари] ([Назва],[Категорія],[Країна],[Кількість],[Термін_днів],[Ціна],[Вага_кг]) VALUES (?,?,?,?,?,?,?)",
            name, cat, country, qty, days, price, kg);

    public static void Fill()
    {
        // назва, категорія, країна, кількість, термін, ціна, вага
        var rows = new (string, string, string, int, int, double, double)[]
        {
            ("Гречка", "Крупи", "Україна", 120, 540, 54.90, 0.8),
            ("Рис довгозернистий", "Крупи", "Італія", 95, 720, 62.50, 1.0),
            ("Пшоно", "Крупи", "Україна", 60, 365, 38.00, 0.9),
            ("Вівсяні пластівці", "Крупи", "Польща", 140, 300, 29.90, 0.5),
            ("Перловка", "Крупи", "Україна", 45, 540, 31.20, 0.8),
            ("Кускус", "Крупи", "Туреччина", 30, 480, 72.00, 0.5),
            ("Молоко 2.5%", "Молочне", "Україна", 200, 10, 36.50, 0.9),
            ("Кефір", "Молочне", "Україна", 150, 7, 33.80, 0.9),
            ("Сир кисломолочний", "Молочне", "Україна", 80, 12, 48.00, 0.35),
            ("Йогурт грецький", "Молочне", "Греція", 110, 21, 39.90, 0.2),
            ("Масло вершкове", "Молочне", "Україна", 70, 40, 89.00, 0.18),
            ("Сметана 20%", "Молочне", "Україна", 90, 14, 44.70, 0.4),
            ("Моцарела", "Молочне", "Італія", 35, 25, 98.00, 0.125),
            ("Чай чорний", "Напої", "Шрі-Ланка", 85, 720, 79.00, 0.1),
            ("Кава мелена", "Напої", "Бразилія", 50, 540, 185.00, 0.25),
            ("Сік яблучний", "Напої", "Україна", 130, 365, 42.00, 1.0),
            ("Мінеральна вода", "Напої", "Україна", 300, 540, 18.50, 1.5),
            ("Лимонад", "Напої", "Польща", 160, 270, 27.00, 1.0),
            ("Квас", "Напої", "Україна", 75, 30, 24.00, 1.5),
            ("Какао", "Напої", "Німеччина", 40, 450, 96.00, 0.2),
            ("Шоколад чорний", "Солодощі", "Бельгія", 180, 360, 64.00, 0.1),
            ("Печиво вівсяне", "Солодощі", "Україна", 210, 120, 32.50, 0.3),
            ("Зефір", "Солодощі", "Україна", 55, 60, 58.00, 0.25),
            ("Мармелад", "Солодощі", "Німеччина", 100, 300, 46.00, 0.2),
            ("Вафлі", "Солодощі", "Україна", 125, 180, 21.00, 0.22),
            ("Халва соняшникова", "Солодощі", "Україна", 65, 90, 52.00, 0.5),
            ("Цукерки асорті", "Солодощі", "Італія", 25, 240, 210.00, 0.5),
            ("Борошно пшеничне", "Бакалія", "Україна", 220, 365, 28.00, 2.0),
            ("Цукор", "Бакалія", "Україна", 250, 720, 34.50, 1.0),
            ("Сіль морська", "Бакалія", "Україна", 90, 1000, 15.00, 1.0),
            ("Олія соняшникова", "Бакалія", "Україна", 170, 365, 68.00, 0.85),
            ("Оливкова олія", "Бакалія", "Іспанія", 40, 540, 245.00, 0.5),
            ("Макарони", "Бакалія", "Італія", 190, 720, 37.00, 0.4),
        };
        foreach (var r in rows) Add(r.Item1, r.Item2, r.Item3, r.Item4, r.Item5, r.Item6, r.Item7);
    }
}
