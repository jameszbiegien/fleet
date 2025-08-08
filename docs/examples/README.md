# Examples

Since there are no public APIs yet, the snippets below illustrate how examples should be written once APIs exist.

## Example Pattern
- Keep examples complete and runnable where possible
- Demonstrate typical usage and edge cases
- Include expected output as comments

### Example: Utility Method
```csharp
namespace Sample
{
    public static class MathUtils
    {
        public static int Add(int a, int b) => a + b;
    }
}

// Usage
var sum = Sample.MathUtils.Add(2, 3);
// Expected: 5
```

Add new example files under this folder when new APIs are introduced.