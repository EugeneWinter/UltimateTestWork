using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW7Classes;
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
    public partial class TaskPage7 : Page
    {
        private int _currentTaskNumber;

        public TaskPage7(int taskNumber)
        {
            InitializeComponent();
            _currentTaskNumber = taskNumber;
            LoadTask(_currentTaskNumber);
        }

        private void LoadTask(int taskNumber)
        {
            UpdateTaskDescription(taskNumber);
            UpdateInputVisibility(taskNumber);
            UpdateAnswerPanelsVisibility(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            string description = taskNumber switch
            {
                1 => "Задание №1: Ввести с клавиатуры два числа. Определить, что больше, сумма квадратов или квадрат суммы этих чисел. Ответ вывести в виде сообщения.",
                2 => "Задание №2: Рассчитать надбавку к зарплате за стаж, если стаж от 2 до 5 лет, надбавка составляет 2%, если стаж от 5 до 10 лет - 5%. Ввести с клавиатуры зарплату и стаж, вывести надбавку и сумму к выплате.",
                3 => "Задание №3: Ввести с клавиатуры координаты точек A(x0, y0) и B(x1, y1). Определить, какая из точек A или B наиболее удалена от начала координат (O(0,0)). Ответ вывести в виде сообщения.",
                4 => "Задание №4: Ввести с клавиатуры значения трех сторон треугольника a, b и c и определить, является ли он прямоугольным. Ответ вывести в виде сообщения.",
                5 => "Задание №5: Ввести с клавиатуры три числа, положительные возвести в квадрат, а отрицательные оставить без изменений.",
                6 => "Задание №6: Ввести с клавиатуры координаты точки A(x, y). Определить, в какой четверти лежит данная точка. Ответ вывести в виде сообщения.",
                7 => "Задание №7: Ввести с клавиатуры координаты точки A(x, y) и определить, лежит ли данная точка внутри окружности радиуса R. Центром окружности является начало координат. Ответ вывести в виде сообщения.",
                8 => "Задание №8: Ввести с клавиатуры значения сторон двух треугольников a1, b1, c1 и a2, b2, c2. Определить, площадь какого треугольника наибольшая. Ответ вывести в виде сообщения.",
                9 => "Задание №9: Определить площадь квадрата (со стороной a) и окружности (радиуса R). Определить, площадь какой из фигур больше. Значения a и R ввести с клавиатуры. Ответ вывести в виде сообщения.",
                10 => "Задание №10: Ввести с клавиатуры три числа, положительные возвести в куб, а отрицательные заменить на 0.",
                11 => "Задание №11: Дано натуральное число. Определить, является ли оно четным, или оканчивается цифрой 3.",
                12 => "Задание №12: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка в первой четверти. Ответ вывести в виде сообщения.",
                13 => "Задание №13: Рассчитать сумму ежемесячных выплат процентов по депозиту, если договор составлен на полгода под 6% годовых или на год под 8% годовых. С клавиатуры ввести сумму вклада и срок договора.",
                14 => "Задание №14: Ввести с клавиатуры два числа. Определить, что больше, разность квадратов или модуль квадрата разности этих чисел. Ответ вывести в виде сообщения.",
                15 => "Задание №15: Ввести с клавиатуры координаты точек A(x0, y0) и B(x1, y1). Определить, какая из точек A или B наименее удалена от начала координат (O(0,0)). Ответ вывести в виде сообщения.",
                16 => "Задание №16: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка внутри тора, образованного окружностями с радиусами r и R с центром в точке O(0,0). Ответ вывести в виде сообщения.",
                17 => "Задание №17: Ввести с клавиатуры координаты точки A(x, y). Определить, лежит ли данная точка в четвертой четверти. Ответ вывести в виде сообщения.",
                18 => "Задание №18:Ввести с клавиатуры значения трех сторон треугольника a, b и c и определить, является ли он равнобедренным. Ответ вывести в виде сообщения.",
                19 => "Задание №19: Ввести с клавиатуры три целых числа (a, b, c). Определить, являются ли они тройкой Пифагора (c^2 = a^2 + b^2 или a^2 = b^2 + c^2 или b^2 = a^2 + c^2). Ответ вывести в виде сообщения.",
                20 => "Задание №20: Определить, какая объемная скорость переноса жидкости больше: 1 л/с или 10^-3 м^3/мин. С экрана ввести объемные скорости перетекания жидкости.",
                21 => "Задание №21: Известны площади круга и квадрата. Определить:\n" +
                "а) уместится ли круг в квадрат;\n" +
                "б) уместится ли квадрат в круге.",
                22 => "Задание №22: Даны объемы и массы двух тел из разных материалов. Материал какого из тел имеет большую плотность?",
                23 => "Задание №23: Известны две скорости, одна в километрах в час, другая в метрах в секунду. Какая из них больше?",
                24 => "Задание №24: Известны площади равностороннего треугольника Sv = a^2 * sqrt(3)/4 и круга Sav = pi * r^2. Определить:\n" +
                "а) уместится ли круг в треугольнике (r = a * sqrt(3)/6);\n" +
                "б) уместится ли треугольник в круге (r = a * sqrt(3)/3).",
                25 => "Задание №25: Известны сопротивления и напряжения для двух несоединенных друг с другом участков электрической цепи. По какому участку протекает меньший ток?",
                26 => "Задание №26: Известны массы и радиусы двух планет: Венера (mv = 4.86 * 10^27 г, rv = 6175 км); Сатурн (ms = 5.68 * 10^29 г, rs = 57750 км). Определить, какая планета имеет наибольшее ускорение силы тяжести (формула для определения ускорения силы тяжести g = G * m / r^2, где универсальная гравитационная постоянная G = 6.7 * 10^-8 г^-1 * см^2 * сек^-2).",
                27 => "Задание №27: Ввести с клавиатуры текущее время и определить время суток (pm – с 0 до 12, am – с 12 до 24).",
                28 => "Задание №28: Ввести с клавиатуры географическую долготу и широту места и определить, в каком полушарии оно находится (в восточном или западном).",
                29 => "Задание №29: Расстояния до двух ярчайших звезд северного полушария равны: Сириус (созвездие Большого Пса) – 8.14 * 10^12 км и Арктур (созвездие Волопаса) – 103 парсека (1 пс = 3.259 световых года). Определить, какая звезда находится дальше.",
                30 => "Задание №30: Дано натуральное число. Определить, является ли оно четным или оканчивается цифрой 7.",
                _ => "Неизвестное задание"
            };
            TbTaskDescription.Text = description;
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            InputTextBox.Visibility = Visibility.Collapsed;
            InputGrid.Visibility = Visibility.Collapsed;
            TbInputHint.Visibility = Visibility.Collapsed;

            switch (taskNumber)
            {
                case 29:
                    break;

                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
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
                case 30:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения через пробел (например: 2 1 3 4):";
                    break;
            }

            Storyboard animation = (InputGrid.Visibility == Visibility.Visible) ?
                (Storyboard)FindResource("ShowInputAnimation") :
                (Storyboard)FindResource("HideInputAnimation");
            animation.Begin(InputGrid);
        }

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            SingleAnswerPanel.Visibility = Visibility.Visible;
            Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
            centerPanel.Begin(SingleAnswerPanel);
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser7());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnGetAnswer_Click(object sender, RoutedEventArgs e)
        {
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
                var parts = GetInputValues(2, "1 2");
                var calculator = new TW7Calculator1(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() == true ? "Сумма квадратов больше" : "Квадрат суммы больше";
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
                var parts = GetInputValues(2, "5 10");
                var calculator = new TW7Calculator2(parts[0], parts[1]);
                TbGetAnswer1.Text = $"Надбавка: {calculator.CalculateA()}\nСумма к выплате: {calculator.CalculateB()}";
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
                var parts = GetInputValues(4, "1 2 3 4");
                var calculator = new TW7Calculator3(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() == true ? "Точка А наиболее удалена" : "Точка B наиболее удалена";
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
                var parts = GetInputValues(3, "1 2 3");
                var calculator = new TW7Calculator4(parts[0], parts[1], parts[2]);
                TbGetAnswer1.Text = calculator.CalculateA() == true ? "Является треугольником" : "Не является треугольником";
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
                var parts = GetInputValues(3, "1 2 -5");
                var calculator = new TW7Calculator5(parts[0], parts[1], parts[2]);
                TbGetAnswer1.Text = $"Результат: {string.Join(", ", calculator.CalculateA())}";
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
                var parts = GetInputValues(2, "5 -5");
                var calculator = new TW7Calculator6(parts[0], parts[1]);
                TbGetAnswer1.Text = $"Точка лежит в {calculator.CalculateA()} четверти";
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
                var parts = GetInputValues(3, "14 -15 10");
                var calculator = new TW7Calculator7(parts[0], parts[1], parts[2]);
                TbGetAnswer1.Text = calculator.CalculateA() == true ? "Точка А лежит внутри окружности" : "Точка А не лежит внутри окружности";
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
                var parts = GetInputValues(6, "70 2 35 -2 -43 0");
                var calculator = new TW7Calculator8(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Площадь 1 треугольника больше" : "Площадь 2 треугольника больше";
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
                var parts = GetInputValues(2, "3 5");
                var calculator = new TW7Calculator9(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Площадь квадрата больше" : "Площадь круга больше";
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
                var parts = GetInputValues(3, "5 -25 3");
                var calculator = new TW7Calculator10(parts[0], parts[1], parts[2]);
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
                var parts = GetInputValues(1, "63");
                var calculator = new TW7Calculator11((int)parts[0]);
                TbGetAnswer1.Text = calculator.CalculateA() == 1 ? "Число чётное" : "Число оканчивается на 3";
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
                var parts = GetInputValues(2, "1 2");
                var calculator = new TW7Calculator12(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Данная точка лежит в 1 четверти" : "Данная точка не лежит в 1 четверти";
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
                var parts = GetInputValues(2, "10 2");
                var calculator = new TW7Calculator13(parts[0], parts[1]);
                TbGetAnswer1.Text = $"Сумма ежемесячных выплат по депозиту: {calculator.CalculateA()}";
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
                var parts = GetInputValues(2, "10 2");
                var calculator = new TW7Calculator14(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Разность квадратов больше" : "Модуль квадрата разности больше";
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
                var parts = GetInputValues(4, "4 5 6 8");
                var calculator = new TW7Calculator15(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Точка А наименее удалена от начала координат" : "Точка B наиболее удалена от координат";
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
                var parts = GetInputValues(4, "2 3 4 5");
                var calculator = new TW7Calculator16(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Данная точка лежит внутри тора" : "Данная точка не лежит внутри тора";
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
                var parts = GetInputValues(2, "3 5 ");
                var calculator = new TW7Calculator17(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Данная точка лежит в 4 четверти" : "Данная точка не лежит в 4 четверти";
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
                var parts = GetInputValues(3, "3 7 3");
                var calculator = new TW7Calculator18(parts[0], parts[1], parts[2]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Треугольник равнобедренный" : "Треугольник неравнобедренный";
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
                var parts = GetInputValues(3, "3 4 5");
                var calculator = new TW7Calculator19((int)parts[0], (int)parts[1], (int)parts[2]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Числа являются тройкой пифагора" : "Числа не являются тройкой пифагора";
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
                var parts = GetInputValues(2, "5 6");
                var calculator = new TW7Calculator20(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "1 скорость больше" : "2 скорость больше";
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
                var parts = GetInputValues(2, "7 9");
                var calculator = new TW7Calculator21(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Круг уместится в квадрате" : "Квадрат уместится в круге";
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
                var parts = GetInputValues(4, "3 5 7 9");
                var calculator = new TW7Calculator22(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Плотность 1 материала больше" : "Плотность 2 материала больше";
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
                var parts = GetInputValues(2, "3 5");
                var calculator = new TW7Calculator23(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "1 скорость больше" : "2 скорость больше";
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
                var parts = GetInputValues(2, "3 5");
                var calculator = new TW7Calculator24(parts[0], parts[1]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Круг уместится в треугольнике" : "Треугольник уместится в круге";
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
                var parts = GetInputValues(4, "3 5 7 9");
                var calculator = new TW7Calculator25(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "По 1 участку протекает меньший ток" : "По 2 участку протекает меньший ток";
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
                var parts = GetInputValues(4, "3 5 7 9");
                var calculator = new TW7Calculator26(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "1 планета имеет наибольшее ускорение силы тяжести" : "2 планета имеет наибольшее ускорение силы тяжести";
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
                var parts = GetInputValues(1, "13");
                var calculator = new TW7Calculator27(parts[0]);
                TbGetAnswer1.Text = calculator.CalculateA() == 1 ? "am" : "pm";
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
                var parts = GetInputValues(1, "13");
                var calculator = new TW7Calculator28(parts[0]);
                TbGetAnswer1.Text = calculator.CalculateA() ? "В восточном" : "В западном";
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
                var parts = GetInputValues(1, "13");
                var calculator = new TW7Calculator29(8.14 * Math.Pow(10, 12), 103);
                TbGetAnswer1.Text = calculator.CalculateA() ? "Сириус дальше" : "Арктур дальше";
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
                var parts = GetInputValues(1, "17");
                var calculator = new TW7Calculator30((int)parts[0]);
                TbGetAnswer1.Text = calculator.CalculateA() == 1 ? "Чётное" : "Оканчивается на 7";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double[] GetInputValues(int expectedCount, string defaultValues)
        {
            string input = InputTextBox.Text;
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