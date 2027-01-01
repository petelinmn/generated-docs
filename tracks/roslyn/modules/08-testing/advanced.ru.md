---
title: "08 · Тестирование: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Как читать отчёт

Примеры ниже — однофайловые программы: тест без xUnit бросает `InvalidOperationException` с отчётом. Строка `PublishAot=false` нужна, потому что библиотека создаёт типы во время работы.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

foreach (string source in new[]
{
    "class [|order|] { }",
    "class {|#0:order|} { }",
    "class order { }",
    "class [|order|] { Cart cart; }",
})
{
    var test = new CSharpAnalyzerTest<NameAnalyzer, DefaultVerifier> { TestCode = source };
    if (source.Contains("#0"))
        test.ExpectedDiagnostics.Add(new DiagnosticResult("SHOP007", DiagnosticSeverity.Warning).WithLocation(0).WithArguments("Order"));
    try { await test.RunAsync(); Console.WriteLine($"OK    {source}"); }
    catch (InvalidOperationException error) { Console.WriteLine($"FAIL  {source}\n{error.Message.Trim()}"); }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class NameAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP007", "Class name", "Class '{0}' must start with a capital letter", "Naming", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            if (char.IsLower(symbol.Symbol.Name[0]))
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, symbol.Symbol.Locations[0], symbol.Symbol.Name));
        }, SymbolKind.NamedType);
    }
}
```

```text
OK    class [|order|] { }
FAIL  class {|#0:order|} { }
Expected diagnostic message arguments to match

Expected diagnostic:
    // /0/Test0.cs(1,7,1,12): warning SHOP007
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("Order"),

Actual diagnostic:
    // /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
FAIL  class order { }
Mismatch between number of diagnostics returned, expected "0" actual "1"

Diagnostics:
// /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
FAIL  class [|order|] { Cart cart; }
Mismatch between number of diagnostics returned, expected "1" actual "2"

Diagnostics:
// /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
// /0/Test0.cs(1,15): error CS0246: The type or namespace name 'Cart' could not be found (are you missing a using directive or an assembly reference?)
DiagnosticResult.CompilerError("CS0246").WithSpan(1, 15, 1, 19).WithArguments("Cart"),
```

Четыре случая:

1. Место совпало — тест прошёл.
2. Место верное, но аргумент сообщения другой. Так ловят `'{0}'` с неправильным именем.
3. Разметку забыли. Отчёт даёт готовую строку `WithSpan(...)`.
4. Пример не компилируется: тип `Cart` не объявлен. Ошибка компилятора считается лишней диагностикой.

## Разметка

| Запись | Значение |
|---|---|
| `[\|код\|]` | диагностика единственного правила |
| `{\|SHOP001:код\|}` | диагностика с этим кодом |
| `{\|#0:код\|}` | место с номером; подробности — в `ExpectedDiagnostics` |
| `$$` | положение курсора (для рефакторингов) |

Код компилятора тоже можно ожидать: `{|CS0246:Cart|}`. Это нужно для примеров с ошибками.

## Настройки правила

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

foreach (var (limit, source) in new[]
{
    ("2", "class Cart { void [|Add|](int a, int b, int c) { } }"),
    ("3", "class Cart { void Add(int a, int b, int c) { } }"),
    ("many", "class Cart { void Add(int a, int b, int c) { } }"),
})
{
    var test = new CSharpAnalyzerTest<ParameterCountAnalyzer, DefaultVerifier>
    {
        TestState =
        {
            Sources = { source },
            AnalyzerConfigFiles = { ("/.editorconfig", $"root = true\n[*.cs]\nshop.max_parameters = {limit}\n") },
        },
    };
    await test.RunAsync();
    Console.WriteLine($"max_parameters = {limit}: passed");
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class ParameterCountAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP003", "Too many parameters", "'{0}' has too many parameters", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            var method = (IMethodSymbol)symbol.Symbol;
            if (method.Locations[0].SourceTree is not { } tree) return;
            AnalyzerConfigOptions options = symbol.Options.AnalyzerConfigOptionsProvider.GetOptions(tree);
            int limit = options.TryGetValue("shop.max_parameters", out string? text) && int.TryParse(text, out int value) ? value : 4;
            if (method.Parameters.Length > limit)
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, SymbolKind.Method);
    }
}
```

```text
max_parameters = 2: passed
max_parameters = 3: passed
max_parameters = many: passed
```

Последний случай — неверное значение: правило не упало и взяло предел по умолчанию. `TestState` содержит ещё `AdditionalFiles`, `AdditionalReferences` и `OutputKind`; последний нужен для верхнеуровневого кода.

Опции языка меняют через `SolutionTransforms`: версия C#, `nullable`, символы `#if`.

## Генератор: точное сравнение

```csharp
#:package Microsoft.CodeAnalysis.CSharp.SourceGenerators.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;

foreach (string name in new[] { "Cart", "Basket" })
{
    var test = new CSharpSourceGeneratorTest<NameGenerator, DefaultVerifier>
    {
        TestState =
        {
            Sources = { "partial class Cart { string Show() => TypeName; }" },
            GeneratedSources = { (typeof(NameGenerator), "Cart.g.cs", SourceText.From($"partial class Cart {{ public const string TypeName = \"{name}\"; }}", Encoding.UTF8)) },
        },
    };
    try { await test.RunAsync(); Console.WriteLine("passed"); }
    catch (InvalidOperationException error) { Console.WriteLine(error.Message.Trim()); }
}

[Generator]
public class NameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource($"{name}.g.cs", SourceText.From($"partial class {name} {{ public const string TypeName = \"{name}\"; }}", Encoding.UTF8)));
    }
}
```

```text
passed
Context: Source generator application
Context: Verifying source generated files
content of 'app\NameGenerator\Cart.g.cs' did not match. Diff shown with expected as baseline:
-partial class Cart { public const string TypeName = "Basket"; }
+partial class Cart { public const string TypeName = "Cart"; }
```

Второй проход намеренно ожидает другое имя: отчёт показывает разницу построчно. Сравниваются имя файла, текст и кодировка, поэтому и генератор, и тест передают `SourceText` с `Encoding.UTF8`.

Способ хорош для коротких файлов. Для длинных ожидаемый текст в тесте неудобно поддерживать.

## Генератор: снимки

Снимок — ожидаемый текст в отдельном файле, который один раз прочитал и принял человек.

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("partial class Cart { } partial class Order { }")]);
GeneratorDriver driver = CSharpGeneratorDriver.Create(new NameGenerator()).RunGenerators(compilation);
string actual = string.Join("\n", driver.GetRunResult().GeneratedTrees.Select(tree => $"// {Path.GetFileName(tree.FilePath)}\n{tree}"));
Console.WriteLine(Snapshot.Matches("names", actual) ? "passed" : "FAILED: compare names.received.txt with names.verified.txt");

static class Snapshot
{
    public static bool Matches(string name, string actual)
    {
        string verified = $"{name}.verified.txt", received = $"{name}.received.txt";
        if (File.Exists(verified) && File.ReadAllText(verified).ReplaceLineEndings() == actual.ReplaceLineEndings())
        {
            File.Delete(received);
            return true;
        }
        File.WriteAllText(received, actual);
        return false;
    }
}

[Generator]
class NameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource($"{name}.g.cs", $"partial class {name} {{ public const string TypeName = \"{name}\"; }}"));
    }
}
```

```text
FAILED: compare names.received.txt with names.verified.txt
```

Первый запуск: снимка нет, тест не прошёл и записал полученный текст. Читаем, принимаем и запускаем снова:

```bash
cat names.received.txt; echo
mv names.received.txt names.verified.txt   # a human has read it and agrees
dotnet run app.cs
```

```text
// Cart.g.cs
partial class Cart { public const string TypeName = "Cart"; }
// Order.g.cs
partial class Order { public const string TypeName = "Order"; }
passed
```

- Файл `*.verified.txt` хранят в репозитории: изменение созданного кода видно в PR.
- `*.received.txt` добавляют в `.gitignore`.
- Снимок проверяет «не изменилось», а не «верно». Принять ошибку так же легко, как верный текст.

Готовая библиотека для этого — Verify с пакетом `Verify.SourceGenerators`: сама открывает сравнение и ведёт файлы. Версия 33 при сборке требует указать спонсорство или основание для льготы, поэтому сначала прочтите условия.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| снимок вместо проверки сборки | созданный код не компилируется, тест зелёный | проверять и компиляцию |
| принимать снимки не глядя | ошибка закреплена | читать разницу в PR |
| `WithSpan` с номерами строк | тест ломается от пустой строки | разметка |
| проверка `GetMessage()` на языке системы | падает у коллеги | сравнивать код и аргументы |
| один тест на всё правило | непонятно, что сломалось | один случай — один тест |

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)

## Источники

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [Testing source generators: cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/source-generators.cookbook.md#unit-testing-of-generators)
- [Verify: maintenance fee](https://github.com/VerifyTests/Verify/blob/main/docs/maintenance-fee.md)
