---
title: "01 · Компилятор как библиотека"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 01-compiler-pipeline
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · Компилятор как библиотека

🌐 **Русский** · [English](overview.en.md)

> Компилятор C# — это обычный пакет NuGet. Ему можно отдать текст программы и спросить, что в ней написано и что не так.

## Коротко

Модуль о том, как устроена компиляция C# и как запустить её из своей программы: получить ошибки, собрать сборку в памяти, настроить компилятор.

## Ключевые идеи

- Компиляция идёт этапами: разбор текста, объявления, привязка имён, выпуск сборки. Каждый этап доступен отдельно.
- `SyntaxTree` — разобранный файл, `Compilation` — все файлы вместе со ссылками и настройками.
- Ошибка — это объект `Diagnostic`: код, важность, место, текст.
- Все объекты неизменяемы: «изменение» создаёт новый.
- На этих же объектах работают IDE, анализаторы и генераторы.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

SyntaxTree tree = CSharpSyntaxTree.ParseText("int total = 5");
foreach (Diagnostic diagnostic in tree.GetDiagnostics())
    Console.WriteLine(diagnostic);
```

```text
(1,14): error CS1002: ; expected
```

Запуск: сохранить в `app.cs` и выполнить `dotnet run app.cs`.

## Когда использовать и когда нет

| Задача | Чем решать |
|---|---|
| правило для кода команды | анализатор Roslyn |
| повторяющийся код по атрибуту | генератор исходников |
| поменять код во всех файлах | синтаксические деревья и `MSBuildWorkspace` |
| найти строку в файлах | обычный поиск |
| узнать о типах во время работы | рефлексия |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | этапы компиляции, `Compilation`, диагностики, `Emit` |
| [2. Продвинутая теория](advanced.ru.md) | неизменяемость, настройки, ссылки на сборки, важность диагностик |
| [3. Экспертная теория](expert.ru.md) | понижение кода, воспроизводимость, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 01-compiler-pipeline level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 01-compiler-pipeline level 6` |

## Связанные материалы

- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
