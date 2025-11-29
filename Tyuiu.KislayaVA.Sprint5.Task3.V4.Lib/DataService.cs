using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.KislayaVA.Sprint5.Task3.V4.Lib
{
    public class DataService : ISprint5Task3V4
    {
        public string SaveToFileTextData(int x)
        {
            double f = Math.Round(Math.Log((x + 1d) / (x + 2d)), 3);

            string ress = f.ToString();

            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.txt");

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate)))
            {
                writer.Write(BitConverter.GetBytes(f));
            }

            return ress;
        }
    }
}