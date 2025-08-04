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
using WpfSolution.View.Pages.TestWork15;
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

namespace WpfSolution.View.Pages.TestWork16
{
    public partial class TaskPageChooser16 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;

        public TaskPageChooser16()
        {
            InitializeComponent();
            _tasks = new List<string>
            {
                "Задание №1: Дан файл f, компоненты которого являются действительными числами. Найти произведение компонент файла.",
                "Задание №2: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g сначала шли положительные, потом отрицательные числа.",
                "Задание №3: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, являющиеся точными квадратами.",
                "Задание №4: Дан файл f, компоненты которого являются действительными числами. Найти сумму наибольшего и наименьшего из значений компонент.",
                "Задание №5: Дан файл, содержащий различные даты. Каждая дата - это число, месяц года. Найти год с наибольшим количеством дат и напечатать его номер.",
                "Задание №6: Дан файл f, компоненты которого являются действительными числами. Найти модуль суммы и квадрат произведения компонент файла.",
                "Задание №7: Дан файл f, компоненты которого являются действительными числами. Найти разность первой и последней компонент файла.",
                "Задание №8: Дан файл f, компоненты которого являются целыми числами. Найти количество чётных чисел среди компонент.",
                "Задание №9: Дан символьный файл f. Получить копию файла в файле g.",
                "Задание №10: Даны символьные файлы f и g. Переплести их с сохранением порядка следования компонент в файл h (чередовать компоненты из f и g). Использовать вспомогательный файл.",
                "Задание №11: Дан файл f, компоненты которого являются действительными числами. Найти сумму компонент файла.",
                "Задание №12: Дан символьный файл f, в файле не менее двух компонент. Определить, являются ли два первых символа файла цифрами. Если да, то установить, является ли число, образованное этими цифрами, чётным.",
                "Задание №13: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, являющиеся чётными числами.",
                "Задание №14: Дан файл f, компоненты которого являются действительными числами. Найти наибольшее из значений модулей компонент с чётными номерами.",
                "Задание №15: Дан файл f, компоненты которого являются действительными числами. Найти последнюю компоненту файла.",
                "Задание №16: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти все весенние даты (март, апрель, май).",
                "Задание №17: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, делящиеся на 3 и не делящиеся на 7.",
                "Задание №18: Дан файл f, компоненты которого являются действительными числами. Найти наименьшее из значений компонент с чётными номерами.",
                "Задание №19: Записать в файл g все чётные числа файла f, а в файл h все нечётные. Порядок следования чисел сохраняется.",
                "Задание №20: Дан символьный файл f. Записать в файл g компоненты файла f в обратном порядке.",
                "Задание №21: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти самую позднюю дату.",
                "Задание №22: Даны символьные файлы f и g. Записать в файл h сначала компоненты файла f, затем компоненты файла g с сохранением порядка.",
                "Задание №23: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g не было двух соседних чисел с одним знаком.",
                "Задание №24: Дан файл f, компоненты которого являются целыми числами. Найти количество квадратов нечётных чисел среди компонент.",
                "Задание №25: Дан файл f, компоненты которого являются действительными числами. Найти сумму квадратов компонент файла.",
                "Задание №26: Дан файл f, компоненты которого являются действительными числами. Найти разность кубов компонент файла.",
                "Задание №27: Дан файл f, компоненты которого являются целыми числами. Найти количество удвоенных нечётных чисел среди компонент.",
                "Задание №28: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g числа шли в следующем порядке: два положительных, два отрицательных, два положительных, два отрицательных и т.д. (предполагается, что число компонент в файле f делится на 4).",
                "Задание №29: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти самую раннюю дату.",
                "Задание №30: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g сначала шли нечетные, потом четные числа.",
                "Задание №31: В первом файле хранится k матриц размерности m x n, во втором - l матриц размерности m x n. Те матрицы из первого файла, у которых a_0 = 0, перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                "Задание №32: В первом файле хранится k матриц размерности m x n, во втором l матриц размерности m x n. Убрать из файла, в котором больше матриц, лишние матрицы в третий файл. Вывести на экран содержимое первого файла; второго файла; третьего файла.",
                "Задание №33: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m x n, вторая размерности m x l. Получить k произведений соответствующих матриц и записать их во второй файл. Вывести на экран содержимое первого и второго файлов.",
                "Задание №34: В первом файле хранится k матриц размерности m x n, во втором l матриц размерности m x n. Добавить во второй файл те матрицы из первого, которых нет во втором. Вывести на экран содержимое первого и второго файлов.",
                "Задание №35: В первом файле хранится k матриц из n строк и n+1 столбцов каждая (последний столбец - столбец свободных членов). Во втором файле хранится k векторов - результатов решений соответствующих систем ЛАУ с матрицами из первого файла. Вывести на экран покомпонентно исходную систему уравнений и результат, проверив его предварительно; добавить в файлы новые данные; удалить ненужную информацию.",
                "Задание №36: В файле хранится k матриц размерности m×n. Для каждой матрицы из файла вычислить сумму её положительных четных элементов. Все матрицы с четными суммами записать в другой файл, заменив их в исходном файле единичными матрицами. Вывести на экран содержимое первого и второго файлов.",
                "Задание №37: В первом файле хранится k матриц размерности m×n, во втором - l матриц размерности m×n. Поменять местами все нечетные (по порядковому номеру в файле) матрицы из первого и второго файлов (до конца меньшего из файлов). Вывести на экран содержимое первого и второго файлов.",
                "Задание №38: В первом файле хранится k квадратных матриц порядка n, во втором – l квадратных матриц. Если k≠l, то в файл с меньшим числом матриц добавить в конец файла недостающее количество единичных матриц. Вывести на экран содержимое первого и второго файлов.",
                "Задание №39: В файле хранится k матриц размерности n×n. Для каждой матрицы из файла вычислить сумму её диагональных элементов. Все матрицы с нечетными суммами записать в другой файл, заменив их в исходном файле транспонированными матрицами. Вывести на экран содержимое первого и второго файлов.",
                "Задание №40: В первом файле хранится k квадратных матриц. Записать в другой файл из исходного файла все симметрические матрицы (A=A′), в третий файл – остальные. Вывести на экран содержимое первого, второго и третьего файлов.",
                "Задание №41: В первом файле хранится k матриц размерности m ×n, во втором – k матриц размерности m × l. Получить k произведений соответствующих матриц из первого и второго файлов и записать их в третий файл в виде компонент структуры, где каждая компонента содержит три матрицы: а) первая размерности m x n из первого файла; б) вторая размерности m × 1 из второго файла; в) третья, матрица размерности m × 1, результат произведения. Вывести на экран содержимое первого и второго файлов.",
                "Задание №42: В первом файле хранится k матриц порядка m × n, во втором - l матриц. Поменять местами все нечетные (1, 3, 5,… по порядковому номеру в файле) матрицы из первого файла с четными матрицами (0, 2, 4, …) второго файла (до конца меньшего из файлов). Оставшиеся в большем файле матрицы переписать в третий файл. Вывести на экран содержимое первого и второго файлов.",
                "Задание №43: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Те матрицы из первого файла, сумма элементов главной диагонали которых равна 5, перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                "Задание №44: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Убрать из файла, в котором меньше матриц, лишние матрицы в третий файл. Вывести на экран содержимое первого файла; второго файла; третьего файла.",
                "Задание №45: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m × n, вторая размерности m × l. Получить k сумму соответствующих матриц и записать их во второй файл. Вывести на экран содержимое первого и второго файлов.",
                "Задание №46: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Добавить во второй файл те матрицы, определитель которых равен 5. Вывести на экран содержимое первого и второго файлов.",
                "Задание №47: В первом файле хранится k матриц из n строк и n+1 столбцов каждая (последний столбец - столбец свободных членов). Во втором файле хранится k векторов. Вывести на экран скалярное произведения k матриц на соответствующие вектора, результат, проверив его предварительно, добавить в файлы новые данные, удалить ненужную информацию.",
                "Задание №48: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить сумму её отрицательных нечетных элементов. Все матрицы с нечетными суммами записать в другой файл, заменив их в исходном файле единичными матрицами. Вывести на экран содержимое первого и второго файлов.",
                "Задание №49: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Поменять местами все четные (по порядковому номеру в файле) матрицы из первого и второго файлов (до конца меньшего из файлов). Вывести на экран содержимое первого и второго файлов.",
                "Задание №50: В первом файле хранится k квадратных матриц порядка n, во втором – l квадратных матриц. Если k≠l, то в файл с большим числом матриц добавить в начало файла недостающее количество единичных матриц. Вывести на экран содержимое первого и второго файлов.",
                "Задание №51: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить разность её диагональных элементов. Все матрицы с четными разностями записать в другой файл, заменив их в исходном файле обратными матрицами. Вывести на экран содержимое первого и второго файлов.",
                "Задание №52: В первом файле хранится k квадратных матриц. Записать в другой файл из исходного файла все обратные матрицы (A = A^(-1)), в третий файл – остальные. Вывести на экран содержимое первого, второго и третьего файлов.",
                "Задание №53: В первом файле хранится k матриц размерности m × n, во втором – k матриц размерности m × l. Получить k разность соответствующих матриц из первого и второго файлов и записать их в третий файл в виде компонент структуры, где каждая компонента содержит три матрицы: первая размерности m × n из первого файла; вторая размерности m × l из второго файла; третья, матрица размерности m × l, результат произведения. Вывести на экран содержимое первого и второго файлов.",
                "Задание №54: В первом файле хранится k матриц порядка m × n, во втором - l матриц. Поменять местами все четные (2, 4, 6… по порядковому номеру в файле) матрицы из первого файла с нечетными матрицами (1, 3, 5, …) второго файла (до конца меньшего из файлов). Оставшиеся в меньшем файле матрицы переписать в третий файл. Вывести на экран содержимое первого и второго файлов.",
                "Задание №55: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Те матрицы из первого файла, у которых сумма первой строки больше 5 перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                "Задание №56: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Записать в третий файл перемножение матриц k. Вывести на экран содержимое первого, второго и третьего файлов.",
                "Задание №57: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m × n, вторая размерности m × l. Записать в третий файл все матрицы, в которых первый столбец равен m × l. Вывести на экран содержимое первого, второго и третьего файлов.",
                "Задание №58: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Добавить во второй файл те матрицы, главные диагонали которых равны. Вывести на экран содержимое первого и второго файлов.",
                "Задание №59: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить скалярное произведение ее диагоналей. Все матрицы, у которых произведение больше 15, записать в другой файл. Вывести на экран содержимое первого и второго файлов.",
                "Задание №60: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Диагонали матриц из второго файла заменить диагонали k матриц размерности m × n у которых первый элемент равен 5 матрицы. Вывести на экран содержимое первого и второго файлов."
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
                ConnectionCore.CoreFrame.Navigate(new TaskPage16(taskNumber));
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