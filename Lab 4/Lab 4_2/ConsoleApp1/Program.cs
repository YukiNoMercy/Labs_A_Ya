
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
        return $"{Name} ({ProductionYear}, Max speed: {MaxSpeed} km/h)";
    }

}

public class CarComparer : IComparable<Car>
{
    public enum SortBy
    {
        Name,
        ProductionYear,
        MaxSpeed,
    }

    private SortBy _sortCriteria;

    public CarComparer(SortBy sortCriteria)
    {
        _sortCriteria = sortCriteria;
    }

    public int Compare(Car x, Car y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        switch (_sortCriteria)
        {
            case SortBy.Name:
                return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
            case SortBy.ProductionYear:
                return x.ProductionYear.CompareTo(y.ProductionYear);
            case SortBy.MaxSpeed:
                return x.MaxSpeed.CompareTo(y.MaxSpeed);
            default:
                return 0;
        }
    }

    public int CompareTo(Car? other)
    {
        throw new NotImplementedException();
    }
}

class Program
{
    static void Main(string[] args)
    {

        Car[] cars = {
            new Car("Toyota Camry", 2020, 220),
            new Car("BMW X5", 2018, 250),
            new Car("Honda Civic", 2022, 200),
            new Car("Audi A4", 2019, 240),
            new Car("Ford Focus", 2021, 210)
        };

        Console.WriteLine("Исходный массив автомобилей:");
        PrintCars(cars);


        var sortedByName = cars.OrderBy(c => c.Name).ToArray();
        Console.WriteLine("По имени (возрастание):");
        PrintCars(sortedByName);

        var sortedByYear = cars.OrderBy(c => c.ProductionYear).ToArray();
        Console.WriteLine("По году выпуска (возрастание):");
        PrintCars(sortedByYear);

        var sortedBySpeed = cars.OrderBy(c => c.MaxSpeed).ToArray();
        Console.WriteLine("По скорости (возрастание):");
        PrintCars(sortedBySpeed);

        var sortedByNameDesc = cars.OrderByDescending(c => c.Name).ToArray();
        Console.WriteLine("По имени (убывание):");
        PrintCars(sortedByNameDesc);
    }
    static void PrintCars(IEnumerable<Car> cars)
        {
            foreach (var car in cars)
            {
                Console.WriteLine(car);
            }
        }
}
