using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HojaevaSZ_01_03
{
    public class SubProduct : BaseProduct
    {
        // Дополнительное поле дочернего класса
        private double fat = 0;

        // Свойство для дополнительно поля
        public double Fat
        {
            get
            {
                return fat;
            }
            set
            {
                if (value >= 0)
                {
                    fat = value;
                }
                else
                {
                    value = 0;
                }
            }
        }

        // Наследуемый конструктор
        public SubProduct(string name, double countProtein, double countUglevod, double countFat) : base(name, countProtein, countUglevod)
        {
            Fat = countFat;
        }

        // Расчет качества с использованием функции базового
        public double GetQ()
        {
            if (fat <= 20)
                return base.GetQ() * 1.2 + Fat * 9;
            else
                return base.GetQ() * 1.5 + Fat * 10;
        }

        //Вывод информации с использованием функции базового
        public string GetInfo()
        {
            return base.GetInfo() + " | Жиры: " + Fat;
        }
    }
}
