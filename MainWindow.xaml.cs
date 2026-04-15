using System.Windows;
using DairyApp.DataApp;

namespace DairyApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrameObject.s_frameMain = MainFrame;
            MainFrame.Navigate(new Pages.Authorization());
        }
    }
}