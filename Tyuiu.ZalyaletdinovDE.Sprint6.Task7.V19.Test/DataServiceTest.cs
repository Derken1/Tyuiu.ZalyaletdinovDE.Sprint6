using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task7.V19.Lib;

namespace Tyuiu.ZalyaetdinovDE.Sprint6.Task7.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V19.csv");
            File.WriteAllText(path, "1;2;3\n4;5;6\n7;8;9\n");

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            int[,] wait = new int[3, 3]
            {
                { 1, 2, 3 },
                { 2, 5, 2 },
                { 7, 8, 9 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}