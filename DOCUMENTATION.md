# Project Documentation

This repository currently has no public APIs, functions, or components implemented. As the codebase grows, this document will serve as the canonical index for all public surfaces, examples, and usage instructions.

## Public API Surface
- None defined yet.

## How to Add a Public API (C#)
Add XML documentation comments to every public type and member. Example:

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
        /// <example>
        /// <code>
        /// var result = MathUtils.Add(2, 3);
        /// Console.WriteLine(result); // 5
        /// </code>
        /// </example>
        public static int Add(int a, int b)
        {
            return a + b;
        }
    }
}
```

### Usage Example
```csharp
// In your application code
var result = Sample.MathUtils.Add(2, 3);
Console.WriteLine($"Sum: {result}");
```

## Documentation Conventions
- Write XML doc comments for all public APIs: `<summary>`, `<param>`, `<returns>`, `<exception>`, `<remarks>`, `<example>`.
- Prefer descriptive names over abbreviations.
- Keep examples compilable and runnable where possible.

## Enabling XML Documentation Output
If/when a `.csproj` is added, enable XML docs so external tools can generate reference documentation:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <!-- Optional: suppress warnings for missing XML docs while drafting -->
    <NoWarn>$(NoWarn);1591</NoWarn>
  </PropertyGroup>
</Project>
```

## Generating a Documentation Site (Optional)
You can use DocFX to build a browsable API reference:
- Install: `dotnet tool update -g docfx`
- Init: `docfx init -q`
- Build: `docfx docfx_project/docfx.json`
- Serve: `docfx serve _site`

## Directory
- See `docs/` for structured guides, API index, and examples.