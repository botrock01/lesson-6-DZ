using System;
using System.Collections.Generic;
using System.Text;
using lesson_6_DZ.Models;

namespace lesson_6_DZ.Services
{
    public class UserService
    {
        private List<User> users = new List<User>();
        private int nextId = 1;

        public List<User> GetAll() => users;

        public User Get(int id) => users.FirstOrDefault(u => u.Id == id);

        public void Create(string username, string password)
        {
            users.Add(new User
            {
                Id = nextId++,
                Username = username,
                Password = password
            });
        }

        public void Update(int id, string username, string password)
        {
            var user = Get(id);
            if (user != null)
            {
                user.Username = username;
                user.Password = password;
            }
        }

        public void Delete(int id)
        {
            var user = Get(id);
            if (user != null)
                users.Remove(user);
        }
    }
}
