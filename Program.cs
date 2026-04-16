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
// Шаг 9: Класс-контейнер для результата операции
public class OperationResult<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public string ErrorMessage { get; set; }

    public OperationResult(bool success, T? value, string errorMessage)
    {
        IsSuccess = success;
        Value = value;
        ErrorMessage = errorMessage;
    }
}

// Шаг 10: Класс Person с переопределённым ToString
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"Person: {Name}, {Age} years old";
    }
}

// Шаг 11: Фабричные методы
public static class OperationFactory
{
    public static OperationResult<T> Success<T>(T value)
    {
        return new OperationResult<T>(true, value, null);
    }

    public static OperationResult<T> Failure<T>(string error)
    {
        return new OperationResult<T>(false, default(T), error);
    }
}


class Program
{

    static OperationResult<Person> CreatePerson(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationFactory.Failure<Person>("Name cannot be empty");

        if (age < 0 || age > 150)
            return OperationFactory.Failure<Person>("Invalid age");

        return OperationFactory.Success(new Person(name, age));
    }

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
        // Шаг 12: Проверка создания Person
        Console.WriteLine("\n=== Testing Person creation ===");

        var res1 = CreatePerson("Alice", 30);
        if (res1.IsSuccess)
            Console.WriteLine($"Created: {res1.Value}");
        else
            Console.WriteLine($"Error: {res1.ErrorMessage}");

        var res2 = CreatePerson("", 25);
        if (res2.IsSuccess)
            Console.WriteLine($"Created: {res2.Value}");
        else
            Console.WriteLine($"Error: {res2.ErrorMessage}");

        var res3 = CreatePerson("Bob", 200);
        if (res3.IsSuccess)
            Console.WriteLine($"Created: {res3.Value}");
        else
            Console.WriteLine($"Error: {res3.ErrorMessage}");
    }
}