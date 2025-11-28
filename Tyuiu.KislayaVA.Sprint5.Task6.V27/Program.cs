using Tyuiu.KislayaVA.Sprint5.Task6.V27.Lib;

DataService ds = new DataService();
Console.Title = "Спринт #5 | Выполнила: Кислая В. А. | РППБ25-1 ";
Console.WriteLine("************************************************************************");
Console.WriteLine("* Спринт #5                                                            *");
Console.WriteLine("* Тема: Работа с бинарными файлами                                     *");
Console.WriteLine("* Задание #6                                                           *");
Console.WriteLine("* Вариант #27                                                          *");
Console.WriteLine("* Выполнила: Кислая В. А. | РППБ25-1                                   *");
Console.WriteLine("************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                             *");
Console.WriteLine("* Вычислить значение по формуле и вывести на консоль.                  *");
Console.WriteLine("************************************************************************");

    Console.WriteLine("Введите путь к файлу:");
    string filePath = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(filePath))
    {
        Console.WriteLine("Путь к файлу не может быть пустым.");
        return;
    }

    filePath = filePath.Trim('"');

    int result = ds.LoadFromDataFile(filePath);
    Console.WriteLine($"Количество трёхзначных чисел: {result}");