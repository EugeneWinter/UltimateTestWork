using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork16;

namespace WpfSolution.View.Pages
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnTask_Click(object sender, RoutedEventArgs e)
        {
            Storyboard transitionStoryboard = (Storyboard)FindResource("PageTransition");
            transitionStoryboard.Begin(MainGrid);

            await Task.Delay(100);

            ConnectionCore.CoreFrame?.Navigate(new TWChooser());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard enterStoryboard = (Storyboard)FindResource("PageEnterTransition");
            enterStoryboard.Begin(MainGrid);
        }
    }
}