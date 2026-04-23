using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_модуля_1
{
    public class RoadSurfaceChilde : RoadSurface
    {
        private double p; // степень сцепления

        // конструктор класса потомка
        public RoadSurfaceChilde(string type, double square, double coeficient, double p) : base(type, square, coeficient)
        {
            this.p = p;
        }

        public double P
        {
            get { return p; }
            set { p = value; }
        }

        // перегрузка метода isValid()
        public override bool isValid()
        {
            return base.isValid() && p > 0;
        }

        // функция Qp, которая определяет «качество» объекта
        public override double GetQuality()
        {
            if (p >= 0 || p <= 10)
            {
                return base.GetQuality() * 1.1 + p * 9;
            }
            else
            {
                return base.GetQuality() * 1.3 + p * 10;
            }
        }

        // метод для вывода информации объекта
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Cтепень сцепления: {p}");
            Console.WriteLine($"Качество объекта Qp: {GetQuality()}");
        }
    }
}
