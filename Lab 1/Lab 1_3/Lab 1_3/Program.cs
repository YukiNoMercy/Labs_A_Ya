using System;
public class Point
{
    private int _coordX;
    private int _coordY;

    public int get_coordX => _coordX;
    public int get_coordY => _coordY;

    public Point(int coordX, int coordY)
    {
        (_coordX, _coordY) = (coordX, coordY);
    }

}

public class Figure
{

    Point[] points;
    public string Name { get; set; }

    #region конструкторы

    public Figure(Point point1, Point point2, Point point3)
        : this("figure", point1, point2, point3)
    {
    }
    public Figure(Point point1, Point point2, Point point3, Point point4)
        : this("figure", point1, point2, point3, point4)
    {
    }
    public Figure(Point point1, Point point2, Point point3, Point point4, Point point5)
        : this("figure", point1, point2, point3, point4, point5)
    {
    }

    public Figure(string name, Point point1, Point point2, Point point3)
    {
        Name = name;
        points = new Point[] { point1, point2, point3 };
    }
    public Figure(string name, Point point1, Point point2, Point point3, Point point4)
    : this(name, point1, point2, point3)
    {
        points = new Point[] { point1, point2, point3, point4 };
    }
    public Figure(string name, Point point1, Point point2, Point point3, Point point4, Point point5)
    : this(name, point1, point2, point3, point4)
    {
        points = new Point[] { point1, point2, point3, point4, point5 };
    }

    #endregion

    public double LenghtSide(Point A, Point B)
    {
        int deltaX = B.get_coordX - A.get_coordX;
        int deltaY = B.get_coordY - A.get_coordY;
        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }

    public double PerimeterCalculator()
    {
        double perimeter = 0;
        for (int i = 0; i < this.points.Length; i++)
        {
            Point currentPoint = this.points[i];
            Point nextPoint = this.points[(i + 1) % this.points.Length];
            perimeter += LenghtSide(currentPoint, nextPoint);
        }
        return perimeter;
    }
}


class Program
{
    public static void Main()
    {
        Point Point1 = new Point(0, 0);
        Point Point2 = new Point(4, 0);
        Point Point3 = new Point(0, 2);

        Figure triengle = new Figure("triengle", Point1, Point2, Point3);

        Point Point4 = new Point(1, 2);

        Figure quadrangleic = new Figure("quadrangleic", Point1, Point2, Point3, Point4);

        Point Point5 = new Point(3, 2);

        Figure pentagon = new Figure("pentagon", Point1, Point2, Point3, Point4, Point5);

        Console.WriteLine($"{triengle.Name} - {triengle.PerimeterCalculator()}");
        Console.WriteLine($"{quadrangleic.Name} - {quadrangleic.PerimeterCalculator()}");
        Console.WriteLine($"{pentagon.Name} - {pentagon.PerimeterCalculator()}");
    }
}