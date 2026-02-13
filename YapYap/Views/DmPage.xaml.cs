using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Views
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool boolValue = value is bool b && b;
            if (Invert)
                boolValue = !boolValue;
            return boolValue ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
    public sealed partial class DmPage : Page
    {
        public ObservableCollection<ChatMessage> Messages { get; } = new();
        private Chat _currentChat;
        private int _currentUserId;

        private DispatcherTimer _pollTimer;
        private const int POLL_INTERVAL_SECONDS = 3; 
        private bool _isPolling = false;
        private DateTime _lastMessageTime = DateTime.MinValue;

        public DmPage()
        {
            this.InitializeComponent();
            this.Loaded += DmPage_Loaded;
            this.Unloaded += DmPage_Unloaded;

            _pollTimer = new DispatcherTimer();
            _pollTimer.Interval = TimeSpan.FromSeconds(POLL_INTERVAL_SECONDS);
            _pollTimer.Tick += PollTimer_Tick;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Chat chat)
            {
                _currentChat = chat;
            }
        }

        private async void DmPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_currentChat != null)
            {
                ChatHeader.Text = _currentChat.OtherUserName ?? "Direct Message";
               
                _currentUserId = App.CurrentUser?.Id ?? 0;

              
                if (_currentChat.Id > 0)
                {
                    await LoadMessagesAsync();

                    StartPolling();
                }
                else
                {
                }
            }
        }

        private void DmPage_Unloaded(object sender, RoutedEventArgs e)
        {
            StopPolling();
        }

        private void StartPolling()
        {
            if (!_pollTimer.IsEnabled && _currentChat?.Id > 0)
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
                await CheckForNewMessagesAsync();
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

        private async Task CheckForNewMessagesAsync()
        {
            if (_currentChat?.Id <= 0)
                return;

            try
            {
                var messages = await App.ApiService.GetChatMessagesAsync(_currentChat.Id);

                if (messages != null && messages.Count > 0)
                {
                    var orderedMessages = messages.OrderBy(m => m.CreatedAt).ToList();
                    var lastMessage = orderedMessages.LastOrDefault();

                    if (lastMessage != null && lastMessage.CreatedAt > _lastMessageTime)
                    {
                        var existingIds = Messages.Select(m => m.Id).ToHashSet();
                        var newMessages = orderedMessages
                            .Where(m => !existingIds.Contains(m.Id))
                            .ToList();

                        foreach (var msg in newMessages)
                        {
                            Messages.Add(msg);
                        }

                        _lastMessageTime = lastMessage.CreatedAt;

                        if (newMessages.Any())
                        {
                            await Task.Delay(50);
                            if (MessagesListView.Items.Count > 0)
                            {
                                MessagesListView.ScrollIntoView(MessagesListView.Items[MessagesListView.Items.Count - 1]);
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

        private async Task LoadMessagesAsync()
        {
            try
            {
                var messages = await App.ApiService.GetChatMessagesAsync(_currentChat.Id);
                Messages.Clear();

                if (messages != null)
                {
                    var orderedMessages = messages.OrderBy(m => m.CreatedAt).ToList();

                    foreach (var msg in orderedMessages)
                    {
                        Messages.Add(msg);
                    }

                    if (orderedMessages.Any())
                    {
                        _lastMessageTime = orderedMessages.Last().CreatedAt;
                    }
                }

                await Task.Delay(100);
                if (MessagesListView.Items.Count > 0)
                {
                    MessagesListView.ScrollIntoView(MessagesListView.Items[MessagesListView.Items.Count - 1]);
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to load messages: {ex.Message}");
            }
        }

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            StopPolling();
            Frame.GoBack();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        private async void MessageTextBox_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter &&
                !Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(Windows.System.VirtualKey.Shift).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
            {
                e.Handled = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            string messageText = MessageTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(messageText))
            {
                return;
            }

            try
            {
                if (_currentChat.Id == 0)
                {
                    await CreateChatIfNeededAsync();

                    StartPolling();
                }

                var sentMessage = await App.ApiService.SendMessageAsync(
                    messageText,
                    chatId: _currentChat.Id
                );

                if (sentMessage != null)
                {
                    if (!Messages.Any(m => m.Id == sentMessage.Id))
                    {
                        Messages.Add(sentMessage);
                        _lastMessageTime = sentMessage.CreatedAt;
                    }

                    MessageTextBox.Text = "";

                    await Task.Delay(50);
                    if (MessagesListView.Items.Count > 0)
                    {
                        MessagesListView.ScrollIntoView(MessagesListView.Items[MessagesListView.Items.Count - 1]);
                    }
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Failed to send message: {ex.Message}");
            }
        }

        private async Task CreateChatIfNeededAsync()
        {
            if (_currentChat.Id == 0 && _currentChat.OtherUserId > 0)
            {
                try
                {
                    var createdChat = await App.ApiService.CreateChatAsync(_currentChat.OtherUserId);

                    _currentChat.Id = createdChat.Id;
                    _currentChat.UserOne = createdChat.UserOne;
                    _currentChat.UserTwo = createdChat.UserTwo;

                    ChatHeader.Text = createdChat.OtherUserName ?? _currentChat.OtherUserName ?? "Direct Message";
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to create chat: {ex.Message}");
                }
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
    }
}
