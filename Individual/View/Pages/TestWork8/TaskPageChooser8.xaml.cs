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
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork8
{
    public partial class TaskPageChooser8 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser8()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Определить, лежит ли точка *А* в области, ограниченной параболой y=2 - x² и осью абсцисс. Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. x=3.5; y=7.2\n" +
                "2. x=-0.5; y=1.2\n" +
                "3. x=-0.72; y=-3.12",
                "Задание №2: Даны три числа. Вывести на экран среднее по значению из них.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=-2.1\n" +
                "2. a=2,1; b=-6.55; c=-0.1\n" +
                "3. a=-9; b=-3.7; c=-0.1",
                "Задание №3: Даны координаты точки х и у и радиус окружности R. Центром окружности является начало координат. Определить, лежит ли данная точка внутри окружности.\n" +
                "Параметры:\n" +
                "1. x=2; y=1.5\n" +
                "2. x=-0.5; y=2.3\n" +
                "3. x=1.5; y=-0.8",
                "Задание №4: Даны значения трех сторон треугольника a, b и c. Определить, является ли он прямоугольным.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=-2.1\n" +
                "2. a=21; b=-6.55; c=0.1\n" +
                "3. a=-9; b=-3.7; c=-0.1",
                "Задание №5: Ввести с клавиатуры номер месяца. Определить сезон в зависимости от номера месяца и вывести сообщение (весна (3,4,5), лето (6,7,8), осень (9,10,11), зима (12,1,2)).\n" +
                "Параметры:\n" +
                "1. Весна\n" +
                "2. Лето\n" +
                "3. Осень\n" +
                "4. Зима",
                "Задание №6: Даны три числа A, B, C. Увеличить числа в два раза, если A+B+C>0, в противном случае заменить на нули.\n" +
                "Параметры:\n" +
                "1. A=-3; B=3.5; C=0.1\n" +
                "2. A=58; B=27; C=-87\n" +
                "3. A=-8; B=-35; C=42",
                "Задание №7: Даны координаты точек A(x₀, y₀) и B(x₁, y₁). Определить, какая из точек A или B наименее удалена от начала координат (O(0,0)).\n" +
                "Параметры:\n" +
                "1. x₀=2; y₀=2; x₁=-4; y₁=0\n" +
                "2. x₀=8; y₀=9; x₁=12; y₁=1\n" +
                "3. x₀=-3.5; y₀=0.9; x₁=2; y₁=3",
                "Задание №8: Даны значения трех сторон треугольника a, b и c и определить, является ли он равнобедренным. Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=1,1\n" +
                "2. a=3; b=6.55; c=6.55\n" +
                "3. a=0.9; b=0.9; c=0.9",
                "Задание №9: Дана стоимость минуты разговора у трех операторов мобильной связи, а также процентная скидка на звонки в выходные дни. Ввести с клавиатуры количество времени разговоров в будние и в выходные дни, определить стоимость разговоров у разных операторов.\n" +
                "Параметры:\n" +
                "1. 50 коп, 10%\n" +
                "2. 45 коп, 8%\n" +
                "3. 55 коп, 12%",
                "Задание №10: Почтовый автомат предлагает поздравительные открытки на три темы в трех вариантах. Ввести с клавиатуры номер темы (от 1 до 3) и номер варианта (a, b, c), выдать нужную открытку (сообщение, например: «Новогодние, вариант c»). Предусмотреть обработку неправильного номера или варианта.\n" +
                "Параметры:\n" +
                "1. Новогодние.\n" +
                "2. С Днем Рождения.\n" +
                "3. С Днем Защитника Отечества.",
                "Задание №11: Даны два числа a и b. Разработать и описать алгоритм, в результате которого числа меняют свой знак на противоположный, если они имеют разный знак и будут заменены на нули, если это не так.\n" +
                "Параметры:\n" +
                "1. a=-3; b=3.5\n" +
                "2. a=5.8; b=2.7\n" +
                "3. a=-8; b=-3.5",
                "Задание №12: Даны три числа. Вывести наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=45, e=13, c=-23\n" +
                "2. a=-31, e=65, c=12\n" +
                "3. a=52, e=-1, c=-33",
                "Задание №13: Даны три числа x, y, z. Разработать и описать алгоритм, в результате которого вывести на экран числа по модулю большие среднего арифметического.\n" +
                "Параметры:\n" +
                "1. x=3.2; y=-7; z=0.5\n" +
                "2. x=2.3; y=3; z=2.5\n" +
                "3. x=23; y=-34; z=89.5",
                "Задание №14: Даны координаты точки B(x,y). Определить, лежит ли данная точка на кривой.\n" +
                "Параметры:\n" +
                "1. x=2.2; y=-6\n" +
                "2. x=0.3; y=3",
                "Задание №15: Даны координаты точки A(x, y). Определить, лежит ли данная точка в четвертой четверти.\n" +
                "Параметры:\n" +
                "1. x=-2,2; y=-6\n" +
                "2. x=5,3; y=3\n" +
                "3. x=-0,8; y=-4",
                "Задание №16: Даны значения трех сторон треугольника a, b и c. Наименьшая из сторон треугольника является стороной квадрата. Определить, площадь какой из фигур больше.\n" +
                "Параметры:\n" +
                "1. a=3; b=5; c=4\n" +
                "2. a=3; b=8; c=11\n" +
                "3. a=9; b=9; c=9",
                "Задание №17: Даны координаты точек A₁(x₁, y₁), A₂(x₂, y₂), A₃(x₃, y₃). Определить, лежат ли эти точки в первой четверти.\n" +
                "Параметры:\n" +
                "1. a=9; b=2\n" +
                "2. a=7; b=3\n" +
                "3. a=0,1; b=4",
                "Задание №18: Даны координаты точки B(x,y). Определить, лежит ли данная точка на кривой y={x²}; если |x|<2.\n" +
                "Параметры:\n" +
                "1. x=5; y=4\n" +
                "2. x=1; y=6\n" +
                "3. x=1; y=1",
                "Задание №19: Даны географические координаты точки A(φ,λ) – широта, λ – долгота. Определить, в каком полушарии находится точка (северное или южное, западное или восточное). Вывести сообщение.\n" +
                "Параметры:\n" +
                "1. φ=30, λ=121\n" +
                "2. φ=-15, λ=50\n" +
                "3. φ=87, λ=223",
                "Задание №20: Даны значения трех сторон треугольника a, b и c. Определить вид треугольника (прямоугольный, равносторонний или простой). Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=1.5\n" +
                "2. a=3; b=6.55; c=6.55\n" +
                "3. a=0.9; b=0.9; c=0.9",
                "Задание №21: Даны два числа A и B. Разработать и описать алгоритм, в результате которого числа меняют свой знак на противоположный, если они имеют разный знак и будут заменены на нули, если это не так.\n" +
                "Параметры:\n" +
                "1. a=-13; b=-3,5\n" +
                "2. a=5,8; b=37\n" +
                "3. a=8; b=-15",
                "Задание №22: Даны три числа. Вывести наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=15, b=13, c=-33\n" +
                "2. a=-38, b=25, c=12\n" +
                "3. a=22, b=-1, c=-33",
                "Задание №23: Даны три числа a, e, c в десятичной системе. Определить, какие из них больше заданного двоичного числа 1101011.\n" +
                "Параметры:\n" +
                "1. a=10, e=34, c=65\n" +
                "2. a=76, e=18, c=55\n" +
                "3. a=81, e=75, c=20",
                "Задание №24: Даны три числа a, e, c в восьмеричной системе. Определить наибольшее из них.\n" +
                "Параметры:\n" +
                "1. a=10, e=34, c=65\n" +
                "2. a=76, e=5, c=55\n" +
                "3. a=11, e=75, c=20",
                "Задание №25: Даны три числа a, e, c в шестнадцатеричной системе. Определить наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=A, e=22, c=41\n" +
                "2. a=4C, e=5, c=37\n" +
                "3. a=B, e=4B, c=14",
                "Задание №26: Даны два числа а, b. Определить сумму их цифр и вывести сообщение.\n" +
                "Параметры:\n" +
                "1. a=56, b=38\n" +
                "2. a=47, b=91\n" +
                "3. a=29, b=76\n" +
                "4. a=19, b=53",
                "Задание №27: Даны два числа а, b. Определить произведение их цифр и вывести сообщение.\n" +
                "Параметры:\n" +
                "1. a=46, b=78\n" +
                "2. a=41, b=81\n" +
                "3. a=39, b=76\n" +
                "4. a=29, b=53",
                "Задание №28: Даны три сопротивления R1, R2, R3. Определить сопротивление цепи при последовательном и параллельном подключении этих сопротивлений.\n" +
                "Параметры:\n" +
                "1. R1=5, R2=10, R3=2\n" +
                "2. R1=3, R2=5, R3=7\n" +
                "3. R1=4, R2=6, R3=8",
                "Задание №29: Написать программу выбора реостата для подключения нагревательной спирали сопротивлением 20 Ом и рассчитанной на напряжение 30 В к источнику с напряжением 45 В. Сообщение вывести.\n" +
                "Параметры:\n" +
                "1. 6 Ом, 2 А\n" +
                "2. 30 Ом, 4 А\n" +
                "3. 800 Ом, 06 А",
                "Задание №30: Написать программу, определяющую, какое из двух значений сопротивлений R1, R2, R3 можно получить с помощью двух резисторов по 6 кОм.\n" +
                "Параметры:\n" +
                "1. R1=6, R2=10, R3=2\n" +
                "2. R1=3, R2=5, R3=7\n" +
                "3. R1=4, R2=12, R3=8",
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage8(taskNumber));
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