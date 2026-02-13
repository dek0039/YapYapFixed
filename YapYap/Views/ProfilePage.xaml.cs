using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using YapYap.Models;
using YapYap.Service;
using YapYap.Sessions;


namespace YapYap.Views
{
    public sealed partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            this.InitializeComponent();

            if (App.CurrentUser != null)
            {
                UsernameInput.Text = App.CurrentUser.Name;
                BioInput.Text = App.CurrentUser.BIO;
            }
        }

        private async void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null) return;

            string newName = UsernameInput.Text.Trim();
            string newBio = BioInput.Text.Trim();

            try
            {
                var updatedUser = await App.ApiService.UpdateUserProfileAsync(App.CurrentUser.Id, newName, newBio);
                App.CurrentUser = updatedUser;

                ErrorText.Text = "Profile saved!";
                ErrorText.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ErrorText.Text = $"Failed to save profile: {ex.Message}";
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            App.AuthToken = null;
            Frame.Navigate(typeof(LoginPage));
        }

        private void GoToChatsPage_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }

        private void GoToSeeFriendPage_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FriendRequestPage));
        }

        private void GoToGroupsPage_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(GroupChat));
        }

        private void GoToSettingsPage_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}