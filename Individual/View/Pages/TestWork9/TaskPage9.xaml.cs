using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW9Classes;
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
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork9
{
    public partial class TaskPage9 : Page
    {
        private int _currentTaskNumber;

        public TaskPage9(int taskNumber)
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
            UpdateInputHints(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            TbTaskDescription.Text = taskNumber switch
            {
                1 => "Задание №1:Даны два целых числа A и B (A<B). Найти все целые числа, расположенные между ними (включая сами числа), в порядке возрастания, а также количество N этих чисел.",
                2 => "Задание №2: Даны два целых числа A и B (A<B). Найти все целые числа, расположенные между ними (не включая сами числа), в порядке убывания, а также количество N этих чисел.",
                3 => "Задание №3: вещественное число A и целое число N (>0). Найти A в степени N:=A⋅A⋅A AN(числа A перемножаются N раз).",
                4 => "Задание №4:Дано вещественное число A и целое число N (>0). Найти все целые степени числа A от 1 до N.",
                5 => "Задание №5:Дано вещественное число A и целое число N (>0). Вычислить сумму 1+A+A2+A3+⋯+AN и сумму 1−A+A2−A3+⋯+(−1)AN.",
                6 => "Задание №6:Дана последовательность чисел от 1 до N и число M (>1). Найти наименьшее целое число K, при котором выполняется неравенство 3K>N, и само значение 3K.",
                7 => "Задание №7:Дана последовательность чисел от 1 до N и число M (>1). Найти наибольшее целое число K, при котором выполняется неравенство 3K<N, и само значение 3K.",
                8 => "Задание №8: Дано вещественное число A (>1). Найти наименьшее целое число N, для которого сумма 1+1/2+⋯+1/N будет больше A, и саму эту сумму.",
                9 => "Задание №9: Дано целое число N (>0). Найти произведение 1⋅2⋅⋯⋅N. Чтобы избежать целочисленного переполнения, вычислять это произведение с помощью вещественной переменной и выводить его как вещественное число.",
                10 => "Задание №10: Дано целое число N (>0). Найти произведение 2⋅1/2⋅1/3⋅⋯⋅1/N.",
                11 => "Задание №11: Дано вещественное число X и целое число N (>0). Найти значение 1+X+X2/2+⋯+XN/N",
                12 => "Задание №12: Дано вещественное число X и целое число N (>0). Найти значение X−X3/3+X5/5−⋯+(−1)NX2N+1/(2N+1).",
                13 => "Задание №13: Дано вещественное число X и целое число N (>0). Найти значение 1−X2/2+X4/4−⋯+(−1)NX2N/(2N).",
                14 => "Задание №14: Дано вещественное число X (∣X∣<1) и целое число N (>0). Найти значение X−X2/2+X3/3−⋯+(−1)N−1XN/N. Полученное число является приближенным значением функции ln(1+X).",
                15 => "Задание №15: Дано вещественное число (|X| < 1 ) и целое число N( > 0). Найти значение X - X3/3 + X5/5 - + (-1)NX2N+1(2N+1). Полученное число является приближенным значением функции arctg в точке X.",
                16 => "Задание №16: Дано целое число N (> 2) и две вещественные точки на числовой оси: A, B (A < B). Отрезок [A, B] разбит на равные отрезки длины H с концами в N точках вида A, A + H, A + 2H, A + 3H, ..., B. Найти значение H и набор из N точек, образующий разбиение отрезка [A, B].",
                17 => "Задание №17: Дано целое число N (> 2) и две вещественные точки на числовой оси: A, B (A < B). Функция F(X) задана формулой F(X) = 1 - sin(X). Найти значения функции F в N равноотстоящих точках, образующих разбиение отрезка [A, B]: F(A), F(A + H), F(A + 2H), ..., F(B).",
                18 => "Задание №18: Дано число D (> 0). Последовательность чисел AN определяется следующим образом: A1 = 2, AN = 2 + 1/AN-1, N = 2, 3, ... Найти первый из номеров K, для которых выполняется условие |AK - AK-1| < D, и вывести этот номер, а также числа AK-1 и AK.",
                19 => "Задание №19: Дано число D (> 0). Последовательность чисел AN определяется следующим образом: A1 = 1, A2 = 2, AN = (AN-2 + AN-1)/2, N = 3, 4, ... Найти первый из номеров K, для которых выполняется условие |AK - AK-1| < D, и вывести этот номер, а также числа AK-1 и AK.",
                20 => "Задание №20: Задано натуральные числа от 10 до N. Вывести нечетные кратные пяти числа.",
                21 => "Задание №21: Вывести квадраты чисел от 11 до 99.",
                22 => "Задание №22: Последовательно ввести значения x, пока не введем для каждого из них вычислить r = sin(x), если 0 < x < 3.14; r = x^3, если -3.14 <= x < 0; r = x^2, если x < -2*3.14 или x > 2*3.14; r = 0 в остальных случаях.",
                23 => "Задание №23: Для заданного n в одном цикле вычислить n! и 2^n.",
                24 => "Задание №24: Задано натуральные числа от 10 до N. Найти наибольшую цифру целого десятичного числа.",
                25 => "Задание №25: Задано натуральные числа от 10 до N. Для натурального числа найти первую цифру и сумму его цифр.",
                26 => "Задание №26: Определить, является ли целое число симметричным, т. е. таким числом, которое одинаково читается слева направо и справа налево (палиндром, перевертыш). Например, числа 123321, 202, 9889, 5555.",
                27 => "Задание №27: Вывести сумму квадратов чисел от 12 до 80 по 1 числу в строке.",
                28 => "Задание №28: Вывести разность квадратов чисел от 22 до 88 по 1 числу в строке.",
                29 => "Задание №29: Дано вещественное число A и натуральные числа от 1 до N (> 0). Найти разности квадратов A и натуральных чисел N.",
                30 => "Задание №30: Задано натуральные числа от 10 до N. Найти наименьшую цифру целого десятичного числа.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hintText = "";
            hintText = taskNumber switch
            {
                1 => "Введите два целых числа A и B через пробел (A < B)",
                2 => "Введите два целых числа A и B через пробел (A < B)",
                3 => "Введите вещественное число A и целое число N через пробел",
                4 => "Введите вещественное число A и целое число N через пробел",
                5 => "Введите вещественное число A и целое число N через пробел",
                6 => "Введите целое число N",
                7 => "Введите два целых числа N и M через пробел",
                8 => "Введите вещественное число A (>1)",
                9 => "Введите целое число N (>0)",
                10 => "Введите целое число N (>0)",
                11 => "Введите вещественное число X и целое число N через пробел",
                12 => "Введите вещественное число X и целое число N через пробел",
                13 => "Введите вещественное число X и целое число N через пробел",
                14 => "Введите вещественное число X (|X|<1) и целое число N через пробел",
                15 => "Введите вещественное число X (|X|<1) и целое число N через пробел",
                16 => "Введите три числа через пробел: A, B (A<B) и N (>2)",
                17 => "Введите три числа через пробел: A, B (A<B) и N (>2)",
                18 => "Введите число D (>0)",
                19 => "Введите число D (>0)",
                20 => "Введите число N (≥10)",
                22 => "Введите значения X через пробел (можно несколько)",
                23 => "Введите целое число N (>0)",
                24 => "Введите целое число N (≥10)",
                25 => "Введите целое число N (≥10)",
                26 => "Введите целое число для проверки на палиндром",
                29 => "Введите вещественное число A и целое число N через пробел",
                30 => "Введите целое число N (≥10)",
                _ => "Введите необходимые данные",
            };
            TbInputHint.Text = hintText;
        }

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            int[] tasksWithTwoOutputs = { 6, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 23, 24, 25, 26, 27, 28, 30 };

            if (tasksWithTwoOutputs.Contains(taskNumber))
            {
                SingleAnswerPanel.Visibility = Visibility.Collapsed;
                DualAnswerPanel.Visibility = Visibility.Visible;

                TbGetAnswer1_Dual.Text = TbGetAnswer1.Text;

                Storyboard showPanel = (Storyboard)FindResource("ShowAnswerPanel1");
                showPanel.Begin(DualAnswerPanel);
            }
            else
            {
                DualAnswerPanel.Visibility = Visibility.Collapsed;
                SingleAnswerPanel.Visibility = Visibility.Visible;

                TbGetAnswer1.Text = TbGetAnswer1_Dual.Text;

                Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
                centerPanel.Begin(SingleAnswerPanel);
            }
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            int[] tasksWithInput = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 22, 23, 24, 25, 26, 29, 30 };

            if (tasksWithInput.Contains(taskNumber))
            {
                InputTextBox.Visibility = Visibility.Visible;
                InputGrid.Visibility = Visibility.Visible;
                Storyboard showInput = (Storyboard)FindResource("ShowInputAnimation");
                showInput.Begin(InputGrid);
            }
            else
            {
                InputGrid.Visibility = Visibility.Collapsed;
                InputTextBox.Visibility = Visibility.Collapsed;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser9());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1_Dual.Text = string.Empty;
            TbGetAnswer2_Dual.Text = string.Empty;
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1_Dual.Text = string.Empty;
            TbGetAnswer2_Dual.Text = string.Empty;
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnGetAnswer_Click(object sender, RoutedEventArgs e)
        {
            switch (_currentTaskNumber)
            {
                case 1:
                    ProcessTask1();
                    break;
                case 2:
                    ProcessTask2();
                    break;
                case 3:
                    ProcessTask3();
                    break;
                case 4:
                    ProcessTask4();
                    break;
                case 5:
                    ProcessTask5();
                    break;
                case 6:
                    ProcessTask6();
                    break;
                case 7:
                    ProcessTask7();
                    break;
                case 8:
                    ProcessTask8();
                    break;
                case 9:
                    ProcessTask9();
                    break;
                case 10:
                    ProcessTask10();
                    break;
                case 11:
                    ProcessTask11();
                    break;
                case 12:
                    ProcessTask12();
                    break;
                case 13:
                    ProcessTask13();
                    break;
                case 14:
                    ProcessTask14();
                    break;
                case 15:
                    ProcessTask15();
                    break;
                case 16:
                    ProcessTask16();
                    break;
                case 17:
                    ProcessTask17();
                    break;
                case 18:
                    ProcessTask18();
                    break;
                case 19:
                    ProcessTask19();
                    break;
                case 20:
                    ProcessTask20();
                    break;
                case 21:
                    ProcessTask21();
                    break;
                case 22:
                    ProcessTask22();
                    break;
                case 23:
                    ProcessTask23();
                    break;
                case 24:
                    ProcessTask24();
                    break;
                case 25:
                    ProcessTask25();
                    break;
                case 26:
                    ProcessTask26();
                    break;
                case 27:
                    ProcessTask27();
                    break;
                case 28:
                    ProcessTask28();
                    break;
                case 29:
                    ProcessTask29();
                    break;
                case 30:
                    ProcessTask30();
                    break;
            }
        }

        private void ProcessTask1()
        {
            try
            {
                var inputs = InputTextBox.Text.Split(' ').Select(int.Parse).ToArray();
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите два целых числа через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var calculator = new TW9Calculator1(inputs[0], inputs[1]);
                var numbers = calculator.CalculateA();
                var count = calculator.CalculateB();

                TbGetAnswer1.Text = $"Числа: {string.Join(", ", numbers)}\nКоличество: {count}";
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
                var inputs = InputTextBox.Text.Split(' ').Select(int.Parse).ToArray();
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите два целых числа через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var calculator = new TW9Calculator2(inputs[0], inputs[1]);
                var numbers = calculator.CalculateA();
                var count = calculator.CalculateB();

                TbGetAnswer1.Text = $"Числа: {string.Join(", ", numbers)}\nКоличество: {count}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите вещественное число и целое число через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var a = double.Parse(inputs[0]);
                var n = int.Parse(inputs[1]);
                var calculator = new Calculator3(a, n);
                var result = calculator.CalculateA();

                TbGetAnswer1.Text = $"{a}^{n} = {result}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите вещественное число и целое число через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var a = double.Parse(inputs[0]);
                var n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator4(a, n);
                var powers = calculator.CalculateB();

                TbGetAnswer1.Text = $"Степени числа {a} от 1 до {n}:\n{string.Join(", ", powers)}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите вещественное число и целое число через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var a = double.Parse(inputs[0]);
                var n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator5(a, n);
                var sum1 = calculator.CalculateA();
                var sum2 = calculator.CalculateB();

                TbGetAnswer1.Text = $"Первая сумма: {sum1}\nВторая сумма: {sum2}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator6(n, 0);
                var k = calculator.CalculateA();
                var value = calculator.CalculateB();

                TbGetAnswer1_Dual.Text = $"Наименьшее K: {k}";
                TbGetAnswer2_Dual.Text = $"Значение 3K: {value}";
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
                var inputs = InputTextBox.Text.Split(' ').Select(int.Parse).ToArray();
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите два целых числа через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var calculator = new TW9Calculator7(inputs[0], inputs[1]);
                var k = calculator.CalculateA();
                var value = calculator.CalculateB();

                TbGetAnswer1.Text = $"Наибольшее K: {k}\nЗначение 3K: {value}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число A (>1)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double a = double.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator8(a);
                var n = calculator.CalculateA();
                var sum = calculator.CalculateB();

                TbGetAnswer1_Dual.Text = $"Наименьшее N: {n}";
                TbGetAnswer2_Dual.Text = $"Сумма: {sum:F4}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (>0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator9(n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Факториал {n}! =";
                TbGetAnswer2_Dual.Text = $"{result:F0}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (>0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator10(n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Произведение для N={n}:";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите X и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Введите два значения: X (вещественное) и N (целое)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double x = double.Parse(inputs[0]);
                int n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator11(x, n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Значение выражения для X={x}, N={n}:";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите X и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Введите два значения: X (вещественное) и N (целое)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double x = double.Parse(inputs[0]);
                int n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator12(x, n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Значение выражения для X={x}, N={n}:";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите X и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Введите два значения: X (вещественное) и N (целое)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double x = double.Parse(inputs[0]);
                int n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator13(x, n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Значение выражения для X={x}, N={n}:";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите X и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Введите два значения: X (|X|<1) и N (целое)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double x = double.Parse(inputs[0]);
                int n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator14(x, n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Приближенное значение ln(1+{x}):";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите X и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Введите два значения: X (|X|<1) и N (целое)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double x = double.Parse(inputs[0]);
                int n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator15(x, n);
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Приближенное значение arctg({x}):";
                TbGetAnswer2_Dual.Text = $"{result:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите A, B и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3)
                {
                    MessageBox.Show("Введите три значения: A, B (A<B) и N (>2)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double a = double.Parse(inputs[0]);
                double b = double.Parse(inputs[1]);
                int n = int.Parse(inputs[2]);
                var calculator = new TW9Calculator16(a, b, n);
                var h = calculator.CalculateH();
                var points = calculator.CalculatePoints();

                TbGetAnswer1_Dual.Text = $"Шаг H: {h:F4}";
                TbGetAnswer2_Dual.Text = $"Точки:\n{string.Join("\n", points.Select(p => p.ToString("F2")))}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите A, B и N через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3)
                {
                    MessageBox.Show("Введите три значения: A, B (A<B) и N (>2)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double a = double.Parse(inputs[0]);
                double b = double.Parse(inputs[1]);
                int n = int.Parse(inputs[2]);
                var calculator = new TW9Calculator17(a, b, n);
                var values = calculator.CalculateFValues();

                TbGetAnswer1_Dual.Text = $"Значения F(X) = 1 - sin(X):";
                TbGetAnswer2_Dual.Text = string.Join("\n", values.Select((v, i) => $"F({a + i * (b - a) / (n - 1):F2}) = {v:F4}"));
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число D (>0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double d = double.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator18(d);
                var (k, akMinus1, ak) = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Номер K: {k}";
                TbGetAnswer2_Dual.Text = $"A{k - 1}: {akMinus1:F6}\nA{k}: {ak:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число D (>0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double d = double.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator19(d);
                var (k, akMinus1, ak) = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Номер K: {k}";
                TbGetAnswer2_Dual.Text = $"A{k - 1}: {akMinus1:F6}\nA{k}: {ak:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator20(n);
                var numbers = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Нечетные числа, кратные 5 до {n}:";
                TbGetAnswer2_Dual.Text = string.Join(", ", numbers);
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
                var calculator = new TW9Calculator21();
                var squares = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Квадраты чисел от 11 до 99:";
                TbGetAnswer2_Dual.Text = string.Join("\n", squares.Select((s, i) => $"{i + 11}² = {s}"));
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите значения x через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var xValues = InputTextBox.Text.Split(' ').Select(double.Parse).ToList();
                var calculator = new TW9Calculator22();
                var results = calculator.Calculate(xValues);

                var output = new System.Text.StringBuilder();
                for (int i = 0; i < xValues.Count; i++)
                {
                    output.AppendLine($"x = {xValues[i]}, r = {results[i]}");
                }

                TbGetAnswer1.Text = output.ToString();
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (>0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator23(n);
                var (factorial, power) = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"{n}! = {factorial}";
                TbGetAnswer2_Dual.Text = $"2^{n}/{n} = {power:F6}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (≥10)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator24(n);
                var maxDigit = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Наибольшая цифра в числе {n}:";
                TbGetAnswer2_Dual.Text = $"{maxDigit}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (≥10)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator25(n);
                var (firstDigit, sumDigits) = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Первая цифра: {firstDigit}";
                TbGetAnswer2_Dual.Text = $"Сумма цифр: {sumDigits}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int number = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator26(number);
                var isSymmetric = calculator.IsSymmetric();

                TbGetAnswer1_Dual.Text = $"Число: {number}";
                TbGetAnswer2_Dual.Text = $"Палиндром: {(isSymmetric ? "Да" : "Нет")}";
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
                var calculator = new TW9Calculator27(12, 80);
                var (productA, productB) = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = $"Произведение цифр числа 12: {productA}";
                TbGetAnswer2_Dual.Text = $"Произведение цифр числа 80: {productB}";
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
                var calculator = new TW9Calculator28();
                var differences = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Разности квадратов:";
                TbGetAnswer2_Dual.Text = string.Join("\n", differences);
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2)
                {
                    MessageBox.Show("Пожалуйста, введите вещественное число и целое число через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var a = double.Parse(inputs[0]);
                var n = int.Parse(inputs[1]);
                var calculator = new TW9Calculator29(a, n);
                var differences = calculator.Calculate();

                TbGetAnswer1.Text = $"Разности квадратов:\n{string.Join("\n", differences)}";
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите число N (≥10)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int n = int.Parse(InputTextBox.Text);
                var calculator = new TW9Calculator30(n);
                var minDigit = calculator.Calculate();

                TbGetAnswer1_Dual.Text = $"Наименьшая цифра в числе {n}:";
                TbGetAnswer2_Dual.Text = $"{minDigit}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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