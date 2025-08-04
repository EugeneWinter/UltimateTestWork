using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using TerminalSolution.Classes.TW17Classes;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork17
{
    public partial class TaskPage17 : Page
    {
        private int _currentTaskNumber;

        public TaskPage17(int taskNumber)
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
            UpdateTaskImage(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            TbTaskDescription.Text = $"Задание №{taskNumber}";
        }

        private void UpdateTaskImage(int taskNumber)
        {
            try
            {
                string imagePath = Path.Combine("Images", $"{taskNumber}.jpg");

                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath, UriKind.Relative);
                    bitmap.EndInit();

                    TaskImage.Source = bitmap;
                    TaskImage.Visibility = Visibility.Visible;
                }
                else
                {
                    TaskImage.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception)
            {
                TaskImage.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            InputTextBox1.Visibility = Visibility.Collapsed;
            DualInputPanel.Visibility = Visibility.Collapsed;
            TripleInputPanel.Visibility = Visibility.Collapsed;
            InputGrid.Visibility = Visibility.Collapsed;
            TbInputHint.Visibility = Visibility.Collapsed;

            switch (taskNumber)
            {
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
                case 29:
                case 30:
                case 31:
                case 32:
                case 33:
                case 34:
                case 35:
                case 36:
                case 37:
                case 38:
                case 39:
                case 40:
                case 41:
                case 42:
                case 43:
                case 44:
                case 45:
                case 46:
                case 47:
                case 48:
                case 49:
                case 50:
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                case 58:
                case 59:
                case 60:
                case 61:
                case 62:
                case 63:
                case 64:
                case 65:
                case 66:
                case 67:
                case 68:
                case 69:
                case 70:
                case 71:
                case 72:
                case 73:
                case 74:
                case 75:
                case 76:
                case 77:
                case 78:
                    InputTextBox1.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;

                    if (taskNumber >= 1 && taskNumber <= 10)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел:";
                    }
                    else if (taskNumber >= 11 && taskNumber <= 28)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber == 29 || taskNumber == 30 || taskNumber == 31 || taskNumber == 32 || taskNumber == 34 || taskNumber == 35)
                    {
                        TbInputHint.Text = "Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber == 33 || taskNumber == 36 || taskNumber == 37 || taskNumber == 38)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел:";
                    }
                    else if (taskNumber >= 39 && taskNumber <= 52)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber == 47)
                    {
                        TbInputHint.Text = "Введите символ (b или c), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber == 48)
                    {
                        TbInputHint.Text = "Введите символ (a или c), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber >= 53 && taskNumber <= 58)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    else if (taskNumber >= 59 && taskNumber <= 66)
                    {
                        TbInputHint.Text = "Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел:";
                    }
                    else if (taskNumber >= 67 && taskNumber <= 71)
                    {
                        TbInputHint.Text = "Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел:";
                    }
                    else if (taskNumber >= 72 && taskNumber <= 78)
                    {
                        TbInputHint.Text = "Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел:";
                    }
                    break;

                default:
                    InputGrid.Visibility = Visibility.Collapsed;
                    break;
            }

            Storyboard animation = (InputGrid.Visibility == Visibility.Visible)
                ? (Storyboard)FindResource("ShowInputAnimation")
                : (Storyboard)FindResource("HideInputAnimation");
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser17());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 78) % 78 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 78 + 1;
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
                case 31: ProcessTask31(); break;
                case 32: ProcessTask32(); break;
                case 33: ProcessTask33(); break;
                case 34: ProcessTask34(); break;
                case 35: ProcessTask35(); break;
                case 36: ProcessTask36(); break;
                case 37: ProcessTask37(); break;
                case 38: ProcessTask38(); break;
                case 39: ProcessTask39(); break;
                case 40: ProcessTask40(); break;
                case 41: ProcessTask41(); break;
                case 42: ProcessTask42(); break;
                case 43: ProcessTask43(); break;
                case 44: ProcessTask44(); break;
                case 45: ProcessTask45(); break;
                case 46: ProcessTask46(); break;
                case 47: ProcessTask47(); break;
                case 48: ProcessTask48(); break;
                case 49: ProcessTask49(); break;
                case 50: ProcessTask50(); break;
                case 51: ProcessTask51(); break;
                case 52: ProcessTask52(); break;
                case 53: ProcessTask53(); break;
                case 54: ProcessTask54(); break;
                case 55: ProcessTask55(); break;
                case 56: ProcessTask56(); break;
                case 57: ProcessTask57(); break;
                case 58: ProcessTask58(); break;
                case 59: ProcessTask59(); break;
                case 60: ProcessTask60(); break;
                case 61: ProcessTask61(); break;
                case 62: ProcessTask62(); break;
                case 63: ProcessTask63(); break;
                case 64: ProcessTask64(); break;
                case 65: ProcessTask65(); break;
                case 66: ProcessTask66(); break;
                case 67: ProcessTask67(); break;
                case 68: ProcessTask68(); break;
                case 69: ProcessTask69(); break;
                case 70: ProcessTask70(); break;
                case 71: ProcessTask71(); break;
                case 72: ProcessTask72(); break;
                case 73: ProcessTask73(); break;
                case 74: ProcessTask74(); break;
                case 75: ProcessTask75(); break;
                case 76: ProcessTask76(); break;
                case 77: ProcessTask77(); break;
                case 78: ProcessTask78(); break;
                default:
                    MessageBox.Show($"Задания №{_currentTaskNumber} не существует", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    break;
            }
        }

        private void ProcessTask1()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator1();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator2();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator3();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator4();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator5();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator6();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator7();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator8();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator9();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ, количество шагов и начальное состояние через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator10();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator11();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator12();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator13();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator14();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator15();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator16();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator17();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator18();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator19();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator20();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator21();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator22.TW17Calculator1();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator23();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator24();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator25();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator26();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator27();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator28();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator29();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator30();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask31()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator31();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask32()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator32();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask33()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator33();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask34()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator34();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask35()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b, c или d), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator35();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask36()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator36();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask37()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator37();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask38()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator38();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask39()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator39();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask40()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator40();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask41()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator41();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask42()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator42();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask43()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator43();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask44()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator44();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask45()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator45();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask46()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator46();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask47()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator47();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask48()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator48();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask49()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator49();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask50()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator50();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask51()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator51();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask52()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator52();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask53()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator53();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask54()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator54();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask55()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator55();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask56()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator56();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask57()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator57();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask58()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator58();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask59()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator59();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask60()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator60();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask61()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator61();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask62()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator62();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask63()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator63();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask64()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator64();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask65()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator65();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask66()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator66();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask67()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator67();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask68()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator68();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask69()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator69();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask70()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator70();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask71()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a, b или c), количество шагов и начальное состояние (0, 1 или 2) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator71();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask72()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator72();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask73()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator73();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask74()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator74();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask75()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator75();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask76()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator76();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask77()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator77();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask78()
        {
            try
            {
                var input = InputTextBox1.Text.Split(' ');
                if (input.Length != 3)
                {
                    MessageBox.Show("Введите символ (a или b), количество шагов и начальное состояние (0 или 1) через пробел");
                    return;
                }

                char symbol = input[0][0];
                int steps = int.Parse(input[1]);
                string initialState = input[2];

                var calculator = new TW17Calculator78();
                string result = calculator.Calculate(symbol, steps, initialState);
                TbGetAnswer1.Text = $"Результат: {result}";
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