using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW13Classes;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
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

namespace WpfSolution.View.Pages.TestWork13
{
    public partial class TaskPage13 : Page
    {
        private int _currentTaskNumber;

        public TaskPage13(int taskNumber)
        {
            InitializeComponent();
            _currentTaskNumber = taskNumber;
            LoadTask(_currentTaskNumber);
        }

        private void LoadTask(int taskNumber)
        {
            UpdateTaskDescription(taskNumber);
            UpdateInputFields(taskNumber);
        }

        private void UpdateTaskDescription(int taskNumber)
        {
            TbTaskDescription.Text = taskNumber switch
            {
                1 => "Задание №1: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в десятичную систему счисления.",
                2 => "Задание №2: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в восьмеричную систему счисления.",
                3 => "Задание №3: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в шестнадцатеричную систему счисления.",
                4 => "Задание №4: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделённых точной. Составить программу перевода этого числа в десятичную систему счисления.",
                5 => "Задание №5: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделённых точной. Составить программу перевода этого числа в восьмеричную систему счисления.",
                6 => "Задание №6: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделённых точной. Составить программу перевода этого числа в шестнадцатеричную систему счисления.",
                7 => "Задание №7: Ввести массив, состоящий из 15-ти элементов(двузначные целые числа). Изменить разрядность цифр, образующих элементы исходного массива и, таким образом, сформировать новый массив.",
                8 => "Задание №8: Ввести массив, состоящий из 9-ти элементов (девять двузначных чисел в восьмеричной системе счисления). Сформировать новый массив путём перевода значений элементов исходного массива в десятичную систему счисления.",
                9 => "Задание №9: Ввести целочисленный массив, состоящий из 7 элементов (семь двузначных чисел). Получить новый массив, состоящий из цифр элементов исходного массива, стоящих в старших разрядах.",
                10 => "Задание №10: Ввести два массива действительных чисел, состоящих из 7 и 9 элементов. Сформировать третий массив из упорядоченных по убыванию значений обоих массивов.",
                11 => "Задание №11: Дан массив, состоящий из 12 двоичных чисел. Удалить элементы, которые встречаются более двух раз.",
                12 => "Задание №12: Ввести массив, в котором только два одинаковых элемента. Определить их местоположение.",
                13 => "Задание №13: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Осуществить циклический сдвиг элементов массива влево на две позиции. Определить разность исходного и полученного после сдвига числа.",
                14 => "Задание №14: Задан массив в двоичной системе счисления. Упорядочить элементы массива по убыванию. Определить сумму чисел.",
                15 => "Задание №15: Задан массив чисел в двоичной системе счисления. Упорядочить элементы массива по возрастанию. Определить среднее значение чисел.",
                16 => "Задание №16: Ввести массив, состоящий из 12 элементов действительного типа. Определить количество чисел, стоящих между максимальным и минимальным элементами.",
                17 => "Задание №17: Задан массив чисел в двоичной системе счисления. Поменять местами максимальный и минимальный элементы.",
                18 => "Задание №18: Задан целочисленный массив. Определить разность между суммой значений элементов массива на участках, где элементы монотонно возрастают и суммой значений элементов массива на участках, где элементы монотонно убывают.",
                19 => "Задание №19: Задан целочисленный массив. Определить, образуют ли значения его элементов, арифметическую прогрессию. Если 'да' - вывести разность прогрессии, если 'нет' - ответ 'не образуют'.",
                20 => "Задание №20: Задан целочисленный массив. Определить, образуют ли значения его элементов, арифметическую прогрессию. Если 'да' - вывести значенатель прогрессии, если 'нет' - ответ 'не образуют'.",
                21 => "Задание №21: Задан целочисленный массив. Вывести индексы тех элементов, значения которых больше, чем у стоящих справа от него. Определить количество таких чисел.",
                22 => "Задание №22: Из заданного целочисленного массива вывести номер последнего из тех его элементов, которые удовлетворяют неравенству Ai-1 < Ai < Ai+1. Если таких элементов нет - вывести 'таких нет'.",
                23 => "Задание №23: В заданном массиве двоичных чисел определить количество чисел, стоящих между максимальным и минимальным элементами. Вывести сообщение, если таких чисел нет.",
                24 => "Задание №24: В заданном массиве двоичных чисел выполнить циклический сдвиг всех элементов вправо на одну позицию.",
                25 => "Задание №25: В заданном массиве двоичных чисел выполнить циклический сдвиг всех элементов влево на одну позицию. Определить сумму чисел до и после операции сдвига.",
                26 => "Задание №26: В заданном массиве двоичных чисел увеличить значение каждого элемента на двоичное число 1010.",
                27 => "Задание №27: Дан массив вещественных чисел. Определить элемент массива (значение и индекс), который наиболее близок к заданному вещественному числу R.",
                28 => "Задание №28: Дан массив двоичных чисел. Определить элемент массива (значение и индекс), который наиболее удалён от заданного двоичного числа D.",
                29 => "Задание №29: Заданы положительное и отрицательное число в двоичной системе (две последовательности нулей и единиц). Составить программу вычисления суммы этих чисел.",
                30 => "Задание №30: Задан целочисленный массив - три десятичных числа. Сформировать массив, состоящий из чисел исходного массива, предоставленныйх в двоичной системе счисления.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateInputFields(int taskNumber)
        {
            TbInputHint.Text = taskNumber switch
            {
                1 => "Введите двоичное число:",
                2 => "Введите двоичное число:",
                3 => "Введите двоичное число:",
                4 => "Введите дробное двоичное число:",
                5 => "Введите дробное двоичное число:",
                6 => "Введите дробное двоичное число:",
                7 => "Введите 15 двузначных чисел через пробел:",
                8 => "Введите 9 восьмеричных чисел через пробел:",
                9 => "Введите 7 двузначных чисел через пробел:",
                10 => "Введите 16 чисел через пробел (7 для первого массива и 9 для второго):",
                11 => "Введите 12 двоичных чисел через пробел:",
                12 => "Введите числа через пробел:",
                13 => "Введите двоичное число:",
                14 => "Введите двоичные числа через пробел:",
                15 => "Введите двоичные числа через пробел:",
                16 => "Введите 12 вещественных чисел через пробел:",
                17 => "Введите 15 целых чисел через пробел:",
                18 => "Введите 12 вещественных чисел через пробел:",
                19 => "Введите 19 целых чисел через пробел:",
                20 => "Введите 16 целых чисел через пробел:",
                21 => "Введите 10 целых чисел через пробел:",
                22 => "Введите 10 целых чисел через пробел:",
                23 => "Введите 10 двоичных чисел через пробел:",
                24 => "Введите 10 двоичных чисел через пробел:",
                25 => "Введите 10 двоичных чисел через пробел:",
                26 => "Введите 10 двоичных чисел через пробел:",
                27 => "Введите 11 вещественных чисел через пробел:",
                28 => "Введите 11 вещественных чисел через пробел:",
                29 => "Введите 2 двоичных числа через пробел:",
                30 => "Введите 3 целых числа через пробел:",
                _ => "Ошибка: неизвестный номер задания. Выберите задание от 1 до 30.",
            };
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser13());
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator1 calculator = new TW13Calculator1();

                int binaryNumber;
                try
                {
                    binaryNumber = Convert.ToInt32(binaryInput, 2);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator2 calculator = new TW13Calculator2();

                int binaryNumber;
                try
                {
                    binaryNumber = Convert.ToInt32(binaryInput, 2);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator3 calculator = new TW13Calculator3();

                int binaryNumber;
                try
                {
                    binaryNumber = Convert.ToInt32(binaryInput, 2);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите дробное двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator4 calculator = new TW13Calculator4();

                double binaryNumber;
                try
                {
                    binaryNumber = double.Parse(binaryInput);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является дробным двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите дробное двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator5 calculator = new TW13Calculator5();

                double binaryNumber;
                try
                {
                    binaryNumber = double.Parse(binaryInput);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является дробным двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите дробное двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator6 calculator = new TW13Calculator6();

                double binaryNumber;
                try
                {
                    binaryNumber = double.Parse(binaryInput);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: введенное значение не является дробным двоичным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = calculator.CalculateA(binaryNumber);

                TbGetAnswer1.Text = $"Исходное число: {result.Original}\nПреобразованное число: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 15 двузначных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator7 calculator = new TW13Calculator7();

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                var result = calculator.CalculateA(numbers);

                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nПреобразованный массив: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 9 восьмеричных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator8 calculator = new TW13Calculator8();

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                var result = calculator.CalculateA(numbers);

                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nПреобразованный массив: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 7 двузначных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator9 calculator = new TW13Calculator9();

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                var result = calculator.CalculateA(numbers);

                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nПреобразованный массив: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 16 чисел через пробел (7 для первого массива и 9 для второго).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator10 calculator = new TW13Calculator10();

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                int[] array1 = numbers.Take(7).ToArray();
                int[] array2 = numbers.Skip(7).Take(9).ToArray();

                var result = calculator.CalculateA(array1, array2);

                TbGetAnswer1.Text = $"Исходные массивы: {result.Original}\nПреобразованный массив: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите двоичные числа через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string[] binaryNumbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                TW13Calculator11 calculator = new TW13Calculator11(binaryNumbers);

                string result = calculator.CalculatorA();

                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите числа через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator12 calculator = new TW13Calculator12();

                var result = calculator.Calculate(numbers);

                TbGetAnswer1.Text = $"{result.Original}\n\n{result.Modified}";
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
                string binaryInput = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(binaryInput))
                {
                    MessageBox.Show("Ошибка: введите двоичное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TW13Calculator13 calculator = new TW13Calculator13();

                var result = calculator.Calculate(binaryInput);

                TbGetAnswer1.Text = $"{result.Original}\n\n{result.Modified}";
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите двоичные числа через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string[] binaryNumbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                TW13Calculator14 calculator = new TW13Calculator14();

                var result = calculator.Calculate(binaryNumbers);

                TbGetAnswer1.Text = $"{result.Original}\n\n{result.Modified}";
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
                TW13Calculator15 calculator = new TW13Calculator15(5);

                string result = calculator.CalculatorA();

                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 12 вещественных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(double.Parse)
                                        .ToArray();

                TW13Calculator16 calculator = new TW13Calculator16(numbers.Length);
                string result = calculator.Calculate(numbers);
                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 15 целых чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator17 calculator = new TW13Calculator17(numbers.Length);
                string result = calculator.Calculate(numbers);
                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 12 вещественных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(double.Parse)
                                        .ToArray();

                TW13Calculator18 calculator = new TW13Calculator18(numbers.Length);
                string result = calculator.Calculate(numbers);
                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 19 целых чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator19 calculator = new TW13Calculator19(numbers.Length);
                string result = calculator.Calculate(numbers);
                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 16 целых чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator20 calculator = new TW13Calculator20(numbers.Length);
                string result = calculator.Calculate(numbers);
                TbGetAnswer1.Text = result;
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 целых чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator21 calculator = new TW13Calculator21();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nИндексы: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 целых чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator22 calculator = new TW13Calculator22();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 двоичных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator23 calculator = new TW13Calculator23();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 двоичных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator24 calculator = new TW13Calculator24();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 двоичных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator25 calculator = new TW13Calculator25();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 10 двоичных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator26 calculator = new TW13Calculator26();
                var result = calculator.CalculateA(numbers);

                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 11 вещественных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(double.Parse)
                                        .ToArray();

                TW13Calculator27 calculator = new TW13Calculator27();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 11 вещественных чисел через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(double.Parse)
                                        .ToArray();

                TW13Calculator28 calculator = new TW13Calculator28();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 2 двоичных числа через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator29 calculator = new TW13Calculator29();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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
                string input = InputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Ошибка: введите 3 целых числа через пробел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();

                TW13Calculator30 calculator = new TW13Calculator30();
                var result = calculator.CalculateA(numbers);
                TbGetAnswer1.Text = $"Исходный массив: {result.Original}\nРезультат: {result.Modified}";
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