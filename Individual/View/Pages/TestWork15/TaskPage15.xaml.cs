using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes;
using WpfSolution.Core;
using TerminalSolution.Classes.TW15Classes;
using System.Linq;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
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

namespace WpfSolution.View.Pages.TestWork15
{
    public partial class TaskPage15 : Page
    {
        private int _currentTaskNumber;

        public TaskPage15(int taskNumber)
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
            TbTaskDescription.Text = taskNumber switch
            {
                1 => "Задание №1: Введите массив символов из 10 элементов. Замените символы-цифры на символ ' * '.",
                2 => "Задание №2: Введите массив символов из 11 элементов. Переведите все строчные буквы-символы в верхний регистр.",
                3 => "Задание №3: Введите массив символов из 12 элементов. Замените каждый символ-цифру на символ '!'.",
                4 => "Задание №4: Ввести массив из 10 символов. Если символ массива является прописной буквой латинского алфавита (т. е. буквой от ‘а’ до ‘z’), замените символ, стоящий перед прописной буквой на пробел.",
                5 => "Задание №5: Введите массив символов из 15 элементов. Измените регистр символа: прописные заменить на строчные, а строчные на прописные.",
                6 => "Задание №6: Дана матрица символов размером 2×6. Сколько раз среди данных символов встречаются символы +, -, *.",
                7 => "Задание №7: Введите массив символов из 15 элементов. Подсчитать количество гласных русских букв.",
                8 => "Задание №8: Дан массив символов, среди которых есть символ двоеточие ‘:’. Определить, сколько символов ему предшествует.",
                9 => "Задание №9: Дан массив символов, содержащий английский текст. Найти количество слов, начинающихся с буквы b.",
                10 => "Задание №10: Дан массив символов. Подсчитать, сколько в нем букв r, k, t.",
                11 => "Задание №11: Дан массив символов. Определить, сколько в нем символов '*’, ‘,’ ‘.’.",
                12 => "Задание №12: Дан массив символов, среди которых есть символ '#’. Определить, сколько символов стоит после него.",
                13 => "Задание №13: Дан массив символов. Определить, сколько раз входит в него группа букв abc.",
                14 => "Задание №14: Дан массив символов. Заменить все двоеточия на точку с запятой. Подсчитать количество замен.",
                15 => "Задание №15: Дан массив символов. Удалить символ «двоеточие» и подсчитать количество удаленных символов.",
                16 => "Задание №16: Дан массив символов. Удалить часть текста, заключенного в скобки (вместе со скобками).",
                17 => "Задание №17: Дан массив символов, в котором есть один символ $. Подсчитать количество символов до этого символа и после него.",
                18 => "Задание №18: Из заданной символьной строки выбрать те символы, которые встречаются в ней только один раз, в том порядке, в котором они встречаются в тексте.",
                19 => "Задание №19: Дан массив символов. Проверить, одинаковое ли число открывающихся и закрывающихся квадратных скобок в данной строке.",
                20 => "Задание №20: Дана матрица символов размером 3×4. Подсчитать, сколько раз среди символов строки встречается символ @.",
                21 => "Задание №21: Дана матрица символов размером 5×4. Сколько раз среди данных символов встречается символ + и сколько раз символ *.",
                22 => "Задание №22: Введите массив символов из 12 элементов. Удвоить все коды символов массива.",
                23 => "Задание №23: Дана матрица символов размером 3×4. Сколько раз среди данных символов встречаются цифры? Заменить цифры на символ !.",
                24 => "Задание №24: Дана матрица символов размером 5×5. Создать строку только из латинских букв.",
                25 => "Задание №25: Дана матрица символов размером 5×5. Упорядочить символы строк по возрастанию их кода.",
                26 => "Задание №26: Дана матрица символов размером 4×4. Определить сумму кодов символов элементов главной диагонали.",
                27 => "Задание №27: Дана матрица символов размером 5×5. Определить символ с наибольшим кодом.",
                28 => "Задание №28: Дан массив символов. Заменить в нем каждую точку многоточнем (тремя точками).",
                29 => "Задание №29: Введите массив символов, состоящий из английских слов и пробелов. Упорядочить данный массив английских слов по алфавиту.",
                30 => "Задание №30: Дана матрица символов размером 5×7. Определить сумму цифр в матрице.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void UpdateAnswerPanelsVisibility(int taskNumber)
        {
            int[] tasksWithTwoOutputs = { 6, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 23, 24, 25, 26, 27, 28, 30 };

            if (tasksWithTwoOutputs.Contains(taskNumber))
            {
                SingleAnswerPanel.Visibility = Visibility.Collapsed;
                DualAnswerPanel.Visibility = Visibility.Visible;

                TbGetAnswer1_Dual.Text = TbGetAnswer1.Text;

                Storyboard showPanel = (Storyboard)FindResource("ShowAnswerPanel1");
                showPanel.Begin(DualAnswerPanel);
            }
            else
            {
                DualAnswerPanel.Visibility = Visibility.Collapsed;
                SingleAnswerPanel.Visibility = Visibility.Visible;

                TbGetAnswer1.Text = TbGetAnswer1_Dual.Text;

                Storyboard centerPanel = (Storyboard)FindResource("CenterAnswerPanel1");
                centerPanel.Begin(SingleAnswerPanel);
            }
        }

        private void UpdateInputVisibility(int taskNumber)
        {
            int[] tasksWithInput = { 1, 2, 3, 4, 5, 7, 22, 29 };

            if (tasksWithInput.Contains(taskNumber))
            {
                InputTextBox.Visibility = Visibility.Visible;
                Storyboard showInput = (Storyboard)FindResource("ShowInputAnimation");
                showInput.Begin(InputGrid);
            }
            else
            {
                Storyboard hideInput = (Storyboard)FindResource("HideInputAnimation");
                hideInput.Completed += (s, e) => InputTextBox.Visibility = Visibility.Collapsed;
                hideInput.Begin(InputGrid);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser15());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 30) % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1_Dual.Text = string.Empty;
            TbGetAnswer2_Dual.Text = string.Empty;
            TbGetAnswer1.Text = string.Empty;
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 30 + 1;
            LoadTask(_currentTaskNumber);
            TbGetAnswer1_Dual.Text = string.Empty;
            TbGetAnswer2_Dual.Text = string.Empty;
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
            }
        }

        private void ProcessTask1()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 10 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator1 calculator = new TW15Calculator1();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 11 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator2 calculator = new TW15Calculator2();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 12 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator3 calculator = new TW15Calculator3();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 10 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator4 calculator = new TW15Calculator4();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 15 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator5 calculator = new TW15Calculator5();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator6 calculator = new TW15Calculator6();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 15 символов через пробел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator7 calculator = new TW15Calculator7();
                string result = calculator.CalculatorA(InputTextBox.Text);
                TbGetAnswer1.Text = result;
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
                TW15Calculator8 calculator = new TW15Calculator8();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator9 calculator = new TW15Calculator9();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator10 calculator = new TW15Calculator10();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator11 calculator = new TW15Calculator11();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator12 calculator = new TW15Calculator12();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator13 calculator = new TW15Calculator13();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator14 calculator = new TW15Calculator14();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator15 calculator = new TW15Calculator15();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                var calculator = new TW15Calculator16();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                var calculator = new TW15Calculator17();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                var calculator = new TW15Calculator18();
                var (original, modified) = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = original;
                TbGetAnswer2_Dual.Text = modified;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask19()
        {
            try
            {
                var calculator = new TW15Calculator19();
                var result = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask20()
        {
            try
            {
                var calculator = new TW15Calculator20();
                (string original, string modified) = calculator.CalculateA();

                TbGetAnswer1_Dual.Text = original;
                TbGetAnswer2_Dual.Text = modified;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask21()
        {
            try
            {
                TW15Calculator21 calculator = new TW15Calculator21();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите 12 символов через пробел", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator22 calculator = new TW15Calculator22();
                var result = calculator.CalculateA(InputTextBox.Text);

                TbGetAnswer1.Text = result.Original + "\n\n" + result.Modified;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask23()
        {
            try
            {
                TW15Calculator23 calculator = new TW15Calculator23();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator24 calculator = new TW15Calculator24();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator25 calculator = new TW15Calculator25();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator26 calculator = new TW15Calculator26();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator27 calculator = new TW15Calculator27();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                TW15Calculator28 calculator = new TW15Calculator28();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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
                if (string.IsNullOrWhiteSpace(InputTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите текст", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TW15Calculator29 calculator = new TW15Calculator29();
                var result = calculator.CalculateA(InputTextBox.Text);
                TbGetAnswer1.Text = result.Modified;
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
                TW15Calculator30 calculator = new TW15Calculator30();
                var result = calculator.CalculateA();
                TbGetAnswer1_Dual.Text = result.Original;
                TbGetAnswer2_Dual.Text = result.Modified;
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