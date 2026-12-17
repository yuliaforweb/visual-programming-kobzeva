using System.Data;
using System.Globalization;

namespace Lab10_Variant27;

// розрахунок за варіантом 27: yij = zi*cos^2(aj) + cbrt(zi^3 + aj*zi), zi = cos(xi + 1)
public static class Formula
{
    public static readonly double[] DefaultX = { 0.3, 0.8, 1.2 };
    public static readonly double[] DefaultA = { 1.1, 1.5, 1.9, 2.2, 2.3, 2.6 };

    public static double Z(double x)
    {
        return Math.Cos(x + 1);
    }

    public static double Y(double x, double a)
    {
        double z = Z(x);
        double c = Math.Cos(a);
        // Math.Cbrt нормально працює і з від'ємними числами
        return z * c * c + Math.Cbrt(z * z * z + a * z);
    }

    // ім'я стовпця для значення a, наприклад a_1.1 (в XML пробіли й "=" не можна)
    public static string ColName(double a)
    {
        return "a_" + a.ToString(CultureInfo.InvariantCulture);
    }

    // з імені стовпця назад дістаємо a
    public static bool TryColValue(string name, out double a)
    {
        a = 0;
        if (!name.StartsWith("a_")) return false;
        return double.TryParse(name.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out a);
    }

    // таблиця: перший стовпець x, далі по стовпцю на кожне a
    public static DataTable BuildTable(double[] xs, double[] arr)
    {
        var t = new DataTable("Table27");
        t.Columns.Add("x", typeof(double));
        foreach (double a in arr)
            t.Columns.Add(ColName(a), typeof(double));
        foreach (double x in xs)
        {
            var row = t.NewRow();
            row[0] = x;
            for (int j = 0; j < arr.Length; j++)
                row[j + 1] = Y(x, arr[j]);
            t.Rows.Add(row);
        }
        return t;
    }
}
