using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using System.IO;

namespace Практическая_работа__13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        int[,] matr;
        Random rnd = new Random();
        public static void Save(int[,] matr)
            {
                SaveFileDialog save = new SaveFileDialog();
                save.DefaultExt = ".txt";
                save.Filter = "Все файлы (*.*) | *.*";
                save.Title = "Сохранение матрицы";
                if (save.ShowDialog() == true)
                {
                    StreamWriter strW = new StreamWriter(save.FileName);
                    strW.WriteLine(matr.GetLength(0));
                    strW.WriteLine(matr.GetLength(1));
                    for (int i = 0; i < matr.GetLength(0); i++)
                    {
                        for (int j = 0; j < matr.GetLength(1); j++)
                        {
                            strW.WriteLine(matr[i, j]);
                        } 

                    }
                    strW.Close();
                }
        }
            public static void Open(ref int[,] matr)
            {
                OpenFileDialog open = new OpenFileDialog();
                open.DefaultExt = ".txt";
                open.Filter = "Все файлы (*.*) | *.*";
                open.Title = "Открытие матрицы";
                if (open.ShowDialog() == true)
                {
                    StreamReader strR = new StreamReader(open.FileName);
                    int length = Convert.ToInt32(strR.ReadLine());
                    int length2 = Convert.ToInt32(strR.ReadLine());
                    matr = new int[length, length2];
                    for (int i = 0; i < matr.GetLength(0); i++)
                    {
                        for(int j = 0; j < matr.GetLength(1); j++)
                        {
                            matr[i, j] = Convert.ToInt32(strR.ReadLine());
                        }
                    }
                    strR.Close();
                }
            }
        private void Exit_click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Description_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вариант №12: Дана матрица размера M * N и целое число K (1 < K < N).\n\rРассчитать сумму и/или произведение K-ого столбца матрицы.\r\nБадайкин Артём ИСП-31 09.12.2025");
        }

        private void Save_click(object sender, RoutedEventArgs e)
        {
            Save(matr);
        }

        private void Open_click(object sender, RoutedEventArgs e)
        {
            Open(ref matr);
            matrix_dg.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }

        private void Generic_click(object sender, RoutedEventArgs e)
        {
            int M = rnd.Next(0, 100);
            int N = rnd.Next(0, 100);
            matr = new int[M, N];
            for (int i = 0; i < M; i++)
            {
                for(int j = 0; j < N; j++)
                {
                    matr[i, j] = rnd.Next(0, 100);
                }
            }
            matrix_dg.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            MatrSize.Text = $"{M} x {N}";
        }

        private void Create_click(object sender, RoutedEventArgs e)
        {
            try
            {
                int M = Convert.ToInt32(MatrStr_tb.Text);
                int N = Convert.ToInt32(MatrCol_tb.Text);
                matr = new int[M, N];
                for (int i = 0; i < M; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        matr[i, j] = 0;
                    }
                }
                matrix_dg.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
                MatrSize.Text = $"{M} x {N}";
            }
            catch
            {
                MessageBox.Show("Ошибка создания. Проверьте данные ввода");
                MatrStr_tb.Focus();
            }
        }

        private void Sumary_click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool f = int.TryParse(ColumnCount_tb.Text, out int K);
                if (f)
                {
                    int sum = CountClass.Sumary(K, matr);
                    Sum_tb.Text = sum.ToString();
                }
                else throw new Exception("Некорректный номер столбца");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Multiplication_click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool f = int.TryParse(ColumnCount_tb.Text, out int K);
                if (f)
                {
                    int mult = CountClass.Multiplication(K, matr);
                    Multipl_tb.Text = mult.ToString();
                }
                else throw new Exception("Некорректный номер столбца");
            }
            catch(Exception text)
            {
                MessageBox.Show(text.Message);
            }
        }
        public void ClearInput()
        {
            MatrCol_tb.Clear();
            MatrStr_tb.Clear();
            ColumnCount_tb.Clear();
        }
        public void ClearMatr()
        {
            matrix_dg.ItemsSource = null;
            matr = null;
        }

        private void ClearInput_click(object sender, TextChangedEventArgs e)
        {
            ClearInput();
        }

        private void Clear_click(object sender, RoutedEventArgs e)
        {
            
            ClearInput();
            Sum_tb.Clear();
            Multipl_tb.Clear();
            ClearMatr();
        }

        private void ClearMatr_click(object sender, RoutedEventArgs e)
        {
            ClearMatr();
        }

        private void CellEditEnding_DataGrid(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexRow = e.Row.GetIndex();
            int indexColumn = e.Column.DisplayIndex;
            bool f;
            f = int.TryParse(((TextBox)e.EditingElement).Text, out int el);
            if (f)
            {
                matr[indexRow, indexColumn] = el;
                Block.Text = $"Ячейка - {indexRow},{indexColumn}";
            }
            else
            {
                MessageBox.Show("Некорректный элемент матрицы");
                ((TextBox)e.EditingElement).Text = 0.ToString();
            }
        }



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PasswordWindow pas = new PasswordWindow();
            pas.Owner = this;
            pas.ShowDialog();
            if (File.Exists("config.ini"))
            {
                string[] line = File.ReadAllLines("config.ini");
                {
                    if (line.Length != 0)
                    {
                        Data1.row = Convert.ToInt32(line[0]);
                        Data1.column = Convert.ToInt32(line[1]);
                    }
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult Close1;
            Close1 = MessageBox.Show("Вы хотите закрыть окно?", "Завершение работы программы", MessageBoxButton.YesNo);
            if (Close1 == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void SettingsSave_click(object sender, RoutedEventArgs e)
        {
            bool f1 = int.TryParse(MatrStr_tb.Text, out int rows);
            bool f2 = int.TryParse(MatrCol_tb.Text, out int columns);
            if (f1 && f2)
            {
                Data1.row = rows;
                Data1.column = columns;
                Settings settings = new Settings();
                settings.ShowDialog();
                MatrStr_tb.Text = Data1.row.ToString();
                MatrCol_tb.Text = Data1.column.ToString();
            }
        }
    }

}
