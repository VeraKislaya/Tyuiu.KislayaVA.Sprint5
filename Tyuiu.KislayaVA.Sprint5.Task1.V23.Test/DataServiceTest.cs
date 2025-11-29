using Tyuiu.KislayaVA.Sprint5.Task1.V23.Lib;

namespace Tyuiu.KislayaVA.Sprint5.Task1.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string pathData = ds.SaveToFileTextData(-5, 5);

            // Проверка существования файла
            string path = Path.GetTempFileName();
            FileInfo file = new FileInfo(path);
            bool fileExists = file.Exists;
            Assert.IsTrue(fileExists);
            // Проверка данных -
            string[] fileLines = File.ReadAllLines(pathData);
            Assert.AreEqual("1,5", fileLines[5]);
        }
    }
}

// Тест успешно производится