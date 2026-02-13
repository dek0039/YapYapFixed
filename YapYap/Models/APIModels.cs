using System;

namespace YapYap.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BIO { get; set; }
        public int status_id { get; set; }
        public DateTime created_at { get; set; }
    }

    public class LoginResponse
    {
        public string token { get; set; }
        public User User { get; set; }
    }

    public class Status
    {
        public int Id { get; set; }
        public string StatusType { get; set; }
    }

    public class FriendRequest
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; }
        public int ReceiverId { get; set; }
        public string ReceiverName { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Friend
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserBio { get; set; }
        public int UserStatusId { get; set; }
    }

    public class Group
    {
        public int Id { get; set; }
        public int AdminId { get; set; }
        public string AdminName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int MemberCount { get; set; }
    }

    public class Chat
    {
        public int Id { get; set; }
        public int UserOne { get; set; }
        public int UserTwo { get; set; }
        public string OtherUserName { get; set; }
        public int OtherUserId { get; set; }
        public ChatMessage LastMessage { get; set; }

        public string GetLastMessagePreview(ChatMessage lastMessage)
        {
            if (lastMessage == null)
                return "No messages yet";

            string preview = lastMessage.Message;
            if (preview.Length > 50)
                preview = preview.Substring(0, 47) + "...";

            return preview;
        }
    }

    public class ChatMessage
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; }
        public int? ChatId { get; set; }
        public int? GroupId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Add these computed properties
        public bool IsFromCurrentUser
        {
            get => SenderId == (App.CurrentUser?.Id ?? 0);
        }

        public string FormattedTime
        {
            get
            {
                var now = DateTime.Now;
                var diff = now - CreatedAt;

                if (diff.TotalMinutes < 1)
                    return "Just now";
                if (diff.TotalHours < 1)
                    return $"{(int)diff.TotalMinutes}m ago";
                if (diff.TotalDays < 1)
                    return CreatedAt.ToString("h:mm tt");
                if (diff.TotalDays < 7)
                    return CreatedAt.ToString("ddd h:mm tt");
                return CreatedAt.ToString("MMM d, h:mm tt");
            }
        }
    }
}