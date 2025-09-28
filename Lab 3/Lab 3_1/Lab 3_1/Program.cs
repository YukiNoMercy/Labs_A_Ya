using System;
struct Vector : IEquatable<Vector>
{
    private double _x;
    private double _y;
    private double _z;

    public double X { get { return _x; } }
    public double Y { get { return _y; } }
    public double Z { get { return _y; } }
    
    public Vector(double x, double y, double z)
    {
        _x = x;
        _y = y;
        _z = z;
    }

    public double Length => Math.Sqrt(X *  X + Y * Y + Z * Z);

    public static Vector operator +(Vector a, Vector b)
    {
        return new Vector(a.X + b.X, a.Y + b.Y, a.Z + b.Z); 
    }
    public static Vector operator -(Vector a, Vector b)
    {
        return new Vector(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
    }
    public static double operator *(Vector a, Vector b)
    {
        return  a.X *b.X + a.Y * b.Y + a.Z * b.Z;
    }
    public static Vector operator *(Vector a, double b)
    {
        return new Vector(a.X * b, a.Y * b, a.Z * b);
    }
    public static Vector operator *(double b, Vector a)
    {
        return new Vector(a.X * b, a.Y * b, a.Z * b);
    }
    public static Vector operator ^(Vector a, Vector b)
    {
        return new Vector(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X);
    }

    public static bool operator ==(Vector v1, Vector v2)
    {
        return v1.Length == v2.Length;
    }

    public static bool operator !=(Vector v1, Vector v2)
    {
        return !(v1 == v2);
    }

    public static bool operator <(Vector v1, Vector v2)
    {
        return v1.Length < v2.Length;
    }

    public static bool operator >(Vector v1, Vector v2)
    {
        return v1.Length > v2.Length;
    }

    public static bool operator <=(Vector v1, Vector v2)
    {
        return v1.Length <= v2.Length;
    }

    public static bool operator >=(Vector v1, Vector v2)
    {
        return v1.Length >= v2.Length;
    }

    public bool Equals(Vector other)
    {
        return this == other;
    }

    public override bool Equals(object obj)
    {
        return obj is Vector other && this == other;
    }

    public override int GetHashCode()
    {
        return Length.GetHashCode();
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z}) [Length: {Length:F2}]";
    }
}

class Program
{
    static void Main()
    {
        Vector v1 = new Vector(1, 2, 3);
        Vector v2 = new Vector(4, 5, 6);

        Console.WriteLine($"v1 = {v1}");
        Console.WriteLine($"v2 = {v2}");
        Console.WriteLine();

        // Сложение
        Vector sum = v1 + v2;
        Console.WriteLine($"v1 + v2 = {sum}");

        // Умножение на число
        Vector scaled = v1 * 2.5;
        Console.WriteLine($"v1 * 2.5 = {scaled}");

        // Скалярное умножение
        double dotProduct = v1 * v2;
        Console.WriteLine($"v1 * v2 (скалярное) = {dotProduct}");

        // Векторное умножение
        Vector crossProduct = v1 ^ v2;
        Console.WriteLine($"v1 ^ v2 (векторное) = {crossProduct}");
        Console.WriteLine();

        // Логические операторы
        Vector v3 = new Vector(0, 0, 3); 
        Vector v4 = new Vector(2, 2, 1); 

        Console.WriteLine($"v3 = {v3}");
        Console.WriteLine($"v4 = {v4}");
        Console.WriteLine();

        Console.WriteLine($"v3 == v4: {v3 == v4}"); 
        Console.WriteLine($"v3 != v4: {v3 != v4}"); 
        Console.WriteLine($"v3 < v4: {v3 < v4}");   
        Console.WriteLine($"v3 > v4: {v3 > v4}");   
        Console.WriteLine($"v3 <= v4: {v3 <= v4}"); 
        Console.WriteLine($"v3 >= v4: {v3 >= v4}"); 
    }
}
