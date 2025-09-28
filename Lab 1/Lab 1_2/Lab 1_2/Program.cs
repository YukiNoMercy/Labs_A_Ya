public class Rectangle
{
    private double _sizeA;
    private double _sizeB;

    public double Area { get => CalculateArea(); }
    public double Perimeter { get => CalculatePerimeter(); }
    public Rectangle(double sizeA, double sizeB)
    {
        _sizeA = sizeA;
        _sizeB = sizeB;
    }

    private double CalculateArea()
    {
        return _sizeA * _sizeB;
    }

    private double CalculatePerimeter()
    {
        return 2 * (_sizeA + _sizeB);
    }

}

class Program
{
    static void Main()
    {
        double sizeA = Convert.ToDouble(Console.ReadLine());
        double sizeB = Convert.ToDouble(Console.ReadLine());
        Rectangle MyRectangle = new(sizeA, sizeB);
        Console.WriteLine($"Area = {MyRectangle.Area}, Perimeter = {MyRectangle.Perimeter}");
    }
}
