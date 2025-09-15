// Lab3

//for (int i = 0; i < 10; i++)
//   {
//       Console.WriteLine(i);
//   }
//int k = 10;
//do
//{
//    Console.WriteLine(k);
//    k--;
//}
//while (k > 0);
//   string txt = "Hello World";
//foreach(char symb in txt )
//   {
//       Console.WriteLine(symb);
//   }  
//for (int i = 1; i < 10; i++)
//{
//    for (int j = 1; j < 10; j++)
//    {
//        Console.Write($"{i * j}\t");
//    }
//    Console.WriteLine();
//}
//for (int i = 0; i < 10; i++)
//{
//    if (i == 5) continue;
//    Console.WriteLine(i);
//}
//while (true)
//{
//    string x = Console.ReadLine();
//    Console.WriteLine(x);
//}
//dayofweek day = dayofweek.Понедельник;
//Console.WriteLine(day);
//enum dayofweek
//{
//    Понедельник = 1, второник, среда, четверг, пятница, суббота, воскресенье
//}
//taskpriority priority = taskpriority.high;
//Console.WriteLine((int)priority);
//enum taskpriority
//{
//    low = 1,

//    medium = 2,

//    high = 3
//}

//dayofweek day = dayofweek.суббота;
//switch (day)
//{
//    case dayofweek.суббота:
//    case dayofweek.воскресенье:
//        Console.WriteLine("Выходной");
//        break;
//    default:
//        Console.WriteLine("Будний день");
//        break;

//}  
//taskpriority priority = taskpriority.high;
//Console.WriteLine((int)priority);
//enum taskpriority
//{
//    low = 1,

//    medium = 2,

//    high = 3
//}
//enum dayofweek
//{
//    Понедельник = 1, второник, среда, четверг, пятница, суббота, воскресенье
//}


//задания 5
for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Всего одна ошибка и ты ошибся.");
}

//задание6
int n = int.Parse(Console.ReadLine());
for (int i = 0; i <= n; i++)
{
    Console.WriteLine($"{i} в квадрате = {i * i }");
}



//Задание 7
string oda = Console.ReadLine();
int Myau = int.Parse(Console.ReadLine());
for (int i = 0; i < Myau; i++)
{
    Console.WriteLine(oda);
}
//задание 8
bool Even = true;

for (int i = 0; i < 10; i++)
{
    int number = int.Parse(Console.ReadLine());
    if (number % 2 != 0)
    {
        Even = false;
    }
}

Console.WriteLine(Even ? "YES" : "NO");

//задание 9 
Console.WriteLine("Добро пожаловать на стрельбище!");
Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
int shots = 0;
for (int i = 0; ; i++)
{
    Console.Write("Нажмите Enter для выстрела:");
    string input = Console.ReadLine();
    if (input == "Стоп")
    {
        break;
    }

    Console.WriteLine("Выстрел совершен.");
    shots++;

}

Console.WriteLine($"Стрельба завершена.");
Console.WriteLine($"Израсходовано боеприпасов:{shots}");


