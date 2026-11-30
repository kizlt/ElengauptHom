namespace ElengauptHom;

class Program
{
    static void Main(string[] args)
    {
        int[] source = { 38, 27, 43, 3, 9, 82, 10 };

        RunSorting("Сортировка слиянием", source, MergeSort);
        RunSorting("Быстрая сортировка", source, QuickSort);
    }

    static void RunSorting(string name, int[] source, Action<int[]> sort)
    {
        int[] array = (int[])source.Clone();

        Console.WriteLine();
        Console.WriteLine(name);
        Console.WriteLine("Исходный массив: " + string.Join(", ", array));
        sort(array);
        Console.WriteLine("Результат: " + string.Join(", ", array));
    }

    static void MergeSort(int[] array)
    {
        if (array.Length < 2)
            return;

        MergeSortRange(array, new int[array.Length], 0, array.Length - 1);
    }

    static void MergeSortRange(int[] array, int[] buffer, int left, int right)
    {
        if (left >= right)
            return;

        int middle = (left + right) / 2;
        MergeSortRange(array, buffer, left, middle);
        MergeSortRange(array, buffer, middle + 1, right);
        Merge(array, buffer, left, middle, right);
    }

    static void Merge(int[] array, int[] buffer, int left, int middle, int right)
    {
        int i = left;
        int j = middle + 1;
        int k = left;

        while (i <= middle && j <= right)
        {
            if (array[i] <= array[j])
                buffer[k++] = array[i++];
            else
                buffer[k++] = array[j++];
        }

        while (i <= middle)
            buffer[k++] = array[i++];

        while (j <= right)
            buffer[k++] = array[j++];

        for (int t = left; t <= right; t++)
            array[t] = buffer[t];
    }

    static void QuickSort(int[] array)
    {
        QuickSortRange(array, 0, array.Length - 1);
    }

    static void QuickSortRange(int[] array, int left, int right)
    {
        if (left >= right)
            return;

        int pivot = array[(left + right) / 2];
        int i = left;
        int j = right;

        while (i <= j)
        {
            while (array[i] < pivot)
                i++;

            while (array[j] > pivot)
                j--;

            if (i <= j)
            {
                (array[i], array[j]) = (array[j], array[i]);
                i++;
                j--;
            }
        }

        QuickSortRange(array, left, j);
        QuickSortRange(array, i, right);
    }
}
