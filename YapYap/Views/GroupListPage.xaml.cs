using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Views
{
    public sealed partial class GroupsListPage : Page
    {
        private ObservableCollection<Group> _groups = new ObservableCollection<Group>();

        public GroupsListPage()
        {
            InitializeComponent();
            Loaded += GroupsListPage_Loaded;
        }

        private async void GroupsListPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadGroupsAsync();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.NavigationMode == NavigationMode.Back)
            {
                await LoadGroupsAsync();
            }
        }

        private async Task LoadGroupsAsync()
        {
            try
            {
                LoadingRing.Visibility = Visibility.Visible;
                GroupsListView.Visibility = Visibility.Collapsed;
                EmptyStatePanel.Visibility = Visibility.Collapsed;

                var groups = await App.ApiService.GetGroupsAsync();

                _groups.Clear();
                if (groups != null)
                {
                    foreach (var group in groups)
                    {
                        _groups.Add(group);
                    }
                }

                GroupsListView.ItemsSource = _groups;

                LoadingRing.Visibility = Visibility.Collapsed;

                if (_groups.Count > 0)
                {
                    GroupsListView.Visibility = Visibility.Visible;
                    EmptyStatePanel.Visibility = Visibility.Collapsed;
                }
                else
                {
                    GroupsListView.Visibility = Visibility.Collapsed;
                    EmptyStatePanel.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                LoadingRing.Visibility = Visibility.Collapsed;
                await ShowErrorDialogAsync($"Failed to load groups: {ex.Message}");
            }
        }

        private void GroupsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Group group)
            {
                Frame.Navigate(typeof(GroupChat), group.Id);
            }
        }

        private async void CreateGroupButton_Click(object sender, RoutedEventArgs e)
        {
            await ShowCreateGroupDialogAsync();
        }

        private async Task ShowCreateGroupDialogAsync()
        {
            var nameTextBox = new TextBox
            {
                PlaceholderText = "Enter group name...",
                Margin = new Thickness(0, 0, 0, 12)
            };

            var descriptionTextBox = new TextBox
            {
                PlaceholderText = "Enter group description (optional)...",
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 80
            };

            var stackPanel = new StackPanel();
            stackPanel.Children.Add(new TextBlock
            {
                Text = "Group Name",
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 4)
            });
            stackPanel.Children.Add(nameTextBox);
            stackPanel.Children.Add(new TextBlock
            {
                Text = "Description",
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                Margin = new Thickness(0, 12, 0, 4)
            });
            stackPanel.Children.Add(descriptionTextBox);

            var dialog = new ContentDialog
            {
                Title = "Create New Group",
                Content = stackPanel,
                PrimaryButtonText = "Create",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                var groupName = nameTextBox.Text?.Trim();
                var groupDescription = descriptionTextBox.Text?.Trim();

                if (string.IsNullOrEmpty(groupName))
                {
                    await ShowErrorDialogAsync("Please enter a group name");
                    return;
                }

                try
                {
                    var newGroup = await App.ApiService.CreateGroupAsync(groupName, groupDescription);

                    if (newGroup != null)
                    {
                        await ShowSuccessDialogAsync($"Group '{groupName}' created successfully!");
                        await LoadGroupsAsync();

                        Frame.Navigate(typeof(GroupChat), newGroup.Id);
                    }
                }
                catch (Exception ex)
                {
                    await ShowErrorDialogAsync($"Failed to create group: {ex.Message}");
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private async Task ShowErrorDialogAsync(string message)
        {
            var dialog = new ContentDialog
            {
                Title = "Error",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }

        private async Task ShowSuccessDialogAsync(string message)
        {
            var dialog = new ContentDialog
            {
                Title = "Success",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }
}