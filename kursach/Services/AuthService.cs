using System;
using System.Collections.Generic;
using System.Linq;
using kursach.Helpers;
using kursach.Models;

namespace kursach.Services
{
    public class AuthService
    {
        private readonly JsonDataService _data;
        private Dictionary<string, UserAccount> _userMap = new Dictionary<string, UserAccount>();

        public UserAccount? CurrentUser { get; private set; }

        public AuthService(JsonDataService data)
        {
            _data = data;
            Reload();
        }

        private void Reload()
        {
            try
            {
                _userMap = _data.LoadUsers().ToDictionary(u => u.Username, u => u);
            }
            catch
            {
                _userMap = new Dictionary<string, UserAccount>();
            }

            if (_userMap.Count == 0)
            {
                var admin = new UserAccount
                {
                    Username = "admin",
                    PasswordHash = PasswordHasher.Hash("admin123"),
                    Role = Role.Admin
                };
                _userMap[admin.Username] = admin;
                _data.SaveUsers(_userMap.Values.ToList());
            }
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            if (_userMap.TryGetValue(username, out var user) &&
                PasswordHasher.Verify(password, user.PasswordHash))
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout() => CurrentUser = null;
        public bool IsAdmin => CurrentUser?.Role == Role.Admin;

        public void CreateUser(string username, string password, Role role)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Ім'я користувача або пароль не можуть бути порожніми.");

            if (_userMap.ContainsKey(username))
                throw new InvalidOperationException("Користувач вже існує.");

            var user = new UserAccount
            {
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                Role = role
            };
            _userMap[username] = user;
            _data.SaveUsers(_userMap.Values.ToList());
        }

        public List<UserAccount> GetAllUsers() => _userMap.Values.ToList();
    }
}