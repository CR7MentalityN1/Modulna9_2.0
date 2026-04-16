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

class Program
{
    static void Main(string[] args)
    {
        // Контейнер для float
        MyContainer<float> floatContainer = new MyContainer<float>();
        floatContainer.SetValue(3.14f);
        Console.WriteLine($"Float value: {floatContainer.GetValue()}");

        // Контейнер для bool
        MyContainer<bool> boolContainer = new MyContainer<bool>();
        boolContainer.SetValue(true);
        Console.WriteLine($"Bool value: {boolContainer.GetValue()}");
    }
}