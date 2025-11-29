using Tyuiu.KislayaVA.Sprint5.Task2.V15.Lib;

namespace Tyuiu.KislayaVA.Sprint5.Task2.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
            // Данные
            
            int[,] matrix = new int[,] {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            string Data = ds.SaveToFileTextData(matrix);
            string fileContent = File.ReadAllText(Data);
            string[] lines = fileContent.Split('\n');

            // Проверка замены нечетных чисел на 0
            Assert.AreEqual("0;2;0", lines[0].Trim());
            Assert.AreEqual("4;0;6", lines[1].Trim());

        }
    }
}