using System;
using System.Globalization;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            const int Capacity = 100;
            double[] values = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        double from = ReadDouble("Введіть початок (10–100): ", 10, 100);
                        double to = ReadDouble("Введіть кінець: ", from, 100);
                        double step = ReadDouble("Введіть крок (0.1–100): ", 0.1, 100);

                        ShowTabulation(from, to, step);
                        Pause();
                        break;

                    case "3":
                        int rows = ReadInt("Введіть кількість рядків (1–20): ", 1, 20);
                        int cols = ReadInt("Введіть кількість стовпців (1–20): ", 1, 20);

                        PrintTwoInputTable(rows, cols);
                        Pause();
                        break;

                    case "4":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        ShowNotImplemented();
                        Pause();
                        break;

                    case "10":
                        if (count == Capacity)
                        {
                            Console.WriteLine("Місця більше немає.");
                        }
                        else
                        {
                            double newValue = ReadDouble("Введіть нове значення: ", 0, 1000000);
                            AddValue(values, ref count, newValue, Capacity);

                            Console.WriteLine("Значення додано.");
                            Console.WriteLine("Кількість елементів: " + count);
                        }
                        Pause();
                        break;

                    case "11":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній. Немає чого видаляти.");
                        }
                        else
                        {
                            ShowValues(values, count);
                            int number = ReadInt("Введіть номер елемента для видалення: ", 1, count);
                            RemoveAt(values, ref count, number - 1);
                        }
                        Pause();
                        break;

                    case "12":
                        ShowStatistics(values, count);
                        Pause();
                        break;

                    case "13":
                        ShowValues(values, count);
                        Pause();
                        break;

                    case "14":
                        ShowPassingDemo();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;

                    default:
                        ShowInvalidMenuChoice();
                        Pause();
                        break;
                }
            }
        }

        // Виведення меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
            Console.WriteLine("Користувач: Леонід");
            Console.WriteLine("1 — показати інформацію про проєкт");
            Console.WriteLine("2 — табулювання функції");
            Console.WriteLine("3 — зведена таблиця на два входи");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — зведена статистика");
            Console.WriteLine("7 — зберегти у файл");
            Console.WriteLine("8 — завантажити з файлу");
            Console.WriteLine("9 — експорт у CSV");
            Console.WriteLine("10 — додати значення");
            Console.WriteLine("11 — видалити значення за номером");
            Console.WriteLine("12 — показати статистику масиву");
            Console.WriteLine("13 — показати всі значення масиву");
            Console.WriteLine("14 — демонстрація передавання параметрів");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Інформація про проєкт
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про програму ===");
            Console.WriteLine("Тема: Бібліотека комп'ютерних ігор");
            Console.WriteLine("Головна сутність: Гра");
            Console.WriteLine("Довідник: Жанр");
            Console.WriteLine("Код (int)");
            Console.WriteLine("Назва (string)");
            Console.WriteLine("Студія (string)");
            Console.WriteLine("Код жанру (int)");
            Console.WriteLine("Рік виходу (int)");
            Console.WriteLine("Ціна (double)");
            Console.WriteLine("Годин награно (int)");
            Console.WriteLine("Оцінка (int)");
            Console.WriteLine("Підсумок: витрати та години за жанрами");
        }

        // Обчислення вартості однієї години гри
        static double CalculateCost(double price, double hours)
        {
            return price / (hours + 1);
        }

        // Табулювання функції
        static void ShowTabulation(double from, double to, double step)
        {
            Console.WriteLine("=== Табулювання функції ===");
            Console.WriteLine("Розрахунок вартості однієї години гри");
            Console.WriteLine("Функція: f(x) = 1200 / (x + 1)");

            PrintTable(from, to, step);
        }

        // Виведення таблиці табулювання
        static void PrintTable(double from, double to, double step)
        {
            Console.WriteLine();
            Console.WriteLine($"{"Години (x)",12}{"Ціна за год. (грн)",20}");
            Console.WriteLine(new string('-', 34));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double result = CalculateCost(1200, x);
                Console.WriteLine($"{x,12:F2}{result,20:F2}");
            }
        }

        // Побудова таблиці на два входи
        static void PrintTwoInputTable(int rows, int cols)
        {
            double[] colSums = new double[cols];

            Console.WriteLine();
            Console.Write($"{"",8}");

            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{c,10}");
            }

            Console.WriteLine($"{"Підсумок",12}");
            Console.WriteLine(new string('-', 8 + cols * 10 + 12));

            double grandTotal = 0;

            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{r,8}");
                double rowSum = 0;

                for (int c = 1; c <= cols; c++)
                {
                    double cellValue = r * 12 + c * 8;
                    Console.Write($"{cellValue,10:F0}");

                    rowSum += cellValue;
                    colSums[c - 1] += cellValue;
                }

                Console.WriteLine($"{rowSum,12:F0}");
                grandTotal += rowSum;
            }

            Console.WriteLine(new string('-', 8 + cols * 10 + 12));
            Console.Write($"{"Підсумок",8}");

            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],10:F0}");
            }

            Console.WriteLine($"{grandTotal,12:F0}");
        }

        // Додавання значення до масиву з оновленням лічильника через ref
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        // Виведення масиву з номерами
        static void ShowValues(double[] values, int count)
        {
            Console.WriteLine("=== Список значень ===");

            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"Номер",10}{"Значення",15}");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,10}{values[i],15:F2}");
            }

            Console.WriteLine("Кількість елементів: " + count);
        }

        // Видалення елемента зі зсувом вліво
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер елемента.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;

            Console.WriteLine("Елемент видалено.");
            Console.WriteLine("Кількість елементів: " + count);
        }

        // Обчислення суми та середнього через out
        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        // Пошук максимального значення та його індексу через out
        static void FindMax(double[] values, int count, out double max, out int maxIndex)
        {
            max = 0;
            maxIndex = -1;

            if (count == 0)
            {
                return;
            }

            max = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    maxIndex = i;
                }
            }
        }

        // Виведення статистики
        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній. Немає статистики.");
                return;
            }

            Statistics(values, count, out double sum, out double average);
            FindMax(values, count, out double max, out int maxIndex);

            Console.WriteLine("=== Статистика масиву ===");
            Console.WriteLine("Кількість елементів: " + count);
            Console.WriteLine($"Сума: {sum:F2}");
            Console.WriteLine($"Середнє значення: {average:F2}");
            Console.WriteLine($"Максимальне значення: {max:F2}");
            Console.WriteLine($"Номер максимального елемента: {maxIndex + 1}");
        }

        // Демонстрація передавання int за значенням
        static void ChangeNumber(int number)
        {
            number = 999;
        }

        // Демонстрація зміни елемента масиву
        static void ChangeArray(double[] numbers)
        {
            if (numbers.Length > 0)
            {
                numbers[0] = 999;
            }
        }

        // Демонстрація різниці між значимим типом і масивом
        static void ShowPassingDemo()
        {
            int number = 5;

            Console.WriteLine("Передавання int:");
            Console.WriteLine("До виклику методу: " + number);
            ChangeNumber(number);
            Console.WriteLine("Після виклику методу: " + number);

            double[] numbers = { 5, 10, 15 };

            Console.WriteLine();
            Console.WriteLine("Передавання масиву:");
            Console.WriteLine("До виклику методу: " + numbers[0]);
            ChangeArray(numbers);
            Console.WriteLine("Після виклику методу: " + numbers[0]);
        }

        // Введення дійсного числа
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть числове значення.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Число повинно бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Введення цілого числа
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Число повинно бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Повідомлення про нереалізовані пункти
        static void ShowNotImplemented()
        {
            Console.WriteLine("Цей пункт буде реалізовано в наступних лабораторних роботах.");
        }

        // Неправильний вибір меню
        static void ShowInvalidMenuChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }
    }
}