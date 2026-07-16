using System.Data;
using System.Diagnostics.CodeAnalysis;
public class MagicSquareMatrix
{
    public static bool IsMagicSquare(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        int sum = 0;
        for (int j = 0; j < n; j++)
        {
            sum += matrix[0, j];
        }
        for (int i = 1; i < n; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < n; j++)
            {
                rowSum += matrix[i, j];
            }
            if (rowSum != sum)
            {
                return false;
            }
        }
        for (int j = 0; j < n; j++)
        {
            int colSum = 0;
            for (int i = 0; i < n; i++)
            {
                colSum += matrix[i, j];
            }
            if (colSum != sum)
            {
                return false;
            }
        }
        int diagSum1 = 0;
        for (int i = 0; i < n; i++)
        {
            diagSum1 += matrix[i, i];
        }
        if (diagSum1 != sum)
        {
            return false;
        }
        int diagSum2 = 0;
        for (int i = 0; i < n; i++)
        {
            diagSum2 += matrix[i, n - 1 - i];
        }
        if (diagSum2 != sum)
        {
            return false;
        }
        return true;
    }
    public static void Main (string[] args)
    {
        int[,] matrix = new int[,]
        {
            { 8, 1, 6 },
            { 3, 5, 7 },
            { 4, 9, 2 }
        };
        bool isMagicSquare = IsMagicSquare(matrix);
        Console.WriteLine(isMagicSquare);
    }
}
    