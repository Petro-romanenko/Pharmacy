using System;
using System.Globalization;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] clients = new string[Capacity];
            int[] typeCodes = new int[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            int[] durations = new int[Capacity];
            int[] processedPhotos = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] isDelivered = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                        Pause();
                        break;

                    case "2":
                        AddSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "3":
                        SeedTestData(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "4":
                        ShowAbout();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту меню.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Фотостудія: Облік фотосесій (Лаб 10) ===");
            Console.WriteLine("1 — показати всі записи (таблиця та підсумок)");
            Console.WriteLine("2 — додати нову фотосесію");
            Console.WriteLine("3 — заповнити тестовими даними (6 записів)");
            Console.WriteLine("4 — про програму");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter, щоб продовжити...");
            Console.ReadLine();
        }

        static void ShowAbout()
    
        {
            
            Console.WriteLine("=== Про програму ===");
            Console.WriteLine("Тема: 25. Фотостудія");
            Console.WriteLine("Сутність: Фотосесія (8 полів у паралельних масивах фіксованої довжини).");
            Console.WriteLine("Підсумкова величина: кількість замовлень у роботі та завершених.");
            Console.WriteLine("Поля: номер, клієнт, код типу, дата, тривалість, фото, ціна, статус.");

        }
        static void AddSession(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто ліміт у 100 записів).");
                return;
            }

            Console.WriteLine("=== Додавання нової фотосесії ===");
            string client = ReadText("Клієнт (ПІБ): ");
            int typeCode = ReadInt("Код типу зйомки з довідника (101 - портрет, 102 - весілля, 103 - студія): ", 100, 999);
            DateTime date = ReadDate("Дата зйомки (дд.мм.рррр): ");
            int duration = ReadInt("Тривалість у годинах (1–24): ", 1, 24);
            int photos = ReadInt("Кількість оброблених фото (0–2000): ", 0, 2000);
            double price = ReadDouble("Ціна замовлення, грн (100–200000): ", 100, 200000);
            bool delivered = ReadBool("Чи віддано замовлення клієнту (так/ні): ");
            ids[count] = nextId;
            clients[count] = client;
            typeCodes[count] = typeCode;
            dates[count] = date;
            durations[count] = duration;
            processedPhotos[count] = photos;
            prices[count] = price;
            isDelivered[count] = delivered;

            count++;
            nextId++;

            Console.WriteLine($"\nУспішно додано фотосесію №{ids[count - 1]}.");
        }
        static void ShowAllSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Список усіх фотосесій ===");
            Console.WriteLine($"{"№",4} | {"Клієнт",-22} | {"Тип",4} | {"Дата",-10} | {"Год.",4} | {"Фото",5} | {"Ціна, грн",11} | {"Статус",-9}");
            Console.WriteLine(new string('-', 86));

            for (int i = 0; i < count; i++)
            {
                string statusText = isDelivered[i] ? "віддано" : "у роботі";
                Console.WriteLine($"{ids[i],4} | {clients[i],-22} | {typeCodes[i],4} | {dates[i]:dd.MM.yyyy} | {durations[i],4} | {processedPhotos[i],5} | {prices[i],11:F2} | {statusText,-9}");
            }

            Console.WriteLine(new string('-', 86));
            Console.WriteLine($"Всього записів: {count}.");
            int completedCount = CountCompletedOrders(isDelivered, count);
            int inProgressCount = count - completedCount;
            Console.WriteLine($"Підсумок замовлень: завершено (віддано) — {completedCount}, у роботі — {inProgressCount}.");
        }
        static int CountCompletedOrders(bool[] isDelivered, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int completed = 0;
            // Підраховуємо кількість замовлень зі статусом «віддано» (true)

            for (int i = 0; i < count; i++)
            {
                if (isDelivered[i])
                {
                    completed++;
                }
            }
            return completed;
        }
        static void SeedTestData(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId, int capacity)
        {
            string[] sampleClients = {
                "Коваленко Олена", "Бондар Андрій", "Мельник Ірина",
                "Ткаченко Максим", "Шевченко Дарина", "Кравчук Олег"
            };
            int[] sampleTypes = { 101, 102, 103, 101, 102, 103 };
            DateTime[] sampleDates = {
                new DateTime(2026, 12, 01), new DateTime(2026, 12, 04), new DateTime(2026, 12, 07),
                new DateTime(2026, 12, 10), new DateTime(2026, 12, 12), new DateTime(2026, 12, 14)
            };
            int[] sampleDurations = { 2, 6, 3, 1, 5, 2 };
            int[] samplePhotos = { 35, 180, 50, 15, 140, 30 };
            double[] samplePrices = { 2400.0, 15000.0, 4500.0, 1200.0, 12500.0, 3000.0 };
            bool[] sampleDelivered = { true, false, true, true, false, false };

            int added = 0;
            for (int i = 0; i < sampleClients.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнилося під час додавання тестових даних.");
                    break;
                }

                ids[count] = nextId;
                clients[count] = sampleClients[i];
                typeCodes[count] = sampleTypes[i];
                dates[count] = sampleDates[i];
                durations[count] = sampleDurations[i];
                processedPhotos[count] = samplePhotos[i];
                prices[count] = samplePrices[i];
                isDelivered[count] = sampleDelivered[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано {added} тестових записів. Поточна кількість у сховищі: {count}.");
        }
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Потрібна дата у форматі дд.мм.рррр (наприклад, 15.12.2026).");
            }
        }
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLower();
                if (input == "так" || input == "yes" || input == "+")
                {
                    return true;
                }
                if (input == "ні" || input == "no" || input == "-")
                {
                    return false;
                }
                Console.WriteLine("Введіть «так» або «ні».");
            }
        }
    }
}

