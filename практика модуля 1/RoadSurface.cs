using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace практика_модуля_1
{
    public class RoadSurface
    {
        private string type;  // тип покрытия
        private double square;  // площадь покрытия
        private double coeficient;  //коэфициент весомости

        // приватный статический литс
        private static List<RoadSurface> listSurface = new List<RoadSurface>();

        // конструктор класса
        public RoadSurface(string type, double square, double coeficient)
        {
            this.type = type;
            this.square = square;
            this.coeficient = coeficient;
        }

        public string Type
        {
            get { return type; }
            set { type = value; }  
        }

        public double Square
        {
            get { return square; }
            set { square = value; }
        }

        public double Coeficient
        {
            get { return coeficient; }
            set { coeficient = value; }
        }

        // функция определения качества объекта Q
        public virtual double GetQuality()
        {
            return square * coeficient;
        }

        // метод вывода информации об объекте
        public virtual void PrintInfo()
        {
            Console.WriteLine($"Тип покрытия: {type}");
            Console.WriteLine($"Площадь покрытия: {square}");
            Console.WriteLine($"Коэфициент весомости: {coeficient}");
            Console.WriteLine($"Качество объекта Q: {GetQuality()}");
        }

        // метод проверки корректности значений полей
        public virtual bool isValid()
        {
            return !string.IsNullOrWhiteSpace(type) && square > 0 && coeficient > 0;
        }

        // метод добавления в статический список валидных объектов
        public static void Add(RoadSurface surface)
        {
            if (surface.isValid())
            {
                listSurface.Add(surface);
                Console.WriteLine("Объект успешно добавлен в список!");
            }
            else
            {
                Console.WriteLine("Ошибка! значения не валидны!");
            }
        }

        // метод удаления одного объекта из списка
        public static void RemoveAt(int index)
        {
            if (index >= 0 && index < listSurface.Count)
            {
                listSurface.RemoveAt(index);
                Console.WriteLine($"объект с индексом {index} был успешно удален");
            }
            else
            {
                Console.WriteLine("Неверный индекс");
            }
        }

        // метод удаления нескольких объектов из списка
        public static void RemoveAt(int index, int count)
        {
            if (index >= 0 && count > 0 && index + count < listSurface.Count)
            {
                listSurface.RemoveRange(index, count);
                Console.WriteLine($"Удалено {count} объектов с индекса {index}");
            }
            else
            {
                Console.WriteLine("Элемент выбран не корректно");
            }
        }

        // метод вычисляющий среднее значение величины Q в коллекции
        public static double AverageQ()
        {
            if (listSurface.Count == 0)
            {
                return 0;
            }

            double sum = 0;

            foreach (var obj in listSurface)
            {
                sum += obj.GetQuality();
            }

            return sum;
        }

        // доп методы для корректности тестов
        public static List<RoadSurface> GetList()
        {
            return new List<RoadSurface>(listSurface);
        }

        public static void ClearList()
        {
            listSurface.Clear();
        }
    }
}
