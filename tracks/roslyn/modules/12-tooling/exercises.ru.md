---
title: "Упражнения: 12 · Инструменты над решением"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 12 · Инструменты над решением

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Список открытого API

**Задача:** выведите в `api.txt` все открытые типы и члены проекта, по одному в строке и в постоянном порядке, чтобы изменение API было видно в PR. Проверьте на проекте:

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

`Shop/Order.cs`:

```csharp
namespace Shop;

public class Order
{
    public int Id { get; init; }
    internal int Version { get; set; }
    public decimal Total(decimal discount) => 100 - discount;
}
internal class Cache { public void Clear() { } }
```

<details>
<summary>Подсказка</summary>

Рекурсивный обход `GlobalNamespace`; пропустите созданные компилятором члены и методы доступа свойств.

</details>

<details>
<summary>Решение</summary>

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.Workspaces.MSBuild@5.13.0
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

using var workspace = MSBuildWorkspace.Create();
Project project = await workspace.OpenProjectAsync("Shop/Shop.csproj");
var lines = new List<string>();
Visit((await project.GetCompilationAsync())!.Assembly.GlobalNamespace);
lines.Sort(StringComparer.Ordinal);
File.WriteAllLines("api.txt", lines);
Console.WriteLine(string.Join("\n", lines));

void Visit(INamespaceOrTypeSymbol container)
{
    foreach (ISymbol member in container.GetMembers())
    {
        if (member is INamespaceSymbol space) { Visit(space); continue; }
        if (member.DeclaredAccessibility != Accessibility.Public || member.IsImplicitlyDeclared) continue;
        if (member is IMethodSymbol { AssociatedSymbol: not null }) continue; // accessors are shown with their property
        lines.Add(member.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) + (member is IPropertySymbol property ? $" : {property.Type}" : member is IMethodSymbol method ? $" : {method.ReturnType}" : ""));
        if (member is INamedTypeSymbol type) Visit(type);
    }
}
```

```text
Shop.Order
Shop.Order.Id : int
Shop.Order.Total(decimal) : decimal
```

`internal` и его члены не попали. Для настоящей библиотеки добавьте `protected` у открытых незапечатанных классов. Готовое средство — `Microsoft.CodeAnalysis.PublicApiAnalyzers`.

</details>

## 2. План перехода

**Задача:** в решении из 60 проектов метод `Log(string)` заменяется на `Log(Level, string)`. Уровень зависит от места: в `catch` — `Error`, иначе `Info`. Составьте план.

<details>
<summary>Подсказка</summary>

Что решает семантика, что — синтаксис? Как выпускать частями?

</details>

<details>
<summary>Решение</summary>

1. Добавить новую перегрузку рядом со старой: решение собирается на каждом шаге.
2. Инструмент: `FindReferencesAsync` для старого символа; для каждого вызова — `FirstAncestorOrSelf<CatchClauseSyntax>()`, граница — лямбда или локальная функция.
3. Просмотр по проектам; сомнительные места — в отчёт, а не в правку.
4. Запись и коммит по группе проектов, сборка и тесты.
5. Старую перегрузку пометить `[Obsolete]`, затем удалить.
6. Чтобы вызовы не вернулись — анализатор или `BannedApiAnalyzers`.

</details>

## 3. Проверить чужой инструмент

**Задача:** коллега показывает код: открывает решение, меняет файлы в цикле и пишет их `File.WriteAllText(document.FilePath, root.ToString())`. Какие замечания?

<details>
<summary>Подсказка</summary>

Потеря trivia, кодировка, загрузка, сгенерированные файлы, просмотр.

</details>

<details>
<summary>Решение</summary>

- `ToString()` у корня теряет trivia в начале и конце файла: нужен `ToFullString()`, а лучше `TryApplyChanges`;
- кодировка и BOM могут измениться;
- не проверяются ошибки загрузки и компиляции;
- затрагиваются файлы в `obj`;
- связанный файл в двух проектах записывается дважды, вторая запись стирает первую;
- нет режима просмотра.

</details>
