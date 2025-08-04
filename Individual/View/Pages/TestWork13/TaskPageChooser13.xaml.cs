using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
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
    public partial class TaskPageChooser13 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser13()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в десятичную систему счисления.",
                "Задание №2: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в восьмеричную систему счисления.",
                "Задание №3: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Составить программу перевода этого числа в шестнадцатеричную систему счисления.",
                "Задание №4: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделенных точкой. Составить программу перевода этого числа в десятичную систему счисления.",
                "Задание №5: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделенных точкой. Составить программу перевода этого числа в восьмеричную систему счисления.",
                "Задание №6: Дано дробное число в двоичной системе счисления, т.е. последовательность цифр 0 и 1, разделенных точкой. Составить программу перевода этого числа в шестнадцатеричную систему счисления.",
                "Задание №7: Ввести массив, состоящий из 15-ти элементов(двузначные целые числа). Изменить разрядность цифр, образующих элементы исходного массива и, таким образом, сформировать новый массив.",
                "Задание №8: Ввести массив, состоящий из 9-ти элементов (девять двузначных чисел в восьмеричной системе счисления). Сформировать новый массив путем перевода значений элементов исходного массива в десятичную систему счисления.   ",
                "Задание №9: Ввести целочисленный массив, состоящий из 7 элементов (семь двузначных чисел). Получить новый массив, состоящий из цифр элементов исходного массива, стоящих в старших разрядах.",
                "Задание №10: Ввести два массива действительных чисел, состоящих из 7 и 9 элементов. Сформировать третий массив из упорядоченных по убыванию значений обоих массивов.",
                "Задание №11: Дан массив, состоящий из 12 двоичных чисел. Удалить элементы, которые встречаются более двух раз.",
                "Задание №12: Ввести массив, в котором только два одинаковых элемента. Определить их местоположение.",
                "Задание №13: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Осуществить циклический сдвиг элементов массива влево на две позиции. Определить разность исходного и полученного после сдвига числа.",
                "Задание №14: Задан массив в двоичной системе счисления. Упорядочить элементы массива по убыванию. Определить сумму чисел.",
                "Задание №15: Задан массив чисел в двоичной системе счисления. Упорядочить элементы массива по возрастанию. Определить среднее значение чисел.",
                "Задание №16: Задан массив чисел в двоичной системе счисления. Поменять местами максимальный и минимальный элементы.",
                "Задание №17: Дано целое число в двоичной системе счисления, т.е. последовательность цифр 0 и 1. Осуществить циклический сдвиг элементов массива вправо на одну позицию. Определить сумму исходного и полученного после сдвига числа.",
                "Задание №18: Задан целочисленный массив. Определить разность между суммой значений элементов массива на участках, где элементы монотонно возрастают и суммой значений элементов массива на участках, где элементы монотонно убывают.",
                "Задание №19: Задан целочисленный массив. Определить, образуют ли значения его элементов, арифметическую прогрессию. Если 'да' - вывести разность прогрессии, если 'нет' - ответ 'не образуют'.",
                "Задание №20: Задан целочисленный массив. Определить, образуют ли значения его элементов, арифметическую прогрессию. Если 'да' - вывести знаменатель прогрессии, если 'нет' - ответ 'не образуют'.",
                "Задание №21: Задан целочисленный массив. Вывести индексы тех элементов, значения которых больше, чем у стоящих справа от него. Определить количество таких чисел.",
                "Задание №22: Из заданного целочисленного массива вывести номер последнего из тех его элементов, которые удовлетворяют неравенству Ai-1 < Ai < Ai+1. Если таких элементов нет - вывести 'таких нет'.",
                "Задание №23: В заданном массиве двоичных чисел определить количество чисел, стоящих между максимальным и минимальным элементами. Вывести сообщение, если таких чисел нет.  ",
                "Задание №24: В заданном массиве двоичных чисел выполнить циклический сдвиг всех элементов вправо на одну позицию.",
                "Задание №25: В заданном массиве двоичных чисел выполнить циклический сдвиг всех элементов влево на одну позицию. Определить сумму чисел до и после операции сдвига.",
                "Задание №26: В заданном массиве двоичных чисел увеличить значение каждого элемента на двоичное число 1010.",
                "Задание №27: Дан массив вещественных чисел. Определить элемент массива (значение и индекс), который наиболее близок к заданному вещественному числу R.",
                "Задание №28: Дан массив двоичных чисел. Определить элемент массива (значение и индекс), который наиболее удален от заданного двоичного числа D.",
                "Задание №29: Заданы положительное и отрицательное число в двоичной системе (две последовательности нулей и единиц). Составить программу вычисления суммы этих чисел.",
                "Задание №30: Задан целочисленный массив - три десятичных числа. Сформировать массив, состоящий из чисел исходного массива, представленных в двоичной системе счисления."
            };
            LoadTasks(_currentPage);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                string content = clickedButton.Content.ToString();
                MessageBox.Show($"Выбрана {content}", "Меню", MessageBoxButton.OK, MessageBoxImage.Information);

                Storyboard menuSlideOut = (Storyboard)FindResource("MenuSlideOut");
                menuSlideOut.Begin(MenuBorder);
            }
        }

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (MenuBorder.Margin.Left < 0)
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

        private void LoadTasks(int page)
        {
            Task1Text.Text = "";
            Task2Text.Text = "";
            Task3Text.Text = "";
            Task4Text.Text = "";
            Task5Text.Text = "";

            Task1Button.Visibility = Visibility.Collapsed;
            Task2Button.Visibility = Visibility.Collapsed;
            Task3Button.Visibility = Visibility.Collapsed;
            Task4Button.Visibility = Visibility.Collapsed;
            Task5Button.Visibility = Visibility.Collapsed;

            int startIndex = page * 5;
            for (int i = 0; i < 5; i++)
            {
                if (startIndex + i < _tasks.Count)
                {
                    switch (i)
                    {
                        case 0:
                            Task1Text.Text = _tasks[startIndex + i];
                            Task1Button.Visibility = Visibility.Visible;
                            break;
                        case 1:
                            Task2Text.Text = _tasks[startIndex + i];
                            Task2Button.Visibility = Visibility.Visible;
                            break;
                        case 2:
                            Task3Text.Text = _tasks[startIndex + i];
                            Task3Button.Visibility = Visibility.Visible;
                            break;
                        case 3:
                            Task4Text.Text = _tasks[startIndex + i];
                            Task4Button.Visibility = Visibility.Visible;
                            break;
                        case 4:
                            Task5Text.Text = _tasks[startIndex + i];
                            Task5Button.Visibility = Visibility.Visible;
                            break;
                    }
                }
            }
        }

        private void TaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                int taskNumber = int.Parse(clickedButton.Name.Replace("Task", "").Replace("Button", ""));
                NavigateToTask(_currentPage * 5 + taskNumber);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void NavigateToTask(int taskNumber)
        {
            if (ConnectionCore.CoreFrame != null)
            {
                ConnectionCore.CoreFrame.Navigate(new TaskPage13(taskNumber));
            }
            else
            {
                MessageBox.Show("Ошибка навигации: CoreFrame не инициализирован.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TWChooser());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 0)
            {
                _currentPage--;
            }
            else
            {
                _currentPage = (_tasks.Count - 1) / 5;
            }
            LoadTasks(_currentPage);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if ((_currentPage + 1) * 5 < _tasks.Count)
            {
                _currentPage++;
            }
            else
            {
                _currentPage = 0;
            }
            LoadTasks(_currentPage);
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

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            InfoPopup.IsOpen = true;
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