using System.Windows;
using System.Windows.Controls;

namespace WeatherApp
{
    
    public partial class MainWindow : Window
    {
        private UsersStorage usersStorage { get; } = new UsersStorage();
        public MainWindow()
        {
            InitializeComponent();
            weeklyWeather_ListBox.ItemsSource = WeatherInfoStorage.GetWeeklyWeatherInfo();

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            var signInUser = usersStorage.GetSignInUser();
            if (signInUser != null && !signInUser.RememberMe)
            {
                usersStorage.SignOut();
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var signInUser = usersStorage.GetSignInUser();
            if (signInUser !=null)
            {
                Authorized(signInUser);
            }
            else
            {
                UnAuthorized();
            }
        }
        private void Authorized (User user)
        {
            LoginName_Label.Content = user.Login;
            LoginName_Label.Visibility = Visibility.Visible;
            PersonalAccount_Label.Visibility = Visibility.Visible;
            SignOut_Button.Visibility = Visibility.Visible;
            SignIn_Button.Visibility = Visibility.Collapsed;
            Registration_Button.Visibility = Visibility.Collapsed;
        }

        private void UnAuthorized()
        {
            LoginName_Label.Content = "";
            LoginName_Label.Visibility = Visibility.Collapsed;
            PersonalAccount_Label.Visibility = Visibility.Collapsed;
            SignOut_Button.Visibility = Visibility.Hidden;
            SignIn_Button.Visibility = Visibility.Visible;
            Registration_Button.Visibility = Visibility.Visible;
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new RegistrationWindow();
            registrationWindow.ShowDialog();

            var user = usersStorage.GetSignInUser();
            if (user !=null)
            {
                Authorized(user);
            }
            else
            {
                UnAuthorized();
            }
        }

        private void DayOfWeekButton_Click(object sender, RoutedEventArgs e)
        {
            var dayWeather = (sender as Button).DataContext as DayForecastModel;
            Details_Stackpanel.DataContext = dayWeather;
            HourlyForecast_Grid.ItemsSource = dayWeather.hourlyForecasts;
            MonitoringPeriod_Label.Content = $"Weather forecast {dayWeather.Date.AddDays(-3):dd MMMM} - {dayWeather.Date.AddDays(3):dd MMMM}";
        }

        private void SignOut_Button_Click(object sender, RoutedEventArgs e)
        {
            usersStorage.SignOut();
            UnAuthorized();
        }

        private void SignIn_Button_Click(object sender, RoutedEventArgs e)
        {
            var authorizationWindow = new AuthorizationWindow();
            authorizationWindow.ShowDialog();
            var user = usersStorage.GetSignInUser();
            if (user != null)
            {
                Authorized(user);
            }
            else
            {
                UnAuthorized();
            }
        }
    }
}