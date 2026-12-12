using Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(1, 2);
            CollectionAssert.AreEqual(new double[] { 3.97, 5.32 }, res);
        }
    }
}
