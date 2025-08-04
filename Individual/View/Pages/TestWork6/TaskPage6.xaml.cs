using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW6Classes;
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
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork6
{
    public partial class TaskPage6 : Page
    {
        private int _currentTaskNumber;

        public TaskPage6(int taskNumber)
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
                1 => "Задание №1: Записать условие, которое является истинным когда\n" +
                      "а) только одно из чисел A и B чётное;\n" +
                      "б) каждое из чисел A, B, C кратно 3.",
                2 => "Задание №2: Записать условие, которое является истинным когда\n" +
                      "а) целое N кратно 4 или 7;\n" +
                      "б) целое N кратно 5 и не оканчивается на 0.",
                3 => "Задание №3: Записать логическое выражение, которое является истинным тогда, когда выполняются условия при заданных числах n, m, k, l:\n" +
                      "n+m > k, но если n > k, то m < l.",
                4 => "Задание №4: Записать логическое выражение, которое является истинным, когда:\n" +
                      "число N делится на 3, то не делится на 9;\n" +
                      "если делится на 4, то делится на 5 и 24 без остатка.",
                5 => "Задание №5: Записать логическое выражение, которое является истинным тогда, когда выполняются условия при заданных числах k, l, n, m:\n" +
                      "n > 1 или m <= l + k = 0;\n" +
                      "если n > 2, то m² > l².",
                6 => "Задание №6: Написать логическое выражение для расчета суммы выплаты по депозиту на вклад:\n" +
                      "до 50000 руб. начисляется 16% годовых;\n" +
                      "от 50000 руб. до 100000 руб - 18% годовых.",
                7 => "Задание №7: Записать логическое выражение, которое является истинным, когда:\n" +
                      "число N четное делится на 7, но не делится на 11 и 13 без остатка.",
                8 => "Задание №8: Написать логическое выражение, которое истинно, когда:\n" +
                      "число N не делится на 3, но делится на 7 и 10 без остатка.",
                9 => "Задание №9: Написать логическое выражение, которое истинно, когда выполняются условия при заданных числах k, l, n, m:\n" +
                      "если k = 0, то l > m;\n" +
                      "но если k < 0, то 2l - 3n < m.",
                10 => "Задание №10: Написать логическое выражение, которое истинно, когда:\n" +
                      "четное число N не делится на 3, но делится на 7;\n" +
                      "если оно не делится на 5, то не делится на 4;\n" +
                      "если делится на 8, то делится на 11.",
                11 => "Задание №11: Написать логическое выражение для расчета стоимости покупки:\n" +
                      "Если стоимость покупки больше 4000 руб, но меньше 6000 руб, скидка 5%;\n" +
                      "если больше 6000 руб, но меньше 10000 руб, скидка 10%.",
                12 => "Задание №12: Написать логическое выражение, которое истинно, когда выполняются условия при заданных числах k, l, n, m:\n" +
                      "k + l + m + n > 0;\n" +
                      "при k > 0 выполняется неравенство 2m > 1;\n" +
                      "при k < 0 истинно n > 3l.",
                13 => "Задание №13: Написать логическое выражение для определения стоимости переговоров:\n" +
                      "Стоимость с 22 часов до 8 часов на 20% ниже;\n" +
                      "а в субботу и воскресенье дополнительно предоставляется скидка 10%.",
                14 => "Задание №14: Логическое выражение ¬(¬X ∧ Y) ∨ (X ∧ ¬Z) записать на алгоритмическом языке\n" +
                      "и составить для него таблицу истинности.",
                15 => "Задание №15: Записать логическое выражение для условия:\n" +
                      "если физика, математика и информатика сданы на 4 или 5,\n" +
                      "то студент получит стипендию (выражение «истина»).",
                16 => "Задание №16: Записать логическое выражение, определяющее,\n" +
                      "что из четырех чисел A, B, C, D два являются четными.",
                17 => "Задание №17: Записать логическое выражение, определяющее,\n" +
                      "что из четырех чисел A, B, C, D одно делится на 3, а другое на 5.",
                18 => "Задание №18: Написать логическое выражение для расчета стоимости покупки:\n" +
                      "Если стоимость покупки больше 10000 руб, но меньше 20000 руб, скидка 5%;\n" +
                      "если больше 20000 руб, но меньше 50000 руб, скидка 10%.",
                19 => "Задание №19: Написать логическое выражение для расчета надбавки к зарплате за стаж:\n" +
                      "Если стаж от 5 до 10 лет, надбавка составляет 2%;\n" +
                      "если стаж от 10 до 20 лет - 10%.",
                20 => "Задание №20: Логическое выражение X ∧ ¬(¬Y ∨ Z) ∨ Y записать на алгоритмическом языке\n" +
                      "и составить для него таблицу истинности.",
                21 => "Задание №21: Написать логическое выражение для выбора коэффициента учета стажа работы:\n" +
                      "Если стаж до 2 лет, то коэффициент равен 11;\n" +
                      "если стаж от 2 до 5 лет – 12;\n" +
                      "если больше 5 лет – 13.",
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
                case 1:
                case 2:
                case 4:
                case 5:
                case 6:
                case 7:
                case 10:
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                    break;

                case 3:
                case 8:
                case 9:
                case 11:
                case 12:
                case 22:
                case 26:
                case 27:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения через пробел (например: 2 1 3 4):";
                    break;

                case 13:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения через пробел (время длительность стоимость день_недели):";
                    break;

                case 25:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения дробей через пробел (A B C D):";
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser6());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 21) % 21 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 21 + 1;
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
            }
        }

        private void ProcessTask1()
        {
            try
            {
                var parts = GetInputValues(3, "1 2 3");
                var calculator = new TW6Calculator1(parts[0], parts[1], parts[2]);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                var parts = GetInputValues(1, "10");
                var calculator = new TW6Calculator2(parts[0]);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                var calculator = new TW6Calculator3(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "9");
                var calculator = new TW6Calculator4(parts[0]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(4, "1 2 3 4");
                var calculator = new TW6Calculator5(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "50000");
                var calculator = new TW6Calculator6(parts[0]);
                TbGetAnswer1.Text = $"Сумма выплаты: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "14");
                var calculator = new TW6Calculator7(parts[0]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "70");
                var calculator = new TW6Calculator8(parts[0]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(4, "0 5 2 1");
                var calculator = new TW6Calculator9(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "14");
                var calculator = new TW6Calculator10(parts[0]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "5000");
                var calculator = new TW6Calculator11(parts[0]);
                TbGetAnswer1.Text = $"Стоимость с учетом скидки: {calculator.CalculateA()}";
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
                var parts = GetInputValues(4, "1 2 3 4");
                var calculator = new TW6Calculator12(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Результат: {calculator.CalculateA()}";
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
                var parts = GetInputValues(4, "10 2 100 1");
                var calculator = new TW6Calculator13(parts[0], parts[1], parts[2], (int)parts[3]);
                TbGetAnswer1.Text = $"Стоимость переговоров: {calculator.CalculateA()}";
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
                var calculator = new TW6Calculator14();
                TbGetAnswer1.Text = "Таблица истинности:\n" +
                                    "X | Y | Z | Результат\n" +
                                    "-----------------\n" +
                                    "0 | 0 | 0 | " + calculator.CalculateA(0, 0, 0) + "\n" +
                                    "0 | 0 | 1 | " + calculator.CalculateA(0, 0, 1) + "\n" +
                                    "0 | 1 | 0 | " + calculator.CalculateA(0, 1, 0) + "\n" +
                                    "0 | 1 | 1 | " + calculator.CalculateA(0, 1, 1) + "\n" +
                                    "1 | 0 | 0 | " + calculator.CalculateA(1, 0, 0) + "\n" +
                                    "1 | 0 | 1 | " + calculator.CalculateA(1, 0, 1) + "\n" +
                                    "1 | 1 | 0 | " + calculator.CalculateA(1, 1, 0) + "\n" +
                                    "1 | 1 | 1 | " + calculator.CalculateA(1, 1, 1);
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
                var parts = GetInputValues(2, "4 5");
                var calculator = new TW6Calculator15(parts[0], parts[1]);
                TbGetAnswer1.Text = $"Получит стипендию: {calculator.CalculateA()}";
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
                var calculator = new TW6Calculator16(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Ровно два четных: {calculator.CalculateA()}";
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
                var parts = GetInputValues(4, "3 5 7 10");
                var calculator = new TW6Calculator17(parts[0], parts[1], parts[2], parts[3]);
                TbGetAnswer1.Text = $"Одно кратно 3, другое 5: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "15000");
                var calculator = new TW6Calculator18(parts[0]);
                TbGetAnswer1.Text = $"Стоимость с учетом скидки: {calculator.CalculateA()}";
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
                var parts = GetInputValues(1, "8");
                var calculator = new TW6Calculator19(parts[0]);
                TbGetAnswer1.Text = $"Коэффициент надбавки: {calculator.CalculateA()}";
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
                var calculator = new TW6Calculator20();
                TbGetAnswer1.Text = "Таблица истинности:\n" +
                                    "X | Y | Z | Результат\n" +
                                    "-----------------\n" +
                                    "0 | 0 | 0 | " + calculator.CalculateA(0, 0, 0) + "\n" +
                                    "0 | 0 | 1 | " + calculator.CalculateA(0, 0, 1) + "\n" +
                                    "0 | 1 | 0 | " + calculator.CalculateA(0, 1, 0) + "\n" +
                                    "0 | 1 | 1 | " + calculator.CalculateA(0, 1, 1) + "\n" +
                                    "1 | 0 | 0 | " + calculator.CalculateA(1, 0, 0) + "\n" +
                                    "1 | 0 | 1 | " + calculator.CalculateA(1, 0, 1) + "\n" +
                                    "1 | 1 | 0 | " + calculator.CalculateA(1, 1, 0) + "\n" +
                                    "1 | 1 | 1 | " + calculator.CalculateA(1, 1, 1);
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
                var parts = GetInputValues(1, "3");
                var calculator = new TW6Calculator21(parts[0]);
                TbGetAnswer1.Text = $"Коэффициент стажа: {calculator.CalculateA()}";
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