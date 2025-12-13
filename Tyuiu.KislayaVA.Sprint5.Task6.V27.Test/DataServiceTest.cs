using Tyuiu.KislayaVA.Sprint5.Task6.V27.Lib;

namespace Tyuiu.KislayaVA.Sprint5.Task6.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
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
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "123 45 678 901 abc 234 xyz 567 890\n111\t222\t333\n444 5555 666");

            var service = new DataService();
            int result = service.LoadFromDataFile(tempFile);

            Assert.AreEqual(11, result);
            File.Delete(tempFile);
        }
    }
}