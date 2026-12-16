using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 50;
        const int RatingCols = 10; // Оцінки 1..10 -> індекси стовпців 0..9

        const string CsvSeparator = ";";
        const int CsvColumns = 8; // Номер;Назва;Студія;КодЖанру;Рік;Ціна;Годин;Оцінка

        static bool hasUnsavedChanges = false;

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

            // Паралельні масиви фіксованої довжини третьої сутності — "Користувач"
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;
            int currentUserIndex = -1;

            // Виводимо повні шляхи до файлів даних при старті
            PrintDataPaths();
            Console.WriteLine();

            // Заповнюємо базові значення перед завантаженням файлів
            SeedDefaultCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            // Автоматичне завантаження усіх трьох сутностей у правильному порядку:
            // 1) довідник жанрів, 2) ігри, 3) користувачі
            LoadAll(
                ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId,
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            hasUnsavedChanges = false;

            Console.WriteLine();
            bool running = true;

            while (running)
            {
                if (currentUserIndex < 0)
                {
                    ShowAuthMenu();
                    string? authChoice = Console.ReadLine();
                    Console.WriteLine();

                    switch (authChoice)
                    {
                        case "1":
                            currentUserIndex = Login(logins, passwordHashes, userActive, userCount);
                            if (currentUserIndex >= 0)
                            {
                                Console.WriteLine($"Вхід успішний. Вітаємо, {fullNames[currentUserIndex]} ({roles[currentUserIndex]})!");
                                Pause();
                            }
                            else
                            {
                                Pause();
                            }
                            break;

                        case "2":
                            if (Register(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId))
                            {
                                hasUnsavedChanges = true;
                            }
                            Pause();
                            break;

                        case "0":
                            if (PromptSaveIfUnsaved(
                                ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count,
                                catIds, catNames, catActive, catCount,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount))
                            {
                                running = false;
                                Console.WriteLine("До побачення!");
                            }
                            break;

                        default:
                            ShowInvalidMenuChoice();
                            Pause();
                            break;
                    }

                    continue;
                }

                string currentRole = roles[currentUserIndex];
                bool isAdmin = currentRole == "адміністратор";

                ShowMenu(logins[currentUserIndex], fullNames[currentUserIndex], currentRole, isAdmin);
                string? choice = Console.ReadLine();
                Console.WriteLine();

                if (choice == "0")
                {
                    if (PromptSaveIfUnsaved(
                        ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count,
                        catIds, catNames, catActive, catCount,
                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount))
                    {
                        currentUserIndex = -1;
                        Console.WriteLine("Ви вийшли з акаунта.");
                        Pause();
                    }
                    continue;
                }

                if (!isAdmin && (choice == "2" || choice == "5" || choice == "7" || choice == "12" || choice == "14"))
                {
                    Console.WriteLine("Доступ заборонено: ця дія доступна лише адміністратору.");
                    Pause();
                    continue;
                }

                switch (choice)
                {
                    case "1":
                        ShowGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount, currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    case "2":
                        AddGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId, catIds, catNames, catActive, catCount, currentUserIndex, roles, userActive, userCount);
                        Pause();
                        break;

                    case "3":
                        SearchByText(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount, currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    case "4":
                        SearchByPriceRange(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catCount, currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    case "5":
                        EditGame(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count, catIds, catNames, catActive, catCount, currentUserIndex, roles, userActive, userCount);
                        Pause();
                        break;

                    case "6":
                        ShowGridMenu(genreIds, prices, ratings, count, catIds, catNames, catCount, currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    case "7":
                        ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, currentUserIndex, roles, userActive, userCount);
                        Pause();
                        break;

                    case "8":
                        ShowSummaryStats(ids, prices, count, currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    case "9":
                        SaveAllMenu(
                            ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count,
                            catIds, catNames, catActive, catCount,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            currentUserIndex, userActive);
                        Pause();
                        break;

                    case "10":
                        LoadAllMenu(
                            ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId,
                            catIds, catNames, catActive, ref catCount, ref nextCatId,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                            ref currentUserIndex);
                        Pause();
                        break;

                    case "11":
                        CsvMenu(
                            ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings,
                            ref count, ref nextId,
                            catIds, catNames, catCount,
                            currentUserIndex, userActive, userCount, roles);
                        Pause();
                        break;

                    case "12":
                        SeedTestGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId, catIds, catNames, catCount, currentUserIndex, roles, userActive, userCount);
                        Pause();
                        break;

                    case "13":
                        ShowAbout();
                        Pause();
                        break;

                    case "14":
                        ShowUsers(userIds, logins, fullNames, roles, userActive, userCount, currentUserIndex);
                        Pause();
                        break;

                    case "15":
                        ChangePassword(passwordHashes, userActive, userCount, currentUserIndex);
                        Pause();
                        break;

                    case "16":
                        AnalyzeStringBytes(currentUserIndex, userActive, userCount);
                        Pause();
                        break;

                    default:
                        ShowInvalidMenuChoice();
                        Pause();
                        break;
                }
            }
        }

        // ==========================================
        // ЗБЕРЕЖЕННЯ ТА ЗАВАНТАЖЕННЯ ФАЙЛІВ (ЛР №15)
        // ==========================================

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PrintDataPaths()
        {
            Console.WriteLine("Шляхи до файлів даних:");
            Console.WriteLine($"  Довідник жанрів: {PathTo("genres.txt")}");
            Console.WriteLine($"  Записи ігор:     {PathTo("games.txt")}");
            Console.WriteLine($"  Користувачі:     {PathTo("users.txt")}");
            Console.WriteLine($"  CSV-файл ігор:   {PathTo("games.csv")}");
        }

        static void SaveAllMenu(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount,
            int currentUserIndex, bool[] sessionActive)
        {
            if (!IsSessionValid(currentUserIndex, sessionActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Збереження даних у текстові файли ===");
            SaveAll(
                ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count,
                catIds, catNames, catActive, catCount,
                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
        }

        static void LoadAllMenu(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, ref int count, ref int nextId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            ref int currentUserIndex)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Завантаження даних із текстових файлів ===");
            LoadAll(
                ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId,
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            currentUserIndex = -1;
            hasUnsavedChanges = false;
            Console.WriteLine("Дані оновлено. Виконайте вхід знову для продовження роботи.");
        }

        static bool PromptSaveIfUnsaved(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            while (true)
            {
                Console.Write("Є незбережені зміни. Зберегти перед виходом? (y/n): ");
                string ans = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                if (ans == "y" || ans == "yes" || ans == "д" || ans == "так")
                {
                    Console.WriteLine();
                    SaveAll(
                        ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count,
                        catIds, catNames, catActive, catCount,
                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
                    return true;
                }

                if (ans == "n" || ans == "no" || ans == "н" || ans == "ні")
                {
                    return true;
                }

                Console.WriteLine("Введіть «y» (так) або «n» (ні).");
            }
        }

        static void SaveAll(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            bool okCats = SaveCategories(catIds, catNames, catActive, catCount);
            bool okGames = SaveGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
            bool okUsers = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);

            if (okCats && okGames && okUsers)
            {
                hasUnsavedChanges = false;
            }
        }

        static void LoadAll(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, ref int count, ref int nextId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            // 1. Спочатку завантажуємо довідник жанрів
            LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            // 2. Потім завантажуємо записи ігор (з перевіркою жанру у довіднику)
            LoadGames(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, ref count, ref nextId, catIds, catCount);

            // 3. Наостанок завантажуємо користувачів
            LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
        }

        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string path = PathTo("genres.txt");
            string[] lines = new string[catCount];

            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + catActive[i].ToString(CultureInfo.InvariantCulture);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено жанрів: {catCount} ({path}).");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти genres.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string path = PathTo("genres.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл genres.txt не знайдено — використовуємо стандартний довідник.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (catCount == CatCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                {
                    continue;
                }

                string name = Normalize(parts[1]);
                if (name.Length == 0)
                {
                    continue;
                }

                if (!bool.TryParse(parts[2], out bool active))
                {
                    continue;
                }

                catIds[catCount] = id;
                catNames[catCount] = name;
                catActive[catCount] = active;
                catCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextCatId = maxId + 1;
            Console.WriteLine($"Завантажено жанрів: {catCount} з genres.txt.");
        }

        static bool SaveGames(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, int count)
        {
            string path = PathTo("games.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + titles[i] + ";"
                    + studios[i] + ";"
                    + genreIds[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + releaseYears[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + prices[i].ToString("F2", CultureInfo.InvariantCulture) + ";"
                    + hoursPlayed[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + ratings[i].ToString(CultureInfo.InvariantCulture);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено ігор: {count} ({path}).");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти games.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadGames(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings,
            ref int count, ref int nextId, int[] validCatIds, int catCount)
        {
            string path = PathTo("games.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл games.txt не знайдено — починаємо з порожнього списку ігор.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == Capacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                {
                    continue;
                }

                string title = Normalize(parts[1]);
                string studio = Normalize(parts[2]);
                if (title.Length == 0 || studio.Length == 0)
                {
                    continue;
                }

                if (!int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int genreId)
                    || FindCategoryIndexById(validCatIds, catCount, genreId) == -1)
                {
                    continue;
                }

                if (!int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int year)
                    || year < 1970 || year > 2026)
                {
                    continue;
                }

                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)
                    || price < 0 || price > 20000)
                {
                    continue;
                }

                if (!int.TryParse(parts[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hours)
                    || hours < 0 || hours > 100000)
                {
                    continue;
                }

                if (!int.TryParse(parts[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out int rating)
                    || rating < 1 || rating > 10)
                {
                    continue;
                }

                ids[count] = id;
                titles[count] = title;
                studios[count] = studio;
                genreIds[count] = genreId;
                releaseYears[count] = year;
                prices[count] = price;
                hoursPlayed[count] = hours;
                ratings[count] = rating;
                count++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено ігор: {count} з games.txt.");
        }

        static bool SaveUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + logins[i] + ";"
                    + passwordHashes[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + fullNames[i] + ";"
                    + roles[i] + ";"
                    + userActive[i].ToString(CultureInfo.InvariantCulture);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} ({path}).");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти users.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено — буде створено акаунт адміністратора.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (userCount == UserCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                {
                    continue;
                }

                string login = Normalize(parts[1]);
                string fullName = Normalize(parts[3]);
                string role = Normalize(parts[4]);

                if (login.Length == 0 || fullName.Length == 0 || role.Length == 0)
                {
                    continue;
                }

                if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hash))
                {
                    continue;
                }

                if (!bool.TryParse(parts[5], out bool active))
                {
                    continue;
                }

                userIds[userCount] = id;
                logins[userCount] = login;
                passwordHashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;
                userCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount} з users.txt.");
        }

        // ==========================================
        // ЕКСПОРТ ТА ІМПОРТ CSV (ЛР №16)
        // ==========================================

        static void CsvMenu(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings,
            ref int count, ref int nextId,
            int[] catIds, string[] catNames, int catCount,
            int currentUserIndex, bool[] userActive, int userCount, string[] roles)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Робота з CSV (games.csv) ===");
            Console.WriteLine("1 — експортувати ігри у CSV");
            Console.WriteLine("2 — імпортувати ігри з CSV");
            Console.Write("Оберіть дію (1–2): ");
            string? action = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (action == "1")
            {
                ExportGamesCsv(ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings, count);
            }
            else if (action == "2")
            {
                if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
                {
                    return;
                }

                ImportGamesCsv(
                    ids, titles, studios, genreIds, releaseYears, prices, hoursPlayed, ratings,
                    ref count, ref nextId, catIds, catCount);
            }
            else
            {
                Console.WriteLine("Невідома дія.");
            }
        }

        static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            bool needQuotes = value.Contains(CsvSeparator)
                              || value.Contains("\"")
                              || value.Contains("\n")
                              || value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }

            // Спочатку подвоюємо внутрішні лапки, потім огортаємо у зовнішні
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Розбір рядка CSV на масив фіксованої довжини з підтримкою лапок і подвоєних лапок
        static bool TrySplitCsvLine(string line, out string[] fields)
        {
            fields = new string[CsvColumns];
            int fieldIndex = 0;
            bool inQuotes = false;
            StringBuilder current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];

                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (!inQuotes && ch.ToString() == CsvSeparator)
                {
                    if (fieldIndex >= CsvColumns - 1)
                    {
                        fields = new string[fieldIndex + 2];
                        return false;
                    }

                    fields[fieldIndex] = current.ToString();
                    fieldIndex++;
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            if (inQuotes)
            {
                return false;
            }

            if (fieldIndex != CsvColumns - 1)
            {
                fields = new string[fieldIndex + 1];
                return false;
            }

            fields[fieldIndex] = current.ToString();
            return true;
        }

        static void ExportGamesCsv(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings, int count)
        {
            string path = PathTo("games.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(CsvSeparator,
                "Номер", "Назва", "Студія", "КодЖанру", "Рік", "Ціна", "Годин", "Оцінка");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(titles[i]),
                    EscapeCsv(studios[i]),
                    genreIds[i].ToString(CultureInfo.InvariantCulture),
                    releaseYears[i].ToString(CultureInfo.InvariantCulture),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    hoursPlayed[i].ToString(CultureInfo.InvariantCulture),
                    ratings[i].ToString(CultureInfo.InvariantCulture));
            }

            try
            {
                File.WriteAllLines(path, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                Console.WriteLine($"Експортовано записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папки для збереження файлу не існує.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у цей файл або папку.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося записати CSV: {ex.Message}");
                Console.WriteLine("Можливо, файл відкритий у Excel або LibreOffice.");
            }
        }

        static void ImportGamesCsv(
            int[] ids, string[] titles, string[] studios, int[] genreIds,
            int[] releaseYears, double[] prices, int[] hoursPlayed, int[] ratings,
            ref int count, ref int nextId, int[] validCatIds, int catCount)
        {
            string path = PathTo("games.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: файл не знайдено ({path}).");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: вказаної папки не існує.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання цього файлу.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати CSV: {ex.Message}");
                Console.WriteLine("Можливо, файл заблокований іншою програмою.");
                return;
            }

            Console.WriteLine("Режим імпорту:");
            Console.WriteLine("1 — додати до наявних записів");
            Console.WriteLine("2 — замінити всі наявні записи");
            Console.Write("Ваш вибір: ");
            string mode = (Console.ReadLine() ?? "1").Trim();

            if (mode == "2")
            {
                count = 0;
            }
            else if (mode != "1")
            {
                Console.WriteLine("Невідомий вибір. Використано режим «додати до наявних».");
            }

            int startIndex = 0;
            if (lines.Length > 0)
            {
                string firstLine = lines[0].TrimStart('\uFEFF');
                if (TrySplitCsvLine(firstLine, out string[] firstFields))
                {
                    if (!int.TryParse(firstFields[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                    {
                        startIndex = 1; // Перший рядок — заголовок
                    }
                }
                else if (firstLine.Length > 0 && !char.IsDigit(firstLine[0]))
                {
                    startIndex = 1;
                }
            }

            int maxId = 0;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] > maxId)
                {
                    maxId = ids[i];
                }
            }

            int readRows = 0;
            int acceptedRows = 0;
            int rejectedRows = 0;
            int overflowRows = 0;

            string[] rejectReasons = new string[lines.Length];
            int rejectCount = 0;

            for (int i = startIndex; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string raw = lines[i];

                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                readRows++;

                if (!TrySplitCsvLine(raw, out string[] parts))
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: полів {parts.Length} замість {CsvColumns} або незакриті лапки";
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: «{parts[0].Trim()}» не є числом (Номер)";
                    continue;
                }

                string title = Normalize(parts[1]);
                string studio = Normalize(parts[2]);
                if (title.Length == 0 || studio.Length == 0)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: порожня назва гри або студія";
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int genreId)
                    || FindCategoryIndexById(validCatIds, catCount, genreId) == -1)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: невідомий код жанру «{parts[3].Trim()}»";
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int year)
                    || year < 1970 || year > 2026)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректний рік «{parts[4].Trim()}»";
                    continue;
                }

                if (!double.TryParse(parts[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price)
                    || price < 0 || price > 20000)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректна ціна «{parts[5].Trim()}»";
                    continue;
                }

                if (!int.TryParse(parts[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int hours)
                    || hours < 0 || hours > 100000)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректна кількість годин «{parts[6].Trim()}»";
                    continue;
                }

                if (!int.TryParse(parts[7].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int rating)
                    || rating < 1 || rating > 10)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректна оцінка «{parts[7].Trim()}»";
                    continue;
                }

                if (count >= Capacity)
                {
                    overflowRows++;
                    continue;
                }

                ids[count] = id;
                titles[count] = title;
                studios[count] = studio;
                genreIds[count] = genreId;
                releaseYears[count] = year;
                prices[count] = price;
                hoursPlayed[count] = hours;
                ratings[count] = rating;
                count++;
                acceptedRows++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextId = maxId + 1;
            if (acceptedRows > 0 || mode == "2")
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine();
            Console.WriteLine("=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Прочитано рядків: {readRows}");
            Console.WriteLine($"Прийнято: {acceptedRows}");
            Console.WriteLine($"Відкинуто: {rejectedRows}");

            for (int i = 0; i < rejectCount; i++)
            {
                Console.WriteLine($"  - {rejectReasons[i]}");
            }

            if (overflowRows > 0)
            {
                Console.WriteLine($"Не помістилося через ліміт сховища ({Capacity}): {overflowRows}");
            }
        }

        // Меню входу та реєстрації
        static void ShowAuthMenu()
        {
            Console.WriteLine("=== Бібліотека комп'ютерних ігор — Вхід ===");
            Console.WriteLine("1 — увійти");
            Console.WriteLine("2 — зареєструватися");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Головне меню з урахуванням ролі
        static void ShowMenu(string login, string fullName, string role, bool isAdmin)
        {
            Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
            Console.WriteLine($"Користувач: {fullName} ({login}) | Роль: {role}");
            if (hasUnsavedChanges)
            {
                Console.WriteLine("Увага: є незбережені зміни!");
            }
            Console.WriteLine("1 — показати всі записи");
            if (isAdmin)
            {
                Console.WriteLine("2 — додати запис");
            }
            Console.WriteLine("3 — знайти за частиною тексту");
            Console.WriteLine("4 — знайти за діапазоном ціни");
            if (isAdmin)
            {
                Console.WriteLine("5 — змінити запис за номером");
            }
            Console.WriteLine("6 — зведена таблиця (жанри x оцінки)");
            if (isAdmin)
            {
                Console.WriteLine("7 — довідник жанрів (перегляд / додавання / вимкнення)");
            }
            Console.WriteLine("8 — підсумки бібліотеки");
            Console.WriteLine("9 — зберегти у файл");
            Console.WriteLine("10 — завантажити з файлу");
            Console.WriteLine("11 — CSV (експорт / імпорт)");
            if (isAdmin)
            {
                Console.WriteLine("12 — заповнити тестовими даними (6 ігор)");
            }
            Console.WriteLine("13 — інформація про проєкт");
            if (isAdmin)
            {
                Console.WriteLine("14 — переглянути користувачів");
            }
            Console.WriteLine("15 — змінити пароль");
            Console.WriteLine("16 — дослід кодів символів та UTF-8");
            Console.WriteLine("0 — вийти з акаунта");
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
        // КОРИСТУВАЧІ, ПАРОЛЬ ТА РОЛІ (ЛР №14)
        // ==========================================

        static bool IsSessionValid(int currentUserIndex, bool[] userActive, int userCount)
        {
            if (currentUserIndex < 0 || currentUserIndex >= userCount || !userActive[currentUserIndex])
            {
                Console.WriteLine("Доступ заборонено: виконайте вхід у систему.");
                return false;
            }

            return true;
        }

        static bool HasAdminAccess(int currentUserIndex, string[] roles, bool[] userActive, int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return false;
            }

            if (roles[currentUserIndex] != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: дія доступна лише адміністратору.");
                return false;
            }

            return true;
        }

        static void EnsureDefaultAdmin(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == "admin")
                {
                    return;
                }
            }

            if (userCount >= UserCapacity)
            {
                return;
            }

            userIds[userCount] = nextUserId++;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Адміністратор Системи";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static bool Register(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId)
        {
            Console.WriteLine("=== Реєстрація користувача ===");

            if (userCount == UserCapacity)
            {
                Console.WriteLine("Сховище користувачів заповнене.");
                return false;
            }

            string login = ReadValidatedText("Логін: ", 3, 20);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadValidatedText("Прізвище та ім'я: ", 2, 50);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;

            Console.WriteLine($"Користувача «{login}» зареєстровано з роллю «користувач».");
            return true;
        }

        static int Login(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            Console.WriteLine("=== Вхід у систему ===");
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine());
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower()
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int[] passwordHashes, bool[] userActive, int userCount, int currentUserIndex)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Зміна пароля ===");
            string currentPass = ReadPassword("Поточний пароль: ");

            if (PasswordHash(currentPass) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string newPass1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (newPass1.Length < 4)
            {
                Console.WriteLine("Новий пароль закороткий (потрібно щонайменше 4 символи).");
                return;
            }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2)
            {
                Console.WriteLine("Нові паролі не збігаються.");
                return;
            }

            passwordHashes[currentUserIndex] = PasswordHash(newPass1);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static void ShowUsers(
            int[] userIds,
            string[] logins,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount,
            int currentUserIndex)
        {
            if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Довідник користувачів ===");
            Console.WriteLine($"{"Код",4} {"Логін",-18} {"Прізвище та ім'я",-26} {"Роль",-15} {"Активний",-9}");
            Console.WriteLine(new string('-', 76));

            for (int i = 0; i < userCount; i++)
            {
                string activeLabel = userActive[i] ? "так" : "ні";
                Console.WriteLine($"{userIds[i],4} {Fit(logins[i], 18)} {Fit(fullNames[i], 26)} {Fit(roles[i], 15)} {activeLabel,-9}");
            }
        }

        // ==========================================
        // ДОСЛІД КОДІВ СИМВОЛІВ ТА UTF-8 (ЛР №14)
        // ==========================================

        static void AnalyzeStringBytes(int currentUserIndex, bool[] userActive, int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

            Console.WriteLine("=== Дослід кодів символів та UTF-8 ===");
            Console.Write("Введіть рядок: ");
            string text = Console.ReadLine() ?? string.Empty;

            Console.WriteLine();
            Console.WriteLine($"{"Символ",-10} {"Код",-10} {"Байт (UTF-8)",-14}");
            Console.WriteLine(new string('-', 36));

            int i = 0;
            int symbolCount = 0;

            while (i < text.Length)
            {
                int codePoint = char.ConvertToUtf32(text, i);
                string unit = char.ConvertFromUtf32(codePoint);
                int byteCount = Encoding.UTF8.GetByteCount(unit);
                string label = unit == " " ? "[пробіл]" : unit;

                Console.WriteLine($"{Fit(label, 10),-10} {codePoint,-10} {byteCount,-14}");
                symbolCount++;
                i += char.IsSurrogatePair(text, i) ? 2 : 1;
            }

            Console.WriteLine(new string('-', 36));
            Console.WriteLine($"Кількість символів (Unicode): {symbolCount} (char.Length: {text.Length})");
            Console.WriteLine($"Обсяг у UTF-8 (GetByteCount): {Encoding.UTF8.GetByteCount(text)} байт");
        }

        // ==========================================
        // ОБРОБКА РЯДКІВ, ПЕРЕВІРКА ТА ФОРМАТУВАННЯ
        // ==========================================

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
            ref int nextCatId,
            int currentUserIndex,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
            {
                return;
            }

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

            hasUnsavedChanges = true;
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
            hasUnsavedChanges = true;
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
            int catCount,
            int currentUserIndex,
            bool[] userActive,
            int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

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
            int catCount,
            int currentUserIndex,
            bool[] userActive,
            int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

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
            int catCount,
            int currentUserIndex,
            bool[] userActive,
            int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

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
            int catCount,
            int currentUserIndex,
            bool[] userActive,
            int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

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
            int catCount,
            int currentUserIndex,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
            {
                return;
            }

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

            hasUnsavedChanges = true;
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
            int catCount,
            int currentUserIndex,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
            {
                return;
            }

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
            hasUnsavedChanges = true;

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

        static void ShowSummaryStats(int[] ids, double[] prices, int count, int currentUserIndex, bool[] userActive, int userCount)
        {
            if (!IsSessionValid(currentUserIndex, userActive, userCount))
            {
                return;
            }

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
            int catCount,
            int currentUserIndex,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            if (!HasAdminAccess(currentUserIndex, roles, userActive, userCount))
            {
                return;
            }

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

            if (added > 0)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine($"Додано тестових записів: {added} (усього у бібліотеці: {count}).");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Про проєкт ===");
            Console.WriteLine("Тема: Бібліотека комп'ютерних ігор");
            Console.WriteLine("Лабораторна робота № 16: Обробка даних формату CSV з опрацюванням винятків");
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

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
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

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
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

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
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

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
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
