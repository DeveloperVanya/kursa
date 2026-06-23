using System;

namespace kursach.Models
{
    public enum Role
    {
        Admin,
        User
    }

    public class UserAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public Role Role { get; set; } = Role.User;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}