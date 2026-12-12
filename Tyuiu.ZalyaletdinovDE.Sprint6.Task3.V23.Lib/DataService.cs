using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23.Lib
{
    public class DataService : ISprint6Task3V23
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows - 1; i++)
            {
                for (int k = i + 1; k < rows; k++)
                {
                    if (matrix[i, 1] > matrix[k, 1])
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            int temp = matrix[i, j];
                            matrix[i, j] = matrix[k, j];
                            matrix[k, j] = temp;
                        }
                    }
                }
            }

            return matrix;
        }
    }
}