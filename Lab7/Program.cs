using SimpleClassLibrary;
using System;

class Program
{
    static void Main()
    {
        Airplane[] flights = null;

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Ввести масив рейсів");
            Console.WriteLine("2. Вивести всі рейси");
            Console.WriteLine("3. Вивести один рейс");
            Console.WriteLine("4. Вихід");
            Console.Write("Виберіть пункт: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    flights = CreateArray();
                    break;

                case "2":
                    PrintAll(flights);
                    break;

                case "3":
                    PrintOne(flights);
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    public static Airplane[] CreateArray()
    {
        Console.Write("Введіть кількість рейсів: ");
        int n = int.Parse(Console.ReadLine());

        Airplane[] arr = new Airplane[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nРейс #{i + 1}");

            Console.Write("Місто відправлення: ");
            string dep = Console.ReadLine();

            Console.Write("Місто прибуття: ");
            string arrCity = Console.ReadLine();

            Console.Write("Дата відправлення (рік місяць день година хвилина): ");
            var d1 = Console.ReadLine().Split(' ');
            Date depDate = new Date(int.Parse(d1[0]), int.Parse(d1[1]), int.Parse(d1[2]),
                                    int.Parse(d1[3]), int.Parse(d1[4]));

            Console.Write("Дата прибуття (рік місяць день година хвилина): ");
            var d2 = Console.ReadLine().Split(' ');
            Date arrDate = new Date(int.Parse(d2[0]), int.Parse(d2[1]), int.Parse(d2[2]),
                                    int.Parse(d2[3]), int.Parse(d2[4]));

            Console.WriteLine("Оберіть одиницю вимірювання дальності:");
            Console.WriteLine("1 – кілометри");
            Console.WriteLine("2 – метри");
            Console.WriteLine("3 – милі");
            Console.Write("Ваш вибір: ");

            DistanceUnits unit = DistanceUnits.Kilometers;
            string u = Console.ReadLine();

            if (u == "1") unit = DistanceUnits.Kilometers;
            else if (u == "2") unit = DistanceUnits.Meters;
            else if (u == "3") unit = DistanceUnits.Miles;

            Console.Write("Введіть дальність польоту: ");
            double d = double.Parse(Console.ReadLine());

            Airplane ap = new Airplane(dep, arrCity, depDate, arrDate, 0);
            ap.SetDistance(d, unit);

            arr[i] = ap;
        }

        return arr;
    }

    public static void PrintOne(Airplane[] arr)
    {
        if (arr == null) { Console.WriteLine("Немає масиву."); return; }

        Console.Write("Номер рейсу: ");
        int i = int.Parse(Console.ReadLine()) - 1;

        if (i < 0 || i >= arr.Length)
        {
            Console.WriteLine("Невірний номер.");
            return;
        }

        Console.WriteLine(arr[i]);
    }

    public static void PrintAll(Airplane[] arr)
    {
        if (arr == null) { Console.WriteLine("Немає масиву."); return; }

        foreach (var f in arr)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine(f);
        }
    }
}
