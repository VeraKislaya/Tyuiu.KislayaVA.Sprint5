using Tyuiu.KislayaVA.Sprint5.Task3.V4.Lib;

namespace Tyuiu.KislayaVA.Sprint5.Task3.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.GetTempFileName();
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
        [TestMethod]
        public void CheckedExists() {
            DataService ds = new DataService();
            int x = 5;
            string expectedText = ds.SaveToFileTextData(x);

            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.txt");
            byte[] bytes = File.ReadAllBytes(path);
            double savedValue = BitConverter.ToDouble(bytes, 0);

            Assert.AreEqual(double.Parse(expectedText), savedValue, 0.0001);
        }
    }
}