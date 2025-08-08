using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocumentationExample.Models;
using DocumentationExample.Services;
using DocumentationExample.Utils;

namespace DocumentationExample
{
    /// <summary>
    /// Main entry point for the Documentation Example application.
    /// This program demonstrates various C# features including classes, interfaces,
    /// async methods, and error handling.
    /// </summary>
    /// <example>
    /// <code>
    /// // Run the application
    /// dotnet run
    /// </code>
    /// </example>
    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Demonstrates usage of various components in the system.
        /// </summary>
        /// <param name="args">Command line arguments (not used in this example)</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <example>
        /// <code>
        /// // Example usage:
        /// await Main(new string[] { });
        /// </code>
        /// </example>
        public static async Task Main(string[] args)
        {
            Console.WriteLine("Documentation Example Application");
            Console.WriteLine("=================================");

            // Initialize services
            var userService = new UserService();
            var calculator = new Calculator();

            // Demonstrate user operations
            var user = await userService.CreateUserAsync("John Doe", "john@example.com");
            Console.WriteLine($"Created user: {user.Name} ({user.Email})");

            // Demonstrate calculator operations
            var result = calculator.Add(10, 5);
            Console.WriteLine($"10 + 5 = {result}");

            var divisionResult = calculator.Divide(10, 2);
            Console.WriteLine($"10 / 2 = {divisionResult}");

            // Demonstrate error handling
            try
            {
                calculator.Divide(10, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
