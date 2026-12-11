using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9.Lib
{
    public class DataService : ISprint6Task1V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double num;
            double[] res = new double[stopValue - startValue + 1];

            for (int x = startValue, index = 0; x <= stopValue; x++, index++)
            {
                if (Math.Sin(x) + 1 != 0)
                {
                    num = 2 * x - 4 + (2 * x - 1) / (double)(Math.Sin(x) + 1);
                }
                else num = 0;
                res[index] = Math.Round(num, 2);
            }
            return res;
        }
    }
}
