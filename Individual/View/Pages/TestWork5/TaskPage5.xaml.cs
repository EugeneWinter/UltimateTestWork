using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW5Classes;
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
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork5
{
    public partial class TaskPage5 : Page
    {
        private int _currentTaskNumber;

        public TaskPage5(int taskNumber)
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
                1 => "Задание №1:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=0:\n" +
                      "a) (A∨¬A∧B)∨C\nб) ¬A∨A∧(B∨C)\nв) (A∨B∧¬C)∧C",
                2 => "Задание №2:Вычислить значение логических выражений при следующих значениях логических переменных X=0,Y=1,Z=0:\n" +
                      "a) X∧¬(Z∨Y)∨¬Z\nб) ¬X∨X∧(Y∨Z)\nв) (X∨Y∧¬Z)∧Z",
                3 => "Задание №3:Вычислить значение логического выражения:\n" +
                      "a) (¬(x∨y<0))∧(y>x) при x=2,y=1\nб) (x≥2)∨(y2≠5) при x=2,y=2",
                4 => "Задание №4:Записать условие, которое является истинным, когда целое A кратно двум или трем.",
                5 => "Задание №5:Записать условие, которое является истинным, когда каждое из чисел A и B нечетное.",
                6 => "Задание №6:Вычислить значение логических выражений при следующих значениях логических переменных X=0,Y=0,Z=1:\n" +
                      "a) X∨Y∧¬Z\nб) ¬X∧¬Y\nв) ¬(X∧Z)∨Y",
                7 => "Задание №7:Записать логическое выражение, описывающее область определения функции:\n" +
                      "a) y=2tanx\nб) y=3/(x−1)",
                8 => "Задание №8:Вычислить значение логического выражения:\n" +
                      "a) (x≥0)∧(y2≠4) при x=1,y=2\nб) (x∨y≠0)∨(y>x) при x=2,y=1",
                9 => "Задание №9:Вычислить значение логического выражения:\n" +
                      "a) (¬(x∨y<0))∨(y>x) при x=1,y=2\nб) (x∨y≠0)∧(y<x) при x=2,y=1",
                10 => "Задание №10:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=1:\n" +
                       "a) A∨¬(A∧B)∨C\nб) ¬A∨C∧¬(B∨C)\nв) (A∨B∧¬C)∨A",
                11 => "Задание №11:Вычислить значение логического выражения:\n" +
                       "a) (¬(x∨y<1))∧(y>x) при x=1,y=2",
                12 => "Задание №12:Записать логическое выражение, определяющее, что число А является трехзначным.",
                13 => "Задание №13:Записать условие, которое истинно, когда только одно из чисел A,B и C меньше 45.",
                14 => "Задание №14:Записать логическое выражение, определяющее, принадлежит ли число A интервалу от -137 до -51 или интервалу от 123 до 55.",
                15 => "Задание №15:Записать условие, которое истинно, когда только одно из чисел X,Y и Z кратно пяти.",
                16 => "Задание №16:Записать условие, которое истинно, когда хотя бы одно из чисел X,Y и Z больше 80.",
                17 => "Задание №17:Вычислить значения логических выражений при следующих значениях логических переменных A=1,B=0,C=0:\n" +
                       "а) A∧¬B∨C\nб) A∧(¬B∨C)\nв) A∨(¬B∧C)",
                18 => "Задание №18:Вычислить значения логических выражений при следующих значениях логических переменных A=0,B=0,C=1:\n" +
                       "а) (¬A∨¬B)∧¬C\nб) (¬A∨¬B)∧(A∨B)\nв) A∧B∨A∧C∨¬C",
                19 => "Задание №19:Записать логическое выражение, описывающее область определения функции:\n" +
                       "а) y=1−cos3x\nб) y=x/(x−3)^2",
                20 => "Задание №20:Записать логическое выражение, описывающее область определения функции:\n" +
                       "а) y=1−cos3x\nб) y=x/(x−3)^2",
                21 => "Задание №21:Вычислить значения логических выражений при следующих значениях логических переменных X=0,Y=0,Z=1:\n" +
                       "а) (X∧¬Y)∨Z\nб) X∧(¬Y∨Z)\nв) X∨(¬(Y∨Z))",
                22 => "Задание №22:Записать логические выражения, которые истинны только при выполнении указанных условий:\n" +
                       "а) неверно, что x≤−5 и x>5\nб) −3.5<y≤8.1 и x≠0",
                23 => "Задание №23:Записать логическое выражение, определяющее, что число A не принадлежит интервалу от -10 до -1 или интервалу от 2 до 15.",
                24 => "Задание №24:Записать логическое выражение, определяющее, что число А является четырехзначным, но не равно 4999.",
                25 => "Задание №25:Записать логическое выражение, определяющее, какая дробь больше: A/B или C/D.",
                26 => "Задание №26:Записать логические выражения, которые истинны только при выполнении указанных условий:\n" +
                       "а) неверно, что x>0 и x<5\nб) 0<y≤6 и x<7",
                27 => "Задание №27:Записать логические выражения, которые истинны только при выполнении указанных условий:\n" +
                       "а) x>3 или x<−1\nб) -4 < y ≤ 2 и x > 0",
                28 => "Задание №28:Записать логическое выражение, описывающее область определения функции y=1/(x−3)^2",
                29 => "Задание №29:Записать логическое выражение, описывающее область определения функции y=cot(2x).",
                30 => "Задание №30:Записать логическое выражение, описывающее область определения и область изменения функции y=1/x^2",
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
                case 3:
                case 8:
                case 9:
                case 11:
                case 22:
                case 26:
                case 27:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения через пробел (например: 2 1):";
                    break;
                case 25:
                    InputTextBox.Visibility = Visibility.Visible;
                    InputGrid.Visibility = Visibility.Visible;
                    TbInputHint.Visibility = Visibility.Visible;
                    TbInputHint.Text = "Введите значения дробей (A B C D):";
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
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser5());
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
                var calculator = new TW5Calculator1(true, false, false);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                var calculator = new TW5Calculator2(false, true, false);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                double x = 2, y = 1;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator3(x, y, 2, 2);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                TbGetAnswer1.Text = "Условие: (A % 2 == 0) || (A % 3 == 0)";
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
                TbGetAnswer1.Text = "Условие: (A % 2 != 0) && (B % 2 != 0)";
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
                var calculator = new TW5Calculator6(false, false, true);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                TbGetAnswer1.Text = "a) x ≠ π/2 + πn, n∈ℤ\nб) x ≠ 1";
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
                double x = 1, y = 2;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator8(x, y, 2, 1);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                double x = 1, y = 2;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator9(x, y, 2, 1);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                var calculator = new TW5Calculator10(true, false, true);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                double x = 1, y = 2;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator11(x, y, 2, 1);
                TbGetAnswer1.Text = $"a) {calculator.CalculateA()}";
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
                TbGetAnswer1.Text = "Условие: (A >= 100) && (A <= 999) && (A % 1 == 0)";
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
                TbGetAnswer1.Text = "Условие: (A < 45) ^ (B < 45) ^ (C < 45)";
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
                TbGetAnswer1.Text = "Условие: (A > -137 && A < -51) || (A > 55 && A < 123)";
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
                TbGetAnswer1.Text = "Условие: (X % 5 == 0) ^ (Y % 5 == 0) ^ (Z % 5 == 0)";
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
                TbGetAnswer1.Text = "Условие: (X > 80) || (Y > 80) || (Z > 80)";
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
                var calculator = new TW5Calculator17(true, false, false);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                var calculator = new TW5Calculator18(false, false, true);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                TbGetAnswer1.Text = "a) x ∈ ℝ\nб) x ≠ 3";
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
                TbGetAnswer1.Text = "a) x ∈ ℝ\nб) x ≠ 3";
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
                var calculator = new TW5Calculator21(false, false, true);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}\nв) {calculator.CalculateC()}";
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
                double x = 0, y = 0;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator22(x, y);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                TbGetAnswer1.Text = "Условие: !(A > -10 && A < -1) || !(A > 2 && A < 15)";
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
                TbGetAnswer1.Text = "Условие: (A >= 1000 && A <= 9999 && A != 4999 && A % 1 == 0)";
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
                double a = 1, b = 2, c = 3, d = 4;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 4)
                    {
                        a = double.Parse(parts[0]);
                        b = double.Parse(parts[1]);
                        c = double.Parse(parts[2]);
                        d = double.Parse(parts[3]);
                    }
                }
                var calculator = new TW5Calculator25(a, b, c, d);
                if (calculator.CalculateA())
                    TbGetAnswer1.Text = "Первая дробь больше";
                else if (a / b == c / d)
                    TbGetAnswer1.Text = "Дроби равны";
                else
                    TbGetAnswer1.Text = "Вторая дробь больше";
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
                double x = 0, y = 0;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator26(x, y);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                double x = 0, y = 0;
                if (!string.IsNullOrEmpty(InputTextBox.Text))
                {
                    var parts = InputTextBox.Text.Split(' ');
                    if (parts.Length >= 2)
                    {
                        x = double.Parse(parts[0]);
                        y = double.Parse(parts[1]);
                    }
                }
                var calculator = new TW5Calculator27(x, y);
                TbGetAnswer1.Text = $"а) {calculator.CalculateA()}\nб) {calculator.CalculateB()}";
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
                TbGetAnswer1.Text = "Условие: x ≠ 3";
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
                TbGetAnswer1.Text = "Условие: x ≠ πn/2, n∈ℤ";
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
                TbGetAnswer1.Text = "Область определения: x ≠ 0\nОбласть значений: y > 0";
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