using System;

class Program
{
    static double Abs(double x)
    {
        if (x < 0) return -x;
        return x;
    }

    static double Pow(double x, int n)
    {
        double result = 1;
        for (int i = 0; i < n; i++)
            result *= x;
        return result;
    }

    static double Exp(double y)
    {
        double sum = 1;
        double term = 1;
        int i = 1;
        while (Abs(term) > 0.0000000001)
        {
            term *= y / i;
            sum += term;
            i++;
        }
        return sum;
    }

    // Рекурсивная первообразная 
    static double F(double x, int n, double a)
    {
        double e = Exp(a * x);

        if (n == 1)
            return e * (a * x - 1) / (a * a);

        return Pow(x, n) * e / a - (n / a) * F(x, n - 1, a);
    }
    static double Integral(double a0, double b, int n, double a)
    {
        if (a0 > b)
            return -Integral(b, a0, n, a);

        return F(b, n, a) - F(a0, n, a);
    }
    static void Main()
    {
        double a, a0, b;
        int n;
        Console.Write("Введите a (a != 0): ");
        a = double.Parse(Console.ReadLine());

        Console.Write("Введите n (n >= 1): ");
        n = int.Parse(Console.ReadLine());

        Console.Write("Введите нижний предел: ");
        a0 = double.Parse(Console.ReadLine());

        Console.Write("Введите верхний предел: ");
        b = double.Parse(Console.ReadLine());

        double result = Integral(a0, b, n, a);
        Console.WriteLine("Результат: " + result);
    }
}