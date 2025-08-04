using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes;
using WpfSolution.Core;
using TerminalSolution.Classes.TW14Classes;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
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

namespace WpfSolution.View.Pages.TestWork14
{
    public partial class TaskPage14 : Page
    {
        private int _currentTaskNumber;

        public TaskPage14(int taskNumber)
        {
            InitializeComponent();
            _currentTaskNumber = taskNumber;
            LoadTask(_currentTaskNumber);
        }

        private void LoadTask(int taskNumber)
        {
            UpdateTaskDescription(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            TbTaskDescription.Text = taskNumber switch
            {
                1 => "Задание №1: Отсортировать по возрастанию элементов последней строки целочисленный двумерный массив 3x4.",//
                2 => "Задание №2: Дан двумерный массив 7x7. Найти сумму модулей отрицательных нечетных элементов.",//
                3 => "Задание №3: Дан двухмерный массив 5x6. Определить среднее арифметическое положительных элементов каждого столбца.",//
                4 => "Задание №4: Дана вещественная квадратная матрица порядка 5. Найти наименьший элемент на побочной диагонали.",//
                5 => "Задание №5: Отсортировать по убыванию элементов последнего столбца целочисленный двумерный массив 5x4.",//
                6 => "Задание №6: В матрице A(4 строки, 3 столбца) поменять местами наибольшие элементы в первом и третьем столбцах.",//
                7 => "Задание №7: В матрице A(3 строки, 4 столбца) поменять местами наименьшие элементы в первой и третьей строке.",//
                8 => "Задание №8: Задана квадратная матрица А размером N x N (N <= 10), состоящая из действительных чисел. Найти произведение наименьших элементов каждого столбца матрицы.",//
                9 => "Задание №9: Дан двухмерный массив 5x6. Определить среднее арифметическое каждого столбца, определить максимум и минимум каждой строки.",//
                10 => "Задание №10: Дан двухмерный массив 7x8. Определить количество нечетных элементов каждого столбца.",//
                11 => "Задание №11: Дан двухмерный массив n x m элементов, найти количество четных и нечетных чисел в массиве.",//
                12 => "Задание №12: Дан двухмерный массив n x m элементов. Определить, сколько раз встречается число 7 среди элементов массива.",//
                13 => "Задание №13: Дан массив из n x m элементов. Найти наибольший элемент массива в каждом столбце.",//
                14 => "Задание №14: Дан массив из n x m элементов. Найти индексы первого наименьшего элемента массива.",//
                15 => "Задание №15: Дан квадратный массив из n элементов. Найти сумму элементов последнего столбца.",//
                16 => "Задание №16: Дан квадратный массив из n элементов. Найти произведение элементов первой строки.",//
                17 => "Задание №17: Дан целочисленный квадратный массив 10x10. Найти сумму элементов каждой строки.",//
                18 => "Задание №18: Дан целочисленный квадратный массив 4x4. Найти строку с наименьшей суммой элементов.",//
                19 => "Задание №19: Дан целочисленный квадратный массив 7x7. Найти строку с наибольшей суммой элементов.",//
                20 => "Задание №20: Дана целочисленная матрица 6x8. Найти произведение положительных элементов первого столбца.",//
                21 => "Задание №21: Дана целочисленная матрица 4x6. Найти сумму каждого столбца матрицы.",//
                22 => "Задание №22: Дана целочисленная матрица размера 5x10. Найти минимальное значение среди сумм элементов всех ее строк.",//
                23 => "Задание №23: Дана целочисленная матрица A[n,m]. Посчитать количество элементов матрицы, превосходящих среднее арифметическое значение элементов матрицы. Принять n=4, m=5.",//
                24 => "Задание №24: Дан двухмерный массив, состоящий из N строк и M столбцов. Найти сумму элементов второй строки массива.",//
                25 => "Задание №25: Дана целочисленная матрица размерности 4x4. Найти количество отрицательных элементов, расположенных во втором столбце данной матрицы.",//
                26 => "Задание №26: Дана целочисленная матрица. Вычислить количество элементов каждого столбца массива, содержащего 7 столбцов, 3 строки.",//
                27 => "Задание №27: Для произвольной матрицы разработать программу вычисления суммы нечетных элементов.",//
                28 => "Задание №28: Дана целочисленная матрица размера 5x5. Переставить местами 4 и 5 строку.",//
                29 => "Задание №29: Для произвольной матрицы найти столбец с наибольшей суммой элементов.",//
                30 => "Задание №30: Найти количество неотрицательных элементов во втором столбце матрицы.",//
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser14());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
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
                TW14Calculator1 calculator = new TW14Calculator1();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = $"Исходная матрица: {result.Original}";
                TbGetAnswer2.Text = $"Преобразованное число: {result.Modified}";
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
                TW14Calculator2 calculator = new TW14Calculator2();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator3 calculator = new TW14Calculator3();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator4 calculator = new TW14Calculator4();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator5 calculator = new TW14Calculator5();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator6 calculator = new TW14Calculator6();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator7 calculator = new TW14Calculator7();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator8 calculator = new TW14Calculator8();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator9 calculator = new TW14Calculator9();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator10 calculator = new TW14Calculator10();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator11 calculator = new TW14Calculator11();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator12 calculator = new TW14Calculator12();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator13 calculator = new TW14Calculator13();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator14 calculator = new TW14Calculator14();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator15 calculator = new TW14Calculator15();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator16 calculator = new TW14Calculator16();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator17 calculator = new TW14Calculator17();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator18 calculator = new TW14Calculator18();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator19 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator20 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator21 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator22 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator23 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator24 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator25 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator26 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator27 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator28 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator29 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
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
                TW14Calculator30 calculator = new();
                var result = calculator.CalculateA();
                TbGetAnswer1.Text = result.Original;
                TbGetAnswer2.Text = result.Modified;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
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