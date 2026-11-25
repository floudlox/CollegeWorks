using System;

class task1
{
    static void Main()
    {
        int x = 13;
        int y = 12;
        Console.WriteLine($"Исходные значения: x = {x}, y = {y}");
        SwapWithoutRef(x, y);
        Console.WriteLine($"После SwapWithoutRef: x = {x}, y = {y}");
        SwapWithRef(ref x, ref y);
        Console.WriteLine($"После SwapWithRef: x = {x}, y = {y}");
    }
    static void SwapWithoutRef(int x, int y)
    {
        int temp = x;
        x = y;
        y = temp;
    }

    static void SwapWithRef(ref int x, ref int y)
    {
        int temp = x;
        x = y;
        y = temp;
    }
}


class Person
{
    public string Name { get; set; }
    public int? Age { get; set; }
}

class task2
{
    static void ResetPersonWithoutRef(Person person)
    {
        person = null;
        Console.WriteLine("Внутри ResetPersonWithoutRef: person установлен в null.");
    }

    static void ResetPersonWithRef(ref Person person)
    {
        person = null;
        Console.WriteLine("Внутри ResetPersonWithRef: person установлен в null.");
    }

    static void Main()
    {
        Person person1 = new Person { Name = "Олежа", Age = 33 };
        Person person2 = new Person { Name = "Иришка", Age = 42 };

        Console.WriteLine("Исходные данные:");
        Console.WriteLine($"Имя: {person1.Name}, Возраст: {person1.Age}");
        Console.WriteLine($"Имя: {person2.Name}, Возраст: {person2.Age}");

        Console.WriteLine("\n--- Попытка сброса БЕЗ ref ---");
        ResetPersonWithoutRef(person1);

        if (person1 != null)
            Console.WriteLine($"person1 не null: Имя: {person1.Name}, Возраст: {person1.Age}");
        else
            Console.WriteLine("person1 is null");

        Console.WriteLine("\n--- Попытка сброса С ref ---");
        ResetPersonWithRef(ref person2);

        if (person2 != null)
            Console.WriteLine($"person2 не null: Имя: {person2.Name}, Возраст: {person2.Age}");
        else
            Console.WriteLine("person2 is null: Имя: null, Возраст: null;");

        Console.WriteLine("\n--- Изменение состояния объекта БЕЗ ref ---");
        Person person3 = new Person { Name = "Васька", Age = 14 };
        Console.WriteLine($"Имя: {person3.Name}, Возраст: {person3.Age}");
    }
}
