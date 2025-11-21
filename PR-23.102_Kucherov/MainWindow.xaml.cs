using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR_23._102_Kucherov
{
    /// <summary>
    /// Главное окно приложения для проверки 12-значного числа
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Конструктор главного окна
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик события изменения текста в поле ввода числа
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void NumberTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Получаем введенный текст и удаляем пробелы
            string input = NumberTextBox.Text.Trim();

            // Активируем кнопку только если введено ровно 12 цифр
            // All(char.IsDigit) проверяет, что все символы являются цифрами
            CalculateButton.IsEnabled = input.Length == 12 && input.All(char.IsDigit);
        }

        /// <summary>
        /// Обработчик нажатия на кнопку расчета
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем введенное число как строку
                string input = NumberTextBox.Text.Trim();

                // Преобразуем строку в массив цифр
                // Select(ch => int.Parse(ch.ToString())) - преобразуем каждый символ в число
                // ToArray() - создаем массив из полученных чисел
                int[] digits = input.Select(ch => int.Parse(ch.ToString())).ToArray();

                // Вычисляем произведение первых 3 цифр (индексы 0, 1, 2)
                int productFirstThree = digits[0] * digits[1] * digits[2];

                // Вычисляем сумму последних 9 цифр
                // Skip(3) - пропускаем первые 3 цифры
                // Take(9) - берем следующие 9 цифр
                // Sum() - вычисляем сумму этих 9 цифр
                int sumLastNine = digits.Skip(3).Take(9).Sum();

                // Проверяем условие: произведение первых 3 цифр равно сумме последних 9 цифр
                bool isEqual = productFirstThree == sumLastNine;

                // Обновляем интерфейс с результатами расчетов
                UpdateResults(digits, productFirstThree, sumLastNine, isEqual);
            }
            catch (Exception ex)
            {
                // Обработка возможных ошибок с выводом сообщения
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обновляет элементы интерфейса с результатами расчетов
        /// </summary>
        /// <param name="digits">Массив цифр введенного числа</param>
        /// <param name="product">Произведение первых 3 цифр</param>
        /// <param name="sum">Сумма последних 9 цифр</param>
        /// <param name="isEqual">Результат проверки равенства</param>
        private void UpdateResults(int[] digits, int product, int sum, bool isEqual)
        {
            // Обновляем текстовые поля с результатами расчетов
            ProductResultText.Text = product.ToString();
            SumResultText.Text = sum.ToString();

            // Устанавливаем цвет и текст итогового результата в зависимости от проверки
            if (isEqual)
            {
                // Если произведение равно сумме - зеленый цвет и положительный текст
                FinalResultText.Text = "ДА - произведение равно сумме!";
                FinalResultText.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                // Если произведение не равно сумме - красный цвет и отрицательный текст
                FinalResultText.Text = "НЕТ - произведение не равно сумме";
                FinalResultText.Foreground = System.Windows.Media.Brushes.Red;
            }

            // Формируем детальную информацию о расчетах для отображения в нижней области

            // Получаем первые 3 цифры как строку
            string firstThreeDigits = string.Join("", digits.Take(3));
            // Получаем последние 9 цифр как строку
            string lastNineDigits = string.Join("", digits.Skip(3).Take(9));

            // Создаем подробное описание расчета
            string details = $"Детали расчета:\n\n";
            details += $"Введенное число: {string.Join("", digits)}\n\n";
            details += $"Первые 3 десятичные цифры: {firstThreeDigits}\n";
            details += $"Произведение: {digits[0]} × {digits[1]} × {digits[2]} = {product}\n\n";
            details += $"Последние 9 десятичных цифр: {lastNineDigits}\n";
            details += $"Сумма: {string.Join(" + ", digits.Skip(3).Take(9))} = {sum}\n\n";
            details += $"Проверка: {product} {(isEqual ? "=" : "≠")} {sum}";

            // Устанавливаем сформированный текст в область деталей
            DetailsText.Text = details;
        }
    }
}