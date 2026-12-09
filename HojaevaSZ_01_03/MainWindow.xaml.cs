using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HojaevaSZ_01_03
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Метод кнопки для получения качества объекта базового класса
        private void btnCalcBase_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (tbNameBaseProduct.Text.Trim() == string.Empty || tbProteinBaseProduct.Text.Trim() == string.Empty
                    || tbUglevodBaseProduct.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Введите все данные", "Ошибка");
                    return;
                }

                if (!double.TryParse(tbProteinBaseProduct.Text.Trim().Replace('.', ','), out double protein)
                    || !double.TryParse(tbUglevodBaseProduct.Text.Trim().Replace('.', ','), out double uglevod))
                {
                    MessageBox.Show("Введите корректные числовые значения", "Ошибка");
                    return;
                }
                var product = new BaseProduct(tbNameBaseProduct.Text.Trim(), protein, uglevod);

                string result = product.GetInfo() + " | Качество: " + product.GetQ();
                tbResult.Text = result;
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Введите корректные числовые значения", "Ошибка");
            }
        }

        // Метод кнопки для получения качества объекта дочернего класса
        private void btnCalcSub_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (tbNameSubProduct.Text.Trim() == string.Empty || tbProteinSubProduct.Text.Trim() == string.Empty
                    || tbUglevodSubProduct.Text.Trim() == string.Empty || tbFatSubProduct.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Введите все данные", "Ошибка");
                    return;
                }
                if (!double.TryParse(tbProteinSubProduct.Text.Trim().Replace('.', ','), out double protein)
                    || !double.TryParse(tbUglevodSubProduct.Text.Trim().Replace('.', ','), out double uglevod)
                    || !double.TryParse(tbFatSubProduct.Text.Trim().Replace('.', ','), out double fat))
                {
                    MessageBox.Show("Введите корректные числовые значения", "Ошибка");
                    return;
                }
                var product = new SubProduct(tbNameSubProduct.Text.Trim(), protein, uglevod, fat);

                string result = product.GetInfo() + " | Качество: " + product.GetQ();
                tbSubResult.Text = result;
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Введите корректные числовые значения", "Ошибка");
            }
        }
    }
}
