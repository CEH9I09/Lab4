using System;

class Program
{
    static double F1(double x) => Math.Pow(2.3, x) - 3 * Math.Pow(x, 2);
    static double F1d(double x) => Math.Log(2.3) * Math.Pow(2.3, x) - 6 * x;
    static double F1dd(double x) => Math.Pow(Math.Log(2.3), 2) * Math.Pow(2.3, x) - 6;

    static double F2(double x) => Math.Pow(x, 3) - 0.1 * Math.Pow(x, 2) + 0.4 * x + 1.2;
    static double F2d(double x) => 3 * Math.Pow(x, 2) - 0.2 * x + 0.4;
    static double F2dd(double x) => 6 * x - 0.2;

    static double Combined(Func<double, double> f, Func<double, double> df,
                           Func<double, double> dd, double a, double b, double eps)
    {
        bool tangentA = f(a) * dd(a) > 0;
        double fa = f(a), fb = f(b);

        for (int k = 0; k < 1000; k++)
        {
            if (Math.Abs(b - a) < eps) break;
            double newA, newB;
            if (tangentA)
            {
                newA = a - fa / df(a);
                newB = (a * fb - b * fa) / (fb - fa);
            }
            else
            {
                newB = b - fb / df(b);
                newA = (a * fb - b * fa) / (fb - fa);
            }
            a = newA; b = newB;
            fa = f(a); fb = f(b);
        }
        return (a + b) / 2;
    }

    static void Solve(Func<double, double> f, Func<double, double> df,
                      Func<double, double> dd, double a, double b,
                      double eps, string label)
    {
        Console.WriteLine($"  {label}:");
        double root = Combined(f, df, dd, a, b, eps);
        Console.WriteLine($"    корень = {root:F4}");
    }

    static void Main()
    {
        double eps = 0.001;
        Console.WriteLine("Задание 6. Комбинированный метод хорд и касательных");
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