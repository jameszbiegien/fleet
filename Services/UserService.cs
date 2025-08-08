using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DocumentationExample.Models;

namespace DocumentationExample.Services
{
    /// <summary>
    /// Provides services for managing user operations in the system.
    /// This service handles user creation, retrieval, updates, and deletion operations.
    /// </summary>
    /// <remarks>
    /// The UserService class implements common CRUD operations for users.
    /// All operations are thread-safe and designed for async execution.
    /// In a real application, this would typically interact with a database.
    /// </remarks>
    /// <example>
    /// <code>
    /// var userService = new UserService();
    /// var user = await userService.CreateUserAsync("John Doe", "john@example.com");
    /// var foundUser = await userService.GetUserByIdAsync(user.Id);
    /// </code>
    /// </example>
    public class UserService : IUserService
    {
        private readonly List<User> _users;
        private readonly object _lock = new object();

        /// <summary>
        /// Initializes a new instance of the UserService class.
        /// </summary>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// </code>
        /// </example>
        public UserService()
        {
            _users = new List<User>();
        }

        /// <summary>
        /// Creates a new user asynchronously with the specified name and email.
        /// </summary>
        /// <param name="name">The full name of the user</param>
        /// <param name="email">The email address of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
        /// <exception cref="ArgumentException">Thrown when name or email is invalid</exception>
        /// <exception cref="InvalidOperationException">Thrown when a user with the same email already exists</exception>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// try
        /// {
        ///     var user = await userService.CreateUserAsync("John Doe", "john@example.com");
        ///     Console.WriteLine($"Created user: {user.Name}");
        /// }
        /// catch (InvalidOperationException ex)
        /// {
        ///     Console.WriteLine($"User already exists: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public async Task<User> CreateUserAsync(string name, string email)
        {
            // Simulate async operation
            await Task.Delay(50);

            lock (_lock)
            {
                // Check if user already exists
                if (_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException($"A user with email '{email}' already exists.");
                }

                var user = new User(name, email);
                _users.Add(user);
                return user;
            }
        }

        /// <summary>
        /// Retrieves a user by their unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user if found; otherwise, null.</returns>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// var userId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        /// var user = await userService.GetUserByIdAsync(userId);
        /// 
        /// if (user != null)
        /// {
        ///     Console.WriteLine($"Found user: {user.Name}");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("User not found");
        /// }
        /// </code>
        /// </example>
        public async Task<User> GetUserByIdAsync(Guid id)
        {
            // Simulate async operation
            await Task.Delay(25);

            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.Id == id);
            }
        }

        /// <summary>
        /// Retrieves a user by their email address asynchronously.
        /// </summary>
        /// <param name="email">The email address of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user if found; otherwise, null.</returns>
        /// <exception cref="ArgumentException">Thrown when email is null or empty</exception>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// var user = await userService.GetUserByEmailAsync("john@example.com");
        /// 
        /// if (user != null)
        /// {
        ///     Console.WriteLine($"Found user: {user.Name}");
        /// }
        /// </code>
        /// </example>
        public async Task<User> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            // Simulate async operation
            await Task.Delay(25);

            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            }
        }

        /// <summary>
        /// Retrieves all users in the system asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of all users.</returns>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// var allUsers = await userService.GetAllUsersAsync();
        /// 
        /// Console.WriteLine($"Total users: {allUsers.Count}");
        /// foreach (var user in allUsers)
        /// {
        ///     Console.WriteLine($"- {user.Name} ({user.Email})");
        /// }
        /// </code>
        /// </example>
        public async Task<List<User>> GetAllUsersAsync()
        {
            // Simulate async operation
            await Task.Delay(50);

            lock (_lock)
            {
                return new List<User>(_users);
            }
        }

        /// <summary>
        /// Deletes a user by their unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete</param>
        /// <returns>A task that represents the asynchronous operation. The task result indicates whether the user was successfully deleted.</returns>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// var userId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        /// bool deleted = await userService.DeleteUserAsync(userId);
        /// 
        /// if (deleted)
        /// {
        ///     Console.WriteLine("User deleted successfully");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("User not found");
        /// }
        /// </code>
        /// </example>
        public async Task<bool> DeleteUserAsync(Guid id)
        {
            // Simulate async operation
            await Task.Delay(25);

            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    _users.Remove(user);
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Gets the total number of users in the system.
        /// </summary>
        /// <returns>The total count of users</returns>
        /// <example>
        /// <code>
        /// var userService = new UserService();
        /// int count = userService.GetUserCount();
        /// Console.WriteLine($"Total users: {count}");
        /// </code>
        /// </example>
        public int GetUserCount()
        {
            lock (_lock)
            {
                return _users.Count;
            }
        }
    }
}