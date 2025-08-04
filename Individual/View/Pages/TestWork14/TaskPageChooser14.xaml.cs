using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.TestWork17;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork14
{
    public partial class TaskPageChooser14 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser14()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Отсортировать по возрастанию элементов последней строки целочисленный двумерный массив 3x4.",//
                "Задание №2: Дан двумерный массив 7x7. Найти сумму модулей отрицательных нечетных элементов.",//
                "Задание №3: Дан двухмерный массив 5x6. Определить среднее арифметическое положительных элементов каждого столбца.",//
                "Задание №4: Дана вещественная квадратная матрица порядка 5. Найти наименьший элемент на побочной диагонали.",//
                "Задание №5: Отсортировать по убыванию элементов последнего столбца целочисленный двумерный массив 5x4.",//
                "Задание №6: В матрице A(4 строки, 3 столбца) поменять местами наибольшие элементы в первом и третьем столбцах.",//
                "Задание №7: В матрице A(3 строки, 4 столбца) поменять местами наименьшие элементы в первой и третьей строке.",//
                "Задание №8: Задана квадратная матрица А размером N x N (N <= 10), состоящая из действительных чисел. Найти произведение наименьших элементов каждого столбца матрицы.", //
                "Задание №9: Дан двухмерный массив 5x6. Определить среднее арифметическое каждого столбца, определить максимум и минимум каждой строки.",//
                "Задание №10: Дан двухмерный массив 7x8. Определить количество нечетных элементов каждого столбца.", //
                "Задание №11: Дан двухмерный массив n x m элементов, найти количество четных и нечетных чисел в массиве.",//
                "Задание №12: Дан двухмерный массив n x m элементов. Определить, сколько раз встречается число 7 среди элементов массива.",//
                "Задание №13: Дан массив из n x m элементов. Найти наибольший элемент массива в каждом столбце.",//
                "Задание №14: Дан массив из n x m элементов. Найти индексы первого наименьшего элемента массива.",//
                "Задание №15: Дан квадратный массив из n элементов. Найти сумму элементов последнего столбца.",//
                "Задание №16: Дан квадратный массив из n элементов. Найти произведение элементов первой строки.",//
                "Задание №17: Дан целочисленный квадратный массив 10x10. Найти сумму элементов каждой строки.",//
                "Задание №18: Дан целочисленный квадратный массив 4x4. Найти строку с наименьшей суммой элементов.",//
                "Задание №19: Дан целочисленный квадратный массив 7x7. Найти строку с наибольшей суммой элементов.",//
                "Задание №20: Дана целочисленная матрица 6x8. Найти произведение положительных элементов первого столбца.",//
                "Задание №21: Дана целочисленная матрица 4x6. Найти сумму каждого столбца матрицы.",//
                "Задание №22: Дана целочисленная матрица размера 5x10. Найти минимальное значение среди сумм элементов всех ее строк.",//
                "Задание №23: Дана целочисленная матрица A[n,m]. Посчитать количество элементов матрицы, превосходящих среднее арифметическое значение элементов матрицы. Принять n=4, m=5.",//
                "Задание №24: Дан двухмерный массив, состоящий из N строк и M столбцов. Найти сумму элементов второй строки массива.",//
                "Задание №25: Дана целочисленная матрица размерности 4x4. Найти количество отрицательных элементов, расположенных во втором столбце данной матрицы.",//
                "Задание №26: Дана целочисленная матрица. Вычислить количество элементов каждого столбца массива, содержащего 7 столбцов, 3 строки.",//
                "Задание №27: Для произвольной матрицы разработать программу вычисления суммы нечетных элементов.",//
                "Задание №28: Дана целочисленная матрица размера 5x5. Переставить местами 4 и 5 строку.",//
                "Задание №29: Для произвольной матрицы найти столбец с наибольшей суммой элементов.",//
                "Задание №30: Найти количество неотрицательных элементов во втором столбце матрицы."//
            };
            LoadTasks(_currentPage);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                string content = clickedButton.Content.ToString();
                MessageBox.Show($"Выбрана {content}", "Меню", MessageBoxButton.OK, MessageBoxImage.Information);

                Storyboard menuSlideOut = (Storyboard)FindResource("MenuSlideOut");
                menuSlideOut.Begin(MenuBorder);
            }
        }

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (MenuBorder.Margin.Left < 0)
            {
                Storyboard menuSlideIn = (Storyboard)FindResource("MenuSlideIn");
                menuSlideIn.Begin(MenuBorder);
            }
            else
            {
                Storyboard menuSlideOut = (Storyboard)FindResource("MenuSlideOut");
                menuSlideOut.Begin(MenuBorder);
            }
        }

        private void LoadTasks(int page)
        {
            Task1Text.Text = "";
            Task2Text.Text = "";
            Task3Text.Text = "";
            Task4Text.Text = "";
            Task5Text.Text = "";

            Task1Button.Visibility = Visibility.Collapsed;
            Task2Button.Visibility = Visibility.Collapsed;
            Task3Button.Visibility = Visibility.Collapsed;
            Task4Button.Visibility = Visibility.Collapsed;
            Task5Button.Visibility = Visibility.Collapsed;

            int startIndex = page * 5;
            for (int i = 0; i < 5; i++)
            {
                if (startIndex + i < _tasks.Count)
                {
                    switch (i)
                    {
                        case 0:
                            Task1Text.Text = _tasks[startIndex + i];
                            Task1Button.Visibility = Visibility.Visible;
                            break;
                        case 1:
                            Task2Text.Text = _tasks[startIndex + i];
                            Task2Button.Visibility = Visibility.Visible;
                            break;
                        case 2:
                            Task3Text.Text = _tasks[startIndex + i];
                            Task3Button.Visibility = Visibility.Visible;
                            break;
                        case 3:
                            Task4Text.Text = _tasks[startIndex + i];
                            Task4Button.Visibility = Visibility.Visible;
                            break;
                        case 4:
                            Task5Text.Text = _tasks[startIndex + i];
                            Task5Button.Visibility = Visibility.Visible;
                            break;
                    }
                }
            }
        }

        private void TaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                int taskNumber = int.Parse(clickedButton.Name.Replace("Task", "").Replace("Button", ""));
                NavigateToTask(_currentPage * 5 + taskNumber);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void NavigateToTask(int taskNumber)
        {
            if (ConnectionCore.CoreFrame != null)
            {
                ConnectionCore.CoreFrame.Navigate(new TaskPage14(taskNumber));
            }
            else
            {
                MessageBox.Show("Ошибка навигации: CoreFrame не инициализирован.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TWChooser());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 0)
            {
                _currentPage--;
            }
            else
            {
                _currentPage = (_tasks.Count - 1) / 5;
            }
            LoadTasks(_currentPage);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if ((_currentPage + 1) * 5 < _tasks.Count)
            {
                _currentPage++;
            }
            else
            {
                _currentPage = 0;
            }
            LoadTasks(_currentPage);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти из приложения?",
                                "Подтверждение выхода",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            InfoPopup.IsOpen = true;
        }
        private void PracticalWork1_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser1());
        }
        private void PracticalWork2_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser2());
        }
        private void PracticalWork3_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser3());
        }
        private void PracticalWork4_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser4());
        }
        private void PracticalWork5_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser5());
        }
        private void PracticalWork6_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser6());
        }
        private void PracticalWork7_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser7());
        }
        private void PracticalWork8_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser8());
        }
        private void PracticalWork9_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser9());
        }
        private void PracticalWork10_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser10());
        }
        private void PracticalWork11_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser11());
        }
        private void PracticalWork12_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser12());
        }
        private void PracticalWork13_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser13());
        }
        private void PracticalWork14_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser14());
        }
        private void PracticalWork15_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser15());
        }
        private void PracticalWork16_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser16());
        }
        private void PracticalWork17_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser17());
        }
        private void Tetris_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TetrisPage());
        }
    }
}