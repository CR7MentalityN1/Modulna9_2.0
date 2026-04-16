using System;
using System.Collections.Generic;

public class MyContainer<T>
{
    private T value;

    public void SetValue(T newValue)
    {
        value = newValue;
    }

    public T GetValue()
    {
        return value;
    }
}

public class GenericUtils
{
    // Обмен значений по ссылке
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Вывод коллекции
    public static void PrintCollection<T>(IEnumerable<T> collection)
    {
        foreach (var item in collection)
            Console.Write(item + " ");
        Console.WriteLine();
    }
}

public class MinMaxFinder<T> where T : IComparable<T>
{
    public static T Max(T a, T b)
    {
        return a.CompareTo(b) > 0 ? a : b;
    }

    public static T Min(T a, T b)
    {
        return a.CompareTo(b) < 0 ? a : b;
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Проверка контейнеров
        MyContainer<float> floatContainer = new MyContainer<float>();
        floatContainer.SetValue(3.14f);
        Console.WriteLine($"Float value: {floatContainer.GetValue()}");

        MyContainer<bool> boolContainer = new MyContainer<bool>();
        boolContainer.SetValue(true);
        Console.WriteLine($"Bool value: {boolContainer.GetValue()}");

        // Проверка Swap для int
        int x = 10, y = 20;
        Console.WriteLine($"\nBefore swap: x={x}, y={y}");
        GenericUtils.Swap(ref x, ref y);
        Console.WriteLine($"After swap: x={x}, y={y}");

        // Проверка Swap для string
        string s1 = "Hello", s2 = "World";
        Console.WriteLine($"Before swap: s1={s1}, s2={s2}");
        GenericUtils.Swap(ref s1, ref s2);
        Console.WriteLine($"After swap: s1={s1}, s2={s2}");

        // Проверка PrintCollection для массива int
        int[] numbers = { 1, 2, 3, 4, 5 };
        Console.Write("Numbers: ");
        GenericUtils.PrintCollection(numbers);

        // Проверка PrintCollection для списка string
        List<string> words = new List<string> { "apple", "banana", "cherry" };
        Console.Write("Words: ");
        GenericUtils.PrintCollection(words);

        // Шаг 8: Проверка MinMaxFinder
        Console.WriteLine($"\nMax of 10 and 20: {MinMaxFinder<int>.Max(10, 20)}");
        Console.WriteLine($"Min of 10 and 20: {MinMaxFinder<int>.Min(10, 20)}");
        Console.WriteLine($"Max of 3.14 and 2.71: {MinMaxFinder<double>.Max(3.14, 2.71)}");
        Console.WriteLine($"Min of 3.14 and 2.71: {MinMaxFinder<double>.Min(3.14, 2.71)}");
        Console.WriteLine($"Max of 'apple' and 'banana': {MinMaxFinder<string>.Max("apple", "banana")}");
        Console.WriteLine($"Min of 'apple' and 'banana': {MinMaxFinder<string>.Min("apple", "banana")}");
    }
}