using System;
using System.Globalization;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int RatingCols = 10; // Оцінки 1..10 -> індекси стовпців 0..9

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Паралельні масиви фіксованої довжини головної сутності "Гра"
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

            // Паралельні масиви фіксованої довжини другої сутності — довідника "Жанр"
            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            SeedDefaultCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "2":
                        AddGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId, catIds, catNames, catActive, catCount);
                        Pause();
                        break;

                    case "3":
                        SearchByText(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "4":
                        SearchByPriceRange(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "5":
                        EditGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catActive, catCount);
                        Pause();
                        break;

                    case "6":
                        ShowGridMenu(genreIds, prices, ratings, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "7":
                        ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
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
                        SeedTestGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "13":
                        ShowAbout();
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
            Console.WriteLine("6 — зведена таблиця (жанри x оцінки)");
            Console.WriteLine("7 — довідник жанрів (перегляд / додавання / вимкнення)");
            Console.WriteLine("8 — підсумки бібліотеки");
            Console.WriteLine("9 — зберегти у файл");
            Console.WriteLine("10 — завантажити з файлу");
            Console.WriteLine("11 — експорт у CSV");
            Console.WriteLine("12 — заповнити тестовими даними (6 ігор)");
            Console.WriteLine("13 — інформація про проєкт");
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

        // ==========================================
        // ОБРОБКА РЯДКІВ, ПЕРЕВІРКА ТА ФОРМАТУВАННЯ
        // ==========================================

        // Прибирає пробіли по краях та стискає повторні пробіли до одного
        static string Normalize(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        // Перевіряє довжину, наявність щонайменше 2 літер і допустимі символи (літери, пробіл, '-', '\'')
        static bool IsValidTextField(string value, int minLen, int maxLen, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (value.Length < minLen)
            {
                errorMessage = $"Помилка: потрібно щонайменше {minLen} символи.";
                return false;
            }

            if (value.Length > maxLen)
            {
                errorMessage = $"Помилка: не більше {maxLen} символів.";
                return false;
            }

            int letterCount = 0;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool allowed = char.IsLetter(c) || c == ' ' || c == '-' || c == '\'' || c == '’';

                if (!allowed)
                {
                    errorMessage = "Помилка: дозволені лише літери, пробіли, дефіс (-) та апостроф (').";
                    return false;
                }

                if (char.IsLetter(c))
                {
                    letterCount++;
                }
            }

            if (letterCount < 2)
            {
                errorMessage = "Помилка: текст повинен містити щонайменше дві літери.";
                return false;
            }

            return true;
        }

        // Зчитує нормалізований та перевірений за змістом текстовий рядок
        static string ReadValidatedText(string prompt, int minLen, int maxLen)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine());

                if (IsValidTextField(normalized, minLen, maxLen, out string error))
                {
                    return normalized;
                }

                Console.WriteLine(error);
            }
        }

        // Зчитує необов'язковий текстовий рядок (Enter залишає поточне значення)
        static string ReadOptionalValidatedText(string prompt, int minLen, int maxLen, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(raw))
                {
                    return currentValue;
                }

                string normalized = Normalize(raw);
                if (IsValidTextField(normalized, minLen, maxLen, out string error))
                {
                    return normalized;
                }

                Console.WriteLine(error);
            }
        }

        // Доповнює короткий рядок пробілами або обрізає задовгий до width із символом '…'
        static string Fit(string? value, int width)
        {
            if (width <= 0)
            {
                return string.Empty;
            }

            string safe = Normalize(value);

            if (safe.Length <= width)
            {
                return safe.PadRight(width);
            }

            if (width == 1)
            {
                return "…";
            }

            return safe.Substring(0, width - 1) + "…";
        }

        // ==========================================
        // ДОВІДНИК ЖАНРІВ (ДРУГА СУТНІСТЬ)
        // ==========================================

        static void SeedDefaultCategories(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId)
        {
            string[] defaults = { "RPG", "Action", "Strategy", "MOBA", "Horror", "Indie" };

            for (int i = 0; i < defaults.Length && catCount < CatCapacity; i++)
            {
                catIds[catCount] = nextCatId;
                catNames[catCount] = Normalize(defaults[i]);
                catActive[catCount] = true;
                catCount++;
                nextCatId++;
            }
        }

        static int FindCategoryIndexById(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static string GetCategoryNameById(int[] catIds, string[] catNames, int catCount, int id)
        {
            int index = FindCategoryIndexById(catIds, catCount, id);
            if (index == -1)
            {
                return "(невідома)";
            }

            return catNames[index];
        }

        static void ManageCategories(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId)
        {
            Console.WriteLine("=== Довідник жанрів ===");
            Console.WriteLine("1 — переглянути всі позиції довідника");
            Console.WriteLine("2 — додати новий жанр");
            Console.WriteLine("3 — вимкнути / увімкнути жанр");
            int action = ReadInt("Оберіть дію (1–3): ", 1, 3);
            Console.WriteLine();

            if (action == 1)
            {
                ShowCategories(catIds, catNames, catActive, catCount, onlyActive: false);
            }
            else if (action == 2)
            {
                AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
            }
            else
            {
                ToggleCategoryActive(catIds, catNames, catActive, catCount);
            }
        }

        static void ShowCategories(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            bool onlyActive)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5} {"Назва жанру",-22} {"Статус",-12}");
            Console.WriteLine(new string('-', 42));

            int shown = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (onlyActive && !catActive[i])
                {
                    continue;
                }

                string status = catActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{catIds[i],5} {Fit(catNames[i], 22)} {status,-12}");
                shown++;
            }

            if (shown == 0)
            {
                Console.WriteLine("Активних жанрів немає.");
            }
        }

        static void AddCategory(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId)
        {
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений (досягнуто ліміт позицій).");
                return;
            }

            string name = ReadValidatedText("Введіть назву нового жанру: ", 2, 30);
            string normalizedNew = name.ToLower();

            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == normalizedNew)
                {
                    Console.WriteLine($"Жанр «{catNames[i]}» уже існує в довіднику (код {catIds[i]}).");
                    return;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;

            Console.WriteLine($"Додано жанр №{catIds[catCount - 1]}: «{catNames[catCount - 1]}».");
        }

        static void ToggleCategoryActive(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            ShowCategories(catIds, catNames, catActive, catCount, onlyActive: false);
            Console.WriteLine();

            int id = ReadInt("Введіть код жанру для зміни стану: ", 1, int.MaxValue);
            int index = FindCategoryIndexById(catIds, catCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Жанру з кодом №{id} не знайдено.");
                return;
            }

            catActive[index] = !catActive[index];
            string stateText = catActive[index] ? "активним" : "вимкненим";
            Console.WriteLine($"Жанр №{catIds[index]} («{catNames[index]}») тепер позначено як {stateText}.");
        }

        static int SelectActiveCategory(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            bool allowEmptyKeepCurrent,
            int currentGenreId)
        {
            bool hasActive = false;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    hasActive = true;
                    break;
                }
            }

            if (!hasActive)
            {
                Console.WriteLine("Увага: немає активних жанрів у довіднику.");
                return allowEmptyKeepCurrent ? currentGenreId : -1;
            }

            Console.WriteLine("Доступні активні жанри:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
                }
            }

            while (true)
            {
                string prompt = allowEmptyKeepCurrent
                    ? $"Оберіть код активного жанру [{currentGenreId} — {GetCategoryNameById(catIds, catNames, catCount, currentGenreId)}] (Enter — без змін): "
                    : "Оберіть код активного жанру: ";

                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (allowEmptyKeepCurrent && string.IsNullOrWhiteSpace(input))
                {
                    return currentGenreId;
                }

                if (!int.TryParse(input, out int chosenId))
                {
                    Console.WriteLine("Помилка: введіть цілий числовий код жанру.");
                    continue;
                }

                int idx = FindCategoryIndexById(catIds, catCount, chosenId);
                if (idx == -1)
                {
                    Console.WriteLine("Жанру з таким кодом не існує. Спробуйте ще раз.");
                    continue;
                }

                if (!catActive[idx])
                {
                    Console.WriteLine("Цей жанр вимкнено і недоступний для вибору. Оберіть активний жанр.");
                    continue;
                }

                return chosenId;
            }
        }

        // ==========================================
        // ЗВЕДЕНА ТАБЛИЦЯ У ДВОВИМІРНОМУ МАСИВІ
        // ==========================================

        static void ShowGridMenu(
            int[] genreIds,
            double[] prices,
            int[] ratings,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            Console.WriteLine("=== Зведена таблиця (Жанри x Оцінки 1..10) ===");
            Console.WriteLine("1 — кількість записів");
            Console.WriteLine("2 — сума цін (грн)");
            int modeChoice = ReadInt("Оберіть режим зведення (1–2): ", 1, 2);
            Console.WriteLine();

            bool sumByPrice = modeChoice == 2;
            double[,] grid = BuildSummaryGrid(genreIds, prices, ratings, count, catIds, catCount, sumByPrice);
            ShowSummaryGrid(grid, catNames, catCount, sumByPrice);
        }

        static double[,] BuildSummaryGrid(
            int[] genreIds,
            double[] prices,
            int[] ratings,
            int count,
            int[] catIds,
            int catCount,
            bool sumByPrice)
        {
            double[,] grid = new double[catCount, RatingCols];

            for (int k = 0; k < count; k++)
            {
                int row = FindCategoryIndexById(catIds, catCount, genreIds[k]);
                int col = ratings[k] - 1;

                if (row >= 0 && col >= 0 && col < RatingCols)
                {
                    grid[row, col] += sumByPrice ? prices[k] : 1.0;
                }
            }

            return grid;
        }

        static void ShowSummaryGrid(
            double[,] grid,
            string[] catNames,
            int catCount,
            bool sumByPrice)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній: зведену таблицю побудувати неможливо.");
                return;
            }

            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            int cellWidth = sumByPrice ? 9 : 6;
            int totalWidth = sumByPrice ? 11 : 8;

            string modeTitle = sumByPrice ? "Режим: сума цін, грн" : "Режим: кількість записів";
            Console.WriteLine(modeTitle);
            Console.WriteLine();

            Console.Write($"{"Жанр",-15}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{(j + 1).ToString().PadLeft(cellWidth)}");
            }
            Console.WriteLine($"{"Разом".PadLeft(totalWidth)}");

            int lineLen = 15 + cols * cellWidth + totalWidth;
            Console.WriteLine(new string('-', lineLen));

            double[] colTotals = new double[cols];
            double rowTotalsSum = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                string label = i < catNames.Length ? catNames[i] : "(жанр)";
                Console.Write(Fit(label, 15));

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;

                    string formatted = $"{val:F0}";
                    Console.Write(formatted.PadLeft(cellWidth));
                }

                string rowTotStr = sumByPrice ? $"{rowTotal:F2}" : $"{rowTotal:F0}";
                Console.WriteLine(rowTotStr.PadLeft(totalWidth));
                rowTotalsSum += rowTotal;
            }

            Console.WriteLine(new string('-', lineLen));
            Console.Write($"{"Разом",-15}");

            double colTotalsSum = 0;
            for (int j = 0; j < cols; j++)
            {
                colTotalsSum += colTotals[j];
                string colTotStr = $"{colTotals[j]:F0}";
                Console.Write(colTotStr.PadLeft(cellWidth));
            }

            string grandStr = sumByPrice ? $"{rowTotalsSum:F2}" : $"{rowTotalsSum:F0}";
            Console.WriteLine(grandStr.PadLeft(totalWidth));

            Console.WriteLine();
            Console.WriteLine("Перевірка підсумків:");
            Console.WriteLine($"  Сума підсумків рядків:  {rowTotalsSum:F2}");
            Console.WriteLine($"  Сума підсумків стовпців: {colTotalsSum:F2}");
            Console.WriteLine(Math.Abs(rowTotalsSum - colTotalsSum) < 1e-6
                ? "  Результат перевірки: суми рядків і стовпців збігаються."
                : "  Результат перевірки: виявлено розбіжність сум!");
        }

        // ==========================================
        // ПЕРЕГЛЯД, ПОШУК ТА ЗМІНА ЗАПИСІВ
        // ==========================================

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

        static void PrintGamesHeader(bool showMatchedColumn = false)
        {
            if (showMatchedColumn)
            {
                Console.WriteLine(
                    $"{"№",4} {"Назва",-22} {"Студія",-16} {"Жанр",-12} {"Рік",5} {"Ціна, грн",11} {"Годин",7} {"Оцінка",7} {"Збіг у полях",-24}");
                Console.WriteLine(new string('-', 119));
            }
            else
            {
                Console.WriteLine(
                    $"{"№",4} {"Назва",-22} {"Студія",-16} {"Жанр",-12} {"Рік",5} {"Ціна, грн",11} {"Годин",7} {"Оцінка",7}");
                Console.WriteLine(new string('-', 94));
            }
        }

        static void PrintGameRow(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int i,
            int[] catIds,
            string[] catNames,
            int catCount,
            string? matchedFields = null)
        {
            string genreName = GetCategoryNameById(catIds, catNames, catCount, genreIds[i]);

            if (matchedFields != null)
            {
                Console.WriteLine(
                    $"{ids[i],4} {Fit(titles[i], 22)} {Fit(studios[i], 16)} {Fit(genreName, 12)} {releaseYears[i],5} {prices[i],11:F2} {hoursPlayed[i],7} {ratings[i],7} {Fit(matchedFields, 24)}");
            }
            else
            {
                Console.WriteLine(
                    $"{ids[i],4} {Fit(titles[i], 22)} {Fit(studios[i], 16)} {Fit(genreName, 12)} {releaseYears[i],5} {prices[i],11:F2} {hoursPlayed[i],7} {ratings[i],7}");
            }
        }

        static void ShowGames(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            Console.WriteLine("=== Усі ігри в бібліотеці ===");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintGamesHeader();
            for (int i = 0; i < count; i++)
            {
                PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i, catIds, catNames, catCount);
            }
            Console.WriteLine(new string('-', 94));
            Console.WriteLine($"Усього записів: {count}.");
        }

        static bool MatchesQuery(string source, string query, bool startsWithOnly)
        {
            if (startsWithOnly)
            {
                return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string BuildMatchedFieldsLabel(
            string title,
            string studio,
            string genreName,
            string query,
            bool startsWithOnly)
        {
            string matched = string.Empty;

            if (MatchesQuery(title, query, startsWithOnly))
            {
                matched += "Назва";
            }

            if (MatchesQuery(studio, query, startsWithOnly))
            {
                matched += matched.Length > 0 ? ", Студія" : "Студія";
            }

            if (MatchesQuery(genreName, query, startsWithOnly))
            {
                matched += matched.Length > 0 ? ", Жанр" : "Жанр";
            }

            return matched;
        }

        // Пошук без урахування регістру й пробілів одразу за всіма текстовими полями
        static void SearchByText(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            Console.WriteLine("=== Пошук за текстом (усі текстові поля) ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, пошук неможливий.");
                return;
            }

            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine());

            if (query.Length == 0)
            {
                Console.WriteLine("Помилка: пошуковий запит порожній або містить лише пробіли.");
                return;
            }

            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("1 — будь-де в тексті");
            Console.WriteLine("2 — лише з початку значення");
            int mode = ReadInt("Оберіть режим (1–2): ", 1, 2);
            bool startsWithOnly = mode == 2;

            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                string genreName = GetCategoryNameById(catIds, catNames, catCount, genreIds[i]);
                string matchedFields = BuildMatchedFieldsLabel(titles[i], studios[i], genreName, query, startsWithOnly);

                if (matchedFields.Length > 0)
                {
                    if (!headerPrinted)
                    {
                        Console.WriteLine();
                        PrintGamesHeader(showMatchedColumn: true);
                        headerPrinted = true;
                    }

                    PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i, catIds, catNames, catCount, matchedFields);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 119));
            Console.WriteLine($"Знайдено записів: {foundCount}.");
        }

        static void SearchByPriceRange(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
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

                    PrintGameRow(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, i, catIds, catNames, catCount);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"Ігор з ціною в діапазоні [{minPrice:F2}; {maxPrice:F2}] грн не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 94));
            Console.WriteLine($"Знайдено записів у діапазоні: {foundCount}.");
        }

        static void EditGame(
            int[] ids,
            string[] titles,
            string[] studios,
            int[] genreIds,
            int[] releaseYears,
            double[] prices,
            int[] hoursPlayed,
            int[] ratings,
            int count,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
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

            titles[index] = ReadOptionalValidatedText($"Назва [{titles[index]}]: ", 2, 80, titles[index]);
            studios[index] = ReadOptionalValidatedText($"Студія [{studios[index]}]: ", 2, 50, studios[index]);
            genreIds[index] = SelectActiveCategory(catIds, catNames, catActive, catCount, allowEmptyKeepCurrent: true, currentGenreId: genreIds[index]);
            releaseYears[index] = ReadOptionalInt($"Рік виходу (1970–2026) [{releaseYears[index]}]: ", 1970, 2026, releaseYears[index]);
            prices[index] = ReadOptionalDouble($"Ціна, грн (0–20000) [{prices[index]:F2}]: ", 0, 20000, prices[index]);
            hoursPlayed[index] = ReadOptionalInt($"Годин награно (0–100000) [{hoursPlayed[index]}]: ", 0, 100000, hoursPlayed[index]);
            ratings[index] = ReadOptionalInt($"Оцінка (1–10) [{ratings[index]}]: ", 1, 10, ratings[index]);

            Console.WriteLine($"Запис №{ids[index]} успішно оновлено.");
        }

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
            ref int nextId,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            int selectedGenreId = SelectActiveCategory(catIds, catNames, catActive, catCount, allowEmptyKeepCurrent: false, currentGenreId: 0);
            if (selectedGenreId == -1)
            {
                return;
            }

            Console.WriteLine("=== Додавання нової гри ===");
            string title = ReadValidatedText("Назва гри: ", 2, 80);
            string studio = ReadValidatedText("Студія-розробник: ", 2, 50);
            int year = ReadInt("Рік виходу (1970–2026): ", 1970, 2026);
            double price = ReadDouble("Ціна, грн (0–20000): ", 0, 20000);
            int hours = ReadInt("Годин награно (0–100000): ", 0, 100000);
            int rating = ReadInt("Оцінка (1–10): ", 1, 10);

            ids[count] = nextId;
            titles[count] = title;
            studios[count] = studio;
            genreIds[count] = selectedGenreId;
            releaseYears[count] = year;
            prices[count] = price;
            hoursPlayed[count] = hours;
            ratings[count] = rating;

            count++;
            nextId++;

            string genreName = GetCategoryNameById(catIds, catNames, catCount, selectedGenreId);
            Console.WriteLine($"Додано гру №{ids[count - 1]}: «{titles[count - 1]}» ({genreName}).");
        }

        // ==========================================
        // ПІДСУМКИ, ТЕСТОВІ ДАНІ ТА ДОПОМІЖНІ МЕТОДИ
        // ==========================================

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
            ref int nextId,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            string[] sampleTitles =
            {
                "The Witcher 3",
                "Cyberpunk 2077",
                "Civilization VI",
                "Dota 2",
                "Resident Evil 4",
                "Hades"
            };
            string[] sampleStudios =
            {
                "CD Projekt Red",
                "CD Projekt Red",
                "Firaxis Games",
                "Valve",
                "Capcom",
                "Supergiant Games"
            };
            int[] sampleGenres = { 1, 1, 3, 4, 5, 6 };
            int[] sampleYears = { 2015, 2020, 2016, 2013, 2023, 2020 };
            double[] samplePrices = { 599.00, 1199.00, 899.00, 0.00, 1499.00, 499.00 };
            int[] sampleHours = { 140, 85, 210, 950, 32, 64 };
            int[] sampleRatings = { 10, 9, 9, 8, 9, 10 };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length && count < Capacity; i++)
            {
                int genreId = FindCategoryIndexById(catIds, catCount, sampleGenres[i]) != -1
                    ? sampleGenres[i]
                    : (catCount > 0 ? catIds[0] : 0);

                ids[count] = nextId++;
                titles[count] = Normalize(sampleTitles[i]);
                studios[count] = Normalize(sampleStudios[i]);
                genreIds[count] = genreId;
                releaseYears[count] = sampleYears[i];
                prices[count] = samplePrices[i];
                hoursPlayed[count] = sampleHours[i];
                ratings[count] = sampleRatings[i];
                count++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added} (усього у бібліотеці: {count}).");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Про проєкт ===");
            Console.WriteLine("Тема: Бібліотека комп'ютерних ігор");
            Console.WriteLine("Лабораторна робота № 13: Обробка рядків і символів засобами стандартної бібліотеки");
            Console.WriteLine("Репозиторій: https://github.com/LevelingC/Game_library");
        }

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

        static void ShowNotImplemented()
        {
            Console.WriteLine("Цей пункт буде реалізовано в наступних лабораторних роботах.");
        }

        static void ShowInvalidMenuChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }
    }
}