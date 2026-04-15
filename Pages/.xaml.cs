using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DairyApp.Pages
{
    public partial class CaptchaWindow : Window
    {
        public CaptchaWindow()
        {
            InitializeComponent();
        }

        private void Image_Click(object sender, MouseButtonEventArgs e)
        {
            Image img = (Image)sender;
            int a = (Convert.ToInt32(img.Tag) + 90) % 360;
            img.Tag = a;
            img.RenderTransform = new RotateTransform(a);
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(Img0.Tag) == 0 &&
                Convert.ToInt32(Img1.Tag) == 0 &&
                Convert.ToInt32(Img2.Tag) == 0 &&
                Convert.ToInt32(Img3.Tag) == 0)
                DialogResult = true;
            else
                MessageBox.Show("Капча собрана неверно");
        }
    }
}