using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Пример данных
        List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };
        List<int> list2 = new List<int> { 10, 20, 30, 40, 50 };

        // Результирующий список
        List<int> result = new List<int>();

        // Алгоритм попарного сложения
        for (int i = 0; i < list1.Count; i++)
        {
            result.Add(list1[i] + list2[i]);
        }

        // Вывод результата
        Console.WriteLine("Сумма элементов по индексам:");
        foreach (int num in result)
        {
            Console.Write(num + " ");
        }
    }
}

