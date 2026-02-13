using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using YapYap.Service;

namespace YapYap.Views
{
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;

            string username = UsernameInput.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username and password are required");
                return;
            }

            try
            {
                var response = await App.ApiService.LoginAsync(username, password);

                App.ApiService.SetAuthToken(response.token);

                App.CurrentUser = response.User;
                App.AuthToken = response.token;

                Frame.Navigate(typeof(MainPage));
            }
            catch (Exception ex)
            {
                ShowError("Invalid username or password");
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(RegisterPage));
        }
    }
}