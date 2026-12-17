namespace Lab01_Variant12;

public static class Formula
{
    // s = 2^(y^x) + (3^x)^y - y*(arctg z - 1/3) / (|x| + 1/(y^2+1))
    // У методичці двійка стоїть у степені (y^x): спочатку y^x, потім 2 в цьому степені.
    // Так виходить 4.23655, як у відповіді з умови.
    public static double Calc(double x, double y, double z)
    {
        double first = Math.Pow(2, Math.Pow(y, x));
        double second = Math.Pow(Math.Pow(3, x), y);
        double top = y * (Math.Atan(z) - 1.0 / 3.0);
        double bottom = Math.Abs(x) + 1.0 / (y * y + 1);
        return first + second - top / bottom;
    }
}
