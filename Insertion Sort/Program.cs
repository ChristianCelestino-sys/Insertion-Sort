using System;

class InsertionSortDemo
{
    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }

    static void Main()
    {
        int[] numbers = { 9, 5, 1, 4, 3 };
        InsertionSort(numbers);

        Console.WriteLine("Insertion Sort:");
        foreach (int n in numbers)
            Console.Write(n + " ");
    }
}
