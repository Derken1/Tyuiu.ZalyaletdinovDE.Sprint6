using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[5, 5]
            {
                {   0, -19,  25,  34,  0 },
                { -19, -16,   1,  -5, 34 },
                {   1,  13,  -5, -17, -5 },
                {   3,  -9, -15,  -1,  0 },
                {   1,  20,  15,  -5, 31 }
            };

            int[,] wait = new int[5, 5]
            {
                {   0, -19,  25,  34,  0 },
                { -19, -16,   1,  -5, 34 },
                {   3,  -9, -15,  -1,  0 },
                {   1,  13,  -5, -17, -5 },
                {   1,  20,  15,  -5, 31 }
            };

            int[,] res = ds.Calculate(mtrx);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}