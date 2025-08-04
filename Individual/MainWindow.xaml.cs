using System.Windows;
using System.Windows.Input;
using WpfSolution.Core;
using WpfSolution.View.Pages;

namespace WpfSolution
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConnectionCore.CoreFrame = MainFrame;
            MainFrame.Navigate(new MainPage());
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                Application.Current.Shutdown();
        }
    }
}