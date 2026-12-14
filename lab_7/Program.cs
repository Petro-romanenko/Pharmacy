using System;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            const int Capacity = 100;
            double[] sessionPrices = new double[Capacity];
            int count = 0;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        double newPrice = ReadDouble("Введіть вартість фотосесії (грн, від 100 до 50000): ", 100, 50000);
                        AddValue(sessionPrices, ref count, newPrice, Capacity);
                        Console.WriteLine($"Поточна кількість записів у Main: {count}");
                        Pause();
                        break;

                    case "3":
                        int toAdd = ReadInt($"Скільки фотосесій додати (від 1 до {Capacity - count})? ", 1, Capacity - count);
                        for (int i = 0; i < toAdd; i++)
                        {
                            double price = ReadDouble($"Ціна фотосесії #{count + 1} (грн): ", 100, 50000);
                            AddValue(sessionPrices, ref count, price, Capacity);
                        }
                        Console.WriteLine($"Заповнення завершено. Нове значення count у Main: {count}");
                        Pause();
                        break;

                    case "4":
                        PrintPricesTable(sessionPrices, count);
                        Pause();
                        break;

                    case "5":
                        if (count == 0)
                        {
                            Console.WriteLine("Список порожній, видаляти нічого.");
                        }
                        else
                        {
                            PrintPricesTable(sessionPrices, count);
                            int number = ReadInt("Введіть номер запису для видалення: ", 1, count);
                            RemoveAt(sessionPrices, ref count, number - 1);
                        }
                        Pause();
                        break;

                    case "6":
                        ShowStatistics(sessionPrices, count);
                        Pause();
                        break;

                    case "7":
                        RunReferenceExperiment();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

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
            Console.WriteLine("=== Фотостудія: Облік вартості замовлень (Лаб 9) ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — додати вартість фотосесії");
            Console.WriteLine("3 — заповнити кілька замовлень з клавіатури");
            Console.WriteLine("4 — показати таблицю цін фотосесій");
            Console.WriteLine("5 — видалити запис за номером");
            Console.WriteLine("6 — показати статистику (сума, середня, найдорожча)");
            Console.WriteLine("7 — дослід: значимий тип проти масиву");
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
            Console.WriteLine("Лабораторна робота №9: Передавання аргументів за значенням і за посиланням (ref / out).");
        }
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Додано вартість {newValue:F2} грн.");
        }
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер запису.");
                return;
            }

            double removedValue = values[index];
            // Зсуваємо елементи масиву вліво, щоб закрити порожнє місце
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Залишилося записів: {count}");
            Console.WriteLine($"Запис #{index + 1} ({removedValue:F2} грн) успішно видалено.");
        }
        static void PrintPricesTable(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Список замовлень порожній.");
                return;
            }

            Console.WriteLine("=== Таблиця вартості фотосесій ===");
            Console.WriteLine($"{"№",-5} | {"Вартість, грн",-15}");
            Console.WriteLine(new string('-', 24));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,-5} | {values[i],-15:F2}");
            }
        }
        static void CalculateSumAndAverage(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0;
        }
        static bool TryFindMaxPrice(double[] values, int count, out double maxPrice, out int maxIndex)
        {
            if (count <= 0)
            {
                maxPrice = 0;
                maxIndex = -1;
                return false;
            }

            maxPrice = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxPrice)
                {
                    maxPrice = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }
        static void ShowStatistics(double[] values, int count)
        {
            if (!TryFindMaxPrice(values, count, out double maxPrice, out int maxIndex))
            {
                Console.WriteLine("Немає даних для статистики (масив порожній).");
                return;
            }

            CalculateSumAndAverage(values, count, out double sum, out double average);

            Console.WriteLine("=== Статистика замовлень фотостудії ===");
            Console.WriteLine($"Кількість фотосесій: {count}");
            Console.WriteLine($"Загальна сума: {sum:F2} грн");
            Console.WriteLine($"Середня вартість: {average:F2} грн");
            Console.WriteLine($"Найдорожча фотосесія: #{maxIndex + 1} — {maxPrice:F2} грн");
        }
        static void RunReferenceExperiment()
        {
            Console.WriteLine("=== Дослід: значимий тип (int) проти масиву (double[]) ===");

            int discountPercent = 10;
            Console.WriteLine($"[До виклику] Змінна discountPercent = {discountPercent}");
            TryChangeIntWithoutRef(discountPercent);
            Console.WriteLine($"[Після виклику] Змінна discountPercent = {discountPercent} (не змінилася, бо передалася копія)\n");

            double[] testPrices = { 1500.0, 2500.0 };
            Console.WriteLine($"[До виклику] Елемент масиву testPrices[0] = {testPrices[0]:F2}");
            ChangeFirstArrayElement(testPrices);
            Console.WriteLine($"[Після виклику] Елемент масиву testPrices[0] = {testPrices[0]:F2} (змінився, бо передалося посилання)");
        }
        static void TryChangeIntWithoutRef(int value)
        {
            value = 50;
        }

        static void ChangeFirstArrayElement(double[] prices)
        {
            prices[0] = 9999.0;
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
