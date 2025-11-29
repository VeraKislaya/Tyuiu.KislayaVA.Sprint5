using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KislayaVA.Sprint5.Task2.V15.Lib
{
    public class DataService : ISprint5Task2V15
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.GetTempFileName();
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);



            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int i = 0; i < rows; i++)
                {
                    var rowValues = new string[columns];
                    for (int j = 0; j < columns; j++)
                    {
                        rowValues[j] = (matrix[i, j] % 2 != 0 ? 0 : matrix[i, j]).ToString();
                        Console.WriteLine(rowValues[j]);
                    }
                    writer.Write(string.Join(";", rowValues));
                    if (i < rows - 1)
                    {
                        writer.WriteLine();
                    }
                }
            }

            return path;
        }
    }
}