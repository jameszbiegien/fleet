using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocumentationExample.Models;

namespace DocumentationExample.Services
{
    /// <summary>
    /// Defines the contract for user management operations.
    /// This interface provides a consistent API for user-related operations
    /// regardless of the underlying implementation.
    /// </summary>
    /// <remarks>
    /// Implementing classes should ensure all methods are thread-safe
    /// and handle errors appropriately. All async methods should be
    /// implemented with proper cancellation token support where applicable.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Using dependency injection
    /// public class UserController
    /// {
    ///     private readonly IUserService _userService;
    ///     
    ///     public UserController(IUserService userService)
    ///     {
    ///         _userService = userService;
    ///     }
    ///     
    ///     public async Task&lt;User&gt; CreateUser(string name, string email)
    ///     {
    ///         return await _userService.CreateUserAsync(name, email);
    ///     }
    /// }
    /// </code>
    /// </example>
    public interface IUserService
    {
        /// <summary>
        /// Creates a new user with the specified name and email.
        /// </summary>
        /// <param name="name">The full name of the user</param>
        /// <param name="email">The email address of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
        /// <exception cref="ArgumentException">Thrown when name or email is invalid</exception>
        /// <exception cref="InvalidOperationException">Thrown when a user with the same email already exists</exception>
        Task<User> CreateUserAsync(string name, string email);

        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user if found; otherwise, null.</returns>
        Task<User> GetUserByIdAsync(Guid id);

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        /// <param name="email">The email address of the user</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user if found; otherwise, null.</returns>
        /// <exception cref="ArgumentException">Thrown when email is null or empty</exception>
        Task<User> GetUserByEmailAsync(string email);

        /// <summary>
        /// Retrieves all users in the system.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of all users.</returns>
        Task<List<User>> GetAllUsersAsync();

        /// <summary>
        /// Deletes a user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete</param>
        /// <returns>A task that represents the asynchronous operation. The task result indicates whether the user was successfully deleted.</returns>
        Task<bool> DeleteUserAsync(Guid id);

        /// <summary>
        /// Gets the total number of users in the system.
        /// </summary>
        /// <returns>The total count of users</returns>
        int GetUserCount();
    }
}