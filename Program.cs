namespace ElengauptHom;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Элементы массива через пробел: ");
        string[] parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int[] source = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out source[i]))
            {
                Console.WriteLine("Некорректный элемент массива.");
                return;
            }
        }

        RunSorting("Сортировка пузырьком", source, BubbleSort);
        RunSorting("Сортировка вставками", source, InsertionSort);
        RunSorting("Сортировка выбором", source, SelectionSort);
    }

    static void RunSorting(string name, int[] source, Action<int[]> sort)
    {
        int[] array = (int[])source.Clone();

        Console.WriteLine();
        Console.WriteLine(name);
        Console.WriteLine("Исходный массив: " + string.Join(", ", array));
        sort(array);
        Console.WriteLine("Результат: " + string.Join(", ", array));
        Console.WriteLine("Сложность в худшем случае: O(n²)");
    }

    static void BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - 1 - i; j++)
            {
                if (array[j] > array[j + 1])
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
            }
        }
    }

    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int value = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > value)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = value;
        }
    }

    static void SelectionSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[j] < array[minIndex])
                    minIndex = j;
            }

            (array[i], array[minIndex]) = (array[minIndex], array[i]);
        }
    }
}
