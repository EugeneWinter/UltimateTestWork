using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW4Classes;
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
    public partial class TaskPage4 : Page
    {
        private int _currentTaskNumber;

        public TaskPage4(int taskNumber)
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
                1 => "Задание №1:\nФункция y = F(x): y= e^2x + 9,7^c\nc = a^2 + √b * x\na = lgx\nЗначения параметров: x = 3.5; b = 0.4",
                2 => "Задание №2:\nФункция y = F(x): y = xa^3 + b^2\na = ln|x|\nb = e^2x + ax\nЗначения параметров: x = 1.3; k = 4",
                3 => "Задание №3:\nФункция y = F(x): y = a^3 / b^2\na = e^√|x|\nb = (sin p^2 + x^3)\nЗначения параметров: x = 2.1; p = 1",
                4 => "Задание №4:\nФункция y = F(x): y = 5√|a - bx|\na = lgx\nb = √x^2 + t^2\nЗначения параметров: x = 2.7; t = -6",
                5 => "Задание №5:\nФункция y = F(x): y = tg^3 x^2 + kt\nx = pt^2 + √k\nk = √pt\nЗначения параметров: t = 4.1; p = 3",
                6 => "Задание №6:\nФункция y = F(x): y = sin^2 * (a + tg^3*b)\na = √|x|\nb = x^4 + m^2\nЗначения параметров: m = 2; x = 1.1",
                7 => "Задание №7:\nФункция y = F(x): y = lg^3 a + cos^5 * x\na = c^4 + k^3\nc = √|x|\nЗначения параметров: k = 8.2; x = 5",
                8 => "Задание №8:\nФункция y = F(x): y = 7 * e^√|x| + cos^4 * x\nx = a + (b + c)^3\nЗначения параметров: a = sin b",
                9 => "Задание №9:\nФункция y = F(x): y = 3√x^2 + c\nx = e^mk\nc = cos^2 * m + k^2\nЗначения параметров: k = 1, m = 1.8",
                10 => "Задание №10:\nФункция y = F(x): y = e^x + 5.8^c\nc = a^2 + √b\na = b^3 + ln|b|\nЗначения параметров: x = 2.8; b = 1.3",
                11 => "Задание №11:\nФункция y = F(x): y = c^2 + √|a|\nc = lg|b|\na = (b + x)^3\nЗначения параметров: b = 7; x = 2",
                12 => "Задание №12:\nФункция y = F(x): y = arctg^2|x|\nx = t^3 + b^2\nt = b^3 + e^√q\nЗначения параметров: q = 2; b = 1.8",
                13 => "Задание №13:\nФункция y = F(x): y = az^7 + sin^2 * w\nz = cos^2 * a + w^2\nw = x^√|a + x|\nЗначения параметров: x = 1.9; a = -0.9",
                14 => "Задание №14:\nФункция y = F(x): y = sin^3x + |a|\na = √b + t\nЗначения параметров: t = b^2 + k^3",
                15 => "Задание №15:\nФункция y = F(x): y = cos^3x + |a|\nx = e^b\nb = |a| + √a + p^2\nЗначения параметров: a = 5.5; p = 4",
                16 => "Задание №16:\nФункция y = F(x): cos^2 * b + b * cos^2 * a^2\na = 3√|b + c|\nb = x + c^2\nЗначения параметров: x = 8.52; c = 9",
                17 => "Задание №17:\nФункция y = F(x): y = cos^3 * (a + b^3)\na = tx + |√b|\nb = lg^2|x|\nЗначения параметров: x = 0.9; t = 2",
                18 => "Задание №18:\nФункция y = F(x): y = a^3 / cos c\nc = lg a + b^2\na = √|x| + e^√b\nЗначения параметров: x = -8; b = 9.5",
                19 => "Задание №19:\nФункция y = F(x): y = xp^2 + t^5\np = x^2 - √|x|\nt = x^2 + a^2\nЗначения параметров: x = 4; a = 3.7",
                20 => "Задание №20:\nФункция y = F(x): y = sin^3 * ax + √b cosx^2\na = lb|x|\nb = x^4 + lgp^3\nЗначения параметров: x = 1.4; p = 1.6",
                21 => "Задание №21:\nФункция y = F(x): y = ln a / lgb^3\na = sin(x^2 + b^2)\nx = n^b + b^2\nЗначения параметров: n=8.1; b = 1.6",
                22 => "Задание №22:\nФункция y = F(x): y = lg^4 * |x + t|\nx = p^2 + t\nt = sin * m^3\nЗначения параметров: m = 5.7; p = 4",
                23 => "Задание №23:\nФункция y = F(x): y = ln^a+b + a^2 / a+t\na == lg |tx + b^2|\nt = xb^2 + √x\nЗначения параметров: b = 0.3; x = 5.2",
                24 => "Задание №24:\nФункция y = F(x): y = cos x^5 - b sin^2 x\nx = a^3 + √t+b\na = t^2 * b\nЗначения параметров: t = 6.2; b = 1.8",
                25 => "Задание №25:\nФункция y = F(x): y = x^3 / t^2\nx = e^√p+a\nt = p^3 + a^3\nЗначения параметров: a = 2; p = 2.6",
                26 => "Задание №26:\nФункция y = F(x): y = x^2 + 3√|x|\nx = cos^2b + sin^2 a\na = √b + t^2\nЗначения параметров: b = 8.1; t = 2",
                27 => "Задание №27:\nФункция y = F(x): y = tg4x + sin x^2\nx = ln|ct| + a^2\nc = t^2 + √a\nЗначения параметров: t = -3; a = 76",
                28 => "Задание №28:\nФункция y = F(x): y = cos^4(a^3 + b)\na = b + t^2 * e^t\nt = k^2 + √b\nЗначения параметров: b = 2.19; k = 1.7",
                29 => "Задание №29:\nФункция y = F(x): y = lg^3|p| + x\np = x(a + b^3)\nx = e^2a + √b\nЗначения параметров: a = 6; b = 4.3",
                30 => "Задание №30:\nФункция y = F(x): y = ln^5 * |x + a^2|\nx = t^2 * √|a + b|\na = t + b^3\nЗначения параметров: t = 3; b = 4.2",
                _ => "Неизвестное задание"
            };
            TbTaskDescription.Text = description;
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            InputTextBox.Visibility = Visibility.Collapsed;
            InputGrid.Visibility = Visibility.Collapsed;
            TbInputHint.Visibility = Visibility.Collapsed;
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser4());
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
                double x = 3.5;
                double b = 0.4;

                var calculator = new TW4Calculator1(x, b);
                double a = calculator.CalculateA();
                double c = calculator.CalculateC();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nc = {c:F6}\ny = {y:F6}";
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
                double x = 1.3;
                double k = 4;

                var calculator = new TW4Calculator2(x, k);
                double a = calculator.CalculateA();
                double b = calculator.CalculateB();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nb = {b:F6}\ny = {y:F6}";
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
                double x = 2.1;
                double p = 1;

                var calculator = new TW4Calculator3(x, p);
                double a = calculator.CalculateA();
                double b = calculator.CalculateB();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nb = {b:F6}\ny = {y:F6}";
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
                double x = 2.7;
                double t = -6;

                var calculator = new TW4Classes4(x, t);
                double a = calculator.CalculateA();
                double b = calculator.CalculateB();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nb = {b:F6}\ny = {y:F6}";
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
                double t = 4.1;
                double p = 3;

                var calculator = new TW4Calculator5(t, p);
                double k = calculator.CalculateK();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"k = {k:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double m = 2;
                double x = 1.1;

                var calculator = new TW4Calculator6(m, x);
                double a = calculator.CalculateA();
                double b = calculator.CalculateB();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nb = {b:F6}\ny = {y:F6}";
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
                double x = 5;
                double k = 8.2;

                var calculator = new TW4Calculator7(x, k);
                double c = calculator.CalculateC();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"c = {c:F6}\na = {a:F6}\ny = {y:F6}";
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
                double b = 0;
                double c = 0;

                var calculator = new TW4Calculator8(b, c);
                double a = calculator.CalculateA();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double k = 1;
                double m = 1.8;

                var calculator = new TW4Calculator9(k, m);
                double x = calculator.CalculateX();
                double c = calculator.CalculateC();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"x = {x:F6}\nc = {c:F6}\ny = {y:F6}";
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
                double x = 2.8;
                double b = 1.3;

                var calculator = new TW4Calculator10(x, b);
                double a = calculator.CalculateA();
                double c = calculator.CalculateC();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nc = {c:F6}\ny = {y:F6}";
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
                double x = 2;
                double b = 7;

                var calculator = new TW4Calculator11(x, b);
                double a = calculator.CalculateA();
                double c = calculator.CalculateC();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nc = {c:F6}\ny = {y:F6}";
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
                double q = 2;
                double b = 1.8;

                var calculator = new TW4Calculator12(q, b);
                double t = calculator.CalculateT();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double x = 1.9;
                double a = -0.9;

                var calculator = new TW4Calculator13(x, a);
                double w = calculator.CalculateW();
                double z = calculator.CalculateZ();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"w = {w:F6}\nz = {z:F6}\ny = {y:F6}";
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
                double b = 0; // Значение не указано
                double k = 0; // Значение не указано

                var calculator = new TW4Calculator14(b, k);
                double t = calculator.CalculateT();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\na = {a:F6}\ny = {y:F6}";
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
                double a = 5.5;
                double p = 4;

                var calculator = new TW4Calculator15(a, p);
                double b = calculator.CalculateB();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"b = {b:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double x = 8.52;
                double c = 9;

                var calculator = new TW4Calculator16(x, c);
                double b = calculator.CalculateB();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"b = {b:F6}\na = {a:F6}\ny = {y:F6}";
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
                double x = 0.9;
                double t = 2;

                var calculator = new TW4Calculator17(x, t);
                double b = calculator.CalculateB();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"b = {b:F6}\na = {a:F6}\ny = {y:F6}";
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
                double x = -8;
                double b = 9.5;

                var calculator = new TW4Calculator18(x, b);
                double a = calculator.CalculateA();
                double c = calculator.CalculateC();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nc = {c:F6}\ny = {y:F6}";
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
                double x = 4;
                double a = 3.7;

                var calculator = new TW4Calculator19(x, a);
                double t = calculator.CalculateT();
                double p = calculator.CalculateP();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\np = {p:F6}\ny = {y:F6}";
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
                double x = 1.4;
                double p = 1.6;

                var calculator = new TW4Calculator20(x, p);
                double b = calculator.CalculateB();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"b = {b:F6}\na = {a:F6}\ny = {y:F6}";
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
                double n = 8.1;
                double b = 1.6;

                var calculator = new TW4Calculator21(n, b);
                double x = calculator.CalculateX();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"x = {x:F6}\na = {a:F6}\ny = {y:F6}";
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
                double m = 5.7;
                double p = 4;

                var calculator = new TW4Calculator22(m, p);
                double t = calculator.CalculateT();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double b = 0.3;
                double x = 5.2;

                var calculator = new TW4Calculator23(b, x);
                double t = calculator.CalculateT();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\na = {a:F6}\ny = {y:F6}";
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
                double t = 6.2;
                double b = 1.8;

                var calculator = new TW4Calculator24(t, b);
                double a = calculator.CalculateA();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double a = 2;
                double p = 2.6;

                var calculator = new TW4Calculator25(a, p);
                double t = calculator.CalculateT();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double b = 8.1;
                double t = 2;

                var calculator = new TW4Calculator26(b, t);
                double a = calculator.CalculateA();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double t = -3;
                double a = 76;

                var calculator = new TW4Calculator27(t, a);
                double c = calculator.CalculateC();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"c = {c:F6}\nx = {x:F6}\ny = {y:F6}";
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
                double b = 2.19;
                double k = 1.7;

                var calculator = new TW4Calculator28(b, k);
                double t = calculator.CalculateT();
                double a = calculator.CalculateA();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"t = {t:F6}\na = {a:F6}\ny = {y:F6}";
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
                double a = 6;
                double b = 4.3;

                var calculator = new TW4Calculator29(a, b);
                double x = calculator.CalculateX();
                double p = calculator.CalculateP();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"x = {x:F6}\np = {p:F6}\ny = {y:F6}";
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
                double t = 3;
                double b = 4.2;

                var calculator = new TW4Calculator30(t, b);
                double a = calculator.CalculateA();
                double x = calculator.CalculateX();
                double y = calculator.CalculateY();

                TbGetAnswer1.Text = $"a = {a:F6}\nx = {x:F6}\ny = {y:F6}";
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