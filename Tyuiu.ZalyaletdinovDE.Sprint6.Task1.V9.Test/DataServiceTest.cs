using Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(1, 2);
            CollectionAssert.AreEqual(new double[] { -1.46, 1.57 }, res);
        }
    }
}
