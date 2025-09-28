using System.Runtime.CompilerServices;

public class Vehicle
{
    public int KoordX { get; set; }
    public int KoordY { get; set; }
    public int Velocity {  get; set; }

    public decimal Cost {  get; set; }
    public int Year { get; set; }

    public Vehicle(int koordX, int koordY, int velocity, decimal cost, int year)
    {
        KoordX = koordX;
        KoordY = koordY;
        Velocity = velocity;
        Cost = cost;
        Year = year;
    }

    public virtual void Info()
    {
        Console.WriteLine($"Координата по X = {KoordX}");
        Console.WriteLine($"Координата по Y = {KoordY}");
        Console.WriteLine($"Скорость = {Velocity}");
        Console.WriteLine($"Стоимость = {Cost}");
        Console.WriteLine($"Год выпуска = {Year}");
    }

}

public class Ship : Vehicle
{   
    public int NumPassagirs {  get; set; }
    public string Port {  get; set; }
    public Ship(int koordX, int koordY, int velocity, decimal cost, int year, int numPassagirs, string port) 
        : base(koordX, koordY, velocity, cost, year)
    {
        NumPassagirs = numPassagirs;
        Port = port;
    }

    public override void Info()
    {
        Console.WriteLine("----Корабль----");
        base.Info();
        Console.WriteLine($"Количество пассажиров = {NumPassagirs}");
        Console.WriteLine($"Порт приписки - {Port}");
    }

}

public class Plane : Vehicle
{
    public int Hight { get; set; }
    public int NumPassagirs { get; set; }
    public Plane(int koordX, int koordY, int velocity, decimal cost, int year, int hight, int numPassagirs) : base(koordX, koordY, velocity, cost, year)
    {
        NumPassagirs = numPassagirs;
        Hight = hight;
    }
    public override void Info()
    {
        Console.WriteLine("----Самолёт----");
        base.Info();
        Console.WriteLine($"высота = {Hight}");
        Console.WriteLine($"Количество пассажиров = {NumPassagirs}");

    }
}

public class Car : Vehicle
{
    public Car(int koordX, int koordY, int velocity, decimal cost, int year) : base(koordX, koordY, velocity, cost, year)
    {
    }
    public override void Info()
    {
        base.Info();
    }
    
}

public class Program
{
    public static void Main()
    {
        Car MyCar = new(10, 5, 15, 15000, 2005);
        Ship MyShip = new(42, 56, 6, 899999999, 2015, 40000, "Североморск");
        Plane MyPlane = new(100, 100, 400, 1000000000000, 2000, 10000, 300);

        MyCar.Info();
        MyShip.Info();
        MyPlane.Info();
    }
}