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
using System.Windows.Shapes;
using System.IO;

namespace Практическая_работа__13
{
    /// <summary>
    /// Логика взаимодействия для Settings.xaml
    /// </summary>
    public partial class Settings : Window
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void Set_click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(tb_Column.Text, out int value)) 
            {
                Data1.column = value;
            }
            else
            {
                MessageBox.Show("Ошибка ввода столбца");
                tb_Column.Focus();
                return;
            }

            if (int.TryParse(tb_Row.Text, out int value2))
            {
                Data1.row = value2;
            }
            else
            {
                MessageBox.Show("Ошибка ввода строки");
                tb_Row.Focus();
                return;
            }
            this.Close();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            tb_Column.Focus();
            tb_Column.Text = Data1.column.ToString();
            tb_Row.Text = Data1.row.ToString();
            if (File.Exists("config.ini"))
            {
                string[] line = File.ReadAllLines("config.ini");
                if (line.Length != 0)
                {
                    Data1.row = Convert.ToInt32(line[0]);
                    Data1.column = Convert.ToInt32(line[1]);
                    tb_Column.Text = Data1.column.ToString();
                    tb_Row.Text = Data1.row.ToString();
                }
            }
        }
    }
}
