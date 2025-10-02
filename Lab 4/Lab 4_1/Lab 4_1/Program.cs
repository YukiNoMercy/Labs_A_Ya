using System;

public class Matrix
{
    private double[,] _matrix;
    private static Random _random = new Random();

    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
        {
            throw new ArgumentException("Количество столбцов и строк должно быть положительным");
        }
        Rows = rows;
        Columns = columns;
        _matrix = new double[Rows, Columns];

        Console.Write("Введите минимальное значение для случайных чисел: ");
        double minvalue = double.Parse(Console.ReadLine());
        Console.Write("Введите максимальное значение для случайных чисел: ");
        double maxValue = double.Parse(Console.ReadLine());

        FillRandom(minvalue, maxValue);

    }

    private void FillRandom(double minValue, double maxValue)
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                _matrix[i, j] = minValue + (_random.NextDouble() * (maxValue - minValue));
            }
        }
    }

    public double this[int row, int column]
    {
        get
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индекс выходит за границы матрицы");
            return _matrix[row, column];
        }
        set
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индекс выходит за границы матрицы");
            _matrix[row, column] = value;
        }
    }

    public static Matrix operator +(Matrix matrix1, Matrix matrix2)
    {
        if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns)
        {
            throw new ArgumentException("Матрицы должны быть одного размера для сложения");
        }
        Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);

        for (int i = 0; i < matrix1.Rows; i++)
        {
            for (int j = 0; j < matrix1.Columns; j++)
            {
                result[i, j] = matrix1[i, j] + matrix2[i, j];
            }
        }

        return result;
    }

    public static Matrix operator -(Matrix matrix1, Matrix matrix2)
    {
        if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns)
        {
            throw new ArgumentException("Матрицы должны быть одного размера для сложения");
        }
        Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);

        for (int i = 0; i < matrix1.Rows; i++)
        {
            for (int j = 0; j < matrix1.Columns; j++)
            {
                result[i, j] = matrix1[i, j] - matrix2[i, j];
            }
        }

        return result;
    }

    public static Matrix operator /(Matrix matrix1, double scalar) 
    {
        if (scalar == 0)
        {
            throw new DivideByZeroException("Деление на 0 невозможно");
        }

        Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);

        for (int i = 0; i < matrix1.Rows; i++)
        {
            for (int j = 0;j < matrix1.Columns; j++)
            {
                result[i, j] = (matrix1[i, j] / scalar);
            }
        }
        return result;
    }

    public static Matrix operator *(Matrix matrix, double scalar)
    {
        Matrix result = new Matrix(matrix.Rows, matrix.Columns);
        for (int i = 0; i < matrix.Rows; i++)
        {
            for(int j = 0; j < matrix.Columns; j++)
            {
                result[i, j] *= scalar;
            }
        }
        return result;
    }
    public static Matrix operator *(double scalar, Matrix matrix)
    {
        return matrix * scalar;
    }

    

    public static Matrix operator *(Matrix a, Matrix b)
    {
        if (a.Columns != b.Rows)
            throw new ArgumentException("Количество столбцов первой матрицы должно равняться количеству строк второй матрицы");

        Matrix result = new Matrix(a.Rows, b.Columns);

        for (int i = 0; i < a.Rows; i++)
        {
            for (int j = 0; j < b.Columns; j++)
            {
                double sum = 0;
                for (int k = 0; k < a.Columns; k++)
                {
                    sum += a[i, k] * b[k, j];
                }
                result[i, j] = sum;
            }
        }

        return result;
    }

    public void Print()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                Console.Write($"{_matrix[i, j]:F2}\t");
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Создание матрицы A 2x3:");
            Matrix A = new Matrix(2, 3);
            Console.WriteLine("Матрица A:");
            A.Print();

            Console.WriteLine("\nСоздание матрицы B 2x3:");
            Matrix B = new Matrix(2, 3);
            Console.WriteLine("Матрица B:");
            B.Print();

            Console.WriteLine("\nСложение матриц A + B:");
            Matrix C = A + B;
            C.Print();

            Console.WriteLine("\nВычитание матриц A - B:");
            Matrix D = A - B;
            D.Print();

            Console.WriteLine("\nСоздание матрицы E 3x2:");
            Matrix E = new Matrix(3, 2);
            Console.WriteLine("Матрица E:");
            E.Print();

            Console.WriteLine("\nУмножение матриц A * E:");
            Matrix F = A * E;
            F.Print();

            Console.WriteLine("\nУмножение матрицы A на число 2:");
            Matrix G = A * 2;
            G.Print();

            Console.WriteLine("\nДеление матрицы A на число 2:");
            Matrix H = A / 2;
            H.Print();

            // Демонстрация работы индексатора
            Console.WriteLine($"\nЭлемент A[0,0] = {A[0, 0]:F2}");
            A[0, 0] = 10.5;
            Console.WriteLine($"После изменения A[0,0] = {A[0, 0]:F2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}