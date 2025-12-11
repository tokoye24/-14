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

namespace Практическая_работа__13
{
    /// <summary>
    /// Логика взаимодействия для PasswordWindow.xaml
    /// </summary>
    public partial class PasswordWindow : Window
    {
        public PasswordWindow()
        {
            InitializeComponent();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            Pass.Focus();
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            if (Pass.Password == "123") Close();
            else
            {
                MessageBox.Show("Неверный пароль");
                Pass.Focus();
            }
        }

        private void Esc_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.Owner.Close();
        }
    }
}
