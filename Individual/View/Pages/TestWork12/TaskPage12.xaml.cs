using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using TerminalSolution.Classes.TW12Classes;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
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

namespace WpfSolution.View.Pages.TestWork12
{
    public partial class TaskPage12 : Page
    {
        private int _currentTaskNumber;

        public TaskPage12(int taskNumber)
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
                1 => "Задание №1: Определить радиус и центр окружности, на которой лежит наибольшее число точек заданного на плоскости массива точек A(xi,yi).",
                2 => "Задание №2: Дан массив фамилий студентов 1-го курса и массив их результатов в беге на 100 метров. Составьте команду из четырёх лучших бегунов для участия в эстафете.",
                3 => "Задание №3: Сформируйте массив L(I,J) с помощью датчика случайных чисел. Увеличьте каждый элемент массива в 3 раза и поменяйте знак на противоположный. Массив выведите в виде таблицы.",
                4 => "Задание №4: Дана квадратная матрица. Сформируйте одномерный массив, состоящий из элементов, расположенных ниже главной диагонали матрицы. Выполните сортировку одномерного массива. Выведите матрицу, одномерный массив до сортировки, одномерный массив после сортировки.",
                5 => "Задание №5: Разработайте программу, реализующую обработку числового двухмерного произвольного массива тремя методами сортировки (пузырьком, вставкой, выбором).",
                6 => "Задание №6: Дана целочисленная матрица размера M x N, элементы которой могут принимать значения от 0 до 100. Различные строки матрицы назовём похожими, если совпадают множества чисел, встречающихся в этих строках. Найдите количество строк, похожих на первую строку данной матрицы.",
                7 => "Задание №7: Найдите в каждой строке матрицы координаты элемента, равного k (если он там есть). Метод поиска - последовательный с барьером.",
                8 => "Задание №8: Дан массив A[3][3]. Найдите строку, сумма элементов которой минимальна, и умножьте на минимальную сумму каждый элемент матрицы.",
                9 => "Задание №9: Дан целочисленный квадратный массив порядка N. Переставьте строки матрицы, чтобы их последние элементы располагались в порядке убывания. Сортировка подсчётом.",
                10 => "Задание №10: Дана матрица размера 5 x 10. Выведите количество столбцов, элементы которых монотонно убывают.",
                11 => "Задание №11: Дана матрица порядка n x m, все элементы которой различны. В каждой строке выберите элемент с наименьшим значением, затем среди этих чисел выберите наибольшее. Укажите индексы элемента с найденным значением.",
                12 => "Задание №12: Найдите максимальный среди элементов тех столбцов, которые упорядочены либо по возрастанию, либо по убыванию. Укажите индексы элемента с найденным значением.",
                13 => "Задание №13: Дана квадратная матрица N x M, состоящая из натуральных чисел. Зеркально отразите её элементы относительно побочной диагонали. Выведите результат на экран.",
                14 => "Задание №14: Дана матрица N x M, состоящая из натуральных чисел. Выберите в строках самые левые наименьшие элементы и поставьте их в первый столбец.",
                15 => "Задание №15: Дано число n. Создайте массив int A[n][n] и заполните его по следующему правилу: числа на диагонали, идущей от правого верхнего в левый нижний угол, равны 1; числа, стоящие выше этой диагонали, равны 0; числа, стоящие ниже этой диагонали, равны 2.",
                16 => "Задание №16: Дано число n и квадратный массив int A[n][n]. Проверьте, является ли массив симметричным относительно главной диагонали.",
                17 => "Задание №17: Даны два числа n и m. Создайте двумерный массив int C[n][m] и заполните его по следующим правилам: числа, стоящие в строке 0 или столбце 0, равны 1 (A[0][j] = 1, A[i][0] = 1); для всех остальных элементов массива A[i][j] = A[i - 1][j] + A[i][j - 1]. Выведите данный массив на экран, отводя на вывод каждого числа ровно 6 символов.",
                18 => "Задание №18: Даны числа n и m. Создайте массив int A[n][m] и заполните его следующей змейкой: 0 1 2 3 4 5\n11 10 9 8 7 6\n12 13 14 15 16 17\n23 22 21 20 19 18.",
                19 => "Задание №19: Даны числа n и m. Создайте массив int[n][m] и заполните его следующим образом: 0 1 3 6 10 14\n2 4 7 11 15 18\n5 8 12 16 19 21\n9 13 17 20 22 23.",
                20 => "Задание №20: Дано число n. Создайте массив int A[2*n+1][2*n+1] и заполните его по спирали, начиная с числа 0 в центральной клетке A[n][n]. Спираль выходит вверх, далее закручивается против часовой стрелки. Выведите массив на экран, отводя на вывод каждого числа ровно 3 символа.",
                21 => "Задание №21: Дан двухмерный массив, содержащий 8 строк и 8 столбцов. Элементами массива являются целые числа. Упорядочите массив по возрастанию элементов побочной диагонали.",
                22 => "Задание №22: Дан квадратный массив из n строк и n столбцов. Необходимо элементам, находящимся на главной диагонали, проходящей из левого верхнего угла в правый нижний (то есть тем элементам A[i][j], для которых i = j), присвоить значение 1, элементам, находящимся ниже главной диагонали, - значение 2.",
                23 => "Задание №23: Создайте массив int A[5][5] и выведите его на экран плюсиком.",
                24 => "Задание №24: Создайте массив int A[5][5] и выведите его на экран восьмёркой.",
                25 => "Задание №25: Создайте массив int A[5][5] и выведите его на экран крестиком.",
                26 => "Задание №26: Дана матрица размера NxM (N > 2, M < 10). Элементами матрицы являются числа 0 и 1. Разрешённая операция - перестановка столбцов. Преобразуйте матрицу так, чтобы первыми в ней были столбцы с единицей в первой строке, затем - столбцы с единицей во второй строке (если такие есть) и т.д. Не разрешается вводить дополнительную матрицу.",
                27 => "Задание №27: Дана матрица размера NxM. Строки считаются похожими, если совпадают множества чисел, встречающиеся в этих строках. Найдите количество строк, похожих на первую.",
                28 => "Задание №28: Дана матрица размера NxM. Строки считаются похожими, если совпадают множества чисел, встречающиеся в этих столбцах. Найдите количество строк, похожих на последнюю.",
                29 => "Задание №29: Создайте массив int A[5][5] и выведите его на экран в виде ромба.",
                _ => "Опаньки, вас тут быть не должно.",
            };
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser12());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 29) % 29 + 1;
            LoadTask(_currentTaskNumber);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 29 + 1;
            LoadTask(_currentTaskNumber);
        }

        private void BtnGetAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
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
                    default:
                        MessageBox.Show("Ошибка: неизвестный номер задания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask1()
        {
            try
            {
                TW12Calculator1 calculator = new TW12Calculator1(10);
                var originalPoints = calculator.GetOriginalPoints();
                TbGetAnswer1.Text = originalPoints;
                var result = calculator.CalculateA();
                TbGetAnswer2.Text = result;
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
                TW12Calculator2 calculator = new TW12Calculator2();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator3 calculator = new TW12Calculator3();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator4 calculator = new TW12Calculator4();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator5 calculator = new TW12Calculator5();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator6 calculator = new TW12Calculator6();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator7 calculator = new TW12Calculator7();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator8 calculator = new TW12Calculator8();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator9 calculator = new TW12Calculator9();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator10 calculator = new TW12Calculator10();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator11 calculator = new TW12Calculator11();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator12 calculator = new TW12Calculator12();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator13 calculator = new TW12Calculator13();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator14 calculator = new TW12Calculator14();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator15 calculator = new TW12Calculator15();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator16 calculator = new TW12Calculator16();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator17 calculator = new TW12Calculator17();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator18 calculator = new TW12Calculator18();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator19 calculator = new TW12Calculator19();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator20 calculator = new TW12Calculator20();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator21 calculator = new TW12Calculator21();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator22 calculator = new TW12Calculator22();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator23 calculator = new TW12Calculator23();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator24 calculator = new TW12Calculator24();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator25 calculator = new TW12Calculator25();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator26 calculator = new TW12Calculator26();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator27 calculator = new TW12Calculator27();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator28 calculator = new TW12Calculator28();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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
                TW12Calculator29 calculator = new TW12Calculator29();
                var (original, modified) = calculator.CalculateA();
                TbGetAnswer1.Text = original;
                TbGetAnswer2.Text = modified;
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