using System;
using System.Globalization;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29.Lib
{
    public class DataService : ISprint6Task5V29
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            double[] numsArray = new double[tokens.Length];

            for (int i = 0; i < tokens.Length; i++)
            {
                string normalized = tokens[i].Replace(',', '.');
                double val = double.Parse(normalized, CultureInfo.InvariantCulture);
                numsArray[i] = Math.Round(val, 3);
            }

            numsArray = numsArray.Where(val => val >= 10).ToArray();
            len = numsArray.Length;

            return numsArray;
        }
    }
}