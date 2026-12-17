namespace Lab02_Variant7;

public static class Tasks
{
    public static int Age(int birthYear, int currentYear)
    {
        return currentYear - birthYear;
    }

    // добуток двох найменших з трьох
    public static double ProductOfTwoSmallest(double a, double b, double c)
    {
        if (a >= b && a >= c)
            return b * c;
        else if (b >= a && b >= c)
            return a * c;
        else
            return a * b;
    }

    public static string GradeText(int grade)
    {
        switch (grade)
        {
            case 5: return "відмінно";
            case 4: return "добре";
            case 3: return "задовільно";
            case 2: return "незадовільно";
            default: return "такої оцінки немає";
        }
    }

    // читаємо дійсне число, кома в дробових числах теж приймається
    public static bool TryNum(string s, out double x)
    {
        s = s.Trim().Replace(',', '.');
        return double.TryParse(s, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out x);
    }

    // рисунок 1: квадрат від -1 до 1, всередині нього круг радіуса 1 не зафарбований
    public static bool InArea1(double x, double y)
    {
        return Math.Abs(x) <= 1 && Math.Abs(y) <= 1 && x * x + y * y >= 1;
    }

    // рисунок 2: квадрат у третій чверті і трикутник (0;0) (1;0) (0;1)
    public static bool InArea2(double x, double y)
    {
        bool square = x >= -1 && x <= 0 && y >= -1 && y <= 0;
        bool triangle = x >= 0 && y >= 0 && x + y <= 1;
        return square || triangle;
    }

    // повертає найбільше, середнє і найменше
    public static void Sort3(double a, double b, double c, out double max, out double mid, out double min)
    {
        max = Math.Max(a, Math.Max(b, c));
        min = Math.Min(a, Math.Min(b, c));
        mid = a + b + c - max - min;
    }

    // 1 - перший старший, 2 - другий старший, 0 - однолітки
    public static int Older(DateTime d1, DateTime d2)
    {
        if (d1 < d2) return 1;
        if (d1 > d2) return 2;
        return 0;
    }

    public static bool TriangleExists(double a, double b, double c)
    {
        return a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a;
    }

    public static string TriangleType(double a, double b, double c)
    {
        if (a == b && b == c) return "рівносторонній";
        if (a == b || b == c || a == c) return "рівнобедрений";
        return "різносторонній";
    }
}
