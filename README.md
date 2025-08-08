# Documentation Example Project

A comprehensive C# project demonstrating best practices for API documentation, including XML comments, usage examples, and error handling patterns.

## Table of Contents

1. [Overview](#overview)
2. [Features](#features)
3. [Project Structure](#project-structure)
4. [Getting Started](#getting-started)
5. [Usage Examples](#usage-examples)
6. [API Documentation](#api-documentation)
7. [Development Guidelines](#development-guidelines)
8. [Contributing](#contributing)
9. [License](#license)

## Overview

The Documentation Example project serves as a template and reference for creating well-documented C# applications. It demonstrates how to write comprehensive XML documentation comments, organize code into logical namespaces, implement proper error handling, and provide clear usage examples.

This project includes:
- **Models**: Data structures with full documentation
- **Services**: Business logic with async operations and proper error handling
- **Utilities**: Helper classes with static and instance methods
- **Examples**: Complete usage scenarios with error handling

## Features

### Core Components

- **User Management**: Complete CRUD operations for user entities
- **Mathematical Operations**: Calculator utility with basic and advanced math functions
- **Async Support**: All I/O operations use async/await patterns
- **Thread Safety**: Service classes implement proper thread synchronization
- **Input Validation**: Comprehensive parameter validation with meaningful error messages
- **Error Handling**: Consistent exception handling patterns throughout

### Documentation Features

- **XML Comments**: Every public API includes comprehensive XML documentation
- **Usage Examples**: Practical code examples for all public methods
- **Parameter Documentation**: Detailed parameter descriptions and constraints
- **Return Value Documentation**: Clear descriptions of return values and types
- **Exception Documentation**: Complete list of possible exceptions and when they occur
- **Namespace Organization**: Logical code organization with clear separation of concerns

## Project Structure

```
DocumentationExample/
├── Models/
│   └── User.cs                 # User data model with validation
├── Services/
│   ├── IUserService.cs         # User service interface
│   └── UserService.cs          # User service implementation
├── Utils/
│   └── Calculator.cs           # Mathematical utility class
├── Program.cs                  # Main application entry point
├── API_Documentation.md        # Comprehensive API reference
└── README.md                   # Project overview and setup guide
```

### Namespace Organization

- `DocumentationExample.Models` - Data models and entities
- `DocumentationExample.Services` - Business logic and service layer
- `DocumentationExample.Utils` - Utility classes and helper methods

## Getting Started

### Prerequisites

- [.NET 6.0 or later](https://dotnet.microsoft.com/download)
- Any C# compatible IDE or text editor

### Installation

1. **Clone the repository** (if applicable):
   ```bash
   git clone <repository-url>
   cd documentation-example
   ```

2. **Restore dependencies** (if any):
   ```bash
   dotnet restore
   ```

3. **Build the project**:
   ```bash
   dotnet build
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

### Quick Start Example

```csharp
using DocumentationExample.Models;
using DocumentationExample.Services;
using DocumentationExample.Utils;

// Create a user service
var userService = new UserService();

// Create a new user
var user = await userService.CreateUserAsync("John Doe", "john@example.com");
Console.WriteLine($"Created: {user}");

// Use calculator utilities
var calculator = new Calculator();
var result = calculator.Add(10, 5);
Console.WriteLine($"10 + 5 = {result}");
```

## Usage Examples

### Working with Users

```csharp
var userService = new UserService();

try
{
    // Create users
    var alice = await userService.CreateUserAsync("Alice Smith", "alice@example.com");
    var bob = await userService.CreateUserAsync("Bob Johnson", "bob@example.com");
    
    // Retrieve user by email
    var foundUser = await userService.GetUserByEmailAsync("alice@example.com");
    
    // Get all users
    var allUsers = await userService.GetAllUsersAsync();
    Console.WriteLine($"Total users: {allUsers.Count}");
    
    // Delete a user
    bool deleted = await userService.DeleteUserAsync(alice.Id);
    Console.WriteLine($"User deleted: {deleted}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"User operation failed: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid input: {ex.Message}");
}
```

### Calculator Operations

```csharp
var calculator = new Calculator();

// Basic arithmetic
Console.WriteLine($"Addition: {calculator.Add(10, 5)}");
Console.WriteLine($"Subtraction: {calculator.Subtract(10, 3)}");
Console.WriteLine($"Multiplication: {calculator.Multiply(4, 5)}");

// Division with error handling
try
{
    Console.WriteLine($"Division: {calculator.Divide(10, 2)}");
    calculator.Divide(10, 0); // This will throw an exception
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Math error: {ex.Message}");
}

// Advanced operations
Console.WriteLine($"Power: {calculator.Power(2, 3)}"); // 2^3 = 8
Console.WriteLine($"Square root: {calculator.SquareRoot(16)}"); // √16 = 4

// Static utility methods
double[] numbers = { 1.5, 2.7, 3.2, 4.8, 5.1 };
Console.WriteLine($"Average: {Calculator.Average(numbers)}");
Console.WriteLine($"Maximum: {Calculator.Max(numbers)}");
Console.WriteLine($"Minimum: {Calculator.Min(numbers)}");
```

### Error Handling Patterns

```csharp
// Input validation
try
{
    var invalidUser = new User("", "invalid-email");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation error: {ex.Message}");
    Console.WriteLine($"Parameter: {ex.ParamName}");
}

// Business logic errors
try
{
    await userService.CreateUserAsync("John", "john@example.com");
    await userService.CreateUserAsync("Jane", "john@example.com"); // Duplicate email
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule violation: {ex.Message}");
}

// Collection operations
try
{
    var emptyAverage = Calculator.Average(new double[0]);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Collection error: {ex.Message}");
}
```

## API Documentation

For detailed API documentation including all methods, parameters, return values, and exceptions, see:

📖 **[Complete API Documentation](API_Documentation.md)**

The API documentation includes:
- Detailed method signatures and descriptions
- Parameter specifications with validation rules
- Return value documentation
- Complete exception reference
- Practical usage examples for every public API
- Error handling guidelines

## Development Guidelines

### XML Documentation Standards

All public APIs must include comprehensive XML documentation:

```csharp
/// <summary>
/// Brief description of what the method does.
/// </summary>
/// <param name="parameterName">Description of the parameter</param>
/// <returns>Description of the return value</returns>
/// <exception cref="ExceptionType">When this exception is thrown</exception>
/// <example>
/// <code>
/// // Usage example
/// var result = SomeMethod("example");
/// </code>
/// </example>
public ReturnType SomeMethod(string parameterName)
{
    // Implementation
}
```

### Error Handling Principles

1. **Validate Early**: Check parameters at method entry points
2. **Meaningful Messages**: Provide clear, actionable error messages
3. **Specific Exceptions**: Use appropriate exception types
4. **Parameter Names**: Include parameter names in ArgumentException
5. **Async Exceptions**: Properly propagate exceptions in async methods

### Code Organization

- Use logical namespace organization
- Separate interfaces from implementations
- Group related functionality in appropriate folders
- Follow consistent naming conventions
- Include comprehensive unit tests (recommended)

### Documentation Requirements

- Every public class, interface, method, and property must have XML documentation
- Include at least one practical usage example for complex APIs
- Document all possible exceptions with specific conditions
- Provide parameter validation rules and constraints
- Include performance considerations for complex operations

## Contributing

When contributing to this project:

1. **Follow Documentation Standards**: Ensure all public APIs include comprehensive XML documentation
2. **Add Usage Examples**: Include practical examples for new functionality
3. **Error Handling**: Implement consistent error handling patterns
4. **Testing**: Add appropriate unit tests for new features
5. **Code Review**: Ensure documentation is clear and examples are correct

### Documentation Checklist

- [ ] XML comments for all public APIs
- [ ] Parameter descriptions and validation rules
- [ ] Return value documentation
- [ ] Exception documentation with conditions
- [ ] At least one usage example per public method
- [ ] Performance notes for complex operations
- [ ] Thread safety considerations where applicable

## License

This project is provided as an educational example. Feel free to use it as a template for your own projects.

---

## Additional Resources

- [C# XML Documentation Comments](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/xmldoc/)
- [.NET API Documentation Guidelines](https://docs.microsoft.com/en-us/dotnet/standard/library-guidance/documentation)
- [Best Practices for Exception Handling](https://docs.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)

*Last updated: 2024-12-08*