using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Views
{
    public class CountToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool hasItems = value is int count && count > 0;
            if (Invert)
                hasItems = !hasItems;
            return hasItems ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
    public sealed partial class MainPage : Page
    {
        public ObservableCollection<Chat> Chats { get; } = new();

        public MainPage()
        {
            this.InitializeComponent();
            this.Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadChatsAsync();
        }

        private async Task LoadChatsAsync()
        {
            try
            {
                var chats = await App.ApiService.GetChatsAsync();
                Chats.Clear();

                if (chats != null)
                {
                    foreach (var chat in chats)
                    {
                        Chats.Add(chat);
                    }
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to load chats: {ex.Message}");
            }
        }

        private void ChatsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Chat chat)
            {
                Frame.Navigate(typeof(DmPage), chat);
            }
        }

        private void GoToSeeChatsPage_Click(object sender, RoutedEventArgs e)
        {
            _ = LoadChatsAsync();
        }

        private void GoToGroupsPage_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(GroupsListPage));
        }

        private void GoToSeeFriendPage_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FriendRequestPage));
        }

        private void GoToProfilePage_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to profile page - uncomment when ProfilePage is created
            // Frame.Navigate(typeof(ProfilePage));

            // For now, show a placeholder message
            var dialog = new ContentDialog
            {
                Title = "Profile",
                Content = "Profile page coming soon!",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };
            _ = dialog.ShowAsync();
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

        private async void NewChat_Click(object sender, RoutedEventArgs e)
        {
            await ShowNewChatDialog();
        }

        private async Task ShowNewChatDialog()
        {
            try
            {
                // Get list of friends
                var friends = await App.ApiService.GetFriendsAsync();

                if (friends == null || friends.Count == 0)
                {
                    await ShowDialog("No Friends", "You need to add friends before starting a chat. Go to the Friends page to add friends.");
                    return;
                }

                var dialog = new ContentDialog
                {
                    Title = "Start New Chat",
                    PrimaryButtonText = "Start Chat",
                    CloseButtonText = "Cancel",
                    XamlRoot = this.Content.XamlRoot
                };

                var listView = new ListView
                {
                    SelectionMode = ListViewSelectionMode.Single,
                    ItemsSource = friends,
                    Height = 300
                };

                listView.ItemTemplate = (DataTemplate)XamlReader.Load(@"
            <DataTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                <StackPanel Padding=""12"" Spacing=""4"">
                    <TextBlock Text=""{Binding UserName}"" FontWeight=""SemiBold"" FontSize=""15""/>
                    <TextBlock Text=""{Binding UserBio}"" FontSize=""12"" Opacity=""0.7"" TextTrimming=""CharacterEllipsis""/>
                </StackPanel>
            </DataTemplate>
        ");

                dialog.Content = listView;

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary && listView.SelectedItem is Friend friend)
                {
                    await StartChatWithFriend(friend);
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to load friends: {ex.Message}");
            }
        }

        private async Task StartChatWithFriend(Friend friend)
        {
            try
            {

                var existingChat = Chats.FirstOrDefault(c => c.OtherUserId == friend.UserId);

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
                await ShowDialog("Error", $"Failed to start chat: {ex.Message}");
            }
        }
    }
}