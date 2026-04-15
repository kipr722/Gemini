using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DairyApp.DataApp;

namespace DairyApp.Pages
{
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            if (TBLogin.Text == "" || TBPassword.Password == "")
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            var user = ConnectObject.GetConnect().Users.FirstOrDefault(x => x.UserLogin == TBLogin.Text && x.UserPassword == TBPassword.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            if (user.UserStatus == 1)
            {
                MessageBox.Show("Вы заблокированы");
                return;
            }

            if (new CaptchaWindow().ShowDialog() != true)
            {
                MessageBox.Show("Капча неверна");
                return;
            }

            if (user.UserRole == 1)
                FrameObject.s_frameMain.Navigate(new AdminPage());
            else
                FrameObject.s_frameMain.Navigate(new UserPage());
        }
    }
}