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
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork5
{
    public partial class TaskPageChooser5 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser5()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=0:\na) (A∨¬A∧B)∨C\nб) ¬A∨A∧(B∨C)\nв) (A∨B∧¬C)∧C",
                "Задание №2:Вычислить значение логических выражений при следующих значениях логических переменных X=0,Y=1,Z=0:\na) X∧¬(Z∨Y)∨¬Z\nб) ¬X∨X∧(Y∨Z)\nв) (X∨Y∧¬Z)∧Z",
                "Задание №3:Вычислить значение логического выражения:\na) (¬(x∨y<0))∧(y>x) при x=2,y=1\nб) (x≥2)∨(y2≠5) при x=2,y=2",
                "Задание №4:Записать условие, которое является истинным, когда целое A кратно двум или трем.",
                "Задание №5:Записать условие, которое является истинным, когда каждое из чисел A и B нечетное.",
                "Задание №6:Вычислить значение логических выражений при следующих значениях логических переменных X=0,Y=0,Z=1:\na) X∨Y∧¬Z\nб) ¬X∧¬Y\nв) ¬(X∧Z)∨Y",
                "Задание №7:Записать логическое выражение, описывающее область определения функции:\na) y=2tanx\nб) y=3/(x−1)",
                "Задание №8:Вычислить значение логического выражения:\na) (x≥0)∧(y2≠4) при x=1,y=2\nб) (x∨y≠0)∨(y>x) при x=2,y=1",
                "Задание №9:Вычислить значение логического выражения:\na) (¬(x∨y<0))∨(y>x) при x=1,y=2\nб) (x∨y≠0)∧(y<x) при x=2,y=1",
                "Задание №10:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=1:\na) A∨¬(A∧B)∨C\nб) ¬A∨C∧¬(B∨C)\nв) (A∨B∧¬C)∨A",
                "Задание №11:Вычислить значение логического выражения:\na) (¬(x∨y<1))∧(y>x) при x=1,y=2",
                "Задание №12:Записать логическое выражение, определяющее, что число А является трехзначным.",
                "Задание №13:Записать условие, которое истинно, когда только одно из чисел A,B и C меньше 45.",
                "Задание №14:Записать логическое выражение, определяющее, принадлежит ли число A интервалу от -137 до -51 или интервалу от 123 до 55.",
                "Задание №15:Записать условие, которое истинно, когда только одно из чисел X,Y и Z кратно пяти.",
                "Задание №16:Записать условие, которое истинно, когда хотя бы одно из чисел X,Y и Z больше 80.",
                "Задание №17:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=0:\nа) A∧¬B∨C\nб) A∧(¬B∨C)\nв) A∨(¬B∧C)",
                "Задание №18:Вычислить значения логических выражений при следующих значениях логических переменных A=0,B=0,C=1:\nа) (¬A∨¬B)∧¬C\nб) (¬A∨¬B)∧(A∨B)\nв) A∧B∨A∧C∨¬C",
                "Задание №19:Записать логическое выражение, описывающее область определения функции:\nа) y=1−cos3x\nб) y=x/(x−3)^2",
                "Задание №20:Записать логическое выражение, описывающее область определения функции:\nа) y=1−cos3x\nб) y=x/(x−3)^2",
                "Задание №21:Вычислить значения логических выражений при следующих значениях логических переменных X=0,Y=0,Z=1:\nа) (X∧¬Y)∨Z\nб) X∧(¬Y∨Z)\nв) X∨(¬(Y∨Z))",
                "Задание №22:Записать логические выражения, которые истинны только при выполнении указанных условий:\nа) неверно, что x≤−5 и x>5\nб) −3.5<y≤8.1 и x≠0",
                "Задание №23:Записать логическое выражение, определяющее, что число A не принадлежит интервалу от -10 до -1 или интервалу от 2 до 15.",
                "Задание №24:Записать логическое выражение, определяющее, что число А является четырехзначным, но не равно 4999.",
                "Задание №25:Записать логическое выражение, определяющее, какая дробь больше: A/B или C/D.",
                "Задание №26:Записать логические выражения, которые истинны только при выполнении указанных условий:\nа) неверно, что x>0 и x<5\nб) 0<y≤6 и x<7",
                "Задание №27:Записать логические выражения, которые истинны только при выполнении указанных условий:\nа) x>3 или x<−1\nб) -4 < y ≤ 2 и x > 0",
                "Задание №28:Записать логическое выражение, описывающее область определения функции y=1/(x−3)^2",
                "Задание №29:Записать логическое выражение, описывающее область определения функции y=cot(2x).",
                "Задание №30:Записать логическое выражение, описывающее область определения и область изменения функции y=1/x^2"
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage5(taskNumber));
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