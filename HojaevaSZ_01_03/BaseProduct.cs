using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HojaevaSZ_01_03
{
    public class BaseProduct
    {
        // Поля базового класса
        private string title;
        private double protein = 0;
        private double uglevod = 0;


        // Свойства для полей
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (value != string.Empty)
                {
                    title = value;
                }
            }
        }

        public double Protein
        {
            get
            {
                return protein;
            }
            set
            {
                if (value >= 0)
                {
                    protein = value;
                }
                else
                {
                    protein = 0;
                }
            }
        }

        public double Uglevod
        {
            get
            {
                return uglevod;
            }
            set
            {
                if (value >= 0)
                {
                    uglevod = value;
                }
                else
                {
                    uglevod = 0;
                }
            }
        }

        // Конструктор
        public BaseProduct(string name, double countProtein, double countUglevod)
        {
            Title = name;
            Protein = countProtein;
            Uglevod = countUglevod;
        }

        // Расчет качества
        public double GetQ()
        {
            return uglevod * 8 + protein * 5;
        }

        // Вывод информации
        public string GetInfo()
        {
            return "Продукт: " + title + " | Белки: " + protein + " | Углеводы: " + uglevod;
        }
    }
}
