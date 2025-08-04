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
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork4
{
    public partial class TaskPageChooser4 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser4()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1:\nФункция y = F(x): y= e^2x + 9,7^c\nc = a^2 + √b * x\na = lgx\nЗначения параметров: x = 3.5; b = 0.4",
                "Задание №2:\nФункция y = F(x): y = xa^3 + b^2\na = ln|x|\nb = e^2x + ax\nЗначения параметров: x = 1.3; k = 4",
                "Задание №3:\nФункция y = F(x): y = a^3 / b^2\na = e^√|x|\nb = (sin p^2 + x^3)\nЗначения параметров: x = 2.1; p = 1",
                "Задание №4:\nФункция y = F(x): y = 5√|a - bx|\na = lgx\nb = √x^2 + t^2\nЗначения параметров: x = 2.7; t = -6",
                "Задание №5:\nФункция y = F(x): y = tg^3 x^2 + kt\nx = pt^2 + √k\nk = √pt\nЗначения параметров: t = 4.1; p = 3",
                "Задание №6:\nФункция y = F(x): y = sin^2 * (a + tg^3*b)\na = √|x|\nb = x^4 + m^2\nЗначения параметров: m = 2; x = 1.1",
                "Задание №7:\nФункция y = F(x): y = lg^3 a + cos^5 * x\na = c^4 + k^3\nc = √|x|\nЗначения параметров: k = 8.2; x = 5",
                "Задание №8:\nФункция y = F(x): y = 7 * e^√|x| + cos^4 * x\nx = a + (b + c)^3\nЗначения параметров: a = sin b",
                "Задание №9:\nФункция y = F(x): y = 3√x^2 + c\nx = e^mk\nc = cos^2 * m + k^2\nЗначения параметров: k = 1, m = 1.8",
                "Задание №10:\nФункция y = F(x): y = e^x + 5.8^c\nc = a^2 + √b\na = b^3 + ln|b|\nЗначения параметров: x = 2.8; b = 1.3",
                "Задание №11:\nФункция y = F(x): y = c^2 + √|a|\nc = lg|b|\na = (b + x)^3\nЗначения параметров: b = 7; x = 2",
                "Задание №12:\nФункция y = F(x): y = arctg^2|x|\nx = t^3 + b^2\nt = b^3 + e^√q\nЗначения параметров: q = 2; b = 1.8",
                "Задание №13:\nФункция y = F(x): y = az^7 + sin^2 * w\nz = cos^2 * a + w^2\nw = x^√|a + x|\nЗначения параметров: x = 1.9; a = -0.9",
                "Задание №14:\nФункция y = F(x): y = sin^3x + |a|\na = √b + t\nЗначения параметров: t = b^2 + k^3",
                "Задание №15:\nФункция y = F(x): y = cos^3x + |a|\nx = e^b\nb = |a| + √a + p^2\nЗначения параметров: a = 5.5; p = 4",
                "Задание №16:\nФункция y = F(x): cos^2 * b + b * cos^2 * a^2\na = 3√|b + c|\nb = x + c^2\nЗначения параметров: x = 8.52; c = 9",
                "Задание №17:\nФункция y = F(x): y = cos^3 * (a + b^3)\na = tx + |√b|\nb = lg^2|x|\nЗначения параметров: x = 0.9; t = 2",
                "Задание №18:\nФункция y = F(x): y = a^3 / cos c\nc = lg a + b^2\na = √|x| + e^√b\nЗначения параметров: x = -8; b = 9.5",
                "Задание №19:\nФункция y = F(x): y = xp^2 + t^5\np = x^2 - √|x|\nt = x^2 + a^2\nЗначения параметров: x = 4; a = 3.7",
                "Задание №20:\nФункция y = F(x): y = sin^3 * ax + √b cosx^2\na = lb|x|\nb = x^4 + lgp^3\nЗначения параметров: x = 1.4; p = 1.6",
                "Задание №21:\nФункция y = F(x): y = ln a / lgb^3\na = sin(x^2 + b^2)\nx = n^b + b^2\nЗначения параметров: n=8.1; b = 1.6",
                "Задание №22:\nФункция y = F(x): y = lg^4 * |x + t|\nx = p^2 + t\nt = sin * m^3\nЗначения параметров: m = 5.7; p = 4",
                "Задание №23:\nФункция y = F(x): y = ln^a+b + a^2 / a+t\na == lg |tx + b^2|\nt = xb^2 + √x\nЗначения параметров: b = 0.3; x = 5.2",
                "Задание №24:\nФункция y = F(x): y = cos x^5 - b sin^2 x\nx = a^3 + √t+b\na = t^2 * b\nЗначения параметров: t = 6.2; b = 1.8",
                "Задание №25:\nФункция y = F(x): y = x^3 / t^2\nx = e^√p+a\nt = p^3 + a^3\nЗначения параметров: a = 2; p = 2.6",
                "Задание №26:\nФункция y = F(x): y = x^2 + 3√|x|\nx = cos^2b + sin^2 a\na = √b + t^2\nЗначения параметров: b = 8.1; t = 2",
                "Задание №27:\nФункция y = F(x): y = tg4x + sin x^2\nx = ln|ct| + a^2\nc = t^2 + √a\nЗначения параметров: t = -3; a = 76",
                "Задание №28:\nФункция y = F(x): y = cos^4(a^3 + b)\na = b + t^2 * e^t\nt = k^2 + √b\nЗначения параметров: b = 2.19; k = 1.7",
                "Задание №29:\nФункция y = F(x): y = lg^3|p| + x\np = x(a + b^3)\nx = e^2a + √b\nЗначения параметров: a = 6; b = 4.3",
                "Задание №30:\nФункция y = F(x): y = ln^5 * |x + a^2|\nx = t^2 * √|a + b|\na = t + b^3\nЗначения параметров: t = 3; b = 4.2"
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage4(taskNumber));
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