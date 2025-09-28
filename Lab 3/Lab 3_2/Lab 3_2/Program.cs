using System.Reflection.Metadata;

using System;
public class Car : IEquatable<Car>
{
    private string _name;
    private string _engine;
    private double _maxSpeed;

    public string CarName { get { return _name; } }
    public string EngineName { get { return _engine; } }
    public double MaxSpeed { get { return _maxSpeed; } }

    public Car(string name, string engine, double maxSpeed)
    {
        _name = name;
        _engine = engine;
        _maxSpeed = maxSpeed;
    }

    public override string ToString()
    {
        return CarName;
    }

    public bool Equals(Car other)
    {
        if (other == null) return false;
        return _name == other._name && 
            _engine == other._engine && 
            _maxSpeed == other._maxSpeed;
    }

    public override bool Equals(object obj)
    {
        return base.Equals(obj as Car);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CarName, EngineName, MaxSpeed);
    }
    public static bool operator ==(Car left, Car right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(Car left, Car right)
    {
        return !(left == right);
    }
}

public class CarsCatalog
{
    private List<Car> cars;

    public CarsCatalog()
    {
        cars = new List<Car>();
    }

    public CarsCatalog(IEnumerable<Car> carCollection)
    {
        cars = new List<Car>(carCollection);
    }
    public void AddCar(Car car)
    {
        cars.Add(car);
    }
    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= cars.Count)
                throw new IndexOutOfRangeException("Индекс выходит за пределы коллекции");

            return $"{cars[index].CarName} - {cars[index].EngineName}";
        }
    }
    public Car this[string name]
    {
        get
        {
            foreach (var car in cars)
            {
                if (car.CarName == name)
                    return car;
            }
            return null;
        }
    }
    public int Count => cars.Count;

    public void PrintCatalog()
    {
        Console.WriteLine("Каталог автомобилей:");
        for (int i = 0; i < cars.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {this[i]} (Макс. скорость: {cars[i].MaxSpeed} км/ч)");
        }
    }
}

class Program
{
    static void Main()
    {
        // Создаем несколько машин
        Car car1 = new Car("Toyota Camry", "V6 3.5L", 240);
        Car car2 = new Car("BMW X5", "Inline-6 3.0L", 250);
        Car car3 = new Car("Mercedes-Benz E-Class", "V8 4.0L", 270);
        Car car4 = new Car("Toyota Camry", "V6 3.5L", 240); // Такая же как car1

        // Демонстрация работы ToString()
        Console.WriteLine("Демонстрация ToString():");
        Console.WriteLine(car1); // Выведет: Toyota Camry
        Console.WriteLine(car2); // Выведет: BMW X5
        Console.WriteLine();

        // Демонстрация сравнения объектов Car
        Console.WriteLine("Демонстрация сравнения машин:");
        Console.WriteLine($"car1 == car2: {car1 == car2}"); // False
        Console.WriteLine($"car1 == car4: {car1 == car4}"); // True
        Console.WriteLine($"car1.Equals(car4): {car1.Equals(car4)}"); // True
        Console.WriteLine();

        // Создаем каталог и добавляем машины
        CarsCatalog catalog = new CarsCatalog();
        catalog.AddCar(car1);
        catalog.AddCar(car2);
        catalog.AddCar(car3);

        // Демонстрация работы индексатора
        Console.WriteLine("Демонстрация индексатора:");
        Console.WriteLine($"catalog[0] = {catalog[0]}"); // Toyota Camry - V6 3.5L
        Console.WriteLine($"catalog[1] = {catalog[1]}"); // BMW X5 - Inline-6 3.0L
        Console.WriteLine($"catalog[2] = {catalog[2]}"); // Mercedes-Benz E-Class - V8 4.0L
        Console.WriteLine();

        // Демонстрация индексатора по строке
        Console.WriteLine("Поиск по названию:");
        Car foundCar = catalog["BMW X5"];
        if (foundCar != null)
        {
            Console.WriteLine($"Найдена машина: {foundCar.CarName}, Двигатель: {foundCar.EngineName}");
        }
        Console.WriteLine();

        // Вывод всего каталога
        catalog.PrintCatalog();
        Console.WriteLine();

        // Демонстрация с использованием коллекции в конструкторе
        Console.WriteLine("Создание каталога из коллекции:");
        List<Car> carList = new List<Car>
        {
            new Car("Audi A4", "2.0L TFSI", 260),
            new Car("Honda Civic", "1.5L Turbo", 220)
        };

        CarsCatalog catalog2 = new CarsCatalog(carList);
        catalog2.PrintCatalog();
    }
}

