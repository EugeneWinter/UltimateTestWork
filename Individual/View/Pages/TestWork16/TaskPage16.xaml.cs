using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TerminalSolution.Classes.TW16Classes;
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
    public partial class TaskPage16 : Page
    {
        private int _currentTaskNumber;

        public TaskPage16(int taskNumber)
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
                1 => "Задание №1: Дан файл f, компоненты которого являются действительными числами. Найти произведение компонент файла.",
                2 => "Задание №2: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g сначала шли положительные, потом отрицательные числа.",
                3 => "Задание №3: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, являющиеся точными квадратами.",
                4 => "Задание №4: Дан файл f, компоненты которого являются действительными числами. Найти сумму наибольшего и наименьшего из значений компонент.",
                5 => "Задание №5: Дан файл, содержащий различные даты. Каждая дата - это число, месяц года. Найти год с наибольшим количеством дат и напечатать его номер.",
                6 => "Задание №6: Дан файл f, компоненты которого являются действительными числами. Найти модуль суммы и квадрат произведения компонент файла.",
                7 => "Задание №7: Дан файл f, компоненты которого являются действительными числами. Найти разность первой и последней компонент файла.",
                8 => "Задание №8: Дан файл f, компоненты которого являются целыми числами. Найти количество чётных чисел среди компонент.",
                9 => "Задание №9: Дан символьный файл f. Получить копию файла в файле g.",
                10 => "Задание №10: Даны символьные файлы f и g. Переплести их с сохранением порядка следования компонент в файл h (чередовать компоненты из f и g). Использовать вспомогательный файл.",
                11 => "Задание №11: Дан файл f, компоненты которого являются действительными числами. Найти сумму компонент файла.",
                12 => "Задание №12: Дан символьный файл f, в файле не менее двух компонент. Определить, являются ли два первых символа файла цифрами. Если да, то установить, является ли число, образованное этими цифрами, чётным.",
                13 => "Задание №13: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, являющиеся чётными числами.",
                14 => "Задание №14: Дан файл f, компоненты которого являются действительными числами. Найти наибольшее из значений модулей компонент с чётными номерами.",
                15 => "Задание №15: Дан файл f, компоненты которого являются действительными числами. Найти последнюю компоненту файла.",
                16 => "Задание №16: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти все весенние даты (март, апрель, май).",
                17 => "Задание №17: Дан файл f, компоненты которого являются целыми числами. Получить в файле g все компоненты файла f, делящиеся на 3 и не делящиеся на 7.",
                18 => "Задание №18: Дан файл f, компоненты которого являются действительными числами. Найти наименьшее из значений компонент с чётными номерами.",
                19 => "Задание №19: Записать в файл g все чётные числа файла f, а в файл h все нечётные. Порядок следования чисел сохраняется.",
                20 => "Задание №20: Дан символьный файл f. Записать в файл g компоненты файла f в обратном порядке.",
                21 => "Задание №21: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти самую позднюю дату.",
                22 => "Задание №22: Даны символьные файлы f и g. Записать в файл h сначала компоненты файла f, затем компоненты файла g с сохранением порядка.",
                23 => "Задание №23: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g не было двух соседних чисел с одним знаком.",
                24 => "Задание №24: Дан файл f, компоненты которого являются целыми числами. Найти количество квадратов нечётных чисел среди компонент.",
                25 => "Задание №25: Дан файл f, компоненты которого являются действительными числами. Найти сумму квадратов компонент файла.",
                26 => "Задание №26: Дан файл f, компоненты которого являются действительными числами. Найти разность кубов компонент файла.",
                27 => "Задание №27: Дан файл f, компоненты которого являются целыми числами. Найти количество удвоенных нечётных чисел среди компонент.",
                28 => "Задание №28: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g числа шли в следующем порядке: два положительных, два отрицательных, два положительных, два отрицательных и т.д. (предполагается, что число компонент в файле f делится на 4).",
                29 => "Задание №29: Дан файл, содержащий различные даты. Каждая дата - это число, месяц и год. Найти самую раннюю дату.",
                30 => "Задание №30: Дан файл f, компоненты которого являются целыми числами. Никакая из компонент файла не равна нулю. Файл f содержит столько же отрицательных чисел, сколько и положительных. Используя вспомогательный файл h, переписать компоненты файла f в файл g так, чтобы в файле g сначала шли нечетные, потом четные числа.",
                31 => "Задание №31: В первом файле хранится k матриц размерности m x n, во втором - l матриц размерности m x n. Те матрицы из первого файла, у которых a_0 = 0, перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                32 => "Задание №32: В первом файле хранится k матриц размерности m x n, во втором l матриц размерности m x n. Убрать из файла, в котором больше матриц, лишние матрицы в третий файл. Вывести на экран содержимое первого файла; второго файла; третьего файла.",
                33 => "Задание №33: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m x n, вторая размерности m x l. Получить k произведений соответствующих матриц и записать их во второй файл. Вывести на экран содержимое первого и второго файлов.",
                34 => "Задание №34: В первом файле хранится k матриц размерности m x n, во втором l матриц размерности m x n. Добавить во второй файл те матрицы из первого, которых нет во втором. Вывести на экран содержимое первого и второго файлов.",
                35 => "Задание №35: В первом файле хранится k матриц из n строк и n+1 столбцов каждая (последний столбец - столбец свободных членов). Во втором файле хранится k векторов - результатов решений соответствующих систем ЛАУ с матрицами из первого файла. Вывести на экран покомпонентно исходную систему уравнений и результат, проверив его предварительно; добавить в файлы новые данные; удалить ненужную информацию.",
                36 => "Задание №36: В файле хранится k матриц размерности m×n. Для каждой матрицы из файла вычислить сумму её положительных четных элементов. Все матрицы с четными суммами записать в другой файл, заменив их в исходном файле единичными матрицами. Вывести на экран содержимое первого и второго файлов.",
                37 => "Задание №37: В первом файле хранится k матриц размерности m×n, во втором - l матриц размерности m×n. Поменять местами все нечетные (по порядковому номеру в файле) матрицы из первого и второго файлов (до конца меньшего из файлов). Вывести на экран содержимое первого и второго файлов.",
                38 => "Задание №38: В первом файле хранится k квадратных матриц порядка n, во втором – l квадратных матриц. Если k≠l, то в файл с меньшим числом матриц добавить в конец файла недостающее количество единичных матриц. Вывести на экран содержимое первого и второго файлов.",
                39 => "Задание №39: В файле хранится k матриц размерности n×n. Для каждой матрицы из файла вычислить сумму её диагональных элементов. Все матрицы с нечетными суммами записать в другой файл, заменив их в исходном файле транспонированными матрицами. Вывести на экран содержимое первого и второго файлов.",
                40 => "Задание №40: В первом файле хранится k квадратных матриц. Записать в другой файл из исходного файла все симметрические матрицы (A=A′), в третий файл – остальные. Вывести на экран содержимое первого, второго и третьего файлов.",
                41 => "Задание №41: В первом файле хранится k матриц размерности m ×n, во втором – k матриц размерности m × l. Получить k произведений соответствующих матриц из первого и второго файлов и записать их в третий файл в виде компонент структуры, где каждая компонента содержит три матрицы: а) первая размерности m x n из первого файла; б) вторая размерности m × 1 из второго файла; в) третья, матрица размерности m × 1, результат произведения. Вывести на экран содержимое первого и второго файлов.",
                42 => "Задание №42: В первом файле хранится k матриц порядка m × n, во втором - l матриц. Поменять местами все нечетные (1, 3, 5,… по порядковому номеру в файле) матрицы из первого файла с четными матрицами (0, 2, 4, …) второго файла (до конца меньшего из файлов). Оставшиеся в большем файле матрицы переписать в третий файл. Вывести на экран содержимое первого и второго файлов.",
                43 => "Задание №43: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Те матрицы из первого файла, сумма элементов главной диагонали которых равна 5, перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                44 => "Задание №44: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Убрать из файла, в котором меньше матриц, лишние матрицы в третий файл. Вывести на экран содержимое первого файла; второго файла; третьего файла.",
                45 => "Задание №45: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m × n, вторая размерности m × l. Получить k сумму соответствующих матриц и записать их во второй файл. Вывести на экран содержимое первого и второго файлов.",
                46 => "Задание №46: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Добавить во второй файл те матрицы, определитель которых равен 5. Вывести на экран содержимое первого и второго файлов.",
                47 => "Задание №47: В первом файле хранится k матриц из n строк и n+1 столбцов каждая (последний столбец - столбец свободных членов). Во втором файле хранится k векторов. Вывести на экран скалярное произведения k матриц на соответствующие вектора, результат, проверив его предварительно, добавить в файлы новые данные, удалить ненужную информацию.",
                48 => "Задание №48: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить сумму её отрицательных нечетных элементов. Все матрицы с нечетными суммами записать в другой файл, заменив их в исходном файле единичными матрицами. Вывести на экран содержимое первого и второго файлов.",
                49 => "Задание №49: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Поменять местами все четные (по порядковому номеру в файле) матрицы из первого и второго файлов (до конца меньшего из файлов). Вывести на экран содержимое первого и второго файлов.",
                50 => "Задание №50: В первом файле хранится k квадратных матриц порядка n, во втором – l квадратных матриц. Если k≠l, то в файл с большим числом матриц добавить в начало файла недостающее количество единичных матриц. Вывести на экран содержимое первого и второго файлов.",
                51 => "Задание №51: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить разность её диагональных элементов. Все матрицы с четными разностями записать в другой файл, заменив их в исходном файле обратными матрицами. Вывести на экран содержимое первого и второго файлов.",
                52 => "Задание №52: В первом файле хранится k квадратных матриц. Записать в другой файл из исходного файла все обратные матрицы (A = A^(-1)), в третий файл – остальные. Вывести на экран содержимое первого, второго и третьего файлов.",
                53 => "Задание №53: В первом файле хранится k матриц размерности m × n, во втором – k матриц размерности m × l. Получить k разность соответствующих матриц из первого и второго файлов и записать их в третий файл в виде компонент структуры, где каждая компонента содержит три матрицы: первая размерности m × n из первого файла; вторая размерности m × l из второго файла; третья, матрица размерности m × l, результат произведения. Вывести на экран содержимое первого и второго файлов.",
                54 => "Задание №54: В первом файле хранится k матриц порядка m × n, во втором - l матриц. Поменять местами все четные (2, 4, 6… по порядковому номеру в файле) матрицы из первого файла с нечетными матрицами (1, 3, 5, …) второго файла (до конца меньшего из файлов). Оставшиеся в меньшем файле матрицы переписать в третий файл. Вывести на экран содержимое первого и второго файлов.",
                55 => "Задание №55: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Те матрицы из первого файла, у которых сумма первой строки больше 5 перенести в конец второго файла. Вывести на экран содержимое первого и второго файлов.",
                56 => "Задание №56: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Записать в третий файл перемножение матриц k. Вывести на экран содержимое первого, второго и третьего файлов.",
                57 => "Задание №57: Файл состоит из k компонент структуры, где каждая компонента содержит две матрицы: первая размерности m × n, вторая размерности m × l. Записать в третий файл все матрицы, в которых первый столбец равен m × l. Вывести на экран содержимое первого, второго и третьего файлов.",
                58 => "Задание №58: В первом файле хранится k матриц размерности m × n, во втором l матриц размерности m × n. Добавить во второй файл те матрицы, главные диагонали которых равны. Вывести на экран содержимое первого и второго файлов.",
                59 => "Задание №59: В файле хранится k матриц размерности m × n. Для каждой матрицы из файла вычислить скалярное произведение ее диагоналей. Все матрицы, у которых произведение больше 15, записать в другой файл. Вывести на экран содержимое первого и второго файлов.",
                60 => "Задание №60: В первом файле хранится k матриц размерности m × n, во втором - l матриц размерности m × n. Диагонали матриц из второго файла заменить диагонали k матриц размерности m × n у которых первый элемент равен 5 матрицы. Вывести на экран содержимое первого и второго файлов.",
                _ => "Опаньки, вас тут быть не должно",
            };
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(InnerGrid);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser16());
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = (_currentTaskNumber - 2 + 60) % 60 + 1;
            LoadTask(_currentTaskNumber);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentTaskNumber = _currentTaskNumber % 60 + 1;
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
                case 31:
                    ProcessTask31();
                    break;
                case 32:
                    ProcessTask32();
                    break;
                case 33:
                    ProcessTask33();
                    break;
                case 34:
                    ProcessTask34();
                    break;
                case 35:
                    ProcessTask35();
                    break;
                case 36:
                    ProcessTask36();
                    break;
                case 37:
                    ProcessTask37();
                    break;
                case 38:
                    ProcessTask38();
                    break;
                case 39:
                    ProcessTask39();
                    break;
                case 40:
                    ProcessTask40();
                    break;
                case 41:
                    ProcessTask41();
                    break;
                case 42:
                    ProcessTask42();
                    break;
                case 43:
                    ProcessTask43();
                    break;
                case 44:
                    ProcessTask44();
                    break;
                case 45:
                    ProcessTask45();
                    break;
                case 46:
                    ProcessTask46();
                    break;
                case 47:
                    ProcessTask47();
                    break;
                case 48:
                    ProcessTask48();
                    break;
                case 49:
                    ProcessTask49();
                    break;
                case 50:
                    ProcessTask50();
                    break;
                case 51:
                    ProcessTask51();
                    break;
                case 52:
                    ProcessTask52();
                    break;
                case 53:
                    ProcessTask53();
                    break;
                case 54:
                    ProcessTask54();
                    break;
                case 55:
                    ProcessTask55();
                    break;
                case 56:
                    ProcessTask56();
                    break;
                case 57:
                    ProcessTask57();
                    break;
                case 58:
                    ProcessTask58();
                    break;
                case 59:
                    ProcessTask59();
                    break;
                case 60:
                    ProcessTask60();
                    break;
            }
        }

        private void ProcessTask1()
        {
            try
            {
                var calculator = new TW16Calculator1();
                string result = calculator.CalculateProduct();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator2();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator3();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator4();
                string result = calculator.CalculateMinMaxSum();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator5();
                string result = calculator.FindYearWithMostDates();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator6();
                string result = calculator.Calculate();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator7();
                string result = calculator.CalculateDifference();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator8();
                string result = calculator.CountEvenNumbers();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator9();
                string result = calculator.CopyFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator10();
                string result = calculator.InterleaveFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator11();
                string result = calculator.CalculateSum();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator12();
                string result = calculator.CheckFirstTwoChars();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator13();
                string result = calculator.FilterEvenNumbers();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator14();
                string result = calculator.FindMaxAbsoluteEvenPosition();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator15();
                string result = calculator.GetLastComponent();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator16();
                string result = calculator.FindSpringDates();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator17();
                string result = calculator.FilterNumbers();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator18();
                string result = calculator.FindMinEvenPosition();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator19();
                string result = calculator.SeparateEvenOdd();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator20();
                string result = calculator.ReverseFileContent();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator21();
                string result = calculator.ProcessDates();

                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator22();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator23();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator24();
                string result = calculator.CountOddSquares();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator25();
                string result = calculator.CalculateSumOfSquares();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator26();
                string result = calculator.CalculateCubeDifference();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator27();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator28();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator29();
                string result = calculator.FindEarliestDate();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var calculator = new TW16Calculator30();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask31()
        {
            try
            {
                var calculator = new TW16Calculator31();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask32()
        {
            try
            {
                var calculator = new TW16Calculator32();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask33()
        {
            try
            {
                var calculator = new TW16Calculator33();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask34()
        {
            try
            {
                var calculator = new TW16Calculator34();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask35()
        {
            try
            {
                var calculator = new TW16Calculator35();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask36()
        {
            try
            {
                var calculator = new TW16Calculator36();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask37()
        {
            try
            {
                var calculator = new TW16Calculator37();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask38()
        {
            try
            {
                var calculator = new TW16Calculator38();
                string result = calculator.ProcessFiles();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask39()
        {
            try
            {
                var calculator = new TW16Calculator39();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessTask40()
        {
            try
            {
                var calculator = new TW16Calculator40();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask41()
        {
            try
            {
                var calculator = new TW16Calculator41();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask42()
        {
            try
            {
                var calculator = new TW16Calculator42();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask43()
        {
            try
            {
                var calculator = new TW16Calculator43();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask44()
        {
            try
            {
                var calculator = new TW16Calculator44();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask45()
        {
            try
            {
                var calculator = new TW16Calculator45();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask46()
        {
            try
            {
                var calculator = new TW16Calculator46();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask47()
        {
            try
            {
                var calculator = new TW16Calculator47();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask48()
        {
            try
            {
                var calculator = new TW16Calculator48();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask49()
        {
            try
            {
                var calculator = new TW16Calculator49();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask50()
        {
            try
            {
                var calculator = new TW16Calculator50();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask51()
        {
            try
            {
                var calculator = new TW16Calculator51();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask52()
        {
            try
            {
                var calculator = new TW16Calculator52();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask53()
        {
            try
            {
                var calculator = new TW16Calculator53();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask54()
        {
            try
            {
                var calculator = new TW16Calculator54();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask55()
        {
            try
            {
                var calculator = new TW16Calculator55();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask56()
        {
            try
            {
                var calculator = new TW16Calculator56();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask57()
        {
            try
            {
                var calculator = new TW16Calculator57();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask58()
        {
            try
            {
                var calculator = new TW16Calculator58();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask59()
        {
            try
            {
                var calculator = new TW16Calculator59();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ProcessTask60()
        {
            try
            {
                var calculator = new TW16Calculator60();
                string result = calculator.ProcessFile();
                MessageBox.Show(result, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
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