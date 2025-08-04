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
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork7
{
    public partial class TaskPageChooser7 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser7()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Ввести с клавиатуры два числа. Определить, что больше, сумма квадратов или квадрат суммы этих чисел. Ответ вывести в виде сообщения.",
                "Задание №2: Рассчитать надбавку к зарплате за стаж, если стаж от 2 до 5 лет, надбавка составляет 2%, если стаж от 5 до 10 лет - 5%. Ввести с клавиатуры зарплату и стаж, вывести надбавку и сумму к выплате.",
                "Задание №3: Ввести с клавиатуры координаты точек A(x0, y0) и B(x1, y1). Определить, какая из точек A или B наиболее удалена от начала координат (O(0,0)). Ответ вывести в виде сообщения.",
                "Задание №4: Ввести с клавиатуры значения трех сторон треугольника a, b и c и определить, является ли он прямоугольным. Ответ вывести в виде сообщения.",
                "Задание №5: Ввести с клавиатуры три числа, положительные возвести в квадрат, а отрицательные оставить без изменений.",
                "Задание №6: Ввести с клавиатуры координаты точки A(x, y). Определить, в какой четверти лежит данная точка. Ответ вывести в виде сообщения.",
                "Задание №7: Ввести с клавиатуры координаты точки A(x, y) и определить, лежит ли данная точка внутри окружности радиуса R. Центром окружности является начало координат. Ответ вывести в виде сообщения.",
                "Задание №8: Ввести с клавиатуры значения сторон двух треугольников a1, b1, c1 и a2, b2, c2. Определить, площадь какого треугольника наибольшая. Ответ вывести в виде сообщения.",
                "Задание №9: Определить площадь квадрата (со стороной a) и окружности (радиуса R). Определить, площадь какой из фигур больше. Значения a и R ввести с клавиатуры. Ответ вывести в виде сообщения.",
                "Задание №10: Ввести с клавиатуры три числа, положительные возвести в куб, а отрицательные заменить на 0.",
                "Задание №11: Дано натуральное число. Определить, является ли оно четным, или оканчивается цифрой 3.",
                "Задание №12: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка в первой четверти. Ответ вывести в виде сообщения.",
                "Задание №13: Рассчитать сумму ежемесячных выплат процентов по депозиту, если договор составлен на полгода под 6% годовых или на год под 8% годовых. С клавиатуры ввести сумму вклада и срок договора.",
                "Задание №14: Ввести с клавиатуры два числа. Определить, что больше, разность квадратов или модуль квадрата разности этих чисел. Ответ вывести в виде сообщения.",
                "Задание №15: Ввести с клавиатуры координаты точек A(x0, y0) и B(x1, y1). Определить, какая из точек A или B наименее удалена от начала координат (O(0,0)). Ответ вывести в виде сообщения.",
                "Задание №16: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка внутри тора, образованного окружностями с радиусами r и R с центром в точке O(0,0). Ответ вывести в виде сообщения.",
                "Задание №17: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка в четвертой четверти. Ответ вывести в виде сообщения.",
                "Задание №18:Ввести с клавиатуры значения трех сторон треугольника a, b и c и определить, является ли он равнобедренным. Ответ вывести в виде сообщения.",
                "Задание №19: Ввести с клавиатуры три целых числа (a, b, c). Определить, являются ли они тройкой Пифагора (c^2 = a^2 + b^2 или a^2 = b^2 + c^2 или b^2 = a^2 + c^2). Ответ вывести в виде сообщения.",
                "Задание №20: Определить, какая объемная скорость переноса жидкости больше: 1 л/с или 10^-3 м^3/мин. С экрана ввести объемные скорости перетекания жидкости.",
                "Задание №21: Известны площади круга и квадрата. Определить:\n" +
                "а) уместится ли круг в квадрат;\n" +
                "б) уместится ли квадрат в круге.",
                "Задание №22: Даны объемы и массы двух тел из разных материалов. Материал какого из тел имеет большую плотность?",
                "Задание №23: Известны две скорости, одна в километрах в час, другая в метрах в секунду. Какая из них больше?",
                "Задание №24: Известны площади равностороннего треугольника Sv = a^2 * sqrt(3)/4 и круга Sav = pi * r^2. Определить:\n" +
                "а) уместится ли круг в треугольнике (r = a * sqrt(3)/6);\n" +
                "б) уместится ли треугольник в круге (r = a * sqrt(3)/3).",
                "Задание №25: Известны сопротивления и напряжения для двух несоединенных друг с другом участков электрической цепи. По какому участку протекает меньший ток?",
                "Задание №26: Известны массы и радиусы двух планет: Венера (mv = 4.86 * 10^27 г, rv = 6175 км); Сатурн (ms = 5.68 * 10^29 г, rs = 57750 км). Определить, какая планета имеет наибольшее ускорение силы тяжести (формула для определения ускорения силы тяжести g = G * m / r^2, где универсальная гравитационная постоянная G = 6.7 * 10^-8 г^-1 * см^2 * сек^-2).",
                "Задание №27: Ввести с клавиатуры текущее время и определить время суток (pm – с 0 до 12, am – с 12 до 24).",
                "Задание №28: Ввести с клавиатуры географическую долготу и широту места и определить, в каком полушарии оно находится (в восточном или западном).",
                "Задание №29: Расстояния до двух ярчайших звезд северного полушария равны: Сириус (созвездие Большого Пса) – 8.14 * 10^12 км и Арктур (созвездие Волопаса) – 103 парсека (1 пс = 3.259 световых года). Определить, какая звезда находится дальше.",
                "Задание №30: Дано натуральное число. Определить, является ли оно четным или оканчивается цифрой 7.",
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage7(taskNumber));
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