using Tyuiu.KislayaVA.Sprint5.Task1.V23.Lib;

// Работает без неймспейса

Console.Title = "Спринт #5| Выполнила: Кислая В. А. | РППб25-1 ";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
Console.WriteLine("* Задание #1                                                              *");
Console.WriteLine("* Вариант #23                                                             *");
Console.WriteLine("* Выполнил: Выполнила: Кислая В. А. | РППб25-1                            *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дана функция на диапазоне от -5 до 5 с шагом 1. Произвести проверку     *");
Console.WriteLine("* деления на ноль. Результат сохранить в текстовый файл                   *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int x = -5;
int y = 5;
Console.WriteLine(" Диапазон от -5 до 5. Шаг 1. Функция");

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

string res = ds.SaveToFileTextData(x, y);
StreamReader sr = new StreamReader(res);
Console.WriteLine("Файл находится по следующему пути " + res);
Console.WriteLine(" Значения функции: ");
string line = sr.ReadLine();
while (line != null)
{
    Console.WriteLine(line);
    line = sr.ReadLine();
}

// Результат выводится, все хорошо