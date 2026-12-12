using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11.Lib
{
    public class DataService : ISprint6Task2V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double num;
            double[] res = new double[stopValue - startValue + 1];

            for (int x = startValue, index = 0; x <= stopValue; x++, index++)
            {
                if (x + 1 != 0)
                {
                    num = Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x;
                }
                else num = 0;
                res[index] = Math.Round(num, 2);
            }
            return res;
        }
    }
}
