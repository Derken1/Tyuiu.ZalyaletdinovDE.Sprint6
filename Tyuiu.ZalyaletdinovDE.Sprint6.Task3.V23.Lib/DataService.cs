using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23.Lib
{
    public class DataService : ISprint6Task3V23
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int[] colArray = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                colArray[i] = matrix[i, 1];
            }

            Array.Sort(colArray);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 1] = colArray[i];
            }

            return matrix;
        }
    }
}