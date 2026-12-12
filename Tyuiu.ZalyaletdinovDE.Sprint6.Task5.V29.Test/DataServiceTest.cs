using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V29.txt");
            File.WriteAllText(path, "-5.1234\n10\n12.3456\n9.999\n15.5\n");

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { 10, 12.346, 15.5 };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}