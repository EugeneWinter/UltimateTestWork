using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW8Classes;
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
    public partial class TaskPage8 : Page
    {
        private int _currentTaskNumber;

        public TaskPage8(int taskNumber)
        {
            InitializeComponent();
            _currentTaskNumber = taskNumber;
            LoadTask(_currentTaskNumber);
        }

        private void LoadTask(int taskNumber)
        {
            UpdateTaskDescription(taskNumber);
            UpdateInputVisibility(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            string description = taskNumber switch
            {
                1 => "Задание №1: Определить, лежит ли точка *А* в области, ограниченной параболой y=2 - x² и осью абсцисс. Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. x=3.5; y=7.2\n" +
                "2. x=-0.5; y=1.2\n" +
                "3. x=-0.72; y=-3.12",
                2 => "Задание №2: Даны три числа. Вывести на экран среднее по значению из них.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=-2.1\n" +
                "2. a=2,1; b=-6.55; c=-0.1\n" +
                "3. a=-9; b=-3.7; c=-0.1",
                3 => "Задание №3: Даны координаты точки х и у и радиус окружности R. Центром окружности является начало координат. Определить, лежит ли данная точка внутри окружности.\n" +
                "Параметры:\n" +
                "1. x=2; y=1.5\n" +
                "2. x=-0.5; y=2.3\n" +
                "3. x=1.5; y=-0.8",
                4 => "Задание №4: Даны значения трех сторон треугольника a, b и c. Определить, является ли он прямоугольным.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=-2.1\n" +
                "2. a=21; b=-6.55; c=0.1\n" +
                "3. a=-9; b=-3.7; c=-0.1",
                5 => "Задание №5: Ввести с клавиатуры номер месяца. Определить сезон в зависимости от номера месяца и вывести сообщение (весна (3,4,5), лето (6,7,8), осень (9,10,11), зима (12,1,2)).\n" +
                "Параметры:\n" +
                "1. Весна\n" +
                "2. Лето\n" +
                "3. Осень\n" +
                "4. Зима",
                6 => "Задание №6: Даны три числа A, B, C. Увеличить числа в два раза, если A+B+C>0, в противном случае заменить на нули.\n" +
                "Параметры:\n" +
                "1. A=-3; B=3.5; C=0.1\n" +
                "2. A=58; B=27; C=-87\n" +
                "3. A=-8; B=-35; C=42",
                7 => "Задание №7: Даны координаты точек A(x₀, y₀) и B(x₁, y₁). Определить, какая из точек A или B наименее удалена от начала координат (O(0,0)).\n" +
                "Параметры:\n" +
                "1. x₀=2; y₀=2; x₁=-4; y₁=0\n" +
                "2. x₀=8; y₀=9; x₁=12; y₁=1\n" +
                "3. x₀=-3.5; y₀=0.9; x₁=2; y₁=3",
                8 => "Задание №8: Даны значения трех сторон треугольника a, b и c и определить, является ли он равнобедренным. Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=1,1\n" +
                "2. a=3; b=6.55; c=6.55\n" +
                "3. a=0.9; b=0.9; c=0.9",
                9 => "Задание №9: Дана стоимость минуты разговора у трех операторов мобильной связи, а также процентная скидка на звонки в выходные дни. Ввести с клавиатуры количество времени разговоров в будние и в выходные дни, определить стоимость разговоров у разных операторов.\n" +
                "Параметры:\n" +
                "1. 50 коп, 10%\n" +
                "2. 45 коп, 8%\n" +
                "3. 55 коп, 12%",
                10 => "Задание №10: Почтовый автомат предлагает поздравительные открытки на три темы в трех вариантах. Ввести с клавиатуры номер темы (от 1 до 3) и номер варианта (a, b, c), выдать нужную открытку (сообщение, например: «Новогодние, вариант c»). Предусмотреть обработку неправильного номера или варианта.\n" +
                "Параметры:\n" +
                "1. Новогодние.\n" +
                "2. С Днем Рождения.\n" +
                "3. С Днем Защитника Отечества.",
                11 => "Задание №11: Даны два числа a и b. Разработать и описать алгоритм, в результате которого числа меняют свой знак на противоположный, если они имеют разный знак и будут заменены на нули, если это не так.\n" +
                "Параметры:\n" +
                "1. a=-3; b=3.5\n" +
                "2. a=5.8; b=2.7\n" +
                "3. a=-8; b=-3.5",
                12 => "Задание №12: Даны три числа. Вывести наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=45, e=13, c=-23\n" +
                "2. a=-31, e=65, c=12\n" +
                "3. a=52, e=-1, c=-33",
                13 => "Задание №13: Даны три числа x, y, z. Разработать и описать алгоритм, в результате которого вывести на экран числа по модулю большие среднего арифметического.\n" +
                "Параметры:\n" +
                "1. x=3.2; y=-7; z=0.5\n" +
                "2. x=2.3; y=3; z=2.5\n" +
                "3. x=23; y=-34; z=89.5",
                14 => "Задание №14: Даны координаты точки B(x,y). Определить, лежит ли данная точка на кривой.\n" +
                "Параметры:\n" +
                "1. x=2.2; y=-6\n" +
                "2. x=0.3; y=3",
                15 => "Задание №15: Даны координаты точки A(x, y). Определить, лежит ли данная точка в четвертой четверти.\n" +
                "Параметры:\n" +
                "1. x=-2,2; y=-6\n" +
                "2. x=5,3; y=3\n" +
                "3. x=-0,8; y=-4",
                16 => "Задание №16: Даны значения трех сторон треугольника a, b и c. Наименьшая из сторон треугольника является стороной квадрата. Определить, площадь какой из фигур больше.\n" +
                "Параметры:\n" +
                "1. a=3; b=5; c=4\n" +
                "2. a=3; b=8; c=11\n" +
                "3. a=9; b=9; c=9",
                17 => "Задание №17: Даны координаты точек A₁(x₁, y₁), A₂(x₂, y₂), A₃(x₃, y₃). Определить, лежат ли эти точки в первой четверти.\n" +
                "Параметры:\n" +
                "1. a=9; b=2\n" +
                "2. a=7; b=3\n" +
                "3. a=0,1; b=4",
                18 => "Задание №18: Даны координаты точки B(x,y). Определить, лежит ли данная точка на кривой y={x²}; если |x|<2.\n" +
                "Параметры:\n" +
                "1. x=5; y=4\n" +
                "2. x=1; y=6\n" +
                "3. x=1; y=1",
                19 => "Задание №19: Даны географические координаты точки A(φ,λ) – широта, λ – долгота. Определить, в каком полушарии находится точка (северное или южное, западное или восточное). Вывести сообщение.\n" +
                "Параметры:\n" +
                "1. φ=30, λ=121\n" +
                "2. φ=-15, λ=50\n" +
                "3. φ=87, λ=223",
                20 => "Задание №20: Даны значения трех сторон треугольника a, b и c. Определить вид треугольника (прямоугольный, равносторонний или простой). Ответ вывести в виде сообщения.\n" +
                "Параметры:\n" +
                "1. a=3; b=3.5; c=1.5\n" +
                "2. a=3; b=6.55; c=6.55\n" +
                "3. a=0.9; b=0.9; c=0.9",
                21 => "Задание №21: Даны два числа A и B. Разработать и описать алгоритм, в результате которого числа меняют свой знак на противоположный, если они имеют разный знак и будут заменены на нули, если это не так.\n" +
                "Параметры:\n" +
                "1. a=-13; b=-3,5\n" +
                "2. a=5,8; b=37\n" +
                "3. a=8; b=-15",
                22 => "Задание №22: Даны три числа. Вывести наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=15, b=13, c=-33\n" +
                "2. a=-38, b=25, c=12\n" +
                "3. a=22, b=-1, c=-33",
                23 => "Задание №23: Даны три числа a, e, c в десятичной системе. Определить, какие из них больше заданного двоичного числа 1101011.\n" +
                "Параметры:\n" +
                "1. a=10, e=34, c=65\n" +
                "2. a=76, e=18, c=55\n" +
                "3. a=81, e=75, c=20",
                24 => "Задание №24: Даны три числа a, e, c в восьмеричной системе. Определить наибольшее из них.\n" +
                "Параметры:\n" +
                "1. a=10, e=34, c=65\n" +
                "2. a=76, e=5, c=55\n" +
                "3. a=11, e=75, c=20",
                25 => "Задание №25: Даны три числа a, e, c в шестнадцатеричной системе. Определить наименьшее из них.\n" +
                "Параметры:\n" +
                "1. a=A, e=22, c=41\n" +
                "2. a=4C, e=5, c=37\n" +
                "3. a=B, e=4B, c=14",
                26 => "Задание №26: Даны два числа а, b. Определить сумму их цифр и вывести сообщение.\n" +
                "Параметры:\n" +
                "1. a=56, b=38\n" +
                "2. a=47, b=91\n" +
                "3. a=29, b=76\n" +
                "4. a=19, b=53",
                27 => "Задание №27: Даны два числа а, b. Определить произведение их цифр и вывести сообщение.\n" +
                "Параметры:\n" +
                "1. a=46, b=78\n" +
                "2. a=41, b=81\n" +
                "3. a=39, b=76\n" +
                "4. a=29, b=53",
                28 => "Задание №28: Даны три сопротивления R1, R2, R3. Определить сопротивление цепи при последовательном и параллельном подключении этих сопротивлений.\n" +
                "Параметры:\n" +
                "1. R1=5, R2=10, R3=2\n" +
                "2. R1=3, R2=5, R3=7\n" +
                "3. R1=4, R2=6, R3=8",
                29 => "Задание №29: Написать программу выбора реостата для подключения нагревательной спирали сопротивлением 20 Ом и рассчитанной на напряжение 30 В к источнику с напряжением 45 В. Сообщение вывести.\n" +
                "Параметры:\n" +
                "1. 6 Ом, 2 А\n" +
                "2. 30 Ом, 4 А\n" +
                "3. 800 Ом, 06 А",
                30 => "Задание №30: Написать программу, определяющую, какое из двух значений сопротивлений R1, R2, R3 можно получить с помощью двух резисторов по 6 кОм.\n" +
                "Параметры:\n" +
                "1. R1=6, R2=10, R3=2\n" +
                "2. R1=3, R2=5, R3=7\n" +
                "3. R1=4, R2=12, R3=8",
                _ => "Неизвестное задание"
            };
            TbTaskDescription.Text = description;
        }

        private void UpdateInputVisibility(int taskNumber)
        {

            switch (taskNumber)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 6:
                case 7:
                case 8:
                case 9:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                case 24:
                case 25:
                case 26:
                case 27:
                case 28:
                case 29:
                case 30:
                    break;

                case 5:
                case 10:
                    TbGetAnswer1.IsReadOnly = false;
                    break;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser8());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
            TbGetAnswer2.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
            TbGetAnswer2.Text = string.Empty;
        }

        private void BtnGetAnswer_Click(object sender, RoutedEventArgs e)
        {
            TbGetAnswer1.Text = string.Empty;
            TbGetAnswer2.Text = string.Empty;
            switch (_currentTaskNumber)
            {
                case 1: ProcessTask1(); break;
                case 2: ProcessTask2(); break;
                case 3: ProcessTask3(); break;
                case 4: ProcessTask4(); break;
                case 5: ProcessTask5(); break;
                case 6: ProcessTask6(); break;
                case 7: ProcessTask7(); break;
                case 8: ProcessTask8(); break;
                case 9: ProcessTask9(); break;
                case 10: ProcessTask10(); break;
                case 11: ProcessTask11(); break;
                case 12: ProcessTask12(); break;
                case 13: ProcessTask13(); break;
                case 14: ProcessTask14(); break;
                case 15: ProcessTask15(); break;
                case 16: ProcessTask16(); break;
                case 17: ProcessTask17(); break;
                case 18: ProcessTask18(); break;
                case 19: ProcessTask19(); break;
                case 20: ProcessTask20(); break;
                case 21: ProcessTask21(); break;
                case 22: ProcessTask22(); break;
                case 23: ProcessTask23(); break;
                case 24: ProcessTask24(); break;
                case 25: ProcessTask25(); break;
                case 26: ProcessTask26(); break;
                case 27: ProcessTask27(); break;
                case 28: ProcessTask28(); break;
                case 29: ProcessTask29(); break;
                case 30: ProcessTask30(); break;
            }
        }

        private void ProcessTask1()
        {
            try
            {
                List<double[]> values = 
                    [
                        [3.5, 7.2],
                        [0.5, 1.2],
                        [-0.72, -3.12]
                    ];
                foreach(var value in values)
                {
                    var calculator = new TW8Calculator1(value[0], value[1]);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Точка А лежит в области" : "Точка А не лежит в области")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask2()
        {
            try
            {
                List<double[]> values =
                    [
                        [3, 3.5, -2.1],
                        [2.1, -6.55, -0.1],
                        [-9, -3.7, -0.1]
                    ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator2(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask3()
        {
            try
            {
                List<double[]> values =
                    [
                        [2, 1.5],
                        [-0.5, 2.3],
                        [1.5, -0.8]
                    ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator3(value[0], value[1], 2);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Точка лежит в области" : "Точка не лежит в области")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask4()
        {
            try
            {
                List<double[]> values =
                    [
                        [3, 3.5, -2.1],
                        [21, -6.55, 0.1],
                        [-9, -3.7, -0.1]
                    ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator4(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Является прямоугольным" : "Не является прямоугольным")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask5()
        {
            try
            {
                var parts = GetInputValues(1, "4");
                var calculator = new TW8Calculator5((int)parts[0]);
                TbGetAnswer2.Text = $"Результат: {string.Join(", ", calculator.CalculateA())}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask6()
        {
            try
            {
                List<double[]> values =
                     [
                        [-3, 3.5, -2.1],
                        [58, 27, -87],
                        [-8, -35, 42]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator6(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"A = {value[0]}, B = {value[1]}, C = {value[2]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask7()
        {
            try
            {
                List<double[]> values =
                     [
                        [2, 2, -4, 0],
                        [8, 9, 12, 1],
                        [-3.5, 0.9, 2, 3]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator7(value[0], value[1], value[2], value[3]);
                    TbGetAnswer1.Text += $"x₀ = {value[0]}, y₀ = {value[1]}, x₁ = {value[2]}, y₁ = {value[3]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Точка А наименее удалена от начала координат" : "Точка B наименее удалена от начала координат")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask8()
        {
            try
            {
                List<double[]> values =
                     [
                        [3, 3.5, 1.1],
                        [3, 6.55, 6.55],
                        [0.9, 0.9, 0.9]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator8(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Треугольник является равнобедренным" : "Треугольник не является равнобедренным")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask9()
        {
            try
            {
                List<double[]> values =
                     [
                        [50, 0.1, 15, 25],
                        [45, 0.8, 10, 30],
                        [55, 0.12, 5, 15]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator9(value[0], value[1], value[2], value[3]);
                    TbGetAnswer1.Text += $"{value[0]} коп., {value[1] * 100}%, {value[2]} мин в будние, {value[3]} в выходные\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask10()
        {
            try
            {
                var parts = GetStringValues(2, "4 Новогодние");
                var calculator = new TW8Calculator10(Convert.ToInt16(parts[0]), parts[1]);
                TbGetAnswer1.Text = $"Результат: {string.Join(", ", calculator.CalculateA())}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask11()
        {
            try
            {
                List<double[]> values =
                     [
                        [-3, 3.5],
                        [5.8, 2.7],
                        [-8, -3.5]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator11(value[0], value[1]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask12()
        {
            try
            {
                List<double[]> values =
                     [
                        [45, 13, -23],
                        [-31, 65, 12],
                        [52, -1, -33]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator12(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, e = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask13()
        {
            try
            {
                List<double[]> values =
                     [
                        [3.2, -7, 0.5],
                        [2.3, 3, 2.5],
                        [23, -34, 89.5]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator13(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}, z = {value[2]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask14()
        {
            try
            {
                List<double[]> values =
                     [
                        [-2.2, -6],
                        [0.3, 3],
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator14(value[0], value[1]);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Данная точка лежит на кривой" : "Данная точка не лежит на кривой")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask15()
        {
            try
            {
                List<double[]> values =
                     [
                        [-2.2, -6],
                        [5.3, 3],
                        [-0.8, -4]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator15(value[0], value[1]);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() == true ? "Данная точка лежит в четвёртой четверти" : "Данная точка не лежит в четвёртой четверти")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask16()
        {
            try
            {
                List<double[]> values =
                     [
                        [3, 5, 4],
                        [3, 8, 11],
                        [9, 9, 9]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator16(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask17()
        {
            try
            {
                List<double[]> values =
                     [
                        [9, 2],
                        [7, 3],
                        [0.1, 4]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator17(value[0], value[1]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() ? "Данные точки лежат в 1 четверти" : "Данные точки не лежат в 1 четверти")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask18()
        {
            try
            {
                List<double[]> values =
                     [
                        [5, 4],
                        [1, 6],
                        [1, 1]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator18(value[0], value[1]);
                    TbGetAnswer1.Text += $"x = {value[0]}, y = {value[1]}\n";
                    TbGetAnswer2.Text += $"{(calculator.CalculateA() ? "Данная точка лежит на кривой" : "Данная точка не лежит на кривой")}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask19()
        {
            try
            {
                List<double[]> values =
                     [
                        [30, 121],
                        [-15, 50],
                        [87, 223]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator19(value[0], value[1]);
                    TbGetAnswer1.Text += $"φ = {value[0]}, λ = {value[1]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask20()
        {
            try
            {
                List<double[]> values =
                     [
                        [3, 3.5, 1.5],
                        [3, 6.55, 6.55],
                        [0.9, 0.9, 0.9]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator20(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask21()
        {
            try
            {
                List<double[]> values =
                     [
                        [-13, -3.5],
                        [5.8, 37],
                        [8, -15]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator21(value[0], value[1]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask22()
        {
            try
            {
                List<double[]> values =
                     [
                        [15, 13, 33],
                        [38, 25, 12],
                        [22, -1, 33]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator22(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask23()
        {
            try
            {
                List<int[]> values =
                     [
                        [10, 34, 65],
                        [76, 18, 55],
                        [81, 75, 20]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator23(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, e = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask24()
        {
            try
            {
                List<int[]> values =
                     [
                        [10, 34, 65],
                        [76, 18, 55],
                        [11, 75, 20]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator24(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {value[0]}, e = {value[1]}, c = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask25()
        {
            try
            {
                List<int[]> values =
                     [
                        [10, 34, 65],
                        [76, 5, 55],
                        [11, 75, 20]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator25(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"a = {Convert.ToString(value[0], 16)}, e = {Convert.ToString(value[1], 16)}, c = {Convert.ToString(value[2], 16)}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask26()
        {
            try
            {
                List<int[]> values =
                     [
                        [56, 38],
                        [47, 91],
                        [29, 76],
                        [19, 53]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator26(value[0], value[1]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask27()
        {
            try
            {
                List<int[]> values =
                     [
                        [46, 78],
                        [41, 81],
                        [39, 76],
                        [29, 53]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator27(value[0], value[1]);
                    TbGetAnswer1.Text += $"a = {value[0]}, b = {value[1]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask28()
        {
            try
            {
                List<int[]> values =
                     [
                        [5, 10, 2],
                        [3, 5, 7],
                        [4, 6, 8]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator28(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"R1 = {value[0]}, R2 = {value[1]}, R3 = {value[2]}\n";
                    TbGetAnswer2.Text += $"{string.Join(", ", calculator.CalculateA())}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask29()
        {
            try
            {
                List<int[]> values =
                     [
                        [6, 2],
                        [30, 4],
                        [800, 6]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator29(value[0], value[1]);
                    TbGetAnswer1.Text += $"{value[0]} Ом, {value[1]} А\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask30()
        {
            try
            {
                List<int[]> values =
                     [
                        [6, 10, 2],
                        [3, 5, 7],
                        [4, 12, 8]
                     ];
                foreach (var value in values)
                {
                    var calculator = new TW8Calculator30(value[0], value[1], value[2]);
                    TbGetAnswer1.Text += $"R1 = {value[0]}, R2 = {value[1]}, R3 = {value[2]}\n";
                    TbGetAnswer2.Text += $"{calculator.CalculateA()}\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double[] GetInputValues(int expectedCount, string defaultValues)
        {
            string input = TbGetAnswer1.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                input = defaultValues;
            }

            var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < expectedCount)
            {
                throw new ArgumentException($"Необходимо ввести {expectedCount} значения через пробел");
            }

            double[] values = new double[expectedCount];
            for (int i = 0; i < expectedCount; i++)
            {
                if (!double.TryParse(parts[i], out values[i]))
                {
                    throw new ArgumentException($"Некорректное значение: {parts[i]}");
                }
            }

            return values;
        }
        private string[] GetStringValues(int expectedCount, string defaultValues)
        {
            string input = TbGetAnswer1.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                input = defaultValues;
            }

            var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < expectedCount)
            {
                throw new ArgumentException($"Необходимо ввести {expectedCount} значения через пробел");
            }

            return parts;
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Кнопка меню нажата");
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            InfoPopup.IsOpen = true;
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

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (MenuBorder.Margin.Left == -400)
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