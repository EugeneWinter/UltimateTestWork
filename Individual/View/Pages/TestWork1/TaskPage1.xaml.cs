using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes;
using WpfSolution.Core;
using TerminalSolution.Classes.TW1Classes;
using System.Linq;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.Tetris;
using WpfSolution.View.Pages.TestWork17;

namespace WpfSolution.View.Pages.TestWork1
{
    public partial class TaskPage1 : Page
    {
        private int _currentTaskNumber;

        public TaskPage1(int taskNumber)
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
                1 => "Задание №1: R = 3t^2 + 3l^5 + 4.9",
                2 => "Задание №2: K = ln(p^2 + y^3) + e^p",
                3 => "Задание №3: G = n(y + 3.5) + √y",
                4 => "Задание №4: D = 9.8a^2 + 5.52cos t^5",
                5 => "Задание №5: L = 1.51 cos x^2 + 2x^3",
                6 => "Задание №6: M = cos 2y + 3.6e^x",
                7 => "Задание №7: N = m^2 + 2.8|m| + 0.55",
                8 => "Задание №8: T = √|6y^2 - 0.1y + 4|",
                9 => "Задание №9: V = ln(y + 0.95) + sin x^4",
                10 => "Задание №10: U = e^y + 7б.355k^2 + sin^2 x",
                11 => "Задание №11: S = 9.756y^7 + 2tg x",
                12 => "Задание №12: K =  7t^2 + 3sin x^3 + 9.2",
                13 => "Задание №13: E = √|3y^2 + 0.5y + 4|",
                14 => "Задание №14: R = |√sin^2 y + 6.835 + e^x|",
                15 => "Задание №15: H = sin y^2 - 2.8y + √|y|",
                16 => "Задание №16: S = √cos 4y^2 + 7.151",
                17 => "Задание №17: N = 3y^2 + √y + a",
                18 => "Задание №18: Z = 3y^2 + √y^3 + 1",
                19 => "Задание №19: P = n√y^3 + 1.09g",
                20 => "Задание №20: U = e^k+y + tgx√y",
                21 => "Задание №21: P = e^y+5.5 + 9.1h^3",
                22 => "Задание №22: T = sin(2u)ln(2y^2 + √x)",
                23 => "Задание №23: G = e^2y + sin(f)",
                24 => "Задание №24: F = 2sin(0.214y^5 + 1)",
                25 => "Задание №25: G = e^2y + sin(f^2)",
                26 => "Задание №26: Z = sin(p^2 + 0.4)^3",
                27 => "Задание №27: W = 1.03v + e^2y + tg|x|",
                28 => "Задание №28: T = e^y+h + √|6.4y|",
                29 => "Задание №29: N = 3y^2 + √|y + 1|",
                30 => "Задание №30: W = e^y+r + 7.2 sinr",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hintText = "";
            hintText = taskNumber switch
            {
                1 => "Введите 2 вещественных числа (t и l) через пробел:",
                2 => "Введите 2 вещественных числа (p и y) через пробел:",
                3 => "Введите 2 вещественных числа (n и y) через пробел:",
                4 => "Введите 2 вещественных числа (a и t) через пробел:",
                5 => "Введите 1 вещественное число (x):",
                6 => "Введите 2 вещественных числа (y и x) через пробел:",
                7 => "Введите 1 вещественное число (m):",
                8 => "Введите 1 вещественное число (y):",
                9 => "Введите 2 вещественных числа (y и x) через пробел:",
                10 => "Введите 3 вещественных числа (y, k и x) через пробел:",
                11 => "Введите 2 вещественных числа (y и x) через пробел:",
                12 => "Введите 2 вещественных числа (t и x) через пробел:",
                13 => "Введите 1 вещественное число (y):",
                14 => "Введите 2 вещественных числа (y и x) через пробел:",
                15 => "Введите 1 вещественное число (y):",
                16 => "Введите 1 вещественное число (y):",
                17 => "Введите 1 вещественное число (y):",
                18 => "Введите 1 вещественное число (y):",
                19 => "Введите 3 вещественных числа (y, g и n) через пробел:",
                20 => "Введите 3 вещественных числа (y, k и x) через пробел:",
                21 => "Введите 2 вещественных числа (y и h) через пробел:",
                22 => "Введите 3 вещественных числа (y, u и x) через пробел:",
                23 => "Введите 2 вещественных числа (y и f) через пробел:",
                24 => "Введите 1 вещественное число (y):",
                25 => "Введите 2 вещественных числа (y и f) через пробел:",
                26 => "Введите 1 вещественное число (p):",
                27 => "Введите 3 вещественных числа (y, v и x) через пробел:",
                28 => "Введите 2 вещественных числа (y и h) через пробел:",
                29 => "Введите 1 вещественное число (y):",
                30 => "Введите 2 вещественных числа (y и r) через пробел:",
                _ => "Введите необходимые данные:",
            };
            TbInputHint.Text = hintText;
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

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            SingleAnswerPanel.Visibility = Visibility.Visible;
            Storyboard showPanel = (Storyboard)FindResource("ShowAnswerPanel1");
            showPanel.Begin(SingleAnswerPanel);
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser1());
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
                var calculator = new TW1Calculator1();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator2();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator3();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator4();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator5();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator6();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator7();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator8();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator9();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator10();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator11();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator12();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator13();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator14();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator15();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator16();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator17();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator18();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator19();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator20();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator21();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator22();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator23();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator24();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator25();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator26();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator27();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator28();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator29();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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
                var calculator = new TW1Calculator30();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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