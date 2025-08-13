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
using System.Windows.Shapes;

namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        private UsersStorage usersStorage { get; } = new UsersStorage();
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void Authorize_Button_Click(object sender, RoutedEventArgs e)
        {
            var login = loginAuthorization_TextBox.Text;
            var password = passwordAuthorization_TextBox.Text;
            var rememberMe = rememberMe_Checkbox.IsChecked.Value;
            var user = new User(login, password, true, rememberMe);
            bool result = usersStorage.SignIn(user);
            if (result)
                Close();

        }
    }
}
