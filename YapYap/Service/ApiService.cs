using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Service
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7174";

        public string AuthToken { get; private set; }

        public ApiService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                       HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl)
            };
        }

        private void SetAuthTokenInternal(string token)
        {
            AuthToken = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            App.AuthToken = token;
        }

        public async Task<Models.LoginResponse> RegisterAsync(string name, string password, string bio = "", int statusId = 1)
        {
            var registerData = new
            {
                name = name,
                password = password,
                BIO = bio,
                status_id = statusId
            };

            var response = await _httpClient.PostAsJsonAsync("api/Auth/register", registerData);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<Models.LoginResponse>();

            Console.WriteLine(loginResponse.token);

            SetAuthTokenInternal(loginResponse.token);

            App.CurrentUser = loginResponse.User;

            return loginResponse;
        }

        public async Task<Models.LoginResponse> LoginAsync(string name, string password)
        {
            var loginData = new
            {
                name = name,
                password = password
            };

            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginData);
            response.EnsureSuccessStatusCode();

            var loginResponse = await response.Content.ReadFromJsonAsync<Models.LoginResponse>();

            SetAuthTokenInternal(loginResponse.token);

            App.CurrentUser = loginResponse.User;

            return loginResponse;
        }

        public void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Models.User>> GetUsersAsync()
        {
            var response = await _httpClient.GetAsync("api/user");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.User>>();
        }

        public async Task<Models.User> GetCurrentUserAsync()
        {
            var response = await _httpClient.GetAsync("api/user/me");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Models.User>();
        }

        public async Task<List<Models.Status>> GetStatusesAsync()
        {
            var response = await _httpClient.GetAsync("api/status");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.Status>>();
        }

        public async Task<List<FriendRequest>> GetIncomingFriendRequestsAsync()
        {
            var response = await _httpClient.GetAsync("api/friendrequest/received");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<FriendRequest>>();
        }

        public async Task<List<FriendRequest>> GetSentFriendRequestsAsync()
        {
            var response = await _httpClient.GetAsync("api/friendrequest/sent");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<FriendRequest>>();
        }

        public async Task SendFriendRequestAsync(int receiverId)
        {
            var dto = new { ReceiverId = receiverId };
            var response = await _httpClient.PostAsJsonAsync("api/friendrequest", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task AcceptFriendRequestAsync(int requestId)
        {
            var dto = new { Status = "accepted" };
            var response = await _httpClient.PutAsJsonAsync($"api/friendrequest/{requestId}", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DenyFriendRequestAsync(int requestId)
        {
            var dto = new { Status = "rejected" };
            var response = await _httpClient.PutAsJsonAsync($"api/friendrequest/{requestId}", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Friend>> GetFriendsAsync()
        {
            var response = await _httpClient.GetAsync("api/friend");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<Friend>>();
        }

        public async Task RemoveFriendAsync(int friendId)
        {
            var response = await _httpClient.DeleteAsync($"api/friend/{friendId}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Models.Group>> GetGroupsAsync()
        {
            var response = await _httpClient.GetAsync("api/group");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.Group>>();
        }

        public async Task<Models.Group> GetGroupDetailsAsync(int groupId)
        {
            var response = await _httpClient.GetAsync($"api/group/{groupId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Models.Group>();
        }

        public async Task<List<Models.User>> GetGroupMembersAsync(int groupId)
        {
            var response = await _httpClient.GetAsync($"api/group/{groupId}/members");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.User>>();
        }

        public async Task AddGroupMemberAsync(int groupId, int userId)
        {
            var dto = new { UserId = userId };
            var response = await _httpClient.PostAsJsonAsync($"api/group/{groupId}/members", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task RemoveGroupMemberAsync(int groupId, int userId)
        {
            var response = await _httpClient.DeleteAsync($"api/group/{groupId}/members/{userId}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<Models.Group> CreateGroupAsync(string name, string description)
        {
            var dto = new { Name = name, Description = description };
            var response = await _httpClient.PostAsJsonAsync("api/group", dto);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Models.Group>();
        }

        // Chat methods
        public async Task<List<Models.Chat>> GetChatsAsync()
        {
            var response = await _httpClient.GetAsync("api/chat");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.Chat>>();
        }

        public async Task<List<Models.ChatMessage>> GetChatMessagesAsync(int chatId)
        {
            var response = await _httpClient.GetAsync($"api/chatmessage/chat/{chatId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.ChatMessage>>();
        }

        public async Task<List<Models.ChatMessage>> GetGroupMessagesAsync(int groupId)
        {
            var response = await _httpClient.GetAsync($"api/chatmessage/group/{groupId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Models.ChatMessage>>();
        }

        public async Task<Models.Chat> GetOrCreateChatAsync(int friendUserId)
        {
            var dto = new { FriendUserId = friendUserId };
            var response = await _httpClient.PostAsJsonAsync("api/chat", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Models.Chat>();
        }

        public async Task<Models.Chat> CreateChatAsync(int otherUserId)
        {
            var dto = new { OtherUserId = otherUserId };
            var response = await _httpClient.PostAsJsonAsync("api/chat", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Models.Chat>();
        }

        public async Task<Models.ChatMessage> SendMessageAsync(string message, int? chatId = null, int? groupId = null)
        {
            var messageData = new
            {
                message = message,
                chatId = chatId,
                groupId = groupId
            };

            var response = await _httpClient.PostAsJsonAsync("api/chatmessage", messageData);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Models.ChatMessage>();
        }

        public async Task<User> UpdateUserProfileAsync(int userId, string name, string bio)
        {
            var updateData = new
            {
                Name = name,
                BIO = bio
            };

            var response = await _httpClient.PutAsJsonAsync($"api/user/{userId}", updateData);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }

            return await response.Content.ReadFromJsonAsync<User>();
        }
    }
}