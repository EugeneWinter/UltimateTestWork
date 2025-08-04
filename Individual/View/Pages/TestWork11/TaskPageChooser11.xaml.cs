using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork12;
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

namespace WpfSolution.View.Pages.TestWork11
{
    public partial class TaskPageChooser11 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser11()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Ввести массив из 14 целых чисел. Найти количество четных элементов.",
                "Задание №2: Ввести массив из 12 целых чисел. Заменить 5-й элемент на среднее арифметическое массива.",
                "Задание №3: Ввести массив из 11 целых чисел. Найти количество элементов, абсолютное значение которых больше среднего арифметического.",
                "Задание №4: Ввести массив из 10 целых чисел. Поменять местами максимальный и первый элементы.",
                "Задание №5: Ввести массив из 9 целых чисел. Поменять местами максимальный и минимальный элементы.",
                "Задание №6: Ввести массив из 20 целых чисел. Определить, каких элементов больше - четных или нечетных.",
                "Задание №7: Ввести массив из 15 вещественных чисел. Найти количество элементов, больших первого элемента.",
                "Задание №8: Ввести массив из 16 вещественных чисел. Найти индексы максимального и минимального элементов.",
                "Задание №9: Ввести массив из 15 целых чисел. Получить новый массив как разность между элементами и средним арифметическим.",
                "Задание №10: Ввести массив из 17 целых чисел. Найти сумму элементов, абсолютное значение которых больше среднего модулей отрицательных элементов.",
                "Задание №11: Ввести массив из 14 целых чисел. Найти количество и сумму четных положительных элементов.",
                "Задание №12: Ввести массив из 12 вещественных чисел. Отсортировать по убыванию. Найти сумму max и min элементов.",
                "Задание №13: Ввести массив из 15 целых чисел. Найти сумму и разность max и min элементов.",
                "Задание №14: Ввести массив из 17 целых чисел. Заменить элементы, кратные 3, на сумму нечетных элементов.",
                "Задание №15: Ввести массив из 14 вещественных чисел. Отсортировать 1-7 по возрастанию, 8-14 по убыванию.",
                "Задание №16: Ввести массив из 12 вещественных чисел. Найти количество чисел между max и min элементами.",
                "Задание №17: Ввести массив из 15 целых чисел. Найти количество отрицательных, произведение положительных и количество нулевых элементов.",
                "Задание №18: Ввести массив из 12 вещественных чисел. Определить границы интервала значений элементов.",
                "Задание №19: Ввести массив из 19 целых чисел. Найти сумму элементов до первого отрицательного.",
                "Задание №20: Ввести массив из 16 целых чисел. Заменить элементы, кратные 3, нулями. Определить количество замен.",
                "Задание №21: Ввести массив из 12 вещественных чисел. Увеличить min элемент в 3 раза и поменять местами с последним.",
                "Задание №22: Ввести массив из 15 вещественных чисел. Расположить элементы в обратном порядке.",
                "Задание №23: Ввести массив из 14 целых чисел. Найти сумму элементов с четными индексами и произведение нечетных по значению.",
                "Задание №24: Ввести массив из 12 вещественных чисел. Найти количество и сумму чисел, меньших последнего элемента.",
                "Задание №25: Ввести массив из 15 целых чисел. Получить новый массив как разность между элементами и суммой положительных элементов.",
                "Задание №26: Ввести массив из 15 вещественных чисел. Найти разность между произведением положительных и произведением модулей отрицательных элементов.",
                "Задание №27: Ввести массив из 19 целых чисел. Заменить четные элементы на максимальный элемент.",
                "Задание №28: Ввести массив из 17 целых чисел. Найти сумму и количество элементов, абсолютное значение которых больше среднего положительных.",
                "Задание №29: Ввести массив из 18 вещественных чисел. Найти частное от деления произведения положительных на сумму модулей отрицательных.",
                "Задание №30: Ввести массив из 15 целых чисел. Найти сумму элементов, больших среднего арифметического."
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage11(taskNumber));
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