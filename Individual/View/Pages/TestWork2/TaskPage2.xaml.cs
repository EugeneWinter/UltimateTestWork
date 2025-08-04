using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW2Classes;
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
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork2
{
    public partial class TaskPage2 : Page
    {
        private int _currentTaskNumber;

        public TaskPage2(int taskNumber)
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
                1 => "Задание №1: G = (e^2y + sin f ) / ln(3,8y + f)",
                2 => "Задание №2: F = (ln d + (3,5d^2 + 1)) / (cos 2y)",
                3 => "Задание №3: U = (ln(k - y) + y^4) / e^y + 2,355k^2",
                4 => "Задание №4: G = (9,33w^3 + √w) / ln(y + 3,5) + √y",
                5 => "Задание №5: D = (7,8a^2 + 3,52t) / ln y + 2i^3",
                6 => "Задание №6: L = (0,81 cos i) / ln y + 2i^3",
                7 => "Задание №7: N = (m^2 + 2,8m + 0,355) / cos 2y + 3,6",
                8 => "Задание №8: T = (2,37 sin(t + 1)) / √4y^2 - 0,1y + 5",
                9 => "Задание №9: V = ((y + 2w)^3) / ln(y + 0,75)",
                10 => "Задание №10: Z = ((y + 2w)^3) / √y + 4,831",
                11 => "Задание №11: D = y^2 + (0,5n + 4,8) / sin y",
                12 => "Задание №12: R = (sin(2t + 1)^2 + 0,3) / ln(t + y)",
                13 => "Задание №13: A = (sin(2y + h) + h^2) / e^h + y",
                14 => "Задание №14: P = (e ^y+2,5 + 7,1h^3) / ln √y + 0,04h",
                15 => "Задание №15: F = (2 sin(0,354y + 1)) / ln(y + 2j)",
                16 => "Задание №16: W = (4t^3 + ln r) / e^y+r + 7,2 sin r",
                17 => "Задание №17: H = (y^2 - 0,8y + √y) / 23,1n^2 + cos n",
                18 => "Задание №18: R = (√sin^2 y + 6,835) / ln(y + k) + 3y^2",
                19 => "Задание №19: E = (ln(0,7y + 2q)) / √3y^2 + 0,5y + 4",
                20 => "Задание №20: K = (2t^2 + 3l + 7,2) / ln y + e^2l",
                21 => "Задание №21: Q = (√k + 2,6p sin k) / x - d^3",
                22 => "Задание №22: S = (4,351y^3 + 2t ln t) / √cos 2y + 4,351",
                23 => "Задание №23: R = (sin^2 y + 0,3d) / e^y + ln d",
                24 => "Задание №24: U = (ln (2k + 4,3)) / e^k+y + √y",
                25 => "Задание №25: L = cos^2 c + (3t^2 + 4) / √c + t",
                26 => "Задание №26: T = (sin 2u) / ln(2y + u)",
                27 => "Задание №27: Z = (sin(p + 0,4)^2) / y^2 + 7,325p",
                28 => "Задание №28: W = (0,004v + e^2y) / e^y/2",
                29 => "Задание №29: T = (0,355h^2 - 4,355) / e^y+h +√2,7y",
                30 => "Задание №30: N = (3y^2 + √y+1) / ln(p + y) + e^p",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hintText = taskNumber switch
            {
                1 => "Введите 2 вещественных числа (y и f) через пробел",
                2 => "Введите 2 вещественных числа (d и y) через пробел",
                3 => "Введите 2 вещественных числа (k и y) через пробел",
                4 => "Введите 2 вещественных числа (w и y) через пробел",
                5 => "Введите 3 вещественных числа (a, t и y) через пробел",
                6 => "Введите 2 вещественных числа (i и y) через пробел",
                7 => "Введите 2 вещественных числа (m и y) через пробел",
                8 => "Введите 2 вещественных числа (t и y) через пробел",
                9 => "Введите 2 вещественных числа (y и w) через пробел",
                10 => "Введите 2 вещественных числа (y и w) через пробел",
                11 => "Введите 2 вещественных числа (y и n) через пробел",
                12 => "Введите 2 вещественных числа (t и y) через пробел",
                13 => "Введите 2 вещественных числа (y и h) через пробел",
                14 => "Введите 2 вещественных числа (y и h) через пробел",
                15 => "Введите 2 вещественных числа (y и j) через пробел",
                16 => "Введите 3 вещественных числа (t, r и y) через пробел",
                17 => "Введите 2 вещественных числа (y и n) через пробел",
                18 => "Введите 2 вещественных числа (y и k) через пробел",
                19 => "Введите 2 вещественных числа (y и q) через пробел",
                20 => "Введите 3 вещественных числа (t, l и y) через пробел",
                21 => "Введите 4 вещественных числа (k, p, x и d) через пробел",
                22 => "Введите 2 вещественных числа (y и t) через пробел",
                23 => "Введите 2 вещественных числа (y и d) через пробел",
                24 => "Введите 2 вещественных числа (k и y) через пробел",
                25 => "Введите 2 вещественных числа (c и t) через пробел",
                26 => "Введите 2 вещественных числа (u и y) через пробел",
                27 => "Введите 2 вещественных числа (p и y) через пробел",
                28 => "Введите 2 вещественных числа (v и y) через пробел",
                29 => "Введите 2 вещественных числа (h и y) через пробел",
                30 => "Введите 2 вещественных числа (y и p) через пробел",
                _ => "Введите необходимые данные",
            };
            TbInputHint.Text = hintText;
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser2());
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
                var calculator = new TW2Calculator1();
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
                var calculator = new TW2Calculator2();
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
                var calculator = new TW2Calculator3();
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
                var calculator = new TW2Calculator4();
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
                var calculator = new TW2Calculator5();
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
                var calculator = new TW2Calculator6();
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
                var calculator = new TW2Calculator7();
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
                var calculator = new TW2Calculator8();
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
                var calculator = new TW2Calculator9();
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
                var calculator = new TW2Calculator10();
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
                var calculator = new TW2Calculator11();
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
                var calculator = new TW2Calculator12();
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
                var calculator = new TW2Calculator13();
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
                var calculator = new TW2Calculator14();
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
                var calculator = new TW2Calculator15();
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
                var calculator = new TW2Calculator16();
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
                var calculator = new TW2Calculator17();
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
                var calculator = new TW2Calculator18();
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
                var calculator = new TW2Calculator19();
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
                var calculator = new TW2Calculator20();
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
                var calculator = new TW2Calculator21();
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
                var calculator = new TW2Calculator22();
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
                var calculator = new TW2Calculator23();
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
                var calculator = new TW2Calculator24();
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
                var calculator = new TW2Calculator25();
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
                var calculator = new TW2Calculator26();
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
                var calculator = new TW2Calculator27();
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
                var calculator = new TW2Calculator28();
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
                var calculator = new TW2Calculator29();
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
                var calculator = new TW2Calculator30();
                var array = calculator.InputArray(InputTextBox.Text);
                var result = calculator.CalculateA(array);
                TbGetAnswer1.Text = $"{result.Original}{result.Modified}";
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