using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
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
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork6
{
    public partial class TaskPageChooser6 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser6()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1:Записать условие, которое является истинным когда\nа) только одно из чисел A и B чётное;\nб) каждое из чисел A, B, C кратно 3",
                "Задание №2:Записать условие, которое является истинным когда\nа) целое N кратно 4 или 7;\nб) целое N кратно 5 и не оканчивается на 0",
                "Задание №3:Записать логическое выражение, которое является истинным тогда, когда выполняются условия при заданных числах n, m, k, l:\nn+m > k, но если n > k, то m < l",
                "Задание №4:Записать логическое выражение, которое является истинным, когда:\nчисло N делится на 3, то не делится на 9;\nесли делится на 4, то делится на 5 и 24 без остатка",
                "Задание №5:Записать логическое выражение, которое является истинным тогда, когда выполняются условия при заданных числах k, l, n, m:\nn > 1 или m <= l + k = 0;\nесли n > 2, то m² > l²",
                "Задание №6:Написать логическое выражение для расчета суммы выплаты по депозиту на вклад:\nдо 50000 руб. начисляется 16% годовых;\nот 50000 руб. до 100000 руб - 18% годовых",
                "Задание №7:Записать логическое выражение, которое является истинным, когда:\nчисло N четное делится на 7, но не делится на 11 и 13 без остатка",
                "Задание №8:Написать логическое выражение, которое истинно, когда:\nчисло N не делится на 3, но делится на 7 и 10 без остатка",
                "Задание №9:Написать логическое выражение, которое истинно, когда выполняются условия при заданных числах k, l, n, m:\nесли k = 0, то l > m;\nно если k < 0, то 2l - 3n < m",
                "Задание №10:Написать логическое выражение, которое истинно, когда:\nчетное число N не делится на 3, но делится на 7;\nесли оно не делится на 5, то не делится на 4;\nесли делится на 8, то делится на 11",
                "Задание №11:Написать логическое выражение для расчета стоимости покупки:\nЕсли стоимость покупки больше 4000 руб, но меньше 6000 руб, скидка 5%;\nесли больше 6000 руб, но меньше 10000 руб, скидка 10%",
                "Задание №12:Написать логическое выражение, которое истинно, когда выполняются условия при заданных числах k, l, n, m:\nk + l + m + n > 0;\nпри k > 0 выполняется неравенство 2m > 1;\nпри k < 0 истинно n > 3l",
                "Задание №13:Написать логическое выражение для определения стоимости переговоров:\nСтоимость с 22 часов до 8 часов на 20% ниже;\nа в субботу и воскресенье дополнительно предоставляется скидка 10%",
                "Задание №14:Логическое выражение ¬(¬X ∧ Y) ∨ (X ∧ ¬Z) записать на алгоритмическом языке\nи составить для него таблицу истинности",
                "Задание №15:Записать логическое выражение для условия:\nесли физика, математика и информатика сданы на 4 или 5,\nто студент получит стипендию (выражение «истина»)",
                "Задание №16:Записать логическое выражение, определяющее,\nчто из четырех чисел A, B, C, D два являются четными",
                "Задание №17:Записать логическое выражение, определяющее,\nчто из четырех чисел A, B, C, D одно делится на 3, а другое на 5",
                "Задание №18:Написать логическое выражение для расчета стоимости покупки:\nЕсли стоимость покупки больше 10000 руб, но меньше 20000 руб, скидка 5%;\nесли больше 20000 руб, но меньше 50000 руб, скидка 10%",
                "Задание №19:Написать логическое выражение для расчета надбавки к зарплате за стаж:\nЕсли стаж от 5 до 10 лет, надбавка составляет 2%;\nесли стаж от 10 до 20 лет - 10%",
                "Задание №20:Логическое выражение X ∧ ¬(¬Y ∨ Z) ∨ Y записать на алгоритмическом языке\nи составить для него таблицу истинности",
                "Задание №21:Написать логическое выражение для выбора коэффициента учета стажа работы:\nЕсли стаж до 2 лет, то коэффициент равен 11;\nесли стаж от 2 до 5 лет – 12;\nесли больше 5 лет – 13"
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage6(taskNumber));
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