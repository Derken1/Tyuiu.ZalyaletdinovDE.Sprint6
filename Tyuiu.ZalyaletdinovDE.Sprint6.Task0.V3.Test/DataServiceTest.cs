using Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(2);
            Assert.AreEqual(4.571, res);
        }
    }
}
