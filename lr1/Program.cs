using System;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LR_One
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабараторная работа 1");
            Console.WriteLine("");
            Console.WriteLine("Выполнил: Бочков Данил Игоревич");
            Console.WriteLine("Группа: ИДПО_ИСИТ-З-У-22/1");
            Console.WriteLine("Дата рождения 22.07.2002");
            Console.WriteLine("Краснодарский Край, г. Лабинск");
            Console.WriteLine("Информатика");
            Console.WriteLine("Киберспорт, Видеомонтаж");
            Console.WriteLine("");
            Console.WriteLine("для завершения работы нажмите любую клавишу...");

            Console.ReadKey();

            double f = 5.0;  // пример значения f
            double y = 3.0;  // пример значения y

            double Z = 35.0 / f + y * f - (f + y) / 4.0;

            Console.WriteLine($"f = {f}");
            Console.WriteLine($"y = {y}");
            Console.WriteLine($"\nВыражение: Z = 35/f + y*f - (f + y)/4");
            Console.WriteLine($"Результат: Z = {Z}");

            Console.WriteLine($"\nИтог: 35/{f} + {y}*{f} - ({f} + {y})/4 = {Z}");

        }
    }
}