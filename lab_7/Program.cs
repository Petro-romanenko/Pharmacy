using System;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int[] typeCodes = { 101, 102, 103 };
            string[] typeNames = { "Портретна", "Весільна", "Студійна" };
            double[] typeHourlyRates = { 1200.0, 2500.0, 1500.0 };
            int[] sessionNumbers = { 1, 2, 3, 4 };
            string[] clients = { "Коваленко Олена", "Бондар Андрій", "Мельник Ірина", "Ткаченко Максим" };
            int[] sessionTypeCodes = { 101, 102, 103, 101 };
            DateTime[] dates = {
                new DateTime(2026, 12, 10),
                new DateTime(2026, 12, 12),
                new DateTime(2026, 12, 14),
                new DateTime(2026, 12, 15)
            };
            int[] durations = { 2, 5, 3, 1 };
            int[] processedPhotos = { 30, 150, 45, 15 };
            double[] prices = { 2400.0, 12500.0, 4500.0, 1200.0 };
            bool[] isDelivered = { true, false, true, false };

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowSessionsTable(sessionNumbers, clients, sessionTypeCodes, dates, durations, processedPhotos, prices, isDelivered); Pause(); break;
                    case "3": ShowTypesTable(typeCodes, typeNames, typeHourlyRates); Pause(); break;
                    case "4": ShowOrdersSummary(isDelivered); Pause(); break;
                    case "5": RunCostTabulation(); Pause(); break;
                    case "0": running = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }
        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Фотостудія ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — таблиця фотосесій");
            Console.WriteLine("3 — довідник типів зйомки");
            Console.WriteLine("4 — статистика замовлень (у роботі / завершено)");
            Console.WriteLine("5 — табулювання вартості оренди студії");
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
            Console.WriteLine("Сутності: Користувач · Фотосесія · Тип зйомки (довідник)");
            Console.WriteLine("\nПоля сутності «Фотосесія»:");
            Console.WriteLine(" - int номер");
            Console.WriteLine(" - string клієнт");
            Console.WriteLine(" - int код — тип зйомки, з довідника");
            Console.WriteLine(" - DateTime дата");
            Console.WriteLine(" - int тривалість у годинах");
            Console.WriteLine(" - int кількість оброблених фото");
            Console.WriteLine(" - double ціна");
            Console.WriteLine(" - bool чи віддано замовлення");
        }
        static void ShowSessionsTable(int[] numbers, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] photos, double[] prices, bool[] isDelivered)
        {
            Console.WriteLine("=== Список фотосесій ===");
            Console.WriteLine($"{"№",-3} | {"Клієнт",-18} | {"Код",-4} | {"Дата",-10} | {"Год.",-4} | {"Фото",-5} | {"Ціна, грн",-10} | {"Статус",-10}");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < numbers.Length; i++)
            {
                string status = isDelivered[i] ? "Віддано" : "У роботі";
                Console.WriteLine($"{numbers[i],-3} | {clients[i],-18} | {typeCodes[i],-4} | {dates[i]:dd.MM.yyyy} | {durations[i],-4} | {photos[i],-5} | {prices[i],-10:F2} | {status,-10}");
            }
        }
        static void ShowTypesTable(int[] codes, string[] names, double[] rates)
        {
            Console.WriteLine("=== Довідник: Типи зйомки ===");
            Console.WriteLine($"{"Код",-5} | {"Назва зйомки",-15} | {"Ставка за год, грн",-18}");
            Console.WriteLine(new string('-', 45));

            for (int i = 0; i < codes.Length; i++)
            {
                Console.WriteLine($"{codes[i],-5} | {names[i],-15} | {rates[i],-18:F2}");
            }
        }
        static int CountCompletedOrders(bool[] isDelivered)
        {
            int completed = 0;
            for (int i = 0; i < isDelivered.Length; i++)
            {
                if (isDelivered[i])
                {
                    completed++;
                }
            }
            return completed;
        }
        static void ShowOrdersSummary(bool[] isDelivered)
        {
            int completed = CountCompletedOrders(isDelivered);
            int inProgress = isDelivered.Length - completed;

            Console.WriteLine("=== Статистика замовлень ===");
            Console.WriteLine($"Завершено (віддано клієнту): {completed}");
            Console.WriteLine($"У роботі (ще обробляються): {inProgress}");
        }
        static void RunCostTabulation()
        {
            Console.WriteLine("=== Розрахунок вартості зйомки за годинами ===");
            double startHours = ReadDouble("Введіть початкову тривалість (год, від 1 до 10): ", 1, 10);
            double endHours = ReadDouble("Введіть кінцеву тривалість (год, від початкової до 24): ", startHours, 24);
            double step = ReadDouble("Введіть крок зміни годин (від 0.5 до 5): ", 0.5, 5);
            int rate = ReadInt("Введіть базову ставку за годину (грн, від 500 до 10000): ", 500, 10000);

            Console.WriteLine();
            TabulateSessionCost(startHours, endHours, step, rate);
        }
        static void TabulateSessionCost(double start, double end, double step, double hourlyRate)
        {
            Console.WriteLine($"{"Тривалість (год)",-18} | {"Вартість (грн)",-15}");
            Console.WriteLine(new string('-', 36));

            for (double hours = start; hours <= end + 0.0001; hours += step)
            {
                double cost = CalculateSessionCost(hours, hourlyRate);
                Console.WriteLine($"{hours,-18:F1} | {cost,-15:F2}");
            }
        }
        static double CalculateSessionCost(double hours, double hourlyRate)
        {
            return hours * hourlyRate;
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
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
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
    }
}
