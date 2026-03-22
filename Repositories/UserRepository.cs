using System;
using System.Linq;
using UserCrudApp.Models;
using UserCrudApp.Interfaces;

namespace UserCrudApp.Repositories
{
    public class UserRepository:IUserRepository
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User GetUserById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public void UpdateUser(User user)
        {
            var existing = GetUserById(user.Id);
            if (existing != null)
            {
                existing.Name = user.Name;
                existing.Email = user.Email;
            }

        }

        public void DeleteUser(int id)
        {
            var user = GetUserById(id);
            if (user != null)
            {
                users.Remove(user);
            }
        }

    }
}
