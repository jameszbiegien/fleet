# Documentation Style Guide (C#)

## Goals
- Make APIs self-explanatory with XML doc comments
- Provide concise summaries and thorough examples
- Document edge cases, exceptions, and performance notes

## Required Elements for Public Members
- `<summary>`: one or two sentences
- `<param>` for each parameter
- `<returns>` for non-void methods
- `<exception>` for expected thrown exceptions
- `<example>` with compilable code
- `<remarks>` for additional details

## Example
```csharp
namespace Sample
{
    /// <summary>
    /// Provides arithmetic utilities.
    /// </summary>
    public static class MathUtils
    {
        /// <summary>
        /// Calculates the sum of two integers.
        /// </summary>
        /// <param name="a">The first addend.</param>
        /// <param name="b">The second addend.</param>
        /// <returns>The resulting sum.</returns>
        /// <exception cref="OverflowException">If the result overflows the bounds of <see cref="int"/>.</exception>
        /// <example>
        /// <code>
        /// var sum = MathUtils.Add(2, 3);
        /// Console.WriteLine(sum); // 5
        /// </code>
        /// </example>
        public static int Add(int a, int b)
        {
            checked { return a + b; }
        }
    }
}
```

## Writing Guidelines
- Prefer active voice and present tense
- Use precise terminology; avoid ambiguity
- Keep summaries short; move details to `<remarks>`
- Link to related APIs with `<see cref="..."/>`

## Versioning and Stability
- Clearly state breaking changes in release notes
- Use semantic versioning for public APIs
- Mark experimental APIs in documentation notes