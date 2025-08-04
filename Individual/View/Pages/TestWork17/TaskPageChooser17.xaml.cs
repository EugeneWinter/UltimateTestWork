using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.IO;
using System.Collections.Generic;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages.TestWork17
{
    public partial class TaskPageChooser17 : Page
    {
        private List<string> _tasks;
        private int _currentPage = 0;
        private const int TasksPerPage = 6;

        public TaskPageChooser17()
        {
            InitializeComponent();
            InitializeTasks();
            LoadTasks(_currentPage);
        }

        private void InitializeTasks()
        {
            _tasks = new List<string>
            {
                "Задание №1:",
                "Задание №2:",
                "Задание №3:",
                "Задание №4:",
                "Задание №5:",
                "Задание №6:",
                "Задание №7:",
                "Задание №8:",
                "Задание №9:",
                "Задание №10:",
                "Задание №11:",
                "Задание №12:",
                "Задание №13:",
                "Задание №14:",
                "Задание №15:",
                "Задание №16:",
                "Задание №17:",
                "Задание №18:",
                "Задание №19:",
                "Задание №20:",
                "Задание №21:",
                "Задание №22:",
                "Задание №23:",
                "Задание №24:",
                "Задание №25:",
                "Задание №26:",
                "Задание №27:",
                "Задание №28:",
                "Задание №29:",
                "Задание №30:",
                "Задание №31:",
                "Задание №32:",
                "Задание №33:",
                "Задание №34:",
                "Задание №35:",
                "Задание №36:",
                "Задание №37:",
                "Задание №38:",
                "Задание №39:",
                "Задание №40:",
                "Задание №41:",
                "Задание №42:",
                "Задание №43:",
                "Задание №44:",
                "Задание №45:",
                "Задание №46:",
                "Задание №47:",
                "Задание №48:",
                "Задание №49:",
                "Задание №50:",
                "Задание №51:",
                "Задание №52:",
                "Задание №53:",
                "Задание №54:",
                "Задание №55:",
                "Задание №56:",
                "Задание №57:",
                "Задание №58:",
                "Задание №59:",
                "Задание №60:",
                "Задание №61:",
                "Задание №62:",
                "Задание №63:",
                "Задание №64:",
                "Задание №65:",
                "Задание №66:",
                "Задание №67:",
                "Задание №68:",
                "Задание №69:",
                "Задание №70:",
                "Задание №71:",
                "Задание №72:",
                "Задание №73:",
                "Задание №74:",
                "Задание №75:",
                "Задание №76:",
                "Задание №77:",
                "Задание №78:",
            };
            LoadTasks(_currentPage);
        }

        private void UpdateTaskImage(int taskNumber, Image imageControl)
        {
            try
            {
                string imagePath = Path.Combine("Images", $"{taskNumber}.jpg");

                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath, UriKind.RelativeOrAbsolute);
                    bitmap.EndInit();

                    imageControl.Source = bitmap;
                    imageControl.Visibility = Visibility.Visible;
                }
                else
                {
                    imageControl.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                imageControl.Visibility = Visibility.Collapsed;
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
            Task1Button.Visibility = Visibility.Collapsed;
            Task2Button.Visibility = Visibility.Collapsed;
            Task3Button.Visibility = Visibility.Collapsed;
            Task4Button.Visibility = Visibility.Collapsed;
            Task5Button.Visibility = Visibility.Collapsed;
            Task6Button.Visibility = Visibility.Collapsed;

            int startIndex = page * TasksPerPage;
            int endIndex = Math.Min(startIndex + TasksPerPage, _tasks.Count);

            for (int i = 0; i < TasksPerPage; i++)
            {
                int taskIndex = startIndex + i;
                if (taskIndex < endIndex)
                {
                    switch (i)
                    {
                        case 0:
                            Task1Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task1Image);
                            Task1Button.Visibility = Visibility.Visible;
                            break;
                        case 1:
                            Task2Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task2Image);
                            Task2Button.Visibility = Visibility.Visible;
                            break;
                        case 2:
                            Task3Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task3Image);
                            Task3Button.Visibility = Visibility.Visible;
                            break;
                        case 3:
                            Task4Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task4Image);
                            Task4Button.Visibility = Visibility.Visible;
                            break;
                        case 4:
                            Task5Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task5Image);
                            Task5Button.Visibility = Visibility.Visible;
                            break;
                        case 5:
                            Task6Text.Text = _tasks[taskIndex];
                            UpdateTaskImage(taskIndex + 1, Task6Image);
                            Task6Button.Visibility = Visibility.Visible;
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
                int buttonNumber = int.Parse(clickedButton.Name.Replace("Task", "").Replace("Button", ""));
                int taskNumber = _currentPage * TasksPerPage + buttonNumber;
                NavigateToTask(taskNumber);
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
                    ConnectionCore.CoreFrame.Navigate(new TaskPage17(taskNumber));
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
                    _currentPage = (_tasks.Count - 1) / 6;
                }
                LoadTasks(_currentPage);
            }

            private void BtnNext_Click(object sender, RoutedEventArgs e)
            {
                if ((_currentPage + 1) * 6 < _tasks.Count)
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