using System;

class Program
{
    static double F1(double x) => Math.Pow(2.3, x) - 3 * Math.Pow(x, 2);
    static double F1d(double x) => Math.Log(2.3) * Math.Pow(2.3, x) - 6 * x;
    static double F1dd(double x) => Math.Pow(Math.Log(2.3), 2) * Math.Pow(2.3, x) - 6;

    static double F2(double x) => Math.Pow(x, 3) - 0.1 * Math.Pow(x, 2) + 0.4 * x + 1.2;
    static double F2d(double x) => 3 * Math.Pow(x, 2) - 0.2 * x + 0.4;
    static double F2dd(double x) => 6 * x - 0.2;

    static double ChooseX0(Func<double, double> f, Func<double, double> dd,
                           double a, double b)
    {
        if (f(a) * dd(a) > 0) return a;
        if (f(b) * dd(b) > 0) return b;
        return double.NaN;
    }

    static double Newton(Func<double, double> f, Func<double, double> df,
                         double x0, double eps)
    {
        double x = x0;
        for (int i = 0; i < 1000; i++)
        {
            double xn = x - f(x) / df(x);
            if (Math.Abs(xn - x) < eps) return xn;
            x = xn;
        }
        return x;
    }

    static void Solve(Func<double, double> f, Func<double, double> df,
                      Func<double, double> dd, double a, double b,
                      double eps, string label)
    {
        Console.WriteLine($"  {label}:");
        double x0 = ChooseX0(f, dd, a, b);
        if (double.IsNaN(x0))
        {
            Console.WriteLine("    Условие выбора x0 не выполнено");
            return;
        }
        double root = Newton(f, df, x0, eps);
        Console.WriteLine($"    x0 = {x0}, корень = {root:F4}");
    }

    static void Main()
    {
        double eps = 0.001;
        Console.WriteLine("Задание 4. Метод касательных (Ньютона)");
        Console.WriteLine();
        Console.WriteLine("Уравнение 1: (2.3)^x - 3x^2 = 0");
        Solve(F1, F1d, F1dd, -1, 0, eps, "[-1; 0]");
        Solve(F1, F1d, F1dd, 0, 1, eps, "[0; 1]");
        Solve(F1, F1d, F1dd, 5, 6, eps, "[5; 6]");
        Console.WriteLine();
        Console.WriteLine("Уравнение 2: x^3 - 0.1x^2 + 0.4x + 1.2 = 0");
        Solve(F2, F2d, F2dd, -1, 0, eps, "[-1; 0]");
    }
}