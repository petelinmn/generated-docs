---
title: "Упражнения: 06 · Исправления кода"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Исправления кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Два лекарства для пустого catch

**Задача:** для пустого `catch` предложите два действия: бросить ошибку дальше и записать её в журнал.

<details>
<summary>Подсказка</summary>

Два вызова `RegisterCodeFix` с разными ключами; новый блок пометьте для форматирования.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Formatting;

await Fix(Open("""
    class Order
    {
        void Save()
        {
            try { Write(); }
            catch (System.IO.IOException) { }
        }
        void Write() { }
    }
    """), new EmptyCatchFix(), new EmptyCatchAnalyzer());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}

static async Task Fix(Document document, CodeFixProvider provider, DiagnosticAnalyzer? analyzer = null)
{
    Compilation compilation = (await document.Project.GetCompilationAsync())!;
    var all = analyzer is null
        ? compilation.GetDiagnostics()
        : await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    Diagnostic diagnostic = all.First(item => provider.FixableDiagnosticIds.Contains(item.Id));

    var actions = new List<CodeAction>();
    await provider.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), default));
    foreach (CodeAction action in actions)
    {
        var operations = await action.GetOperationsAsync(default);
        Solution changed = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;
        Console.WriteLine($"[{action.Title}]\n{await changed.GetDocument(document.Id)!.GetTextAsync()}");
    }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class EmptyCatchAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP001", "Empty catch", "The error is swallowed", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (node.Node is CatchClauseSyntax { Block.Statements.Count: 0 } clause)
                node.ReportDiagnostic(Diagnostic.Create(Rule, clause.CatchKeyword.GetLocation()));
        }, SyntaxKind.CatchClause);
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
class EmptyCatchFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ["SHOP001"];
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        var clause = root.FindToken(context.Span.Start).Parent!.FirstAncestorOrSelf<CatchClauseSyntax>()!;
        Register("Rethrow", "throw;");
        Register("Log the error", "logger.LogError(\"The operation failed\");");

        void Register(string title, string statement) => context.RegisterCodeFix(CodeAction.Create(title, _ =>
        {
            BlockSyntax block = clause.Block.AddStatements(SyntaxFactory.ParseStatement(statement)).WithAdditionalAnnotations(Formatter.Annotation);
            return Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(clause.Block, block)));
        }, equivalenceKey: title), context.Diagnostics);
    }
}
```

```text
[Rethrow]
class Order
{
    void Save()
    {
        try { Write(); }
        catch (System.IO.IOException) { throw; }
    }
    void Write() { }
}
[Log the error]
class Order
{
    void Save()
    {
        try { Write(); }
        catch (System.IO.IOException) { logger.LogError("The operation failed"); }
    }
    void Write() { }
}
```

Второй вариант предполагает поле `logger`. Честнее предлагать его, только если такое поле у класса есть: это проверяет семантическая модель.

</details>

## 2. Осторожное удаление

**Задача:** удаляйте переменную, которой присвоено, но которую не читают (`CS0219`), не теряя вызовов.

<details>
<summary>Подсказка</summary>

Компилятор сообщает `CS0219` только для постоянных значений. Убедитесь в этом и проверьте правую часть.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Fix(Open("""
    class Order
    {
        int Next() => 1;
        void Save()
        {
            int id = Next(); // takes a number
            int size = 5;
        }
    }
    """), new UnusedValueFix());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}

static async Task Fix(Document document, CodeFixProvider provider, DiagnosticAnalyzer? analyzer = null)
{
    Compilation compilation = (await document.Project.GetCompilationAsync())!;
    var all = analyzer is null
        ? compilation.GetDiagnostics()
        : await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    Diagnostic diagnostic = all.First(item => provider.FixableDiagnosticIds.Contains(item.Id));

    var actions = new List<CodeAction>();
    await provider.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), default));
    foreach (CodeAction action in actions)
    {
        var operations = await action.GetOperationsAsync(default);
        Solution changed = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;
        Console.WriteLine($"[{action.Title}]\n{await changed.GetDocument(document.Id)!.GetTextAsync()}");
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
class UnusedValueFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ["CS0219"];
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        if (root.FindNode(context.Span).FirstAncestorOrSelf<LocalDeclarationStatementSyntax>() is { Declaration.Variables: [{ Initializer.Value: LiteralExpressionSyntax }] } statement)
            context.RegisterCodeFix(CodeAction.Create("Remove the variable",
                _ => Task.FromResult(context.Document.WithSyntaxRoot(root.RemoveNode(statement, SyntaxRemoveOptions.KeepNoTrivia)!)), "Remove"), context.Diagnostics);
    }
}
```

```text
[Remove the variable]
class Order
{
    int Next() => 1;
    void Save()
    {
        int id = Next(); // takes a number
    }
}
```

`id` остался: для вызова компилятор не выдаёт `CS0219`. Проверка на литерал защищает, если список кодов расширят.

</details>

## 3. Метод через SyntaxGenerator

**Задача:** добавьте в `Cart` метод `Clear`, обнуляющий `Count`, и сделайте класс `sealed`, не используя `SyntaxFactory`.

<details>
<summary>Подсказка</summary>

`DocumentEditor.AddMember` и `SetModifiers`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

Document document = Open("""
    class Cart
    {
        public int Count { get; set; }
        public bool Empty() { return Count == 0; }
    }
    """);
DocumentEditor editor = await DocumentEditor.CreateAsync(document);
var type = editor.OriginalRoot.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
SyntaxGenerator make = editor.Generator;
editor.AddMember(type, make.MethodDeclaration("Clear", accessibility: Accessibility.Public, statements:
[
    make.AssignmentStatement(make.IdentifierName("Count"), make.LiteralExpression(0)),
]));
editor.SetModifiers(type, make.GetModifiers(type).WithIsSealed(true));
Document changed = await Simplifier.ReduceAsync(editor.GetChangedDocument(), Simplifier.Annotation);
changed = await Formatter.FormatAsync(changed);
Console.WriteLine(await changed.GetTextAsync());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}
```

```text
sealed class Cart
{
    public int Count { get; set; }
    public bool Empty() { return Count == 0; }

    public void Clear()
    {
        Count = 0;
    }
}
```

</details>

## 4. Что проверить в исправлении

**Задача:** составьте список тестов для исправления `LocalTimeFix`.

<details>
<summary>Подсказка</summary>

Оформление, имена, контекст, повторное применение.

</details>

<details>
<summary>Решение</summary>

- обычная замена;
- комментарий до и после выражения;
- нет `using System`; есть псевдоним `Clock`;
- собственный тип `TimeProvider` в проекте: имя должно остаться полным;
- два нарушения в одном выражении: `DateTime.Now - DateTime.Now.Date`;
- «исправить всё» в двух файлах;
- результат собирается, правило молчит;
- смена смысла: местное время стало UTC — об этом сказано в названии действия или на странице правила.

</details>
