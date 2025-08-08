# API Documentation Template

This template provides a standardized format for documenting C# APIs, functions, and components. Use this as a guide when creating documentation for your own projects.

## Documentation Standards Checklist

- [ ] All public classes have comprehensive XML documentation
- [ ] All public methods include parameter descriptions
- [ ] Return values are documented with types and descriptions
- [ ] All possible exceptions are documented with conditions
- [ ] Usage examples are provided for complex methods
- [ ] Thread safety considerations are noted where applicable
- [ ] Performance considerations are documented for complex operations

## Class Documentation Template

```csharp
/// <summary>
/// [Brief description of what the class does - 1-2 sentences]
/// [Optional: More detailed description of the class purpose and responsibilities]
/// </summary>
/// <remarks>
/// [Optional: Additional implementation details, design decisions, thread safety notes]
/// [Include any important limitations or considerations]
/// [Performance characteristics if relevant]
/// </remarks>
/// <example>
/// <code>
/// // Basic usage example
/// var instance = new YourClass();
/// var result = instance.SomeMethod("parameter");
/// Console.WriteLine(result);
/// </code>
/// </example>
public class YourClass
{
    // Class implementation
}
```

## Interface Documentation Template

```csharp
/// <summary>
/// [Brief description of the interface contract - what it defines]
/// [Describe what implementing classes should provide]
/// </summary>
/// <remarks>
/// [Implementation guidelines and requirements]
/// [Thread safety expectations]
/// [Any design patterns or principles to follow]
/// </remarks>
/// <example>
/// <code>
/// // Example of using the interface
/// public class ExampleImplementation : IYourInterface
/// {
///     public ReturnType Method(ParameterType param)
///     {
///         // Implementation
///     }
/// }
/// 
/// // Usage with dependency injection
/// public class Consumer
/// {
///     private readonly IYourInterface _service;
///     
///     public Consumer(IYourInterface service)
///     {
///         _service = service;
///     }
/// }
/// </code>
/// </example>
public interface IYourInterface
{
    // Interface definition
}
```

## Property Documentation Template

```csharp
/// <summary>
/// [Brief description of what the property represents]
/// </summary>
/// <value>[Description of the property value and its type]</value>
/// <example>
/// <code>
/// var instance = new YourClass();
/// Console.WriteLine(instance.PropertyName); // Example output or usage
/// </code>
/// </example>
public PropertyType PropertyName { get; set; }

/// <summary>
/// [For read-only properties, describe how the value is determined]
/// </summary>
/// <value>[Description including when/how it's set]</value>
public PropertyType ReadOnlyProperty { get; }
```

## Method Documentation Template

### Simple Method

```csharp
/// <summary>
/// [Brief description of what the method does]
/// </summary>
/// <param name="parameter1">[Description of first parameter, including constraints]</param>
/// <param name="parameter2">[Description of second parameter, including constraints]</param>
/// <returns>[Description of return value and its meaning]</returns>
/// <exception cref="ArgumentException">Thrown when [specific condition]</exception>
/// <exception cref="ArgumentNullException">Thrown when [parameter] is null</exception>
/// <example>
/// <code>
/// var instance = new YourClass();
/// var result = instance.SimpleMethod("example", 42);
/// Console.WriteLine($"Result: {result}");
/// </code>
/// </example>
public ReturnType SimpleMethod(string parameter1, int parameter2)
{
    // Implementation
}
```

### Async Method

```csharp
/// <summary>
/// [Brief description of the async operation]
/// [Mention what I/O or long-running operations are performed]
/// </summary>
/// <param name="parameter">[Parameter description including validation rules]</param>
/// <returns>
/// A task that represents the asynchronous operation. 
/// The task result contains [description of the actual return value].
/// </returns>
/// <exception cref="ArgumentException">Thrown when [specific condition]</exception>
/// <exception cref="InvalidOperationException">Thrown when [operation cannot be completed]</exception>
/// <example>
/// <code>
/// var service = new YourService();
/// try
/// {
///     var result = await service.AsyncMethod("parameter");
///     Console.WriteLine($"Success: {result}");
/// }
/// catch (InvalidOperationException ex)
/// {
///     Console.WriteLine($"Operation failed: {ex.Message}");
/// }
/// </code>
/// </example>
public async Task<ReturnType> AsyncMethod(string parameter)
{
    // Async implementation
}
```

### Static Method

```csharp
/// <summary>
/// [Brief description of the static method]
/// [Mention that it's a utility method that doesn't require instance]
/// </summary>
/// <param name="collection">[Description of collection parameter]</param>
/// <returns>[Description of computed result]</returns>
/// <exception cref="ArgumentNullException">Thrown when collection is null</exception>
/// <exception cref="ArgumentException">Thrown when collection is empty</exception>
/// <example>
/// <code>
/// // Static method usage - no instance required
/// var numbers = new[] { 1.0, 2.0, 3.0, 4.0, 5.0 };
/// var result = YourClass.StaticMethod(numbers);
/// Console.WriteLine($"Result: {result}");
/// 
/// // Handle exceptions
/// try
/// {
///     YourClass.StaticMethod(null); // Will throw ArgumentNullException
/// }
/// catch (ArgumentNullException ex)
/// {
///     Console.WriteLine($"Error: {ex.Message}");
/// }
/// </code>
/// </example>
public static ReturnType StaticMethod(IEnumerable<double> collection)
{
    // Static implementation
}
```

### Overloaded Methods

```csharp
/// <summary>
/// [Description of the method - common functionality]
/// [This overload: specific details about this version]
/// </summary>
/// <param name="a">[First parameter description]</param>
/// <param name="b">[Second parameter description]</param>
/// <returns>[Return value description]</returns>
/// <example>
/// <code>
/// var calculator = new Calculator();
/// int result = calculator.Add(10, 5); // Integer addition
/// </code>
/// </example>
public int Add(int a, int b)
{
    return a + b;
}

/// <summary>
/// [Description of the method - common functionality]
/// [This overload: how it differs from the integer version]
/// </summary>
/// <param name="a">[First parameter description with type-specific notes]</param>
/// <param name="b">[Second parameter description with type-specific notes]</param>
/// <returns>[Return value description with precision notes]</returns>
/// <example>
/// <code>
/// var calculator = new Calculator();
/// double result = calculator.Add(10.5, 5.25); // Floating-point addition
/// </code>
/// </example>
public double Add(double a, double b)
{
    return a + b;
}
```

## Constructor Documentation Template

```csharp
/// <summary>
/// Initializes a new instance of the [ClassName] class with [description of what's being initialized].
/// </summary>
/// <param name="parameter">[Description of constructor parameter]</param>
/// <exception cref="ArgumentException">Thrown when [parameter validation fails]</exception>
/// <example>
/// <code>
/// // Basic construction
/// var instance = new YourClass("parameter");
/// 
/// // Construction with validation handling
/// try
/// {
///     var instance = new YourClass("");
/// }
/// catch (ArgumentException ex)
/// {
///     Console.WriteLine($"Invalid parameter: {ex.Message}");
/// }
/// </code>
/// </example>
public YourClass(string parameter)
{
    // Constructor implementation
}
```

## Enum Documentation Template

```csharp
/// <summary>
/// [Description of what the enumeration represents]
/// [When and how it should be used]
/// </summary>
/// <example>
/// <code>
/// var status = Status.Active;
/// if (status == Status.Active)
/// {
///     Console.WriteLine("Item is active");
/// }
/// </code>
/// </example>
public enum Status
{
    /// <summary>
    /// [Description of this enum value and when it's used]
    /// </summary>
    Active = 1,
    
    /// <summary>
    /// [Description of this enum value and when it's used]
    /// </summary>
    Inactive = 2,
    
    /// <summary>
    /// [Description of this enum value and when it's used]
    /// </summary>
    Pending = 3
}
```

## Common Documentation Patterns

### Error Handling Documentation

```csharp
/// <summary>
/// [Method description]
/// </summary>
/// <param name="input">[Parameter description with validation rules]</param>
/// <returns>[Return description]</returns>
/// <exception cref="ArgumentNullException">
/// Thrown when <paramref name="input"/> is null.
/// </exception>
/// <exception cref="ArgumentException">
/// Thrown when <paramref name="input"/> is empty or contains invalid characters.
/// </exception>
/// <exception cref="InvalidOperationException">
/// Thrown when the operation cannot be completed due to the current state of the object.
/// </exception>
/// <example>
/// <code>
/// try
/// {
///     var result = method.ProcessInput("valid input");
/// }
/// catch (ArgumentException ex)
/// {
///     Console.WriteLine($"Invalid input: {ex.Message}");
/// }
/// catch (InvalidOperationException ex)
/// {
///     Console.WriteLine($"Cannot process: {ex.Message}");
/// }
/// </code>
/// </example>
```

### Thread Safety Documentation

```csharp
/// <summary>
/// [Method description]
/// </summary>
/// <param name="data">[Parameter description]</param>
/// <returns>[Return description]</returns>
/// <remarks>
/// This method is thread-safe and can be called concurrently from multiple threads.
/// [OR: This method is not thread-safe. External synchronization is required for concurrent access.]
/// </remarks>
/// <example>
/// <code>
/// // Safe for concurrent use
/// var tasks = Enumerable.Range(0, 10)
///     .Select(i => Task.Run(() => method.ThreadSafeOperation(i)))
///     .ToArray();
/// await Task.WhenAll(tasks);
/// </code>
/// </example>
```

### Performance Documentation

```csharp
/// <summary>
/// [Method description]
/// </summary>
/// <param name="collection">[Parameter description]</param>
/// <returns>[Return description]</returns>
/// <remarks>
/// Time Complexity: O(n) where n is the number of elements in the collection.
/// Space Complexity: O(1) - uses constant additional space.
/// [OR: This operation may be expensive for large collections. Consider using async version for collections > 1000 elements.]
/// </remarks>
/// <example>
/// <code>
/// var largeCollection = Enumerable.Range(1, 1000000);
/// // For large collections, consider performance implications
/// var result = YourClass.ProcessCollection(largeCollection);
/// </code>
/// </example>
```

## Documentation Best Practices

### Do's

✅ **Use clear, concise language**
- Write in present tense for summaries
- Use action verbs ("Calculates", "Retrieves", "Creates")
- Be specific about what the method does

✅ **Provide practical examples**
- Show real-world usage scenarios
- Include error handling in examples
- Demonstrate edge cases when relevant

✅ **Document all parameters thoroughly**
- Specify validation rules and constraints
- Mention null handling behavior
- Include range restrictions or format requirements

✅ **Be comprehensive with exceptions**
- Document all possible exceptions
- Specify exact conditions that trigger exceptions
- Use `<paramref>` to reference parameters

✅ **Include performance considerations**
- Mention time/space complexity for algorithms
- Note async vs sync implications
- Warn about expensive operations

### Don'ts

❌ **Don't repeat the method name**
- Bad: "Adds two numbers using the Add method"
- Good: "Calculates the sum of two numbers"

❌ **Don't use implementation details in summaries**
- Bad: "Uses a for loop to iterate through the collection"
- Good: "Finds the maximum value in the collection"

❌ **Don't skip exception documentation**
- Always document exceptions that public methods can throw
- Include specific conditions for each exception

❌ **Don't write overly verbose descriptions**
- Keep summaries concise but complete
- Save detailed explanations for remarks section

❌ **Don't forget to update documentation**
- Keep documentation in sync with code changes
- Update examples when method signatures change

## Markdown Documentation Structure

When creating separate documentation files (like API_Documentation.md), use this structure:

```markdown
# [Project Name] API Documentation

## Table of Contents
1. [Overview](#overview)
2. [Getting Started](#getting-started)
3. [API Reference](#api-reference)
   - [Namespace.ClassName](#classname)
4. [Examples](#examples)
5. [Error Handling](#error-handling)

## Overview
[Project description and purpose]

## Getting Started
[Installation and setup instructions]

## API Reference

### ClassName

**Namespace:** `Your.Namespace`

[Class description]

#### Properties
| Property | Type | Description |
|----------|------|-------------|
| PropertyName | Type | Description |

#### Methods

##### MethodName(parameters)
[Method documentation with parameters, returns, exceptions, and examples]

## Examples
[Comprehensive usage examples]

## Error Handling
[Common exceptions and handling patterns]
```

---

**Remember:** Good documentation is just as important as good code. Take the time to write clear, comprehensive documentation that helps other developers (and your future self) understand and use your APIs effectively.

*Template version: 1.0 | Last updated: 2024-12-08*