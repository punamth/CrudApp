using System;
using UserCrudApp.Models;
using UserCrudApp.Repositories;
using UserCrudApp.Interfaces;

namespace UserCrudApp
{
    class Program
    {
        static void Main(string[] args)
        {
            IUserRepository repo = new UserRepository();

            while (true)
            {
                Console.WriteLine("\n--- USER CRUD MENU ---");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. View Users");
                Console.WriteLine("3. Edit User");
                Console.WriteLine("4. Delete User");
                Console.WriteLine("5. Exit");

                int choice = ReadInt("Choose option: ");

                switch (choice)
                {
                    case 1:
                        int id = ReadInt("Enter Id: ");

                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine() ?? string.Empty;

                        Console.Write("Enter Email: ");
                        string email = Console.ReadLine() ?? string.Empty;

                        repo.AddUser(new User { Id = id, Name = name, Email = email });
                        Console.WriteLine("User added successfully!");
                        break;

                    case 2:
                        var users = repo.GetAllUsers();
                        foreach (var u in users)
                        {
                            Console.WriteLine($"Id: {u.Id}, Name: {u.Name}, Email: {u.Email}");
                        }
                        break;

                    case 3:
                        int updateId = ReadInt("Enter Id to update: ");

                        Console.Write("Enter New Name: ");
                        string newName = Console.ReadLine() ?? string.Empty;

                        Console.Write("Enter New Email: ");
                        string newEmail = Console.ReadLine() ?? string.Empty;

                        repo.UpdateUser(new User
                        {
                            Id = updateId,
                            Name = newName,
                            Email = newEmail
                        });

                        Console.WriteLine("User updated!");
                        break;

                    case 4:
                        int deleteId = ReadInt("Enter Id to delete: ");

                        repo.DeleteUser(deleteId);
                        Console.WriteLine("User deleted!");
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                    return value;
                Console.WriteLine("Invalid number. Please enter a valid integer.");
            }
        }
    }
}

