
using System;
using System.Globalization;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            // Перевірка введення коефіцієнта a
            if (!TryReadDouble(txtA.Text, out double a))
            {
                MessageBox.Show(
                    "Введіть коректне значення a!",
                    "Помилка введення",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Перевірка введення коефіцієнта b
            if (!TryReadDouble(txtB.Text, out double b))
            {
                MessageBox.Show(
                    "Введіть коректне значення b!",
                    "Помилка введення",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Перевірка введення коефіцієнта c
            if (!TryReadDouble(txtC.Text, out double c))
            {
                MessageBox.Show(
                    "Введіть коректне значення c!",
                    "Помилка введення",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Перевірка коефіцієнта a
            if (a == 0)
            {
                MessageBox.Show(
                    "Коефіцієнт a не може дорівнювати нулю!",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            // Обчислення дискримінанта
            double D = Math.Pow(b, 2) - 4 * a * c;

            // Виведення дискримінанта
            lblD.Text = $"Дискримінант: D = {D:F3}";

            // Приховуємо попередні результати
            panelX1.Visibility = Visibility.Collapsed;
            panelX2.Visibility = Visibility.Collapsed;

            if (D > 0)
            {
                // Обчислення двох коренів
                double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                double x2 = (-b - Math.Sqrt(D)) / (2 * a);

                lblMessage.Text = "Рівняння має два корені.";

                lblX1.Text = $"Перший корінь: x1 = {x1:F3}";
                lblX2.Text = $"Другий корінь: x2 = {x2:F3}";

                // Показуємо обидва корені
                panelX1.Visibility = Visibility.Visible;
                panelX2.Visibility = Visibility.Visible;
            }
            else if (D == 0)
            {
                // Обчислення одного кореня
                double x = -b / (2 * a);

                lblMessage.Text = "Рівняння має один корінь.";

                lblX1.Text = $"Корінь: x = {x:F3}";

                // Показуємо тільки один корінь
                panelX1.Visibility = Visibility.Visible;
            }
            else
            {
                lblMessage.Text =
                    "Рівняння не має дійсних коренів.";
            }
        }

        // Метод перевірки введення
        private bool TryReadDouble(string input, out double value)
        {
            string normalized = input.Replace(',', '.');

            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value)
                && double.IsFinite(value);
        }
    }
}
