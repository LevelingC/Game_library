using System;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
                Console.WriteLine("Користувач: Леонід");
                Console.WriteLine("1 — показати всі записи");
                Console.WriteLine("2 — додати запис");
                Console.WriteLine("3 — знайти за умовою");
                Console.WriteLine("4 — змінити запис");
                Console.WriteLine("5 — видалити запис");
                Console.WriteLine("6 — зведена таблиця (таблиця на два входи)");
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт у CSV");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        // У лабораторній 7 пункт 1 слугує довідкою або виведенням структури, 
                        // а надалі тут буде вивід таблиці записів. Для звіту покажемо довідку (пункт 2 вимог рівня А).
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        // Табулювання функції, осмисленої для теми (наприклад, вартість за годину залежно від награних годин)
                        ShowTabulation();
                        Pause();
                        break;
                    case "3":
                        // Зведена таблиця на два входи вкладеними циклами (Рівень Б з підсумками та динамічним розміром)
                        ShowTwoInputTable();
                        Pause();
                        break;
                    case "4":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        Console.WriteLine("Цей пункт буде реалізовано в наступних лабораторних роботах.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }
        // Метод паузи та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Пункт 2 рівня А: Довідка про програму та сутність
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про програму ===");
            Console.WriteLine("Тема проєкту: Бібліотека комп'ютерних ігор");
            Console.WriteLine("Головна сутність: Гра (Game)");
            Console.WriteLine("Перелік полів запису:");
            Console.WriteLine("  1. Код (int) — унікальний ідентифікатор гри");
            Console.WriteLine("  2. Назва (string) — назва комп'ютерної гри");
            Console.WriteLine("  3. Студія (string) — студія-розробник");
            Console.WriteLine("  4. Код жанру (int) — код жанру з довідника");
            Console.WriteLine("  5. Рік виходу (int) — рік релізу гри");
            Console.WriteLine("  6. Ціна (double) — ціна гри (грн)");
            Console.WriteLine("  7. Годин награно (int) — загальний час гри");
            Console.WriteLine("  8. Оцінка (int) — оцінка користувача (від 1 до 10)");
            Console.WriteLine("Підсумкова величина: скільки грошей витрачено й скільки годин награно за жанрами.");
        }

        // Пункт 3 рівня А: Табулювання функції
        static void ShowTabulation()
        {
            Console.WriteLine("=== Табулювання функції ===");
            Console.WriteLine("Розрахунок умовної вартості однієї години гри: f(x) = Price / (Hours + 1)");
            Console.WriteLine("Де x — кількість награних годин (від 10 до 100 з кроком 15).");
            Console.WriteLine();
            double basePrice = 1200.0;
            double from = 10.0;
            double to = 100.0;
            double step = 15.0;
            Console.WriteLine($"{"Години (x)",12}{"Ціна за год. (грн)",20}");
            Console.WriteLine(new string('-', 34));
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double costPerHour = basePrice / (x + 1.0);
                Console.WriteLine($"{x,12:F1}{costPerHour,20:F2}");
            }
        }
        // Зведена таблиця на два входи з динамічними межами та підсумками
        static void ShowTwoInputTable()
        {
            Console.WriteLine("=== Зведена таблиця на два входи (Рівень Б) ===");
            Console.Write("Введіть кількість рядків (наприклад, категорії/років, від 1 до 10): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0 || rows > 20)
            {
                Console.WriteLine("Помилка: введено некоректну кількість рядків! Повернення в меню.");
                return;
            }
            Console.Write("Введіть кількість стовпців (наприклад, жанрів/оцінок, від 1 до 10): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0 || cols > 20)
            {
                Console.WriteLine("Помилка: введено некоректну кількість стовпців! Повернення в меню.");
                return;
            }
            Console.WriteLine();
            // Масив для збереження сум по стовпцях
            double[] colSums = new double[cols];
            // Виведення шапки таблиці
            Console.Write($"{"",8}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{c,10}");
            }
            Console.WriteLine($"{"Підсумок",12}");
            Console.WriteLine(new string('-', 8 + cols * 10 + 12));
            double grandTotal = 0.0;
            // Зовнішній цикл (рядки)
            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{r,8}");
                double rowSum = 0.0;
                // Внутрішній цикл (стовпці)
                for (int c = 1; c <= cols; c++)
                {
                    // Обчислення значення комірки (наприклад, умовні витрати або години)
                    double cellValue = r * 12 + c * 8;
                    Console.Write($"{cellValue,10:F0}");
                    rowSum += cellValue;
                    colSums[c - 1] += cellValue;
                }
                // Виведення підсумку рядка
                Console.WriteLine($"{rowSum,12:F0}");
                grandTotal += rowSum;
            }
            // Лінія роздільника перед підсумковим рядком
            Console.WriteLine(new string('-', 8 + cols * 10 + 12));
            // Виведення рядка підсумків по стовпцях
            Console.Write($"{"Підсумок",8}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],10:F0}");
            }
            // Загальний підсумок у правому нижньому куті
            Console.WriteLine($"{grandTotal,12:F0}");
        }
    }
}
