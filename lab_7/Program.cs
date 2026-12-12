using System;
using System.Globalization;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Паралельні масиви головної сутності "Гра"
            int[] ids = new int[Capacity];
            string[] titles = new string[Capacity];
            string[] studios = new string[Capacity];
            int[] genreIds = new int[Capacity];
            int[] releaseYears = new int[Capacity];
            double[] prices = new double[Capacity];
            int[] hoursPlayed = new int[Capacity];
            int[] ratings = new int[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
                        Pause();
                        break;

                    case "2":
                        AddGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId);
                        Pause();
                        break;

                    case "3":
                        SearchByText(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
                        Pause();
                        break;

                    case "4":
                        SearchByPriceRange(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
                        Pause();
                        break;

                    case "5":
                        EditGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
                        Pause();
                        break;

                    case "6":
                        DeleteGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count);
                        Pause();
                        break;

                    case "7":
                        ShowAbout();
                        Pause();
                        break;

                    case "8":
                        ShowSummaryStats(ids, prices, count);
                        Pause();
                        break;

                    case "9":
                    case "10":
                    case "11":
                        ShowNotImplemented();
                        Pause();
                        break;

                    case "12":
                        SeedTestGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId);
                        Pause();
                        break;

                    case "13":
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

        // Головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
            Console.WriteLine("Користувач: Леонід");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти за частиною тексту");
            Console.WriteLine("4 — знайти за діапазоном ціни");
            Console.WriteLine("5 — змінити запис за номером");
            Console.WriteLine("6 — видалити запис за номером");
            Console.WriteLine("7 — показати інформацію про проєкт");
            Console.WriteLine("8 — підсумки бібліотеки");
            Console.WriteLine("9 — зберегти у файл");
            Console.WriteLine("10 — завантажити з файлу");
            Console.WriteLine("11 — експорт у CSV");
            Console.WriteLine("12 — заповнити тестовими даними (6 ігор)");
            Console.WriteLine("13 — демонстрація передавання параметрів");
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

        // Лінійний пошук індексу запису за унікальним номером (ID)
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        // Виведення заголовка таблиці ігор
        static void PrintGamesHeader()
        {
            Console.WriteLine(
                $"{"№",4} {"Назва",-24} {"Студія",-18} {"Жанр",5} {"Рік",6} {"Ціна, грн",11} {"Годин",7} {"Оцінка",7}");
            Console.WriteLine(new string('-', 88));
        }

        // Виведення одного рядка таблиці за індексом i
        static void PrintGameRow(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int i)
        {
            Console.WriteLine(
                $"{ids[i],4} {titles[i],-24} {studios[i],-18} {genreIds[i],5} {releaseYears[i],6} {prices[i],11:F2} {hoursPlayed[i],7} {ratings[i],7}");
        }

        // Пошук за частиною текстового поля (назва або студія)
        static void SearchByText(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count)
        {
            Console.WriteLine("=== Пошук за частиною тексту ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, пошук неможливий.");
                return;
            }

            int fieldChoice = ReadInt("Шукати за: 1 — назвою гри, 2 — студією: ", 1, 2);
            string query = ReadText("Введіть фрагмент тексту для пошуку: ");

            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                bool isMatch = fieldChoice == 1
                    ? titles[i].Contains(query)
                    : studios[i].Contains(query);

                if (isMatch)
                {
                    if (!headerPrinted)
                    {
                        Console.WriteLine();
                        PrintGamesHeader();
                        headerPrinted = true;
                    }

                    PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"Знайдено записів: {foundCount}.");
        }

        // Пошук за діапазоном числового поля (ціна, грн)
        static void SearchByPriceRange(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count)
        {
            Console.WriteLine("=== Пошук за діапазоном ціни ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, пошук неможливий.");
                return;
            }

            double minPrice = ReadDouble("Введіть нижню межу ціни, грн (0–20000): ", 0, 20000);
            double maxPrice = ReadDouble("Введіть верхню межу ціни, грн (0–20000): ", 0, 20000);

            if (minPrice > maxPrice)
            {
                Console.WriteLine($"Помилка: нижня межа ({minPrice:F2}) не може бути більшою за верхню ({maxPrice:F2}).");
                return;
            }

            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= minPrice && prices[i] <= maxPrice)
                {
                    if (!headerPrinted)
                    {
                        Console.WriteLine();
                        PrintGamesHeader();
                        headerPrinted = true;
                    }

                    PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"Ігор з ціною в діапазоні [{minPrice:F2}; {maxPrice:F2}] грн не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"Знайдено записів у діапазоні: {foundCount}.");
        }

        // Зміна запису за номером (порожній Enter залишає поточне значення; номер не змінюється)
        static void EditGame(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count)
        {
            Console.WriteLine("=== Зміна запису ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, немає записів для зміни.");
                return;
            }

            int id = ReadInt("Введіть номер запису (ID): ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (номер не редагується). Натисніть Enter, щоб залишити поточне значення.");

            titles[index] = ReadOptionalText($"Назва [{titles[index]}]: ", titles[index]);
            studios[index] = ReadOptionalText($"Студія [{studios[index]}]: ", studios[index]);
            genreIds[index] = ReadOptionalInt($"Код жанру (1–6) [{genreIds[index]}]: ", 1, 6, genreIds[index]);
            releaseYears[index] = ReadOptionalInt($"Рік виходу (1970–2026) [{releaseYears[index]}]: ", 1970, 2026, releaseYears[index]);
            prices[index] = ReadOptionalDouble($"Ціна, грн (0–20000) [{prices[index]:F2}]: ", 0, 20000, prices[index]);
            hoursPlayed[index] = ReadOptionalInt($"Годин награно (0–100000) [{hoursPlayed[index]}]: ", 0, 100000, hoursPlayed[index]);
            ratings[index] = ReadOptionalInt($"Оцінка (1–10) [{ratings[index]}]: ", 1, 10, ratings[index]);

            Console.WriteLine($"Запис №{ids[index]} успішно оновлено.");
        }

        // Видалення запису за номером зі зсувом усіх паралельних масивів
        static void DeleteGame(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            ref int count)
        {
            Console.WriteLine("=== Видалення запису ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, видаляти нічого.");
                return;
            }

            int id = ReadInt("Введіть номер запису (ID) для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не знайдено.");
                return;
            }

            Console.Write($"Справді видалити запис №{ids[index]} («{titles[index]}»)? (так/ні): ");
            string? confirm = Console.ReadLine();

            if (confirm == null || confirm.Trim().ToLower() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            // Зсуваємо всі паралельні масиви вліво до count - 1, щоб не було порожнини
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                studios[i] = studios[i + 1];
                genreIds[i] = genreIds[i + 1];
                releaseYears[i] = releaseYears[i + 1];
                prices[i] = prices[i + 1];
                hoursPlayed[i] = hoursPlayed[i + 1];
                ratings[i] = ratings[i + 1];
            }

            count--;
            Console.WriteLine($"Запис №{id} видалено. Залишилося записів: {count}.");
        }

        // Рівень Б: обчислення підсумків за один прохід масиву через out-параметри
        static void CalculateLibrarySummary(
            int[] ids,
            double[] prices,
            int count,
            out int recordCount,
            out double totalPrice,
            out double minPrice,
            out int minPriceId,
            out double maxPrice,
            out int maxPriceId,
            out double averagePrice)
        {
            recordCount = count;
            totalPrice = 0;
            minPrice = 0;
            minPriceId = 0;
            maxPrice = 0;
            maxPriceId = 0;
            averagePrice = 0;

            if (count == 0)
            {
                return;
            }

            minPrice = prices[0];
            minPriceId = ids[0];
            maxPrice = prices[0];
            maxPriceId = ids[0];

            for (int i = 0; i < count; i++)
            {
                totalPrice += prices[i];

                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }

                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }
            }

            averagePrice = totalPrice / count;
        }

        // Виведення підсумків бібліотеки
        static void ShowSummaryStats(int[] ids, double[] prices, int count)
        {
            Console.WriteLine("=== Підсумки бібліотеки (за ціною ігор) ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє: підсумки не обчислюються (записів: 0).");
                return;
            }

            CalculateLibrarySummary(
                ids,
                prices,
                count,
                out int recordCount,
                out double totalPrice,
                out double minPrice,
                out int minPriceId,
                out double maxPrice,
                out int maxPriceId,
                out double averagePrice);

            Console.WriteLine($"Кількість записів: {recordCount}");
            Console.WriteLine($"Загальна вартість ігор: {totalPrice:F2} грн");
            Console.WriteLine($"Найменша ціна: {minPrice:F2} грн (запис №{minPriceId})");
            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} грн (запис №{maxPriceId})");
            Console.WriteLine($"Середня ціна: {averagePrice:F2} грн");
        }

        // Додавання нового запису гри у паралельні масиви
        static void AddGame(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            ref int count,
            ref int nextId)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            Console.WriteLine("=== Додавання нової гри ===");
            string title = ReadText("Назва гри: ");
            string studio = ReadText("Студія-розробник: ");
            int genreId = ReadInt("Код жанру (1-RPG, 2-Action, 3-Strategy, 4-MOBA, 5-Horror, 6-Indie): ", 1, 6);
            int year = ReadInt("Рік виходу (1970–2026): ", 1970, 2026);
            double price = ReadDouble("Ціна, грн (0–20000): ", 0, 20000);
            int hours = ReadInt("Годин награно (0–100000): ", 0, 100000);
            int rating = ReadInt("Оцінка (1–10): ", 1, 10);

            ids[count] = nextId;
            titles[count] = title;
            studios[count] = studio;
            genreIds[count] = genreId;
            releaseYears[count] = year;
            prices[count] = price;
            hoursPlayed[count] = hours;
            ratings[count] = rating;

            count++;
            nextId++;

            Console.WriteLine($"Додано гру №{ids[count - 1]}: «{titles[count - 1]}».");
        }

        // Виведення всіх записів таблицею та підсумків теми
        static void ShowGames(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count)
        {
            Console.WriteLine("=== Бібліотека ігор ===");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintGamesHeader();

            for (int i = 0; i < count; i++)
            {
                PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i);
            }

            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"Записів: {count}.");

            CalculateLibraryTotals(prices, hoursPlayed, count, out double totalSpent, out int totalHours);
            Console.WriteLine($"Загальні витрати на бібліотеку: {totalSpent:F2} грн");
            Console.WriteLine($"Загальна кількість награних годин: {totalHours} год");
        }

        // Обчислення загальних витрат і награних годин
        static void CalculateLibraryTotals(double[] prices, int[] hoursPlayed, int count, out double totalSpent, out int totalHours)
        {
            totalSpent = 0;
            totalHours = 0;

            if (count == 0)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                totalSpent += prices[i];
                totalHours += hoursPlayed[i];
            }
        }

        // Тестове заповнення 6 готовими записами ігор
        static void SeedTestGames(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            ref int count,
            ref int nextId)
        {
            string[] sampleTitles =
            {
                "The Witcher 3",
                "Dota 2",
                "Dead by Daylight",
                "Cyberpunk 2077",
                "S.T.A.L.K.E.R. 2",
                "Hades"
            };

            string[] sampleStudios =
            {
                "CD Projekt Red",
                "Valve",
                "Behaviour",
                "CD Projekt Red",
                "GSC Game World",
                "Supergiant Games"
            };

            int[] sampleGenres = { 1, 4, 5, 1, 2, 6 };
            int[] sampleYears = { 2015, 2013, 2016, 2020, 2024, 2020 };
            double[] samplePrices = { 899.00, 0.00, 429.00, 1099.00, 1399.00, 515.00 };
            int[] sampleHours = { 185, 1420, 96, 130, 74, 65 };
            int[] sampleRatings = { 10, 9, 8, 9, 9, 10 };

            int added = 0;

            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, додано лише частину тестових записів.");
                    break;
                }

                ids[count] = nextId;
                titles[count] = sampleTitles[i];
                studios[count] = sampleStudios[i];
                genreIds[count] = sampleGenres[i];
                releaseYears[count] = sampleYears[i];
                prices[count] = samplePrices[i];
                hoursPlayed[count] = sampleHours[i];
                ratings[count] = sampleRatings[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в бібліотеці: {count}.");
        }

        // Інформація про проєкт
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про програму ===");
            Console.WriteLine("Тема: Бібліотека комп'ютерних ігор");
            Console.WriteLine("Головна сутність: Гра");
            Console.WriteLine("Довідник: Жанр");
            Console.WriteLine("Поля: Код (int), Назва (string), Студія (string), Код жанру (int),");
            Console.WriteLine("      Рік виходу (int), Ціна (double), Годин награно (int), Оцінка (int)");
            Console.WriteLine("Підсумок: загальні витрати та награні години");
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

        // Зчитування непорожнього текстового рядка
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        // Зчитування тексту для редагування (порожній Enter залишає поточне значення)
        static string ReadOptionalText(string prompt, string currentValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }

            return input.Trim();
        }

        // Зчитування дійсного числа для редагування (порожній Enter залишає поточне значення)
        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть числове значення або натисніть Enter.");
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

        // Зчитування цілого числа для редагування (порожній Enter залишає поточне значення)
        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число або натисніть Enter.");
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