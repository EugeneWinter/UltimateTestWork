using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes;
using WpfSolution.Core;
using TerminalSolution.Classes.TW11Classes;
using System.Linq;
using TerminalSolution.Classes.TW1Classes;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.TestWork17;

namespace WpfSolution.View.Pages.TestWork10
{
    public partial class TaskPage10 : Page
    {
        private int _currentTaskNumber;

        public TaskPage10(int taskNumber)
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
                1 => "Задание №1: Возвести число А в целую степень N.",
                2 => "Задание №2: Вычислить факториал заданного целого числа. Факториал числа N вычисляется по формуле: N! = 1·2·3···N.",
                3 => "Задание №3: Вычислить сумму S квадратов чисел от 1 до N.",
                4 => "Задание №4: Вычислить сумму S квадратов четных и кубов нечетных чисел от 1 до N.",
                5 => "Задание №5: Найти все числа, не кратные пяти и кратные 3, и сумма цифр которых также не кратные пяти и кратна 3.",
                6 => "Задание №6: Найти все числа, кратные пяти, для чисел от 1 до N.",
                7 => "Задание №7: Является ли заданное натуральное число степенью двойки?",
                8 => "Задание №8: Разложить заданное число на простые множители.",
                9 => "Задание №9: Число, равное сумме всех своих делителей, включая единицу, называется совершенным. Найти и напечатать все совершенные числа в интервале от 2 до x.",
                10 => "Задание №10: Найти сумму квадратов чисел от m до n.",
                11 => "Задание №11: Найти сумму квадратов нечетных чисел в интервале, заданном значениями переменных m и n.",
                12 => "Задание №12: Найти произведение целых нечетных чисел, кратных 7 и от -80 до 80.",
                13 => "Задание №13: Найти сумму целых положительных чисел, кратных 9 и от -10 до 10.",
                14 => "Задание №14: Дано натуральное число n в диапазоне от 100 до 800. Определить количество трехзначных натуральных чисел больше n.",
                15 => "Задание №15: Дано натуральное число n. Получить все натуральные числа, меньшие n и взаимно простые с ним (целые числа называются взаимно простыми, если они не имеют никаких общих делителей, кроме ±1).",
                16 => "Задание №16: Даны целые числа p и q. Получить все делители числа q, взаимно простые с p.",
                17 => "Задание №17: Дано натуральное число n. Получить все простые делители этого числа.",
                18 => "Задание №18: Найти 100 первых простых чисел (простое число — это натуральное число, которое имеет ровно два различных натуральных делителя: единицу и самого себя).",
                19 => "Задание №19: Найти произведение квадратов четных чисел в интервале, заданном значениями переменных m и n.",
                20 => "Задание №20: Дано натуральное число n. Вычислить 1·2 + 2·3·4 + … + n(n+1)·…·2n.",
                21 => "Задание №21: Вычислить разность кубов N нечетных натуральных чисел.",
                22 => "Задание №22: Найдите квадрат разности чисел от m до n.",
                23 => "Задание №23: Найти сумму целых отрицательных чисел, кратных 5 и от -20 до 20.",
                24 => "Задание №24: Найти сумму целых положительных чисел, кратных 4 и меньших 100.",
                25 => "Задание №25: Составить программу, вычисляющую разность квадратов всех чисел от 1 до N.",
                26 => "Задание №26:Написать программу вывода всех нечетных чисел от 100 до 200 включительно.",
                27 => "Задание №27: Найти произведение кубов чисел от m до n.",
                28 => "Задание №28: Даны натуральные числа n, m. Получить все меньшие n натуральные числа, квадрат суммы цифр которых равен m.",
                29 => "Задание №29: Найти произведение квадратов нечетных чисел в интервале, заданном значениями переменных m и n.",
                30 => "Задание №30: Найти сумму квадратов четных чисел в интервале, заданном значениями переменных m и n.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hintText = taskNumber switch
            {
                1 => "Введите число A и степень N через пробел (например: 2 3)",
                2 => "Введите целое число N для вычисления факториала",
                3 => "Введите число N для вычисления суммы квадратов",
                4 => "Введите число N для вычисления суммы квадратов четных и кубов нечетных",
                5 => "Введите максимальное число N (по умолчанию до 1000)",
                6 => "Введите число N для поиска чисел, кратных 5",
                7 => "Введите натуральное число N для проверки на степень двойки",
                8 => "Введите натуральное число N для разложения на простые множители",
                9 => "Введите число X для поиска совершенных чисел (от 2 до X)",
                10 => "Введите числа M и N через пробел для суммы квадратов (M < N)",
                11 => "Введите числа M и N через пробел для суммы квадратов нечетных",
                12 => "Не требует ввода (работает с фиксированным диапазоном -80..80)",
                13 => "Не требует ввода (работает с фиксированным диапазоном -10..10)",
                14 => "Введите трехзначное число N (100 ≤ N ≤ 800)",
                15 => "Введите натуральное число N для поиска взаимно простых чисел",
                16 => "Введите числа P и Q через пробел для поиска делителей",
                17 => "Введите натуральное число N для поиска простых делителей",
                18 => "Не требует ввода (находит 100 первых простых чисел)",
                19 => "Введите числа M и N через пробел для произведения квадратов четных",
                20 => "Введите натуральное число N для вычисления суммы ряда",
                21 => "Не требует ввода (вычисляет разность кубов нечетных чисел)",
                22 => "Введите числа M и N через пробел для квадрата разности",
                23 => "Не требует ввода (работает с фиксированным диапазоном -20..20)",
                24 => "Не требует ввода (работает с фиксированным диапазоном до 100)",
                25 => "Введите число N для вычисления разности квадратов",
                26 => "Не требует ввода (выводит нечетные числа 100..200)",
                27 => "Введите числа M и N через пробел для произведения кубов",
                28 => "Введите числа N и M через пробел для поиска чисел",
                29 => "Введите числа M и N через пробел для произведения квадратов нечетных",
                30 => "Введите числа M и N через пробел для суммы квадратов четных",
                _ => "Введите необходимые данные",
            };
            TbInputHint.Text = hintText;
        }

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            int[] tasksWithListOutput = { 1, 3, 4, 5, 6, 8, 9, 14, 15, 16, 17, 18, 26, 28 };

            if (tasksWithListOutput.Contains(taskNumber))
            {
                SingleAnswerPanel.Visibility = Visibility.Visible;
                TbGetAnswer1.AcceptsReturn = true;
                TbGetAnswer1.TextWrapping = TextWrapping.Wrap;
                TbGetAnswer1.Height = 200;
                Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
                centerPanel.Begin(SingleAnswerPanel);
            }
            else
            {
                SingleAnswerPanel.Visibility = Visibility.Visible;
                TbGetAnswer1.AcceptsReturn = false;
                TbGetAnswer1.TextWrapping = TextWrapping.NoWrap;
                TbGetAnswer1.Height = 100;
                Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
                centerPanel.Begin(SingleAnswerPanel);
            }
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            int[] tasksWithInput = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 14, 15, 16, 17, 19, 20, 22, 25, 27, 28, 29, 30 };
            int[] tasksWithoutInput = { 12, 13, 18, 21, 23, 24, 26 };

            if (tasksWithInput.Contains(taskNumber))
            {
                InputTextBox.Visibility = Visibility.Visible;
                InputGrid.Visibility = Visibility.Visible;
                Storyboard showInput = (Storyboard)FindResource("ShowInputAnimation");
                showInput.Begin(InputGrid);
            }
            else if (tasksWithoutInput.Contains(taskNumber))
            {
                InputTextBox.Visibility = Visibility.Collapsed;
                InputGrid.Visibility = Visibility.Collapsed;
                BtnGetAnswer_Click(null, null);
            }
            else
            {
                InputTextBox.Visibility = Visibility.Collapsed;
                InputGrid.Visibility = Visibility.Collapsed;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser10());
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToList();
                var calculator = new TW10Calculator1();
                var result = calculator.CalculateA(values, values[1]);
                TbGetAnswer1.Text = $"Результат: {string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator2();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Факториал {n}! = {result}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator3();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Сумма квадратов: {string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator4();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Результат: {string.Join(", ", result)}";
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
                var calculator = new TW10Calculator5();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Найденные числа:\n{string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator6();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Числа, кратные 5: {string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator7();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"{n} {(result ? "является" : "не является")} степенью двойки";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator8();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Простые множители: {string.Join(", ", result)}";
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
                var x = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator9();
                var result = calculator.CalculateA(x);
                TbGetAnswer1.Text = result.Count > 0
                    ? $"Совершенные числа до {x}:\n{string.Join("\n", result)}"
                    : $"Нет совершенных чисел до {x}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator10();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Сумма квадратов: {result}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator11();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Сумма квадратов нечетных: {result}";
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
                var calculator = new TW10Calculator12();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Произведение чисел: {result}";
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
                var calculator = new TW10Calculator13();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Сумма чисел: {result}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator14();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Числа: {string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator15();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Взаимно простые числа: {string.Join(", ", result)}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator16();
                var result = calculator.CalculatorA(values[0], values[1]);
                TbGetAnswer1.Text = $"Делители: {string.Join(", ", result)}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator17();
                var result = calculator.Dividers(n);
                TbGetAnswer1.Text = $"Простые делители: {string.Join(", ", result)}";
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
                var calculator = new TW10Calculator18();
                var result = calculator.Calculator();
                TbGetAnswer1.Text = $"Первые 100 простых чисел: {string.Join(", ", result)}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator19();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Произведение квадратов: {result}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator20(n);
                var result = calculator.CalculatorA();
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
                var calculator = new TW10Calculator21();
                var result = calculator.Calculator();
                TbGetAnswer1.Text = $"Разность кубов: {result}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator22();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Квадрат разности: {result}";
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
                var calculator = new TW10Calculator23();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Сумма отрицательных чисел: {result}";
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
                var calculator = new TW10Calculator24();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Сумма чисел: {result}";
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
                var n = int.Parse(InputTextBox.Text);
                var calculator = new TW10Calculator25();
                var result = calculator.CalculateA(n);
                TbGetAnswer1.Text = $"Разность квадратов: {result}";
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
                var calculator = new TW10Calculator26();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Нечетные числа: {string.Join(", ", result)}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator27();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Произведение кубов: {result}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator28();
                var result = calculator.Calculate(values[0], values[1]);
                TbGetAnswer1.Text = $"Числа: {string.Join(", ", result)}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator29();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Произведение квадратов: {result}";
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
                var values = InputTextBox.Text.Split().Select(int.Parse).ToArray();
                var calculator = new TW10Calculator30();
                var result = calculator.CalculateA(values[0], values[1]);
                TbGetAnswer1.Text = $"Сумма квадратов четных: {result}";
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