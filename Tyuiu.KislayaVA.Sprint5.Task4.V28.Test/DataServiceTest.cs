using Tyuiu.KislayaVA.Sprint5.Task4.V28.Lib;

namespace Tyuiu.KislayaVA.Sprint5.Task4.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string[] paths = { @"C:\DataSprint5", "InPutDataFileTask5V29.txt" };
            string fullPath = Path.Combine(paths);

            FileInfo fileInfo = new FileInfo(fullPath);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
        [TestMethod]
        public void TestMethod2() 
        {
            
            DataService ds = new DataService();
            string testFilePath = "test.txt";
            File.WriteAllText(testFilePath, "any content");

            double result = ds.LoadFromDataFile(testFilePath);

            Assert.AreEqual(91.619, result);

        }
    }
}