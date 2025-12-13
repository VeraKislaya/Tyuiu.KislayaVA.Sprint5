using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.KislayaVA.Sprint5.Task5.V29.Lib
{
    public class DataService : ISprint5Task5V29
    {
        public double LoadFromDataFile(string path)
        {
            double res = 99;

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                {
                    if ((number < res) && (number >= 10) && (Math.Round(number) == number))
                        res = number;
                }
            }
            return res;
        }
    }
}