using System;
using System.Collections.Generic;
using UserCrudApp.Models;

namespace UserCrudApp.Interfaces
{
    public interface IUserRepository
    {
        void AddUser(User user);
        List<User> GetAllUsers();
        User GetUserById(int id);
        void UpdateUser(User user);
        void DeleteUser(int id);

    }
}
