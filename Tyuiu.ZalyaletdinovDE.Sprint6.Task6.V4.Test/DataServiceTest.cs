using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task6.V4.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V4.txt");
            File.WriteAllText(path, "sun tree moon\napple green sky");

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);
            string wait = "sun moon green";

            Assert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}