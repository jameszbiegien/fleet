# API Documentation

## Table of Contents
1. [Overview](#overview)
2. [Models](#models)
   - [User](#user)
3. [Services](#services)
   - [IUserService](#iuserservice)
   - [UserService](#userservice)
4. [Utilities](#utilities)
   - [Calculator](#calculator)
5. [Examples](#examples)
6. [Error Handling](#error-handling)

## Overview

The Documentation Example project demonstrates comprehensive C# API documentation with XML comments, proper error handling, and detailed usage examples. This project includes models, services, and utility classes that showcase best practices for public API design.

## Models

### User

**Namespace:** `DocumentationExample.Models`

Represents a user in the system with basic profile information. The User class is immutable after construction to ensure data integrity.

#### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `Guid` | Gets the unique identifier for the user (auto-generated) |
| `Name` | `string` | Gets the full name of the user |
| `Email` | `string` | Gets the email address of the user (validated format) |
| `CreatedAt` | `DateTime` | Gets the UTC timestamp when the user was created |

#### Constructors

##### `User(string name, string email)`

Initializes a new instance of the User class with the specified name and email.

**Parameters:**
- `name` (string): The full name of the user. Cannot be null or empty.
- `email` (string): The email address of the user. Must be a valid email format.

**Exceptions:**
- `ArgumentException`: Thrown when name is null, empty, or whitespace only.
- `ArgumentException`: Thrown when email is null, empty, or not in a valid email format.

**Example:**
```csharp
// Valid user creation
var user = new User("John Doe", "john@example.com");
Console.WriteLine($"User ID: {user.Id}");
Console.WriteLine($"Name: {user.Name}");
Console.WriteLine($"Email: {user.Email}");
Console.WriteLine($"Created: {user.CreatedAt}");

// This will throw an ArgumentException
try
{
    var invalidUser = new User("", "invalid-email");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

#### Methods

##### `ToString()`

Returns a string representation of the user.

**Returns:** A string containing the user's name and email in the format "Name (Email)"

**Example:**
```csharp
var user = new User("John Doe", "john@example.com");
Console.WriteLine(user.ToString()); // Output: "John Doe (john@example.com)"
```

##### `Equals(object obj)`

Determines whether the specified object is equal to the current user. Two users are considered equal if they have the same Id.

**Parameters:**
- `obj` (object): The object to compare with the current user

**Returns:** `true` if the specified object is equal to the current user; otherwise, `false`

##### `GetHashCode()`

Returns the hash code for this user based on the user's Id.

**Returns:** A hash code for the current user

---

## Services

### IUserService

**Namespace:** `DocumentationExample.Services`

Defines the contract for user management operations. This interface provides a consistent API for user-related operations regardless of the underlying implementation.

#### Methods

##### `CreateUserAsync(string name, string email)`

Creates a new user with the specified name and email.

**Parameters:**
- `name` (string): The full name of the user
- `email` (string): The email address of the user

**Returns:** `Task<User>` - A task that represents the asynchronous operation containing the created user

**Exceptions:**
- `ArgumentException`: Thrown when name or email is invalid
- `InvalidOperationException`: Thrown when a user with the same email already exists

##### `GetUserByIdAsync(Guid id)`

Retrieves a user by their unique identifier.

**Parameters:**
- `id` (Guid): The unique identifier of the user

**Returns:** `Task<User>` - A task containing the user if found; otherwise, null

##### `GetUserByEmailAsync(string email)`

Retrieves a user by their email address.

**Parameters:**
- `email` (string): The email address of the user

**Returns:** `Task<User>` - A task containing the user if found; otherwise, null

**Exceptions:**
- `ArgumentException`: Thrown when email is null or empty

##### `GetAllUsersAsync()`

Retrieves all users in the system.

**Returns:** `Task<List<User>>` - A task containing a list of all users

##### `DeleteUserAsync(Guid id)`

Deletes a user by their unique identifier.

**Parameters:**
- `id` (Guid): The unique identifier of the user to delete

**Returns:** `Task<bool>` - A task indicating whether the user was successfully deleted

##### `GetUserCount()`

Gets the total number of users in the system.

**Returns:** `int` - The total count of users

### UserService

**Namespace:** `DocumentationExample.Services`

Provides services for managing user operations in the system. This service handles user creation, retrieval, updates, and deletion operations. All operations are thread-safe and designed for async execution.

**Implements:** `IUserService`

#### Constructor

##### `UserService()`

Initializes a new instance of the UserService class.

**Example:**
```csharp
var userService = new UserService();
```

#### Methods

All methods implement the `IUserService` interface. See [IUserService](#iuserservice) for method signatures.

**Usage Examples:**

```csharp
var userService = new UserService();

// Create a new user
try
{
    var user = await userService.CreateUserAsync("John Doe", "john@example.com");
    Console.WriteLine($"Created user: {user.Name}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"User already exists: {ex.Message}");
}

// Retrieve user by ID
var userId = user.Id;
var foundUser = await userService.GetUserByIdAsync(userId);
if (foundUser != null)
{
    Console.WriteLine($"Found user: {foundUser.Name}");
}

// Retrieve user by email
var userByEmail = await userService.GetUserByEmailAsync("john@example.com");

// Get all users
var allUsers = await userService.GetAllUsersAsync();
Console.WriteLine($"Total users: {allUsers.Count}");

// Delete a user
bool deleted = await userService.DeleteUserAsync(userId);
Console.WriteLine($"User deleted: {deleted}");

// Get user count
int count = userService.GetUserCount();
Console.WriteLine($"Current user count: {count}");
```

---

## Utilities

### Calculator

**Namespace:** `DocumentationExample.Utils`

Provides basic mathematical calculation operations. This utility class implements common arithmetic operations with proper error handling. The Calculator class is designed to be stateless and thread-safe.

#### Instance Methods

##### `Add(int a, int b)`

Adds two integer numbers.

**Parameters:**
- `a` (int): The first number to add
- `b` (int): The second number to add

**Returns:** `int` - The sum of the two numbers

**Example:**
```csharp
var calculator = new Calculator();
int result = calculator.Add(10, 5); // Returns 15
int negativeResult = calculator.Add(-10, 5); // Returns -5
```

##### `Add(double a, double b)`

Adds two double-precision floating-point numbers.

**Parameters:**
- `a` (double): The first number to add
- `b` (double): The second number to add

**Returns:** `double` - The sum of the two numbers

**Example:**
```csharp
var calculator = new Calculator();
double result = calculator.Add(10.5, 5.25); // Returns 15.75
```

##### `Subtract(int a, int b)`

Subtracts the second number from the first number.

**Parameters:**
- `a` (int): The number to subtract from
- `b` (int): The number to subtract

**Returns:** `int` - The difference between the two numbers

**Example:**
```csharp
var calculator = new Calculator();
int result = calculator.Subtract(10, 3); // Returns 7
```

##### `Subtract(double a, double b)`

Subtracts the second double-precision number from the first.

**Parameters:**
- `a` (double): The number to subtract from
- `b` (double): The number to subtract

**Returns:** `double` - The difference between the two numbers

##### `Multiply(int a, int b)`

Multiplies two integer numbers.

**Parameters:**
- `a` (int): The first number to multiply
- `b` (int): The second number to multiply

**Returns:** `int` - The product of the two numbers

**Example:**
```csharp
var calculator = new Calculator();
int result = calculator.Multiply(4, 5); // Returns 20
```

##### `Multiply(double a, double b)`

Multiplies two double-precision floating-point numbers.

**Parameters:**
- `a` (double): The first number to multiply
- `b` (double): The second number to multiply

**Returns:** `double` - The product of the two numbers

##### `Divide(int a, int b)`

Divides the first number by the second number.

**Parameters:**
- `a` (int): The dividend (number to be divided)
- `b` (int): The divisor (number to divide by)

**Returns:** `double` - The quotient of the division

**Exceptions:**
- `DivideByZeroException`: Thrown when the divisor is zero

**Example:**
```csharp
var calculator = new Calculator();
double result = calculator.Divide(10, 2); // Returns 5.0

// Handle division by zero
try
{
    calculator.Divide(10, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

##### `Divide(double a, double b)`

Divides the first double-precision number by the second.

**Parameters:**
- `a` (double): The dividend (number to be divided)
- `b` (double): The divisor (number to divide by)

**Returns:** `double` - The quotient of the division

**Exceptions:**
- `DivideByZeroException`: Thrown when the divisor is zero

##### `Power(double baseNumber, double exponent)`

Calculates the power of a number raised to the specified exponent.

**Parameters:**
- `baseNumber` (double): The base number
- `exponent` (double): The exponent to raise the base to

**Returns:** `double` - The result of baseNumber raised to the power of exponent

**Example:**
```csharp
var calculator = new Calculator();
double result = calculator.Power(2, 3); // Returns 8.0 (2^3)
double squareRoot = calculator.Power(9, 0.5); // Returns 3.0 (√9)
double reciprocal = calculator.Power(2, -1); // Returns 0.5 (1/2)
```

##### `SquareRoot(double number)`

Calculates the square root of the specified number.

**Parameters:**
- `number` (double): The number to calculate the square root of

**Returns:** `double` - The square root of the number

**Exceptions:**
- `ArgumentException`: Thrown when the number is negative

**Example:**
```csharp
var calculator = new Calculator();
double result = calculator.SquareRoot(16); // Returns 4.0

// Handle negative numbers
try
{
    calculator.SquareRoot(-4);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

#### Static Methods

##### `Average(IEnumerable<double> numbers)`

Calculates the average of a collection of double-precision numbers. This is a static method that can be called without creating an instance.

**Parameters:**
- `numbers` (IEnumerable<double>): The collection of numbers to average

**Returns:** `double` - The arithmetic mean of the numbers

**Exceptions:**
- `ArgumentNullException`: Thrown when the numbers collection is null
- `ArgumentException`: Thrown when the numbers collection is empty

**Example:**
```csharp
// Using static method
double[] values = { 1.0, 2.0, 3.0, 4.0, 5.0 };
double average = Calculator.Average(values); // Returns 3.0

// Using with List
var list = new List<double> { 10.0, 20.0, 30.0 };
double listAverage = Calculator.Average(list); // Returns 20.0
```

##### `Max(IEnumerable<double> numbers)`

Finds the maximum value in a collection of numbers.

**Parameters:**
- `numbers` (IEnumerable<double>): The collection of numbers to find the maximum from

**Returns:** `double` - The largest number in the collection

**Exceptions:**
- `ArgumentNullException`: Thrown when the numbers collection is null
- `ArgumentException`: Thrown when the numbers collection is empty

**Example:**
```csharp
double[] values = { 1.5, 7.2, 3.8, 9.1, 2.4 };
double max = Calculator.Max(values); // Returns 9.1
```

##### `Min(IEnumerable<double> numbers)`

Finds the minimum value in a collection of numbers.

**Parameters:**
- `numbers` (IEnumerable<double>): The collection of numbers to find the minimum from

**Returns:** `double` - The smallest number in the collection

**Exceptions:**
- `ArgumentNullException`: Thrown when the numbers collection is null
- `ArgumentException`: Thrown when the numbers collection is empty

**Example:**
```csharp
double[] values = { 1.5, 7.2, 3.8, 9.1, 2.4 };
double min = Calculator.Min(values); // Returns 1.5
```

---

## Examples

### Complete Usage Example

```csharp
using System;
using System.Threading.Tasks;
using DocumentationExample.Models;
using DocumentationExample.Services;
using DocumentationExample.Utils;

class Program
{
    static async Task Main(string[] args)
    {
        // Initialize services
        var userService = new UserService();
        var calculator = new Calculator();

        // User operations
        try
        {
            // Create users
            var user1 = await userService.CreateUserAsync("Alice Smith", "alice@example.com");
            var user2 = await userService.CreateUserAsync("Bob Johnson", "bob@example.com");
            
            Console.WriteLine($"Created users:");
            Console.WriteLine($"- {user1}");
            Console.WriteLine($"- {user2}");

            // Retrieve users
            var foundUser = await userService.GetUserByEmailAsync("alice@example.com");
            Console.WriteLine($"Found user by email: {foundUser}");

            // List all users
            var allUsers = await userService.GetAllUsersAsync();
            Console.WriteLine($"Total users: {allUsers.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"User operation error: {ex.Message}");
        }

        // Calculator operations
        Console.WriteLine("\nCalculator Operations:");
        
        // Basic arithmetic
        Console.WriteLine($"10 + 5 = {calculator.Add(10, 5)}");
        Console.WriteLine($"10 - 3 = {calculator.Subtract(10, 3)}");
        Console.WriteLine($"4 * 5 = {calculator.Multiply(4, 5)}");
        Console.WriteLine($"10 / 2 = {calculator.Divide(10, 2)}");
        
        // Advanced operations
        Console.WriteLine($"2^3 = {calculator.Power(2, 3)}");
        Console.WriteLine($"√16 = {calculator.SquareRoot(16)}");
        
        // Static methods
        double[] numbers = { 1.0, 2.0, 3.0, 4.0, 5.0 };
        Console.WriteLine($"Average of [1,2,3,4,5] = {Calculator.Average(numbers)}");
        Console.WriteLine($"Max of [1,2,3,4,5] = {Calculator.Max(numbers)}");
        Console.WriteLine($"Min of [1,2,3,4,5] = {Calculator.Min(numbers)}");
    }
}
```

### Error Handling Examples

```csharp
// User validation errors
try
{
    var invalidUser = new User("", "invalid-email");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"User creation error: {ex.Message}");
}

// Duplicate user creation
try
{
    await userService.CreateUserAsync("John", "john@example.com");
    await userService.CreateUserAsync("Jane", "john@example.com"); // Same email
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Duplicate user error: {ex.Message}");
}

// Calculator division by zero
try
{
    var result = calculator.Divide(10, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Math error: {ex.Message}");
}

// Calculator negative square root
try
{
    var result = calculator.SquareRoot(-4);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Math error: {ex.Message}");
}

// Empty collection operations
try
{
    var average = Calculator.Average(new double[0]);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Collection error: {ex.Message}");
}
```

---

## Error Handling

All public APIs in this project follow consistent error handling patterns:

### Common Exception Types

- **ArgumentException**: Thrown when method parameters are invalid (null, empty, out of range)
- **ArgumentNullException**: Thrown when required parameters are null
- **InvalidOperationException**: Thrown when operations cannot be completed due to object state
- **DivideByZeroException**: Thrown when attempting mathematical division by zero

### Best Practices

1. **Validate Input**: All public methods validate their parameters and throw meaningful exceptions
2. **Async Exception Handling**: Async methods properly propagate exceptions through Task results
3. **Thread Safety**: Service classes use appropriate locking mechanisms for thread safety
4. **Meaningful Messages**: All exceptions include descriptive error messages
5. **Parameter Names**: ArgumentException and ArgumentNullException include parameter names for debugging

### Exception Handling Guidelines

- Always wrap API calls in try-catch blocks when appropriate
- Handle specific exception types rather than catching generic Exception
- Log exceptions for debugging and monitoring
- Provide user-friendly error messages in applications
- Use async/await pattern properly to handle exceptions in async methods

---

*Generated on: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC*