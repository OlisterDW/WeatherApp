using System.Windows;

namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        private UsersStorage usersStorage { get; } = new UsersStorage();
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Register_Button_Click(object sender, RoutedEventArgs e)
        {
            var login = login_TextBox.Text;
            var password = password_TextBox.Text;
            var confirmPassword = confirmPassword_TextBox.Text;
            if (login == "" || password == "" || confirmPassword =="")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }
            User user = new User(login, password, true, true);

            var existingUser = usersStorage.GetAllUsers().FirstOrDefault(x=>x.Login == user.Login);
            if (existingUser != null)
            {
                MessageBox.Show("Такой пользователь уже существует");
                return;
            }
            usersStorage.Add(user);
            MessageBox.Show("Регистрация успешно завершена");
            Close();
        }
    }
}
