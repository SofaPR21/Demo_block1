using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_модуля_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var r1 = new RoadSurface("Асфальт", 100, 2.5);
            var r2 = new RoadSurface("Галька", 110, 3.2);

            var r3 = new RoadSurfaceChilde("Щебень", 150, 1.8, 5);
            var r4 = new RoadSurfaceChilde("Пластилин", 90, 4.8, 2);

            // Добавление объектов
            Console.WriteLine("Добавление объектов...");
            RoadSurface.Add(r1);
            RoadSurface.Add(r2);
            RoadSurface.Add(r3);
            RoadSurface.Add(r4);

            // Проверка валидности объекта
            var r5 = new RoadSurface("", -10, -4);
            RoadSurface.Add(r5);

            var r6 = new RoadSurfaceChilde("", -10, -4, -1);
            RoadSurface.Add(r6);

            Console.WriteLine("---Список объектов---");
            var list = RoadSurface.GetList();
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"Объект {i}");
                list[i].PrintInfo();
                Console.WriteLine("\n");
            }

            // среднее Q
            Console.WriteLine($"Среднее Q: {RoadSurface.AverageQ()}");

            // Удаление объекта 1
            RoadSurface.RemoveAt(1);

            // удаление нескольких объектов 0-2
            RoadSurface.RemoveAt(0, 2);
        }
    }
}
