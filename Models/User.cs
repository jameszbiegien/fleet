using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentationExample.Models
{
    /// <summary>
    /// Represents a user in the system with basic profile information.
    /// This class serves as a data model for user-related operations.
    /// </summary>
    /// <remarks>
    /// The User class is immutable after construction to ensure data integrity.
    /// All properties are read-only and must be set during object creation.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a new user
    /// var user = new User("John Doe", "john@example.com");
    /// Console.WriteLine($"User: {user.Name}, Email: {user.Email}");
    /// </code>
    /// </example>
    public class User
    {
        /// <summary>
        /// Gets the unique identifier for the user.
        /// This value is automatically generated when the user is created.
        /// </summary>
        /// <value>A unique GUID identifying the user</value>
        public Guid Id { get; }

        /// <summary>
        /// Gets the full name of the user.
        /// </summary>
        /// <value>The user's full name as a string</value>
        /// <example>
        /// <code>
        /// var user = new User("John Doe", "john@example.com");
        /// Console.WriteLine(user.Name); // Output: "John Doe"
        /// </code>
        /// </example>
        public string Name { get; }

        /// <summary>
        /// Gets the email address of the user.
        /// The email must be in a valid format.
        /// </summary>
        /// <value>The user's email address</value>
        /// <example>
        /// <code>
        /// var user = new User("John Doe", "john@example.com");
        /// Console.WriteLine(user.Email); // Output: "john@example.com"
        /// </code>
        /// </example>
        public string Email { get; }

        /// <summary>
        /// Gets the date and time when the user was created.
        /// This value is automatically set to the current UTC time during construction.
        /// </summary>
        /// <value>The UTC timestamp when the user was created</value>
        public DateTime CreatedAt { get; }

        /// <summary>
        /// Initializes a new instance of the User class with the specified name and email.
        /// </summary>
        /// <param name="name">The full name of the user. Cannot be null or empty.</param>
        /// <param name="email">The email address of the user. Must be a valid email format.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when name is null, empty, or whitespace only.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when email is null, empty, or not in a valid email format.
        /// </exception>
        /// <example>
        /// <code>
        /// // Valid user creation
        /// var user = new User("John Doe", "john@example.com");
        /// 
        /// // This will throw an ArgumentException
        /// try
        /// {
        ///     var invalidUser = new User("", "invalid-email");
        /// }
        /// catch (ArgumentException ex)
        /// {
        ///     Console.WriteLine($"Error: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public User(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            if (!IsValidEmail(email))
                throw new ArgumentException("Email must be in a valid format.", nameof(email));

            Id = Guid.NewGuid();
            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Validates whether the provided email address is in a valid format.
        /// </summary>
        /// <param name="email">The email address to validate</param>
        /// <returns>True if the email is valid; otherwise, false</returns>
        /// <remarks>
        /// This method uses a simple validation that checks for the presence of '@' and '.'
        /// For production use, consider using more robust email validation.
        /// </remarks>
        /// <example>
        /// <code>
        /// bool isValid = User.IsValidEmail("test@example.com"); // Returns true
        /// bool isInvalid = User.IsValidEmail("invalid-email"); // Returns false
        /// </code>
        /// </example>
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Returns a string representation of the user.
        /// </summary>
        /// <returns>A string containing the user's name and email</returns>
        /// <example>
        /// <code>
        /// var user = new User("John Doe", "john@example.com");
        /// Console.WriteLine(user.ToString()); // Output: "John Doe (john@example.com)"
        /// </code>
        /// </example>
        public override string ToString()
        {
            return $"{Name} ({Email})";
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current user.
        /// Two users are considered equal if they have the same Id.
        /// </summary>
        /// <param name="obj">The object to compare with the current user</param>
        /// <returns>True if the specified object is equal to the current user; otherwise, false</returns>
        public override bool Equals(object obj)
        {
            return obj is User user && Id.Equals(user.Id);
        }

        /// <summary>
        /// Returns the hash code for this user.
        /// </summary>
        /// <returns>A hash code based on the user's Id</returns>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}