using Tyuiu.KislayaVA.Sprint5.Task7.V26.Lib;
namespace Tyuiu.KislayaVA.Sprint5.Task7.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
        [TestMethod]
        public void TestMethod2()
        {
            string testContent = "Hello 123 world!";
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, testContent);

            DataService ds = new DataService();
            string resultPath = ds.LoadDataAndSave(tempFile);

            string result = File.ReadAllText(resultPath);
            string expected = "word 123 word!";

            Assert.AreEqual(expected, result);
        }
     }
}