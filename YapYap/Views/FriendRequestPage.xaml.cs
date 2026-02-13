using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Views
{
    public sealed partial class FriendRequestPage : Page
    {
        public ObservableCollection<Friend> Friends { get; } = new();
        public ObservableCollection<FriendRequest> IncomingRequests { get; } = new();

        public FriendRequestPage()
        {
            this.InitializeComponent();
            this.Loaded += FriendRequestPage_Loaded;
        }

        private async void FriendRequestPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }

        private async void SendFriendRequest_Click(object sender, RoutedEventArgs e)
        {
            string usernameTag = UsernameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(usernameTag))
            {
                await ShowDialog("Error", "Please enter a username.");
                return;
            }

            try
            {
                var allUsers = await App.ApiService.GetUsersAsync();
                var user = allUsers.Find(u => u.Name.Equals(usernameTag, StringComparison.OrdinalIgnoreCase));

                if (user == null)
                {
                    await ShowDialog("Error", "User not found.");
                    return;
                }

                await App.ApiService.SendFriendRequestAsync(user.Id);
                await ShowDialog("Success", "Friend request sent!");
                UsernameTextBox.Text = "";
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to send request: {ex.Message}");
            }
        }

        private async void RemoveFriend_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int friendshipId)
            {
                try
                {
                    await App.ApiService.RemoveFriendAsync(friendshipId);
                    await ShowDialog("Success", "Friend removed.");
                    await LoadFriendsAsync();
                }
                catch (Exception ex)
                {
                    await ShowDialog("Error", $"Failed to remove friend: {ex.Message}");
                }
            }
        }

        private async void AcceptRequest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int requestId)
            {
                try
                {
                    await App.ApiService.AcceptFriendRequestAsync(requestId);
                    await ShowDialog("Success", "Friend request accepted.");
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    await ShowDialog("Error", $"Failed to accept request: {ex.Message}");
                }
            }
        }

        private async void DenyRequest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int requestId)
            {
                try
                {
                    await App.ApiService.DenyFriendRequestAsync(requestId);
                    await ShowDialog("Success", "Friend request denied.");
                    await LoadIncomingRequestsAsync();
                }
                catch (Exception ex)
                {
                    await ShowDialog("Error", $"Failed to deny request: {ex.Message}");
                }
            }
        }

        private async Task LoadDataAsync()
        {
            await LoadFriendsAsync();
            await LoadIncomingRequestsAsync();
        }

        private async Task LoadFriendsAsync()
        {
            try
            {
                var friends = await App.ApiService.GetFriendsAsync();
                Friends.Clear();

                if (friends != null)
                {
                    foreach (var f in friends)
                    {
                        Friends.Add(f);
                    }
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to load friends: {ex.Message}");
            }
        }

        private async Task LoadIncomingRequestsAsync()
        {
            try
            {
                var req = await App.ApiService.GetIncomingFriendRequestsAsync();
                IncomingRequests.Clear();

                if (req != null)
                {
                    foreach (var r in req)
                    {
                        IncomingRequests.Add(r);
                    }
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to load incoming requests: {ex.Message}");
            }
        }

        private async Task ShowDialog(string title, string content)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = content,
                CloseButtonText = "Ok",
                XamlRoot = this.Content.XamlRoot
            };
            await dialog.ShowAsync();
        }

        private async void MessageFriend_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int friendUserId)
            {
                try
                {
                  
                    var friend = Friends.FirstOrDefault(f => f.UserId == friendUserId);
                    if (friend == null) return;


                    var chats = await App.ApiService.GetChatsAsync();
                    var existingChat = chats?.FirstOrDefault(c => c.OtherUserId == friendUserId);

                    if (existingChat != null)
                    {
                
                        Frame.Navigate(typeof(DmPage), existingChat);
                    }
                    else
                    {
                        var newChat = new Chat
                        {
                            Id = 0,
                            OtherUserId = friend.UserId,
                            OtherUserName = friend.UserName,
                            LastMessage = null
                        };

                        Frame.Navigate(typeof(DmPage), newChat);
                    }
                }
                catch (Exception ex)
                {
                    await ShowDialog("Error", $"Failed to open chat: {ex.Message}");
                }
            }
        }
    }
}