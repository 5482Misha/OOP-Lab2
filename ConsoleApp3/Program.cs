
using System;
using System.Globalization;
using System.Text;

namespace SumsConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int n = ReadPositiveInt("Введіть ціле додатне число n: ");
            int k = ReadPositiveInt("Введіть ціле додатне число k: ");

            Console.WriteLine("\nОберіть суму для обчислення:");
            Console.WriteLine("1 - S1 = 1^n + 2^(n/2) + ... + k^(n/k)");
            Console.WriteLine("2 - S2 = 1^k + 2^k + ... + n^k");
            Console.WriteLine("3 - S3 = 1/n + 2/n^2 + ... + k/n^k");

            Console.Write("\nВаш вибір: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Помилка! Необхідно ввести номер варіанту.");
                return;
            }

            double sum = 0;

            switch (choice)
            {
                case 1:
                    for (int i = 1; i <= k; i++)
                    {
                        sum += Math.Pow(i, (double)n / i);
                    }

                    Console.WriteLine($"\nРезультат S1 = {sum:F3}");
                    break;

                case 2:
                    for (int i = 1; i <= n; i++)
                    {
                        sum += Math.Pow(i, k);
                    }

                    Console.WriteLine($"\nРезультат S2 = {sum:F3}");
                    break;

                case 3:
                    for (int i = 1; i <= k; i++)
                    {
                        sum += (double)i / Math.Pow(n, i);
                    }

                    Console.WriteLine($"\nРезультат S3 = {sum:F3}");
                    break;

                default:
                    Console.WriteLine("Помилка! Такого варіанту не існує.");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Помилка! Введіть ціле додатне число більше нуля.");
            }
        }
    }
}
