using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3.Lib
{
    public class DataService : ISprint6Task0V3
    {
        public double Calculate(int x)
        {
            double val = 4 * Math.Pow(x, 3) / (double)(Math.Pow(x, 3) - 1);
            return Math.Round(val, 3);
        }
    }
}
