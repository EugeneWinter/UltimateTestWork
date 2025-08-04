using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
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
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;
using WpfSolution.View.Pages.Tetris;

namespace WpfSolution.View.Pages
{
    public partial class TWChooser : Page
    {
        public TWChooser()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var storyboard = (Storyboard)Resources["PageEnterTransition"];
            storyboard.Begin(this);
        }

        private void PracticalWorkButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                string buttonName = button.Name;
                int workNumber = int.Parse(buttonName.Replace("PracticalWorkButton", ""));

                var storyboard = (Storyboard)Resources["PageTransition"];
                storyboard.Completed += (s, _) => NavigateToPracticalWork(workNumber);
                storyboard.Begin(this);
            }
        }

        private void NavigateToPracticalWork(int workNumber)
        {
            Page practicalWorkPage = null;

            switch (workNumber)
            {
                case 1:
                    practicalWorkPage = new TaskPageChooser1();
                    break;
                case 2:
                    practicalWorkPage = new TaskPageChooser2();
                    break;
                case 3:
                    practicalWorkPage = new TaskPageChooser3();
                    break;
                case 4:
                    practicalWorkPage = new TaskPageChooser4();
                    break;
                case 5:
                    practicalWorkPage = new TaskPageChooser5();
                    break;
                case 6:
                    practicalWorkPage = new TaskPageChooser6();
                    break;
                case 7:
                    practicalWorkPage = new TaskPageChooser7();
                    break;
                case 8:
                    practicalWorkPage = new TaskPageChooser8();
                    break;
                case 9:
                    practicalWorkPage = new TaskPageChooser9();
                    break;
               case 10:
                    practicalWorkPage = new TaskPageChooser10();
                    break;
                case 11:
                    practicalWorkPage = new TaskPageChooser11();
                    break;
                case 12:
                    practicalWorkPage = new TaskPageChooser12();
                    break;
                case 13:
                    practicalWorkPage = new TaskPageChooser13();
                    break;
                case 14:
                    practicalWorkPage = new TaskPageChooser14();
                    break;
                case 15:
                    practicalWorkPage = new TaskPageChooser15();
                    break;
                case 16:
                    practicalWorkPage = new TaskPageChooser16();
                    break;
                case 17:
                    practicalWorkPage = new TaskPageChooser17();
                    break;
                case 18:
                    practicalWorkPage = new TetrisPage();
                    break;

                default:
                    MessageBox.Show("Страница не найдена.");
                    return;
            }

            NavigationService.Navigate(practicalWorkPage);
        }
    }
}