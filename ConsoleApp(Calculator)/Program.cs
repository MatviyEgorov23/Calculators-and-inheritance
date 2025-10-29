using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp_Calculator_;

namespace ConsoleApp_Calculator_
{
    class Program
    {
        static void Main()
        {
            Console.Title = "Меню калькулятора";

            while (true)
            {
                Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1 — Звичайний калькулятор");
                Console.WriteLine("2 — Науковий калькулятор");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                    break;

                switch (choice)
                {
                    case "1":
                        RunBasicCalculator();
                        break;
                    case "2":
                        RunScientificCalculator();
                        break;
                    default:
                        Console.WriteLine("❌ Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }

            Console.WriteLine("\n✅ Програму завершено.");
        }

        static void RunBasicCalculator()
        {
            Calculator calc = new Calculator();

            Console.Write("\nВведіть перше число: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Введіть друге число: ");
            double b = double.Parse(Console.ReadLine());

            Console.WriteLine("\nОберіть операцію (+, -, *, /): ");
            string op = Console.ReadLine();

            try
            {
                double result = 0;
                if (op == "+") result = calc.Add(a, b);
                else if (op == "-") result = calc.Subtract(a, b);
                else if (op == "*") result = calc.Multiply(a, b);
                else if (op == "/") result = calc.Divide(a, b);
                else
                {
                    Console.WriteLine("❌ Невідома операція!");
                    return;
                }

                Console.WriteLine($"✅ Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка: {ex.Message}");
            }
        }

        static void RunScientificCalculator()
        {
            ScientificCalculator sci = new ScientificCalculator();

            Console.WriteLine("\n=== НАУКОВИЙ КАЛЬКУЛЯТОР ===");
            Console.WriteLine("1 — sin(x)");
            Console.WriteLine("2 — cos(x)");
            Console.WriteLine("3 — tg(x)");
            Console.WriteLine("4 — ctg(x)");
            Console.WriteLine("5 — x ^ y");
            Console.WriteLine("6 — log_y(x) (Логарифм x за основою y)");
            Console.WriteLine("7 — ln(x)");
            Console.WriteLine("8 — |x|");
            Console.WriteLine("9 — n!");
            Console.WriteLine("10 — divide (with log)");
            Console.WriteLine("11 — П (pi)");
            Console.WriteLine("12 — e (число Ейлера)");
            Console.WriteLine("13 — √x (Квадратний корінь)");
            Console.WriteLine("14 — 3√x (Кубічний корінь)"); 
            Console.WriteLine("15 — x% (Відсоток: x/100)");
            Console.WriteLine("0 — Назад");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                return;

            try
            {
                double result = 0;

                switch (choice)
                {
                    case "1":
                        Console.Write("x = "); result = sci.Sin(double.Parse(Console.ReadLine())); break;
                    case "2":
                        Console.Write("x = "); result = sci.Cos(double.Parse(Console.ReadLine())); break;
                    case "3":
                        Console.Write("x = "); result = sci.Tan(double.Parse(Console.ReadLine())); break;
                    case "4":
                        Console.Write("x = "); result = sci.Ctg(double.Parse(Console.ReadLine())); break;
                    case "5":
                        Console.Write("x = "); double x = double.Parse(Console.ReadLine());
                        Console.Write("y = "); double y = double.Parse(Console.ReadLine());
                        result = sci.Pow(x, y); break;
                    case "6":
                        Console.Write("x (аргумент) = ");
                        double xLog = double.Parse(Console.ReadLine());
                        Console.Write("y (основа) = ");
                        double yBase = double.Parse(Console.ReadLine());
                        result = sci.Log(xLog, yBase); break;
                    case "7":
                        Console.Write("x = "); result = sci.Ln(double.Parse(Console.ReadLine())); break;
                    case "8":
                        Console.Write("x = "); result = sci.Abs(double.Parse(Console.ReadLine())); break;
                    case "9":
                        Console.Write("n = "); result = sci.Factorial(int.Parse(Console.ReadLine())); break;
                    case "10":
                        Console.Write("a = "); double a = double.Parse(Console.ReadLine());
                        Console.Write("b = "); double b = double.Parse(Console.ReadLine());
                        result = sci.Divide(a, b); break;
                    case "11":
                        result = sci.GetPi(); break;
                    case "12":
                        result = sci.GetE(); break;
                    case "13":
                        Console.Write("x = "); result = sci.Sqrt(double.Parse(Console.ReadLine())); break;
                    case "14": 
                        Console.Write("x = "); result = sci.CubeRoot(double.Parse(Console.ReadLine())); break;
                    case "15":
                        Console.Write("x = "); result = sci.Percent(double.Parse(Console.ReadLine())); break;
                    default:
                        Console.WriteLine("❌ Невірна операція!");
                        return;
                }

                Console.WriteLine($"✅ Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка: {ex.Message}");
            }
        }
    }
}
