using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task4.V2.Lib
{
    public class DataService : ISprint6Task4V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x - 0.7 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = Math.Cos(x) / (x - 0.7) - Math.Sin(x) * 12 * x + 2;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}