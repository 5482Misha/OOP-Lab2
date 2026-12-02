
using System;
using System.Globalization;
using System.Text;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Розв'язання квадратного рівняння");
            Console.WriteLine("ax^2 + bx + c = 0\n");

            double a = ReadDouble("Введіть коефіцієнт a: ");
            double b = ReadDouble("Введіть коефіцієнт b: ");
            double c = ReadDouble("Введіть коефіцієнт c: ");

            if (a == 0)
            {
                Console.WriteLine(
                    "\nПомилка! Коефіцієнт a не може дорівнювати нулю."
                );
                return;
            }

            double D = Math.Pow(b, 2) - 4 * a * c;

            Console.WriteLine($"\nДискримінант D = {D:F3}");

            if (D > 0)
            {
                double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                double x2 = (-b - Math.Sqrt(D)) / (2 * a);

                Console.WriteLine("Рівняння має два корені:");
                Console.WriteLine($"x1 = {x1:F3}");
                Console.WriteLine($"x2 = {x2:F3}");
            }
            else if (D == 0)
            {
                double x = -b / (2 * a);

                Console.WriteLine("Рівняння має один корінь:");
                Console.WriteLine($"x = {x:F3}");
            }
            else
            {
                Console.WriteLine(
                    "Рівняння не має дійсних коренів."
                );
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу.");
            Console.ReadKey();
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string normalized = input.Replace(',', '.');

                    if (double.TryParse(
                        normalized,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double value)
                        && double.IsFinite(value))
                    {
                        return value;
                    }
                }

                Console.WriteLine(
                    "Помилка вводу! Введіть коректне число."
                );
            }
        }
    }
}
