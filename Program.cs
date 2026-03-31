using System;

namespace FunctionCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ВЫЧИСЛЕНИЕ ФУНКЦИИ F(x) ===");

            // Выбор функции
            Console.WriteLine("\nВыберите функцию:");
            Console.WriteLine("1. √x * cos²(x)");
            Console.WriteLine("2. x²/sin²(x) + 1");
            Console.WriteLine("3. 7·sin²(x) - (1/(2x))·cos(x)");
            Console.WriteLine("4. tg(x/2) + 2/cos(x)");
            Console.WriteLine("5. 6·arcsin²(x) + 1/(3x)");
            Console.WriteLine("6. 2/sin²(x) + 1");
            Console.WriteLine("7. sin²(x) - 1/cos(2x)");
            Console.WriteLine("8. 2·tg(x/2) + 1/x");
            Console.WriteLine("9. 3√x + tg(1/x)");
            Console.WriteLine("10. 3√(x³) + ctg(1/x)");
            Console.WriteLine("11. 2·cos(√x) + 0,5/x");
            Console.WriteLine("12. ½·ctg(x/4) + 4/x");
            Console.WriteLine("13. ctg(x/3) + (1/(2x))·sin(x)");
            Console.WriteLine("14. x / cos²(x)");
            Console.WriteLine("15. 10x / cos²(3x)");

            int choice = SafeReadInt("Ваш выбор (1-15): ", 1, 15);

            try
            {
                double a = SafeReadDouble("Введите a: ");
                double b = SafeReadDouble("Введите b: ");
                double h = SafeReadDouble("Введите h: ");

                if (a > b) throw new Exception("a > b");
                if (h <= 0) throw new Exception("h <= 0");

                Console.WriteLine("\n┌──────────┬─────────────┐");
                Console.WriteLine("│    x     │    F(x)     │");
                Console.WriteLine("├──────────┼─────────────┤");

                int success = 0, errors = 0;

                for (double x = a; x <= b + h / 2; x += h)
                {
                    try
                    {
                        double result = Calculate(x, choice);
                        Console.WriteLine($"│ {x,8:F4} │ {result,11:F6} │");
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"│ {x,8:F4} │ {ex.Message,11} │");
                        errors++;
                    }
                }

                Console.WriteLine("└──────────┴─────────────┘");
                Console.WriteLine($"\nВычислено: {success} точек, ошибок: {errors}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }

        static int SafeReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input))
                    {
                        Console.WriteLine("   Ошибка: введите число!");
                        continue;
                    }
                    int value = int.Parse(input);
                    if (value < min || value > max)
                    {
                        Console.WriteLine($"   Ошибка: введите число от {min} до {max}!");
                        continue;
                    }
                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("   Ошибка: введите целое число!");
                }
            }
        }

        static double SafeReadDouble(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input))
                    {
                        Console.WriteLine("   Ошибка: введите число!");
                        continue;
                    }
                    return double.Parse(input);
                }
                catch (FormatException)
                {
                    Console.WriteLine("   Ошибка: введите число (используйте точку)!");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("   Ошибка: число слишком большое!");
                }
            }
        }

        static double Calculate(double x, int n)
        {
            switch (n)
            {
                case 1: return F1(x);
                case 2: return F2(x);
                case 3: return F3(x);
                case 4: return F4(x);
                case 5: return F5(x);
                case 6: return F6(x);
                case 7: return F7(x);
                case 8: return F8(x);
                case 9: return F9(x);
                case 10: return F10(x);
                case 11: return F11(x);
                case 12: return F12(x);
                case 13: return F13(x);
                case 14: return F14(x);
                case 15: return F15(x);
                default: throw new Exception("Неверный номер функции");
            }
        }

        static double F1(double x)
        {
            if (x < 0) throw new Exception("x<0");
            return Math.Sqrt(x) * Math.Pow(Math.Cos(x), 2);
        }

        static double F2(double x)
        {
            double sin = Math.Sin(x);
            if (Math.Abs(sin) < 1e-10) throw new Exception("sin(x)=0");
            return x * x / (sin * sin) + 1;
        }

        static double F3(double x)
        {
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            return 7 * Math.Pow(Math.Sin(x), 2) - (1 / (2 * x)) * Math.Cos(x);
        }

        static double F4(double x)
        {
            if (Math.Abs(Math.Cos(x)) < 1e-10) throw new Exception("cos(x)=0");
            return Math.Tan(x / 2) + 2 / Math.Cos(x);
        }

        static double F5(double x)
        {
            if (Math.Abs(x) > 1) throw new Exception("|x|>1");
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            return 6 * Math.Pow(Math.Asin(x), 2) + 1 / (3 * x);
        }

        static double F6(double x)
        {
            double sin = Math.Sin(x);
            if (Math.Abs(sin) < 1e-10) throw new Exception("sin(x)=0");
            return 2 / (sin * sin) + 1;
        }

        static double F7(double x)
        {
            if (Math.Abs(Math.Cos(2 * x)) < 1e-10) throw new Exception("cos(2x)=0");
            return Math.Pow(Math.Sin(x), 2) - 1 / Math.Cos(2 * x);
        }

        static double F8(double x)
        {
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            return 2 * Math.Tan(x / 2) + 1 / x;
        }

        static double F9(double x)
        {
            if (x < 0) throw new Exception("x<0");
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            if (Math.Abs(Math.Cos(1 / x)) < 1e-10) throw new Exception("tg не определён");
            return 3 * Math.Sqrt(x) + Math.Tan(1 / x);
        }

        static double F10(double x)
        {
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            if (Math.Abs(Math.Sin(1 / x)) < 1e-10) throw new Exception("ctg не определён");
            return 3 * Math.Sqrt(x * x * x) + 1 / Math.Tan(1 / x);
        }

        static double F11(double x)
        {
            if (x < 0) throw new Exception("x<0");
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            return 2 * Math.Cos(Math.Sqrt(x)) + 0.5 / x;
        }

        static double F12(double x)
        {
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            if (Math.Abs(Math.Sin(x / 4)) < 1e-10) throw new Exception("ctg не определён");
            return 0.5 * (1 / Math.Tan(x / 4)) + 4 / x;
        }

        static double F13(double x)
        {
            if (Math.Abs(x) < 1e-10) throw new Exception("x=0");
            if (Math.Abs(Math.Sin(x / 3)) < 1e-10) throw new Exception("ctg не определён");
            return 1 / Math.Tan(x / 3) + (1 / (2 * x)) * Math.Sin(x);
        }

        static double F14(double x)
        {
            if (Math.Abs(Math.Cos(x)) < 1e-10) throw new Exception("cos(x)=0");
            return x / (Math.Cos(x) * Math.Cos(x));
        }

        static double F15(double x)
        {
            if (Math.Abs(Math.Cos(3 * x)) < 1e-10) throw new Exception("cos(3x)=0");
            return 10 * x / (Math.Cos(3 * x) * Math.Cos(3 * x));
        }
    }
}