using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using YapYap.Models;
using YapYap.Service;

namespace YapYap.Views
{
    public sealed partial class GroupChat : Page
    {
        private int _groupId;
        private Group _currentGroup;
        private ObservableCollection<User> _members = new ObservableCollection<User>();
        private ObservableCollection<ChatMessage> _messages = new ObservableCollection<ChatMessage>();

        private DispatcherTimer _pollTimer;
        private const int POLL_INTERVAL_SECONDS = 3; 
        private bool _isPolling = false;
        private DateTime _lastMessageTime = DateTime.MinValue;

        public GroupChat()
        {
            InitializeComponent();
            this.Unloaded += GroupChat_Unloaded;

            _pollTimer = new DispatcherTimer();
            _pollTimer.Interval = TimeSpan.FromSeconds(POLL_INTERVAL_SECONDS);
            _pollTimer.Tick += PollTimer_Tick;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter == null)
            {
                await ShowErrorDialogAsync("No group specified");
                Frame.GoBack();
                return;
            }

            if (!(e.Parameter is int groupId) || groupId <= 0)
            {
                await ShowErrorDialogAsync($"Invalid group ID: {e.Parameter}");
                Frame.GoBack();
                return;
            }

            _groupId = groupId;

            try
            {
                await LoadGroupDetailsAsync();
                await LoadGroupMembersAsync();
                await LoadGroupMessagesAsync();

                StartPolling();
            }
            catch (Exception ex)
            {
                await ShowErrorDialogAsync($"Failed to load group: {ex.Message}");
                Frame.GoBack();
            }
        }

        private void GroupChat_Unloaded(object sender, RoutedEventArgs e)
        {

            StopPolling();
        }

        private void StartPolling()
        {
            if (!_pollTimer.IsEnabled && _groupId > 0)
            {
                _pollTimer.Start();
            }
        }

        private void StopPolling()
        {
            if (_pollTimer.IsEnabled)
            {
                _pollTimer.Stop();
            }
        }

        private async void PollTimer_Tick(object sender, object e)
        {
            if (_isPolling)
                return;

            _isPolling = true;

            try
            {
                await CheckForUpdatesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Poll error: {ex.Message}");
            }
            finally
            {
                _isPolling = false;
            }
        }

        private async Task CheckForUpdatesAsync()
        {
            if (_groupId <= 0)
                return;

            try
            {

                await CheckForNewMessagesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking for updates: {ex.Message}");
            }
        }

        private async Task CheckForNewMessagesAsync()
        {
            try
            {
                var messages = await App.ApiService.GetGroupMessagesAsync(_groupId);

                if (messages != null && messages.Count > 0)
                {
                    var orderedMessages = messages.OrderBy(m => m.CreatedAt).ToList();
                    var lastMessage = orderedMessages.LastOrDefault();

                    if (lastMessage != null && lastMessage.CreatedAt > _lastMessageTime)
                    {
                        var existingIds = _messages.Select(m => m.Id).ToHashSet();
                        var newMessages = orderedMessages
                            .Where(m => !existingIds.Contains(m.Id))
                            .ToList();

                        foreach (var msg in newMessages)
                        {
                            _messages.Add(msg);
                        }

                        _lastMessageTime = lastMessage.CreatedAt;

                        if (newMessages.Any())
                        {
                            await Task.Delay(50);
                            if (MessagesScrollViewer.ScrollableHeight > 0)
                            {
                                MessagesScrollViewer.ChangeView(null, MessagesScrollViewer.ScrollableHeight, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking for new messages: {ex.Message}");
            }
        }

        private async Task CheckForMemberUpdatesAsync()
        {
            try
            {
                var members = await App.ApiService.GetGroupMembersAsync(_groupId);

                if (members != null)
                {
                    var existingIds = _members.Select(m => m.Id).ToHashSet();
                    var newMemberIds = members.Select(m => m.Id).ToHashSet();


                    if (!existingIds.SetEquals(newMemberIds))
                    {
                        _members.Clear();
                        foreach (var member in members)
                        {
                            _members.Add(member);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking for member updates: {ex.Message}");
            }
        }

        private async Task LoadGroupDetailsAsync()
        {
            try
            {
                _currentGroup = await App.ApiService.GetGroupDetailsAsync(_groupId);
                GroupNameTextBlock.Text = $"Group Chat – {_currentGroup.Name}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load group details: {ex.Message}");
            }
        }

        private async Task LoadGroupMembersAsync()
        {
            try
            {
                var members = await App.ApiService.GetGroupMembersAsync(_groupId);
                _members.Clear();
                foreach (var member in members)
                {
                    _members.Add(member);
                }
                MembersListView.ItemsSource = _members;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load members: {ex.Message}");
            }
        }

        private async Task LoadGroupMessagesAsync()
        {
            try
            {
                var messages = await App.ApiService.GetGroupMessagesAsync(_groupId);
                _messages.Clear();

                var orderedMessages = messages.OrderBy(m => m.CreatedAt).ToList();

                foreach (var message in orderedMessages)
                {
                    _messages.Add(message);
                }

                if (orderedMessages.Any())
                {
                    _lastMessageTime = orderedMessages.Last().CreatedAt;
                }

                MessagesItemsControl.ItemsSource = _messages;

                await Task.Delay(100);
                if (MessagesScrollViewer.ScrollableHeight > 0)
                {
                    MessagesScrollViewer.ChangeView(null, MessagesScrollViewer.ScrollableHeight, null);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load messages: {ex.Message}");
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        private async void MessageTextBox_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                var shiftState = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(Windows.System.VirtualKey.Shift);
                bool isShiftPressed = (shiftState & Windows.UI.Core.CoreVirtualKeyStates.Down) == Windows.UI.Core.CoreVirtualKeyStates.Down;

                if (!isShiftPressed)
                {
                    e.Handled = true;
                    await SendMessageAsync();
                }
            }
        }

        private async Task SendMessageAsync()
        {
            var messageText = MessageTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(messageText))
                return;

            try
            {
                SendButton.IsEnabled = false;
                MessageTextBox.IsEnabled = false;

                var sentMessage = await App.ApiService.SendMessageAsync(messageText, groupId: _groupId);

                if (!_messages.Any(m => m.Id == sentMessage.Id))
                {
                    _messages.Add(sentMessage);
                    _lastMessageTime = sentMessage.CreatedAt;
                }

                MessageTextBox.Text = string.Empty;

                await Task.Delay(100);
                if (MessagesScrollViewer.ScrollableHeight > 0)
                {
                    MessagesScrollViewer.ChangeView(null, MessagesScrollViewer.ScrollableHeight, null);
                }
            }
            catch (Exception ex)
            {
                await ShowErrorDialogAsync($"Failed to send message: {ex.Message}");
            }
            finally
            {
                SendButton.IsEnabled = true;
                MessageTextBox.IsEnabled = true;
                MessageTextBox.Focus(FocusState.Programmatic);
            }
        }

        private async void InviteButton_Click(object sender, RoutedEventArgs e)
        {
            var userName = InviteUserTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                await ShowErrorDialogAsync("Please enter a username to invite");
                return;
            }

            try
            {
                var allUsers = await App.ApiService.GetUsersAsync();
                var user = allUsers.Find(u => u.Name.Equals(userName, StringComparison.OrdinalIgnoreCase));

                if (user == null)
                {
                    await ShowErrorDialogAsync($"User '{userName}' not found");
                    return;
                }

                if (_members.Any(m => m.Id == user.Id))
                {
                    await ShowErrorDialogAsync($"{userName} is already a member of this group");
                    return;
                }

                await App.ApiService.AddGroupMemberAsync(_groupId, user.Id);
                InviteUserTextBox.Text = string.Empty;
                await LoadGroupMembersAsync();
                await ShowSuccessDialogAsync($"{userName} invited successfully!");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already in group"))
                {
                    await ShowErrorDialogAsync($"{userName} is already a member of this group");
                }
                else if (ex.Message.Contains("404") || ex.Message.Contains("Not Found"))
                {
                    await ShowErrorDialogAsync("Group not found. Please go back and try again.");
                }
                else
                {
                    await ShowErrorDialogAsync($"Failed to invite user: {ex.Message}");
                }
            }
        }

        private async void LeaveGroupButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                Title = "Leave Group",
                Content = "Are you sure you want to leave this group?",
                PrimaryButtonText = "Leave",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    StopPolling();
                    var currentUserId = App.CurrentUser?.Id ?? 0;
                    await App.ApiService.RemoveGroupMemberAsync(_groupId, currentUserId);
                    Frame.GoBack();
                }
                catch (Exception ex)
                {
                    await ShowErrorDialogAsync($"Failed to leave group: {ex.Message}");
                }
            }
        }

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            StopPolling();
            Frame.GoBack();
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