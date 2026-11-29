namespace ElengauptHom;

class Program
{
    static readonly Random random = new Random();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Главное меню ===");
            Console.WriteLine("1. Линейный поиск");
            Console.WriteLine("2. Бинарный поиск");
            Console.WriteLine("3. Хеш-поиск");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            switch (Console.ReadLine())
            {
                case "1":
                    LinearSearchDemo();
                    break;
                case "2":
                    BinarySearchDemo();
                    break;
                case "3":
                    HashSearchDemo();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    static void LinearSearchDemo()
    {
        int[] array = CreateArray(20);
        Console.WriteLine("Массив: " + string.Join(", ", array));

        if (!TryReadInt(out int target))
        {
            Console.WriteLine("Некорректное число.");
            return;
        }

        Console.WriteLine(LinearSearch(array, target) ? "Элемент найден." : "Элемент не найден.");
    }

    static void BinarySearchDemo()
    {
        int[] array = CreateArray(20);
        Array.Sort(array);
        Console.WriteLine("Отсортированный массив: " + string.Join(", ", array));

        if (!TryReadInt(out int target))
        {
            Console.WriteLine("Некорректное число.");
            return;
        }

        Console.WriteLine(BinarySearch(array, target) ? "Элемент найден." : "Элемент не найден.");
    }

    static void HashSearchDemo()
    {
        int[] array = CreateArray(20);
        Dictionary<int, int> map = new Dictionary<int, int>();
        for (int i = 0; i < array.Length; i++)
            map[array[i]] = i;

        Console.WriteLine("Ключи словаря: " + string.Join(", ", map.Keys));

        if (!TryReadInt(out int target))
        {
            Console.WriteLine("Некорректное число.");
            return;
        }

        Console.WriteLine(map.TryGetValue(target, out int index)
            ? $"Элемент найден, позиция {index}."
            : "Элемент не найден.");
    }

    static bool LinearSearch(int[] array, int target)
    {
        foreach (int value in array)
        {
            if (value == target)
                return true;
        }

        return false;
    }

    static bool BinarySearch(int[] sortedArray, int target)
    {
        int left = 0;
        int right = sortedArray.Length - 1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;

            if (sortedArray[middle] == target)
                return true;

            if (sortedArray[middle] < target)
                left = middle + 1;
            else
                right = middle - 1;
        }

        return false;
    }

    static int[] CreateArray(int size)
    {
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = random.Next(1, 1_000_000);

        return array;
    }

    static bool TryReadInt(out int value)
    {
        Console.Write("Искомое число: ");
        return int.TryParse(Console.ReadLine(), out value);
    }
}
