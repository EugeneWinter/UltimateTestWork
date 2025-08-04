using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Task1.Classes;
using TerminalSolution.Classes.TW3Classes;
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
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork3
{
    public partial class TaskPage3 : Page
    {
        private int _currentTaskNumber;

        public TaskPage3(int taskNumber)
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
            string description = taskNumber switch
            {
                1 => "Задание №1: L = (√(eˣ - cos⁴(x²a⁵)) + arctg⁴(a - x⁵)) / e√|a + xc⁴|",
                2 => "Задание №2: L = ctg²c + (2x² + 5) / √(c + t)",
                3 => "Задание №3: A = (tg(y³ - h⁴) + h²) / (sin³h + y)",
                4 => "Задание №4: F = √((2 + y)² + ⁷√sin(y + 5)) / (ln(x + 1) - y³)",
                5 => "Задание №5: G = (tg(x⁴ - 6) - cos³(z + xy)) / cos⁴(x³c²)",
                6 => "Задание №6: K = (√(x + b - a) + ln(y)) / arctg(b + a)",
                7 => "Задание №7: D = (cos(x³ + 6) - sin(y - a)) / (ln(x⁴) - 2sin⁵x)",
                8 => "Задание №8: P = (a⁵ + sin⁴(y - c)) / (sin³(x - y) + |x - y|)",
                9 => "Задание №9: R = (cos³y + 2ˣd) / (eʸ + ln(sin²x + 7.4))",
                10 => "Задание №10: U = (eˣ² + cos²(x - 4)) / (arctg(x) + 5.2y)",
                11 => "Задание №11: I = 2.33ln(√(1 + cos²y)) / (eʸ + sin²x)",
                12 => "Задание №12: G = (cos³|y + x| - (x + y)) / (arctg⁴(x + a) · x⁵)",
                13 => "Задание №13: R = a/(x - a) + (bˣ + cos³x) / (log³a + 4.5)",
                14 => "Задание №14: R = (sin(x² + 4) + 4.3) / sin³(x⁴)",
                15 => "Задание №15: N = (m² + 2.8m + 0.355) / (cos²y + 3.6)",
                16 => "Задание №16: P = (sin³x + ln(2y + 3x)) / (tᵉ + √x)",
                17 => "Задание №17: T = (√(x + b - a) + ln(y)) / arctg(b + a)",
                18 => "Задание №18: S = (4.351y³ + 2t·ln(t)) / √(cos²y + 4.351)",
                19 => "Задание №19: D = (K⁻ᵃʳˣ - a√6 - cos(3ab)) / sin²(a·arcsin(x) + ln(y))",
                20 => "Задание №20: U = (tgʸ + sin⁵x·√(b - c)) / √(a - b + c)",
                21 => "Задание №21: N = ⁵√(z + √(z·x))/(e^x + a^5arctgx)",
                22 => "Задание №22: F = cos(x² + 2) + (3.5x² + 1) / cos²y",
                23 => "Задание №23: F = (√|x| + cos³x + z⁴) / (ln(x) - arcsin(bx - a))",
                24 => "Задание №24: f = (cos⁷(bx⁵) - (sin(a²) + cos(x³ + z⁵ - a²))) / (arcsin(a²) + arccos(x⁷ - a²))",
                25 => "Задание №25: J = (ctg³(a³) + arctg²a) / √(yᵗᵍˣ)",
                26 => "Задание №26: U = (ln(x³ + y) - y⁴) / (eʸ + 5.4k³)",
                27 => "Задание №27: P = (a⁵ + arccos(a + x³) - sin⁴(y - c)) / (sin³(x + y) + |x - y|)",
                28 => "Задание №28: G = (tg(x⁴ - 6) - cos³ˣ(z + x³y)) / cos²(x³c²)",
                29 => "Задание №29: R = (cos²y + 2.4d) / (eʸ + ln(sin²x + 6))",
                30 => "Задание №30: K = √((3 + x)⁶ - ln(x)) / (e⁰ + arcsin(6x²))",
                _ => "Неизвестное задание"
            };
            TbTaskDescription.Text = description;
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hint = taskNumber switch
            {
                1 => "Введите через пробел значения переменных: x, a, c",
                2 => "Введите через пробел значения переменных: c, x, t",
                3 => "Введите через пробел значения переменных: y, h",
                4 => "Введите через пробел значения переменных: y, x",
                5 => "Введите через пробел значения переменных: x, z, y, c",
                6 => "Введите через пробел значения переменных: x, b, a, y",
                7 => "Введите через пробел значения переменных: x, y, a",
                8 => "Введите через пробел значения переменных: a, y, c, x",
                9 => "Введите через пробел значения переменных: y, x, d",
                10 => "Введите через пробел значения переменных: x, y",
                11 => "Введите через пробел значения переменных: y, x",
                12 => "Введите через пробел значения переменных: y, x, a",
                13 => "Введите через пробел значения переменных: a, x, b",
                14 => "Введите значение переменной: x",
                15 => "Введите через пробел значения переменных: m, y",
                16 => "Введите через пробел значения переменных: x, y, t, e",
                17 => "Введите через пробел значения переменных: x, b, a, y",
                18 => "Введите через пробел значения переменных: y, t",
                19 => "Введите через пробел значения переменных: K, a, r, x, b, y",
                20 => "Введите через пробел значения переменных: y, x, b, c, a",
                21 => "Введите через пробел значения переменных: z, x, a",
                22 => "Введите через пробел значения переменных: x, y",
                23 => "Введите через пробел значения переменных: x, z, b, a",
                24 => "Введите через пробел значения переменных: b, x, a, z",
                25 => "Введите через пробел значения переменных: a, y, x",
                26 => "Введите через пробел значения переменных: x, y, k",
                27 => "Введите через пробел значения переменных: a, x, y, c",
                28 => "Введите через пробел значения переменных: x, z, y, c",
                29 => "Введите через пробел значения переменных: y, x, d",
                30 => "Введите значение переменной: x",
                _ => "Введите необходимые переменные через пробел"
            };
            TbInputHint.Text = hint;
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            InputTextBox.Visibility = Visibility.Visible;
            InputGrid.Visibility = Visibility.Visible;
            Storyboard showInput = (Storyboard)FindResource("ShowInputAnimation");
            showInput.Begin(InputGrid);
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser3());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = string.Empty;
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = string.Empty;
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double a = double.Parse(inputs[1]);
                double c = double.Parse(inputs[2]);

                var calculator = new TW3Calculator1(x, a, c);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double c = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double t = double.Parse(inputs[2]);

                var calculator = new TW3Calculator2(c, x, t);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double h = double.Parse(inputs[1]);

                var calculator = new TW3Calculator3(h, y);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);

                var calculator = new TW3Calculator4(x, y);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double z = double.Parse(inputs[1]);
                double y = double.Parse(inputs[2]);
                double c = double.Parse(inputs[3]);

                var calculator = new TW3Calculator5(x, c, y, z);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double b = double.Parse(inputs[1]);
                double a = double.Parse(inputs[2]);
                double y = double.Parse(inputs[3]);

                var calculator = new TW3Calculator6(y, x, a, b);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);
                double a = double.Parse(inputs[2]);

                var calculator = new TW3Calculator7(x, y, a);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double a = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);
                double c = double.Parse(inputs[2]);
                double x = double.Parse(inputs[3]);

                var calculator = new TW3Calculator8(y, c, a, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double d = double.Parse(inputs[2]);

                var calculator = new TW3Calculator9(y, d, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);

                var calculator = new TW3Calculator10(x, y);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);

                var calculator = new TW3Calculator11(y, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double a = double.Parse(inputs[2]);

                var calculator = new TW3Calculator12(x, y, a);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double a = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double b = double.Parse(inputs[2]);

                var calculator = new TW3Calculator13(a, b, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 1) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);

                var calculator = new TW3Calculator14(x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double m = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);

                var calculator = new TW3Calculator15(y, m);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);
                double t = double.Parse(inputs[2]);
                double e = double.Parse(inputs[3]);

                var calculator = new TW3Calculator16(y, t, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double b = double.Parse(inputs[1]);
                double a = double.Parse(inputs[2]);
                double y = double.Parse(inputs[3]);

                var calculator = new TW3Calculator17(y, x, a, b);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double t = double.Parse(inputs[1]);

                var calculator = new TW3Calculator18(y, t);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 6) throw new ArgumentException("Неверное количество параметров");

                double K = double.Parse(inputs[0]);
                double a = double.Parse(inputs[1]);
                double r = double.Parse(inputs[2]);
                double x = double.Parse(inputs[3]);
                double b = double.Parse(inputs[4]);
                double y = double.Parse(inputs[5]);

                var calculator = new TW3Calculator19(y, a, b, r, x, K);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 5) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double b = double.Parse(inputs[2]);
                double c = double.Parse(inputs[3]);
                double a = double.Parse(inputs[4]);

                var calculator = new TW3Calculator20(y, x, a, b, c);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double z = double.Parse(inputs[0]);
                double a = double.Parse(inputs[1]);
                double x = double.Parse(inputs[2]);

                var calculator = new TW3Calculator21(z, a, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 2) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);

                var calculator = new TW3Calculator22(y, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double z = double.Parse(inputs[1]);
                double b = double.Parse(inputs[2]);
                double a = double.Parse(inputs[3]);

                var calculator = new TW3Calculator23(x, z, a, b);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double b = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double a = double.Parse(inputs[2]);
                double z = double.Parse(inputs[3]);

                var calculator = new TW3Calculator24(a, b, x, z);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double a = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);
                double x = double.Parse(inputs[2]);

                var calculator = new TW3Calculator25(a, y, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double y = double.Parse(inputs[1]);
                double k = double.Parse(inputs[2]);

                var calculator = new TW3Calculator26(x, y, k);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double a = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double y = double.Parse(inputs[2]);
                double c = double.Parse(inputs[3]);

                var calculator = new TW3Calculator27(y, a, x, c);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 4) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);
                double z = double.Parse(inputs[1]);
                double y = double.Parse(inputs[2]);
                double c = double.Parse(inputs[3]);

                var calculator = new TW3Calculator28(z, x, c, y);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                if (inputs.Length != 3) throw new ArgumentException("Неверное количество параметров");

                double y = double.Parse(inputs[0]);
                double x = double.Parse(inputs[1]);
                double d = double.Parse(inputs[2]);

                var calculator = new TW3Calculator29(y, d, x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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
                var inputs = InputTextBox.Text.Split(' ');
                if (inputs.Length != 1) throw new ArgumentException("Неверное количество параметров");

                double x = double.Parse(inputs[0]);

                var calculator = new TW3Calculator30(x);
                double result = calculator.Calculate();
                TbGetAnswer1.Text = $"Результат: {result:F6}";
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