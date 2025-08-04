using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW11Classes;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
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
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork11
{
    public partial class TaskPage11 : Page
    {
        private int _currentTaskNumber;

        public TaskPage11(int taskNumber)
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
                1 => "Задание №1: Ввести массив, состоящий из 14 элементов целого типа. Найти количество элементов четных по значению.",
                2 => "Задание №2: Ввести массив, состоящий из 12 элементов целого типа. Получить новый массив, заменив значение пятого элемента среднеарифметическим исходного массива.",
                3 => "Задание №3: Задан целочисленный массив, состоящий из 11 элементов. Найти количество элементов, абсолютное значение которых больше среднего арифметического.",
                4 => "Задание №4: Ввести целочисленный массив, состоящий из 10 элементов. Поменять местами максимальный и первый элементы массива.",
                5 => "Задание №5: Ввести целочисленный массив, состоящий из 9 элементов. Поменять местами максимальный и минимальный элементы массива.",
                6 => "Задание №6: Ввести массив, состоящий из 20 элементов целого типа. Определить индексы (местоположение) максимального и минимального элементов.",
                7 => "Задание №7: Задан массив, состоящий из 15 элементов вещественного типа. Определить количество элементов, значения которых больше первого элемента.",
                8 => "Задание №8: Задан массив, состоящий из 16 элементов вещественного типа. Определить индексы (местоположение) максимального и минимального элементов.",
                9 => "Задание №9: Дан массив, состоящий из 15 элементов целого типа. Получить новый массив, как разность между элементами исходного массива и его среднего арифметического",
                10 => "Задание №10: Ввести целочисленный массив, состоящий из 17 элементов (положительных и отрицательных). Найти сумму элементов, абсолютное значение которых больше среднеарифметического модулей отрицательных элементов.",
                11 => "Задание №11: Ввести целочисленный массив, состоящий из 14 элементов. Вычислить количество и сумму четных по значению положительных элементов.",
                12 => "Задание №12: Ввести массив, состоящий из 12 элементов действительного типа. Расположить элементы в порядке убывания. Вычислить сумму максимального и минимального элементов массива.",
                13 => "Задание №13: Ввести целочисленный массив, состоящий из 15 элементов. Определить сумму и разность максимального и минимального элементов.",
                14 => "Задание №14: Ввести целочисленный массив, состоящий из 17 элементов. Заменить элементы кратные трём на сумму нечётных по значению элементов.",
                15 => "Задание №15: Ввести массив, состоящий из 14 элементов действительного типа. Расположить элементы с 1 по 7 по возрастанию, а с 8 по 14 - в порядке убывания.",
                16 => "Задание №16: Ввести массив, состоящий из 12 элементов действительного типа. Определить количество чисел, стоящих между максимальным и минимальным элементами",
                17 => "Задание №17: Ввести массив, состоящий из 15 элементов целого типа. Определить количество отрицательных, произведение положительных и количество нулевых элементов.",
                18 => "Задание №18: Ввести массив, состоящий из 12 элементов действительного типа. Определить границы интервала, в котором находятся значения элементов массива.",
                19 => "Задание №19: Дан массив - 19 элементов целого типа. Найти сумму элементов, расположенных до первого отрицательного элемента. Если отрицательных элементов нет, то выдать соответствующее сообщение.",
                20 => "Задание №20: Ввести массив, состоящий из 16 элементов целого типа. Заменить все элементы, кратные трём, нулями. Определить количество замен.",
                21 => "Задание №21: В заданном массиве M(12) действительных чисел увеличить минимальный элемент в три раза и поменять местами с последним.",
                22 => "Задание №22: Дан массив М(15) вещественных чисел. Расположить элементы в обратном порядке.",
                23 => "Задание №23: Ввести массив, состоящий из 14 элементов целого типа. Определить сумму элементов четных по индексу и произведение элементов нечетных по значению.",
                24 => "Задание №24: Ввести массив, состоящий из 12 элементов действительного типа. Определить количество и сумму чисел, значения которых меньше значения последнего элемента.",
                25 => "Задание №25: Дан массив, состоящий из 15 элементов целого типа (положительных и отрицательных). Получить новый массив, элементы которого определяются как разность между элементами исходного массива и суммой положительных элементов заданного массива.",
                26 => "Задание №26: Дан массив, состоящий из 15 элементов действительного типа. Определить разность между произведением всех положительных элементов и произведением модулей всех отрицательных.",
                27 => "Задание №27: В массиве целых чисел с количеством элементов 19 определить максимальное число и заменить им все четные по значению элементы.",
                28 => "Задание №28: Ввести целочисленный массив, состоящий из 17 элементов. Найти сумму и количество элементов, абсолютное значение которых больше среднеарифметического положительных элементов.",
                29 => "Задание №29: Дан массив, состоящий из 18 элементов действительного типа. Определить частное от деления произведения всех положительных элементов и суммы модулей всех отрицательных.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputHints(int taskNumber)
        {
            string hintText = "";
            hintText = taskNumber switch
            {
                1 => "Введите 14 целых чисел через пробел:",
                2 => "Введите 12 целых чисел через пробел:",
                3 => "Введите 11 целых чисел через пробел:",
                4 => "Введите 10 целых чисел через пробел:",
                5 => "Введите 9 целых чисел через пробел:",
                6 => "Введите 20 целых чисел через пробел:",
                7 => "Введите 15 вещественных чисел через пробел:",
                8 => "Введите 16 вещественных чисел через пробел:",
                9 => "Введите 15 целых чисел через пробел:",
                10 => "Введите 17 целых чисел через пробел:",
                11 => "Введите 14 целых чисел через пробел:",
                12 => "Введите 12 вещественных чисел через пробел:",
                13 => "Введите 15 целых чисел через пробел:",
                14 => "Введите 17 целых чисел через пробел:",
                15 => "Введите 14 вещественных чисел через пробел:",
                16 => "Введите 12 вещественных чисел через пробел:",
                17 => "Введите 15 целых чисел через пробел:",
                18 => "Введите 12 вещественных чисел через пробел:",
                19 => "Введите 19 целых чисел через пробел:",
                20 => "Введите 16 целых чисел через пробел:",
                21 => "Введите 12 вещественных чисел через пробел:",
                22 => "Введите 15 вещественных чисел через пробел:",
                23 => "Введите 14 целых чисел через пробел:",
                24 => "Введите 12 вещественных чисел через пробел:",
                25 => "Введите 15 целых чисел через пробел:",
                26 => "Введите 15 вещественных чисел через пробел:",
                27 => "Введите 19 целых чисел через пробел:",
                28 => "Введите 17 целых чисел через пробел:",
                29 => "Введите 18 вещественных чисел через пробел:",
                _ => "Введите необходимые данные",
            };
            TbInputHint.Text = hintText;
        }

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            int[] dualOutputTasks = { 6, 8, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 23, 24, 25, 26, 27, 28, 29 };

            if (dualOutputTasks.Contains(taskNumber))
            {
                SingleAnswerPanel.Visibility = Visibility.Collapsed;
                DualAnswerPanel.Visibility = Visibility.Visible;

                Storyboard showPanel = (Storyboard)FindResource("ShowAnswerPanel1");
                showPanel.Begin(DualAnswerPanel);
            }
            else
            {
                DualAnswerPanel.Visibility = Visibility.Collapsed;
                SingleAnswerPanel.Visibility = Visibility.Visible;

                Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
                centerPanel.Begin(SingleAnswerPanel);
            }
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            InputGrid.Visibility = Visibility.Visible;
            InputTextBox.Visibility = Visibility.Visible;

            Storyboard showInput = (Storyboard)FindResource("ShowInputAnimation");
            showInput.Begin(InputGrid);

            InputTextBox.Text = string.Empty;

            InputTextBox.Focus();
        }

        private void BtnGetAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask1()
        {
            var calculator = new TW11Calculator1();
            var array = calculator.CalculateA(InputTextBox.Text, 14);
            TbGetAnswer1.Text = calculator.CalculateB(array);
        }

        private void ProcessTask2()
        {
            var calculator = new TW11Calculator2();
            var array = calculator.CalculateA(InputTextBox.Text, 12);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask3()
        {
            var calculator = new TW11Calculator3();
            var array = calculator.CalculateA(InputTextBox.Text, 11);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask4()
        {
            var calculator = new TW11Calculator4();
            var array = calculator.CalculateA(InputTextBox.Text, 10);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask5()
        {
            var calculator = new TW11Calculator5();
            var array = calculator.CalculateA(InputTextBox.Text, 9);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask6()
        {
            var calculator = new TW11Calculator6();
            var array = calculator.CalculateA(InputTextBox.Text, 20);
            var (maxIdx, minIdx) = calculator.CalculatorB(array);
            TbGetAnswer1_Dual.Text = $"Индекс максимума: {maxIdx}";
            TbGetAnswer2_Dual.Text = $"Индекс минимума: {minIdx}";
        }

        private void ProcessTask7()
        {
            var calculator = new TW11Calculator7();
            var array = calculator.CalculateA(InputTextBox.Text, 15);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask8()
        {
            var calculator = new TW11Calculator8();
            var array = calculator.CalculateA(InputTextBox.Text, 16);
            var (maxIdx, minIdx) = calculator.CalculatorB(array);
            TbGetAnswer1_Dual.Text = $"Индекс максимума: {maxIdx}";
            TbGetAnswer2_Dual.Text = $"Индекс минимума: {minIdx}";
        }

        private void ProcessTask9()
        {
            var calculator = new TW11Calculator9();
            var array = calculator.CalculateA(InputTextBox.Text, 15);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask10()
        {
            var calculator = new TW11Calculator10();
            var array = calculator.CalculateA(InputTextBox.Text, 17);
            TbGetAnswer1.Text = calculator.CalculatorB(array);
        }

        private void ProcessTask11()
        {
            var calculator = new TW11Calculator11();
            var array = calculator.InputArray(InputTextBox.Text, 14);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask12()
        {
            var calculator = new TW11Calculator12();
            var array = calculator.InputArray(InputTextBox.Text, 12);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask13()
        {
            var calculator = new TW11Calculator13();
            var array = calculator.InputArray(InputTextBox.Text, 15);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask14()
        {
            var calculator = new TW11Calculator14();
            var array = calculator.InputArray(InputTextBox.Text, 17);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask15()
        {
            var calculator = new TW11Calculator15();
            var array = calculator.InputArray(InputTextBox.Text, 14);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask16()
        {
            var calculator = new TW11Calculator16();
            var array = calculator.InputArray(InputTextBox.Text, 12);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask17()
        {
            var calculator = new TW11Calculator17();
            var array = calculator.InputArray(InputTextBox.Text, 15);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask18()
        {
            var calculator = new TW11Calculator18();
            var array = calculator.InputArray(InputTextBox.Text, 12);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask19()
        {
            var calculator = new TW11Calculator19();
            var array = calculator.InputArray(InputTextBox.Text, 19);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask20()
        {
            var calculator = new TW11Calculator20();
            var array = calculator.InputArray(InputTextBox.Text, 16);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask21()
        {
            var calculator = new TW11Calculator21();
            var array = calculator.InputArray(InputTextBox.Text, 12);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask22()
        {
            var calculator = new TW11Calculator22();
            var array = calculator.InputArray(InputTextBox.Text, 15);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask23()
        {
            var calculator = new TW11Calculator23();
            var array = calculator.InputArray(InputTextBox.Text, 14);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask24()
        {
            var calculator = new TW11Calculator24();
            var array = calculator.InputArray(InputTextBox.Text, 12);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask25()
        {
            var calculator = new TW11Calculator25();
            var array = calculator.InputArray(InputTextBox.Text, 15);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask26()
        {
            var calculator = new TW11Calculator26();
            var array = calculator.InputArray(InputTextBox.Text, 15);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask27()
        {
            var calculator = new TW11Calculator27();
            var array = calculator.InputArray(InputTextBox.Text, 19);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask28()
        {
            var calculator = new TW11Calculator28();
            var array = calculator.InputArray(InputTextBox.Text, 17);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void ProcessTask29()
        {
            var calculator = new TW11Calculator29();
            var array = calculator.InputArray(InputTextBox.Text, 18);
            TbGetAnswer1_Dual.Text = calculator.Calculate(array);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser11());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTaskNumber > 1)
            {
                _currentTaskNumber--;
                LoadTask(_currentTaskNumber);
                ClearAnswers();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTaskNumber < 29)
            {
                _currentTaskNumber++;
                LoadTask(_currentTaskNumber);
                ClearAnswers();
            }
        }

        private void ClearAnswers()
        {
            TbGetAnswer1.Text = string.Empty;
            TbGetAnswer1_Dual.Text = string.Empty;
            TbGetAnswer2_Dual.Text = string.Empty;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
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

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            InfoPopup.IsOpen = true;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Закрыть приложение?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Content is StackPanel stackPanel &&
                stackPanel.Children[1] is TextBlock textBlock)
            {
                int taskNumber = int.Parse(textBlock.Text.Split('№').Last());
                _currentTaskNumber = taskNumber;
                LoadTask(taskNumber);
                ClearAnswers();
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