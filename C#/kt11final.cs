using System;

public abstract class Vehicle
{
    protected string brand;
    protected string model;
    protected int year;

    public Vehicle(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }

    public abstract void StartEngine();

    public virtual string GetInfo()
    {
        return $"Транспортное средство: {brand} {model}, {year} год выпуска";
    }

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }
}

public interface IDrivable
{
    void Drive();
}

public class Car : Vehicle, IDrivable
{
    private int numberOfDoors;

    public Car(string brand, string model, int year, int numberOfDoors)
        : base(brand, model, year)
    {
        this.numberOfDoors = numberOfDoors;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель автомобиля заведён");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", количество дверей: {numberOfDoors}";
    }

    public void Drive()
    {
        Console.WriteLine("Автомобиль едет по дороге");
    }

    public int NumberOfDoors
    {
        get { return numberOfDoors; }
        set { numberOfDoors = value; }
    }
}

public class Motorcycle : Vehicle, IDrivable
{
    private bool hasSidecar;

    public Motorcycle(string brand, string model, int year, bool hasSidecar)
        : base(brand, model, year)
    {
        this.hasSidecar = hasSidecar;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель мотоцикла заведён");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", наличие коляски: {(hasSidecar ? "есть" : "нет")}";
    }

    public void Drive()
    {
        Console.WriteLine("Мотоцикл едет по дороге");
    }

    public bool HasSidecar
    {
        get { return hasSidecar; }
        set { hasSidecar = value; }
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] vehicles = new Vehicle[]
        {
            new Car("Toyota", "Cresta JZX90", 1996, 4),
            new Car("Nissan", "Laurel c33", 1992, 4),
            new Motorcycle("Yamaha", "YZ-450", 2026, false),
            new Motorcycle("Yamaha", "Slider", 2008, false)
        };

        foreach (Vehicle v in vehicles)
        {
            v.StartEngine();
            Console.WriteLine(v.GetInfo());
            Console.WriteLine();
        }

        IDrivable[] drivables = new IDrivable[]
        {
            new Car("Toyota", "Cresta JZX90", 1996, 4),
            new Car("Nissan", "Laurel c33", 1992, 4),
            new Motorcycle("Yamaha", "YZ-450", 2026, false),
            new Motorcycle("Yamaha", "Slider", 2008, false)
        };

        foreach (IDrivable d in drivables)
        {
            d.Drive();
        }
    }
}
