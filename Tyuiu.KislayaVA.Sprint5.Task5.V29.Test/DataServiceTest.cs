using Tyuiu.KislayaVA.Sprint5.Task5.V29.Lib;
namespace Tyuiu.KislayaVA.Sprint5.Task5.V29.Test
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
            string testFile = "test.txt";
            File.WriteAllLines(testFile, new[]
            {
            "99.5",
            "15",
            "9",
            "10.0",
            "25.3",
            "14",
            "10"
        });

            var result = ds.LoadFromDataFile(testFile);

            Assert.AreEqual(result, 10);

            File.Delete(testFile);
        }
    }
}