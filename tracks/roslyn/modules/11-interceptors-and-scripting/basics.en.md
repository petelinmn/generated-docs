---
title: "11 · Interceptors and scripting: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Interceptors and scripting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the compiler as a library](../01-compiler-pipeline/overview.en.md), [generators](../07-source-generators/overview.en.md) · **Time:** ~45 min

## What this module is about

The discounts of the shop change every week: "a tenth if the total is over a thousand". For one line the program has to be built and deployed. One would like to keep the formula in settings and run it. The second task is the opposite: the call `Price.Parse("300 rub")` parses a constant text at every run although the answer is known already at build time.

After the module the reader can:

- run a formula from a string and report a mistake in it;
- explain why a script is compiled once;
- replace a call with an interceptor.

## Model: when a dish is cooked

Ordinary code is a ready dish: assembled beforehand. A script is cooked in front of the guest: the recipe can be changed, but one has to wait and keep a cook, the compiler, in the kitchen. An interceptor is a replacement at serving: the menu says one thing, and the kitchen has agreed beforehand to bring the same thing, but ready.

```mermaid
flowchart LR
  subgraph B["build"]
    S["source code"] --> G["generator + interceptor"] --> D["assembly"]
  end
  subgraph R["run time"]
    D --> P["program"]
    T["a string with a formula"] --> C["Roslyn inside the program"] --> P
  end
```

## Discount formulas

The fields of an order are available to a formula by name: they are taken from the `Order` object.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

var options = ScriptOptions.Default.AddReferences(typeof(Order).Assembly).AddImports("System");
string[] rules = ["Total > 1000 ? Total * 0.1m : 0", "Math.Min(Items * 10, 50)", "Totl * 2", "Total / (Items - Items)"];

foreach (string rule in rules)
{
    Script<decimal> script = CSharpScript.Create<decimal>(rule, options, typeof(Order));
    Diagnostic? error = script.Compile().FirstOrDefault(item => item.Severity == DiagnosticSeverity.Error);
    if (error is not null) { Console.WriteLine($"{rule}  ->  {error}"); continue; }

    ScriptRunner<decimal> run = script.CreateDelegate(); // compile once, run many times
    try { Console.WriteLine($"{rule}  ->  {await run(new Order(1500, 3))}, {await run(new Order(400, 9))}"); }
    catch (DivideByZeroException exception) { Console.WriteLine($"{rule}  ->  {exception.GetType().Name}"); }
}

public record Order(decimal Total, int Items);
```

```text
Total > 1000 ? Total * 0.1m : 0  ->  150.0, 0
Math.Min(Items * 10, 50)  ->  30, 50
Totl * 2  ->  (1,1): error CS0103: The name 'Totl' does not exist in the current context
Total / (Items - Items)  ->  DivideByZeroException
```

- **`ScriptOptions`** is what a script sees: the assembly with `Order` and the namespace `System`.
- **`typeof(Order)`** is the type of the object with data. It has to be `public`.
- **`Compile()`** returns errors without running. The typo `Totl` is found with its place: a formula can be rejected already when settings are saved.
- **`CreateDelegate()`** gives a ready function. Compilation takes noticeable time, and a call is almost like an ordinary method.
- The last formula is right for the compiler but fails when run: a type check does not replace exception handling.

The line `PublishAot=false` is obligatory: with Native AOT code cannot be created at run time.

## Replacing a call at build time

An interceptor is a method with the attribute `InterceptsLocation`. The attribute holds the place of one call, and the compiler directs this call to the interceptor. Such methods are created by a [generator](../07-source-generators/overview.en.md).

`Shop.Generators/Shop.Generators.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

`Shop.Generators/PriceInterceptor.cs`:

```csharp
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shop.Generators;

[Generator]
public sealed class PriceInterceptor : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var calls = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Parse" }, ArgumentList.Arguments.Count: 1 },
            (match, token) =>
            {
                var call = (InvocationExpressionSyntax)match.Node;
                if (match.SemanticModel.GetSymbolInfo(call, token).Symbol?.ContainingType.ToDisplayString() != "Shop.Price") return null;
                if (match.SemanticModel.GetConstantValue(call.ArgumentList.Arguments[0].Expression, token).Value is not string text) return null;
                if (!int.TryParse(text.Split(' ')[0], out int value)) return null;
                return match.SemanticModel.GetInterceptableLocation(call, token) is { } location
                    ? new Call(value, $"{location.GetInterceptsLocationAttributeSyntax()} // {System.IO.Path.GetFileName(location.GetDisplayLocation())}")
                    : (Call?)null;
            }).Where(call => call is not null).Select((call, _) => call!.Value);

        context.RegisterSourceOutput(calls.Collect(), (output, all) =>
        {
            // One method for all calls with the same price.
            var methods = all.GroupBy(call => call.Value).Select(group => $$"""
                {{string.Join("\n", group.Select(call => call.Attribute))}}
                public static int Parse{{group.Key}}(string text) => {{group.Key}};
                """);
            output.AddSource("PriceInterceptors.g.cs", $$"""
                // <auto-generated/>
                #pragma warning disable CS9113 // the compiler reads the arguments
                namespace System.Runtime.CompilerServices
                {
                    [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
                    file sealed class InterceptsLocationAttribute(int version, string data) : System.Attribute { }
                }

                namespace Shop.Generated
                {
                    file static class PriceInterceptors
                    {
                {{string.Join("\n", methods)}}
                    }
                }
                """);
        });
    }

    private record struct Call(int Value, string Attribute);
}
```

- Calls of `Shop.Price.Parse` with a constant string are selected: `GetConstantValue` gives its value.
- `GetInterceptableLocation` returns the place of a call, and `GetInterceptsLocationAttributeSyntax` a ready attribute.
- Calls with the same price get one method with several attributes.
- The attribute itself is declared `file`: it does not clash with the same one of another generator.

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <InterceptorsNamespaces>$(InterceptorsNamespaces);Shop.Generated</InterceptorsNamespaces>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop.Generators/Shop.Generators.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

`InterceptorsNamespaces` is a permission: interceptors are accepted only from the named namespaces.

`Shop/Program.cs`:

```csharp
using Shop;

string typed = "700 rub";
Console.WriteLine(Price.Parse("300 rub"));
Console.WriteLine(Price.Parse("300 rub") + Price.Parse("50 rub"));
Console.WriteLine(Price.Parse(typed));

namespace Shop
{
    public static class Price
    {
        public static int Parse(string text)
        {
            Console.WriteLine($"parsing '{text}' at run time");
            return int.Parse(text.Split(' ')[0]);
        }
    }
}
```

```bash
dotnet run --project Shop
```

```text
300
350
parsing '700 rub' at run time
700
```

The line "parsing…" is printed once, for the value from a variable. Calls with a constant string did not get into `Parse`. The created file:

```bash
sed -n '/namespace Shop.Generated/,$p' Shop/obj/Debug/net11.0/generated/Shop.Generators/Shop.Generators.PriceInterceptor/PriceInterceptors.g.cs
```

```text
namespace Shop.Generated
{
    file static class PriceInterceptors
    {
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNj8AAABQcm9ncmFtLmNz")] // Program.cs(4,25)
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNmoAAABQcm9ncmFtLmNz")] // Program.cs(5,25)
public static int Parse300(string text) => 300;
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNoMAAABQcm9ncmFtLmNz")] // Program.cs(5,50)
public static int Parse50(string text) => 50;
    }
}
```

The original `Program.cs` has not changed. That is both the strength and the danger: the code does not show that another method is called. Interceptors are meant for libraries that do **the same thing but faster**. This is how ASP.NET Core replaces `MapGet` and configuration binding for the sake of Native AOT.

## When to use

**Fits:** formulas and rules changed by trusted people; internal tools; an interceptor is an optimisation of a library.

**Does not fit, better take something else:**

- rules from customers → an expression evaluator without access to .NET;
- a choice from several ready options → ordinary settings and a `switch`;
- logging of all calls → a decorator or middleware, they are visible in the code.

| | Script | `Emit` into memory | Expression evaluator | Interceptor |
|---|---|---|---|---|
| When | run time | run time | run time | build time |
| Abilities | all of C# | all of C#, classes | formulas only | replacing a call |
| Safe for untrusted input | no | no | yes, if limited | — |
| Native AOT | no | no | depends on the library | yes |
| Program size | +Roslyn | +Roslyn | small | unchanged |

## Try it yourself

<details>
<summary>Write the formula `Total > 1000 ? "a lot" : 0`. What does `Compile` answer?</summary>

The error `CS0173`: a string and a number have no common type, so the type of the whole expression cannot be determined.

</details>

<details>
<summary>Remove `Shop.Generated` from `InterceptorsNamespaces`. What happens?</summary>

A compile error: interception from this namespace is not allowed. The message suggests the needed line for the project.

</details>

<details>
<summary>Replace `typed` with a `const string`. How many times is "parsing" printed?</summary>

Not once: the value of a constant is known at build time.

</details>

## Common mistakes

- ❌ `EvaluateAsync` for every order → ✅ `CreateDelegate` once, and keep it.
- ❌ Running a formula from an input field of a site → ✅ a limited language.
- ❌ An interceptor with different behaviour → ✅ the same result, only faster.

## Summary

- A script is compilation inside a program: flexible, but expensive and with full rights.
- Mistakes in a formula are visible before it runs.
- An interceptor replaces one call and requires the project's permission.

**Next:** all the tools worked with one project. Changing a whole solution at once is in [module 12](../12-tooling/overview.en.md).

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Interceptors](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
