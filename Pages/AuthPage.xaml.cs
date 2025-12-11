using Sergeev_Kiku_UP2_322;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sergeev_Kiku_UP2_322.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private User currentUser;
        public AuthPage()
        {
            InitializeComponent();
        }

        private void buttonauth_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(logintextbox.Text) || string.IsNullOrEmpty(passwordbox.Password))
            {
                MessageBox.Show("Введите логин или пароль");
                return;
            }

            using (var db = new Entities())
            {
                var user = db.Users.AsNoTracking().FirstOrDefault(u => u.user_login == logintextbox.Text && u.user_password == passwordbox.Password);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден");
                }
                else
                {
                    MessageBox.Show("Успешный вход!");
                    NavigationService.Navigate(new Pages.UserPage(user));
                }
            }
        }
    }
}
