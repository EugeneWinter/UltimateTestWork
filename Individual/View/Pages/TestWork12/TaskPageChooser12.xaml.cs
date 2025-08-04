using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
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

namespace WpfSolution.View.Pages.TestWork12
{
    public partial class TaskPageChooser12 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser12()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Определить радиус и центр окружности, на которой лежит наибольшее число точек заданного на плоскоти массива точек A(xi,yi).",
                "Задание №2: Дан массив фамилий студентов 1-го курса и массив их результатов в беге на 100 метров составьте команду из четырёх лучших бегунов для участия в эстафете.",
                "Задание №3: Сформируйте массив L(I,J) с помощью датчика случайных чисел. Увеличить каждый каждый элемент массива в 3 раза и поменяйте знак на противоположный. Массив выведите в виде таблицы.",
                "Задание №4: Дана квадратная матрица. Сформировать одномнрный массив, состоящий из элементов, расположенных ниже главной диагонали матрицы. Выполнить сортировку одномерного массива. Вывести матрицу, одномерный массив до сортировки, одномерный массив после сортировки.",
                "Задание №5: Разработать программу, реализующую обработку числового двухмерного произвольного массива тремя методами сортировки (пузырьком, вставкой, выбором).",
                "Задание №6: Дана целочисленная матрица размера M x N, элементы которой могут принимать значения от 0 до 100. Различные строки матрицы назовём похожими, если совпадают множества чисел, встречающихся в этих строках. Найти количество строк, похожих на первую строку данной матрицы.",
                "Задание №7: Найти в каждой строке матрицы координаты элемента, равного k(если он там есть). Метод поиска - послежовательный с барьером.",
                "Задание №8: Дан массив A[3][3] Найти строку, сумма элементов которой минимальна, и умножить на минимальную сумму каждый элемент матрицы.",
                "Задание №9: Дан целочисленная квадратная матрица порядка N. Переставить строки матрицы, чтобы их последние элементы располагались в порядке убывания. Сортировка подсчетом.",
                "Задание №10:Дана матрица размера 5 x 10. Вывести количество столбцов, элементы которых монотонно убывают.",
                "Задание №11: Дана матрица порядка n x m, все элементы которой различны. В каждой строке выбирается элемент с наименьшим значением, затем среди этих чисел выбирается наибольшее. Указать индексы элемента с найденным значением.",
                "Задание №12: Найти максимальный среди элементов тех столбцов, которые упорядочены, либо по возрастарнию, либо по убыванию. указать индексы элементы с найденным значением.",
                "Задание №13: Дана вадратная матрица N x M, состоящая из натуральных чисел. Зеркально отразить ее элементы относительно побожной диагонали. Вывести результат на экран.",
                "Задание №14: Дана матрица N x M, состоящая из натуральных чисел. Выбрать в строках самые левые наименьше элементы и поставить их в первый столбец.",
                "Задание №15: Дано число n. Создайте массив int A[n][n], и заполните его по следующему правилу: числа на диагонали, идущей от правого верхнего в левый нижний угол равны 1; числа, стоящие выше этой диагонали, равны 0; числа, стоящие ниже этой диагонали, равны 2.",
                "Задание №16: Дано число n и квадратный массив int A[n][n]. Проверьте, является ли массив симметричным относительно главной диагонили.",
                "Задание №17: Даны два числа n и m. Создайте двумерный массив int C[n][m] и заполните его по следующим правилам: числа, стоящие в строке 0 или столбце 0 равны одному (A[0][j] = 1, A[i][0] = 1); Для всех остальных элементов массива A[i][j] = A[i - 1][j] + A[i][j - 1], т.е каждый элемент равен сумме двух элементов, стоящиъ слева и сверху от него. Выведите данный массив на экран, отводя на вывод каждого числа ровно 6 символов.",
                "Задание №18: Даны числа n и m. Создайте массив int A[n][m] и заполните его следующей змейкой (см.задание)",
                "Задание №19: Даны числа n и m. Создайте массив int[n][m] и заполните его следущим образом (см.задание)",
                "Задание №20: Выведите массив на экран, отводя на вывод каждого числа ровно 3 символа. Дано число n. Создайте массив int A[2*n+1][2*n+1] и заполните его по спирали начиная с числа 0 в центральной клетке A[n][n]. Спираль выходит вверх, далее закручивается против часовой стрелки. Выведите массив на экран отводя на вывод каждого числа ровно 3 символа.",
                "Задание №21: Дан двухмерный массив, содержащий 8 строк и 8 столбцов. Элементами массива являются целые числа. Упорядочить массив по возрастанию элементов побочной диагонали",
                "Задание №22: Дан квадратный массив из n строк и n столбцов. Необходимо элементам, находящимся на главной диагонали, проходящей из левого верхнего угла в правый нижний(то есть тем элементам A[i][j], для которых i=j) присвоить значение 1, элементам, находящимся ниже главной диагонали - значение 2, то есть получить такой массив.",
                "Задание №23: Создайте массив int A[5][5] и выведите его на экран плюсиком.",
                "Задание №24: Создайте массив int A[5][5] и выведите его на экран восьмёрочкой.",
                "Задание №25: Создайте массив int A[5][5] и выведите его на экран крестиком.",
                "Задание №26: Дана матрица размера NxM (N>2, M<10). Элементами матрицы являются числа 0 и 1. Разрешенная операция - перестановка столбов. Преобразовать матрицу так, чтобы первыми в ней были столбцы с единицей в первой строке, затем - столбцы с единицей во второй строке(если такие есть) и т.д. Не разрешается вводить дополнительную матрицу.",
                "Задание №27: Дана матрица размера NxM. Строки считать похожими, если совпадают множества чисел, встречающиеся в этих строках. Найти количество строк, похожих на первую.",
                "Задание №28: Дана матрица размера NxM. Строки считать похожими, если совпадают множества чисел, встречающиеся в этих столбцах. Найти количество строк, похожих на последнюю.",
                "Задание №29: Создайте массив int A[5][5] и выведите его на экран в виде ромба."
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage12(taskNumber));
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