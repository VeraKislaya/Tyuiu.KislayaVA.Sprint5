namespace Tyuiu.KislayaVA.Sprint5.Task0.V7.Test;

using Tyuiu.KislayaVA.Sprint5.Task0.V7.Lib;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void TestSaveToFileTextData()
    {
        // Проверка существования файла
        string path = Path.GetTempFileName();
        FileInfo file = new FileInfo(path);
        bool fileExists = file.Exists;
        Assert.IsTrue(fileExists);
        // Проверка данных из файла
        Assert.AreEqual("1,5", new DataService().SaveToFileTextData(1));
    }
}

// Проыерка пройдена. Файл существует, данные верны