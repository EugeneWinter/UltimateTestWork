using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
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

namespace WpfSolution.View.Pages.TestWork15
{
    public partial class TaskPageChooser15 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser15()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Введите массив символов из 10 элементов. Замените символы-цифры на символ ' * '.",
                "Задание №2: Введите массив символов из 11 элементов. Переведите все строчные буквы-символы в верхний регистр.",
                "Задание №3: Введите массив символов из 12 элементов. Замените каждый символ-цифру на символ '!'.",
                "Задание №4: Ввести массив из 10 символов. Если символ массива является прописной буквой латинского алфавита (т. е. буквой от ‘а’ до ‘z’), замените символ, стоящий перед прописной буквой на пробел.",
                "Задание №5: Введите массив символов из 15 элементов. Измените регистр символа: прописные заменить на строчные, а строчные на прописные.",
                "Задание №6: Дана матрица символов размером 2×6. Сколько раз среди данных символов встречаются символы +, -, *.",
                "Задание №7: Введите массив символов из 15 элементов. Подсчитать количество гласных русских букв.",
                "Задание №8: Дан массив символов, среди которых есть символ двоеточие ‘ :’. Определить, сколько символов ему предшествует.",
                "Задание №9: Дан массив символов, содержащий английский текст. Найти количество слов, начинающихся с буквы b.",
                "Задание №10: Дан массив символов. Подсчитать, сколько в нем букв r, k, t.",
                "Задание №11: Дан массив символов. Определить, сколько в нем символов '*’, ‘,’ ‘.’",
                "Задание №12: Дан массив символов, среди которых есть символ '#’. Определить, сколько символов стоит после него.",
                "Задание №13: Дан массив символов. Определить, сколько раз входит в него группа букв abc.",
                "Задание №14: Дан массив символов. Заменить все двоеточия ( ) на точку с запятой ( ) Подсчитать количество замен.",
                "Задание №15: Дан массив символов. Удалить символ «двоеточие» ( ) и подсчитать количество удаленных символов.",
                "Задание №16: Дан массив символов. Удалить часть текста, заключенного в скобки (вместе со скобками).",
                "Задание №17: Дан массив символов, в котором есть один символ $. Подсчитать количество символов до этого символа и после него.",
                "Задание №18: Из заданной символьной строки выбрать те символы, которые встречаются в ней только один раз, в том порядке, в котором они встречаются в тексте.",
                "Задание №19: Дан массив символов. Проверить, одинаковое ли число открывающихся и закрывающихся квадратных скобок в данной строке.",
                "Задание №20: Дана матрица символов размером 3×4. Подсчитать, сколько раз среди символов строки встречается символ @.",
                "Задание №21: Дана матрица символов размером 5×4. Сколько раз среди данных символов встречается символ + и сколько раз символ *.",
                "Задание №22: Введите массив символов из 12 элементов. Удвоить все коды символов массива.",
                "Задание №23: Дана матрица символов размером 3×4. Сколько раз среди данных символов встречаются цифры? Заменить цифры на символ !.",
                "Задание №24: Дана матрица символов размером 5×5. Создать строку только из латинских букв.",
                "Задание №25: Дана матрица символов размером 5×5. Упорядочить символы строк по возрастанию их кода.",
                "Задание №26: Дана матрица символов размером 4×4. Определить сумму кодов символов элементов главной диагонали.",
                "Задание №27: Дана матрица символов размером 5×5. Определить символ с наибольшим кодом.",
                "Задание №28: Дан массив символов. Заменить в нем каждую точку многоточнем (тремя точками).",
                "Задание №29: Введите массив символов, состоящий из английских слов и пробелов. Упорядочить данный массив английских слов по алфавиту.",
                "Задание №30: Дана матрица символов размером 5×7. Определить сумму цифр в матрице."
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage15(taskNumber));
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