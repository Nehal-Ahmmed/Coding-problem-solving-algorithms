using System;

class SquareMatrixProblem
{

    class Matrix
    {
        public int size;
        public double[,] arr;

        public Matrix(double[,] brr)
        {
            arr = brr;
            size = brr.GetLength(0);
        }

        public static Matrix operator +(Matrix a, Matrix b)
        {
            double[,] crr = new double[a.size, b.size];
             for (int i = 0; i < crr.GetLength(0); i++)
            {
                for (int j = 0; j < crr.GetLength(1); j++)
                {
                    crr[i,j]=a.arr[i,j] + b.arr[i,j];
                }
            }
            return new Matrix(crr);
        }

        public static Matrix operator -(Matrix a, Matrix b)
        {
            double[,] crr = new double[a.size, b.size];
             for (int i = 0; i < crr.GetLength(0); i++)
            {
                for (int j = 0; j < crr.GetLength(1); j++)
                {
                    crr[i,j]=a.arr[i,j] - b.arr[i,j];
                }
            }
            return new Matrix(crr);
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            double[,] crr = new double[a.size, b.size];

            for (int i = 0; i < crr.GetLength(0); i++)
            {
                for (int j = 0; j < crr.GetLength(1); j++)
                {
                    crr[i, j] = 0;
                    for (int k = 0; k < crr.GetLength(0); k++)
                    {
                        crr[i, j] += a.arr[i, k] * b.arr[k, j];
                    }
                }
            }

            return new Matrix(crr);
        }
        
        public void Display()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
    public static void main()
    {
        double[,] arr = { { 1, 2 }, { 1, 2 } };
        double[,] brr = { { 1, 2 }, { 1, 2 } };
        Matrix matrix1 = new Matrix(arr);
        Matrix matrix2 = new Matrix(brr);

        Console.WriteLine("Matrix 1:");
        matrix1.Display();

        Console.WriteLine("\nMatrix 2:");
        matrix2.Display();

        Matrix matrix3 = matrix1 + matrix2;
        Console.WriteLine("\nMatrix 1 + Matrix 2:");
        matrix3.Display();

        Matrix matrix4 = matrix1 - matrix2;
        Console.WriteLine("\nMatrix 1 - Matrix 2:");
        matrix4.Display();

        Matrix matrix5 = matrix1 * matrix2;
        Console.WriteLine("\nMatrix 1 * Matrix 2:");
        matrix5.Display();
    }
}