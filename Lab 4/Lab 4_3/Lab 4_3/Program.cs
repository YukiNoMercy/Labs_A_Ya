using System;
using System.Collections;
using System.Collections.Generic;

// Класс Car из предыдущего задания
public class Car
{
    public string Name { get; set; }
    public int ProductionYear { get; set; }
    public int MaxSpeed { get; set; }

    public Car(string name, int productionYear, int maxSpeed)
    {
        Name = name;
        ProductionYear = productionYear;
        MaxSpeed = maxSpeed;
    }

    public override string ToString()
    {
        return $"{Name} ({ProductionYear}), Max Speed: {MaxSpeed} km/h";
    }
}

// Класс CarCatalog с различными итераторами
public class CarCatalog : IEnumerable<Car>
{
    private Car[] _cars;

    public CarCatalog(Car[] cars)
    {
        _cars = cars ?? throw new ArgumentNullException(nameof(cars));
    }

    // 1. Прямой проход с первого элемента до последнего
    public IEnumerator<Car> GetEnumerator()
    {
        for (int i = 0; i < _cars.Length; i++)
        {
            yield return _cars[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    // 2. Обратный проход от последнего к первому
    public IEnumerable<Car> Reverse()
    {
        for (int i = _cars.Length - 1; i >= 0; i--)
        {
            yield return _cars[i];
        }
    }

    // 3. Проход по элементам с фильтром по году выпуска
    public IEnumerable<Car> FilterByProductionYear(int year)
    {
        foreach (var car in _cars)
        {
            if (car.ProductionYear == year)
            {
                yield return car;
            }
        }
    }

    // 4. Проход по элементам с фильтром по максимальной скорости
    public IEnumerable<Car> FilterByMaxSpeed(int minSpeed)
    {
        foreach (var car in _cars)
        {
            if (car.MaxSpeed >= minSpeed)
            {
                yield return car;
            }
        }
    }

    // Дополнительный метод: фильтр по диапазону скорости
    public IEnumerable<Car> FilterBySpeedRange(int minSpeed, int maxSpeed)
    {
        foreach (var car in _cars)
        {
            if (car.MaxSpeed >= minSpeed && car.MaxSpeed <= maxSpeed)
            {
                yield return car;
            }
        }
    }

    // Дополнительный метод: фильтр по году выпуска (новее чем)
    public IEnumerable<Car> FilterByYearNewerThan(int year)
    {
        foreach (var car in _cars)
        {
            if (car.ProductionYear >= year)
            {
                yield return car;
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Создаем массив автомобилей
        Car[] carsArray = {
            new Car("Toyota Camry", 2020, 220),
            new Car("BMW X5", 2018, 250),
            new Car("Honda Civic", 2022, 200),
            new Car("Audi A4", 2020, 240),
            new Car("Ford Focus", 2021, 210),
            new Car("Mercedes E-Class", 2018, 260),
            new Car("Hyundai Elantra", 2022, 190)
        };

        // Создаем каталог автомобилей
        CarCatalog catalog = new CarCatalog(carsArray);

        Console.WriteLine("1. ПРЯМОЙ ПРОХОД (от первого к последнему):");
        foreach (var car in catalog)
        {
            Console.WriteLine($"  {car}");
        }

        Console.WriteLine("\n2. ОБРАТНЫЙ ПРОХОД (от последнего к первому):");
        foreach (var car in catalog.Reverse())
        {
            Console.WriteLine($"  {car}");
        }

        Console.WriteLine("\n3. ФИЛЬТР ПО ГОДУ ВЫПУСКА (2020 год):");
        foreach (var car in catalog.FilterByProductionYear(2020))
        {
            Console.WriteLine($"  {car}");
        }

        Console.WriteLine("\n4. ФИЛЬТР ПО МАКСИМАЛЬНОЙ СКОРОСТИ (от 230 км/ч):");
        foreach (var car in catalog.FilterByMaxSpeed(230))
        {
            Console.WriteLine($"  {car}");
        }

        Console.WriteLine("\n5. ФИЛЬТР ПО ДИАПАЗОНУ СКОРОСТИ (200-230 км/ч):");
        foreach (var car in catalog.FilterBySpeedRange(200, 230))
        {
            Console.WriteLine($"  {car}");
        }

        Console.WriteLine("\n6. ФИЛЬТР ПО ГОДУ ВЫПУСКА (2020 и новее):");
        foreach (var car in catalog.FilterByYearNewerThan(2020))
        {
            Console.WriteLine($"  {car}");
        }

        // Демонстрация вложенных циклов foreach
        Console.WriteLine("\n7. КОМБИНАЦИЯ ФИЛЬТРОВ:");
        Console.WriteLine("   Автомобили 2022 года с скоростью от 200 км/ч:");
        foreach (var car in catalog.FilterByProductionYear(2022))
        {
            if (car.MaxSpeed >= 200)
            {
                Console.WriteLine($"    {car}");
            }
        }
    }
}