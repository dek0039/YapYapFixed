using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using YapYap.Service;
using System.Diagnostics;

namespace YapYap.Views
{
    public sealed partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;

            string bio = BioInput.Text.Trim();
            string username = UserNameInput.Text.Trim();
            string password = PasswordInput.Password;
            string confirm = ConfirmInput.Password;

            if (string.IsNullOrWhiteSpace(bio) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowError("All fields are required");
                return;
            }

            if (password != confirm)
            {
                ShowError("Passwords do not match");
                return;
            }
            Debug.WriteLine("Hello from WinUI!");
            try
            {
                var response = await App.ApiService.RegisterAsync(
                    name: username,
                    password: password,
                    bio: bio, //  fix pls
                    statusId: 1
                );

            

                Frame.Navigate(typeof(LoginPage));
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void GoToLoginPage(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LoginPage));
        }
    }
}