using System.Text;

namespace Lab03_Variant7;

public static class Tasks
{
    public static double MetersToCm(double meters)
    {
        return meters * 100;
    }

    public static long SumEven(int a, int b)
    {
        if (a > b)
        {
            int t = a;
            a = b;
            b = t;
        }
        long sum = 0;
        for (int i = a; i <= b; i++)
        {
            if (i % 2 == 0)
                sum += i;
        }
        return sum;
    }

    // "1^3=1;3^3=27;5^3=125" (у методичці приклад 3^3=9 з помилкою, правильно 27)
    public static string Cubes(int from, int to, int step)
    {
        var sb = new StringBuilder();
        for (int i = from; i <= to; i += step)
        {
            sb.Append(i).Append("^3=").Append((long)i * i * i).Append(";");
        }
        return sb.ToString().TrimEnd(';');
    }
}
