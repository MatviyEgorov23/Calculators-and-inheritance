using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Calculator_
{
    public class ScientificCalculator : Calculator
    {
        // Перевизначення Divide з логуванням
        public override double Divide(double a, double b)
        {
            Console.WriteLine($"[LOG] Divide викликано з аргументами ({a}, {b})");
            return base.Divide(a, b); // Виклик базового методу
        }

        public double Sin(double degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            return Math.Sin(radians);
        }

        public double Cos(double degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            return Math.Cos(radians);
        }

        public double Tan(double degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            return Math.Tan(radians);
        }

        public double Ctg(double degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            double t = Math.Tan(radians);
            if (t == 0)
                throw new Exception("Неможливо обчислити ctg(0°).");
            return 1 / t;
        }

        public double Pow(double x, double y)
        {
            return Math.Pow(x, y);
        }

        /// <summary>
        /// Обчислює логарифм за довільною основою.
        /// </summary>
        public double Log(double x, double newBase)
        {
            if (x <= 0 || newBase <= 0 || newBase == 1)
                throw new Exception("Аргумент логарифма (x) та основа (b) повинні бути > 0, а основа (b) не повинна дорівнювати 1!");

            // Використовуємо вбудовану функцію Math.Log(x, base)
            return Math.Log(x, newBase);
        }

        public double Log10(double x)
        {
            if (x <= 0)
                throw new Exception("Аргумент логарифма має бути більше 0!");
            return Math.Log10(x);
        }

        public double Ln(double x)
        {
            if (x <= 0)
                throw new Exception("Аргумент натурального логарифма має бути більше 0!");
            return Math.Log(x);
        }

        public double Abs(double x)
        {
            return Math.Abs(x);
        }

        public double Factorial(int n)
        {
            if (n < 0)
                throw new Exception("Факторіал визначений лише для невід’ємних чисел.");

            double result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        /// <summary>
        /// Обчислює квадратний корінь числа.
        /// </summary>
        public double Sqrt(double x)
        {
            if (x < 0)
                throw new Exception("Неможливо обчислити квадратний корінь з від'ємного числа.");
            return Math.Sqrt(x);
        }

        /// <summary>
        /// Обчислює кубічний корінь числа (дозволено для від'ємних чисел).
        /// </summary>
        public double CubeRoot(double x)
        {
            // Обчислення кубічного кореня: x^(1/3)
            return Math.Pow(x, 1.0 / 3.0);
        }

        /// <summary>
        /// Перетворює число у його відсоткове значення (ділить на 100).
        /// </summary>
        public double Percent(double x)
        {
            return x / 100.0;
        }

        // --- Константи ---
        public double GetPi() => Math.PI;
        public double GetE() => Math.E;
    }
}
