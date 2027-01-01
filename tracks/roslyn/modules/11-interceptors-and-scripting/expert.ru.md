---
title: "11 · Перехватчики и скрипты: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Перехватчики и скрипты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Безопасность скриптов

В .NET нет песочницы внутри процесса. Скрипт читает файлы, открывает сеть, завершает программу.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string[] rules = ["Total * 0.1m", "System.IO.Directory.GetFiles(\".\").Length", "((System.Func<int>)(() => { while (true); }))()"];
foreach (string rule in rules)
    Console.WriteLine($"{(IsFormula(rule) ? "allowed " : "rejected")} {rule}");
Console.WriteLine(await CSharpScript.EvaluateAsync<bool>("System.IO.Directory.Exists(\".\")")); // nothing stops a script

// An allow-list: only numbers, names of known fields and arithmetic.
static bool IsFormula(string text)
{
    ExpressionSyntax root = SyntaxFactory.ParseExpression(text);
    return !root.ContainsDiagnostics && root.DescendantNodesAndSelf().All(node => node switch
    {
        IdentifierNameSyntax name => name.Identifier.ValueText is "Total" or "Items",
        LiteralExpressionSyntax literal => literal.IsKind(SyntaxKind.NumericLiteralExpression),
        BinaryExpressionSyntax or ParenthesizedExpressionSyntax => true,
        _ => false,
    });
}
```

```text
allowed  Total * 0.1m
rejected System.IO.Directory.GetFiles(".").Length
rejected ((System.Func<int>)(() => { while (true); }))()
True
```

Первая часть — белый список: разрешены только числа, два имени и арифметика, всё остальное отвергается. Последняя строка показывает, что сам скрипт ничем не ограничен.

Что **не** защищает:

- чёрный список слов: `System.IO` можно написать через псевдоним, отражение или `dynamic`;
- убрать `using` и ссылки: основные типы доступны всегда;
- `CancellationToken`: он проверяется только между шагами.

Рабочие варианты для недоверенного кода: белый список узлов, как выше, но с ограничением длины текста и глубины; отдельный процесс или контейнер с лимитами памяти, времени и без сети; язык, созданный для встраивания. Общие правила — в [треке о безопасности приложений](../../../application-security/overview.ru.md).

## Правила перехвата

| Условие | Требование |
|---|---|
| что перехватывается | вызов обычного метода; не конструктор, не свойство, не преобразование в делегат |
| подпись | совпадает с исходной, получатель — первым параметром для метода экземпляра |
| место объявления | не внутри обобщённого типа |
| обобщённый метод | столько параметров типа, сколько у исходного метода и его типов вместе, либо ни одного |
| доступ | перехватчик доступен из места вызова |
| число перехватчиков | один на вызов, иначе ошибка |
| разрешение | `InterceptorsNamespaces` в проекте |

Место кодируется как контрольная сумма файла и позиция. Отсюда следствие: писать атрибут руками бессмысленно — любая правка файла делает его неверным. Поддержка стала постоянной в SDK 9.0.200; в .NET 8 свойство называлось `InterceptorsPreviewNamespaces`, а место задавалось путём, строкой и столбцом.

## Как устроен скрипт

Roslyn разбирает текст в режиме `SourceCodeKind.Script`: операторы и объявления разрешены на верхнем уровне, последнее выражение — результат. Текст превращается в класс `Submission#0`, переменные — в его поля, поэтому продолжение видит их. Сборка загружается загрузчиком скриптов; её имя начинается с `ℛ`.

Отличия от обычного C#:

- есть директивы `#r "путь"` и `#load "файл"`;
- нельзя объявить пространство имён;
- методы расширения объявляются прямо на верхнем уровне;
- `await` разрешён без `async`.

## Справочник: Scripting API

| Метод | Назначение |
|---|---|
| `EvaluateAsync<T>` | выполнить и вернуть результат |
| `RunAsync` | выполнить и вернуть состояние |
| `Create<T>(code, options, globalsType)` | подготовить |
| `script.Compile()` | диагностики без выполнения |
| `script.CreateDelegate()` | функция для многократного вызова |
| `script.ContinueWith<T>(code)` | следующий шаг без выполнения |
| `state.GetVariable(name)` | значение переменной |
| `ScriptOptions.WithReferences`, `AddImports`, `WithFilePath`, `WithEmitDebugInformation` | настройки |

## Подвохи

- **Первый запуск** заметно дольше: загружается сам компилятор. Прогревайте при старте.
- **Размер:** Roslyn добавляет к программе десятки мегабайт.
- **`globals` не потокобезопасен сам по себе:** передавайте новый объект в каждый вызов.
- **Культура:** в скрипте `1.5` — всегда точка, но `ToString()` зависит от настроек процесса.
- **Отладчик** при перехвате входит в созданный метод; без `EmitCompilerGeneratedFiles` это сбивает с толку.
- **Два генератора перехватили один вызов** — ошибка сборки, решить её можно только отключив одного.

## Вопросы с собеседований

<details>
<summary>Чем `CreateDelegate` лучше `EvaluateAsync`?</summary>

Одна компиляция и одна сборка вместо новой при каждом вызове.

</details>

<details>
<summary>Можно ли безопасно выполнить C# от пользователя?</summary>

Внутри процесса — нет. Нужен белый список синтаксиса или изолированный процесс.

</details>

<details>
<summary>Остановит ли `CancellationToken` скрипт с `while (true)`?</summary>

Нет, только завершение процесса.

</details>

<details>
<summary>Как выгрузить созданную сборку?</summary>

Собираемый `AssemblyLoadContext`, `Unload()` и отсутствие ссылок на её типы.

</details>

<details>
<summary>Что такое перехватчик?</summary>

Метод, на который компилятор заменяет конкретный вызов, указанный в `InterceptsLocation`.

</details>

<details>
<summary>Почему перехватчики не пишут руками?</summary>

Место хранит контрольную сумму файла: после правки оно неверно.

</details>

<details>
<summary>Для чего их используют в ASP.NET Core?</summary>

Заменить отражение в минимальных API и привязке настроек созданным кодом для Native AOT.

</details>

<details>
<summary>Можно ли перехватить `new Order()`?</summary>

Нет, только вызовы обычных методов.

</details>

<details>
<summary>Работает ли Scripting API с Native AOT?</summary>

Нет: там нельзя создавать код во время работы.

</details>

<details>
<summary>Чем перехватчик отличается от Harmony и подобных?</summary>

Действует при сборке, в пределах своего проекта и не меняет чужие сборки.

</details>

## Чек-лист code review

- Источник текста скрипта доверенный, это записано.
- Компиляция кэшируется, число разных текстов ограничено.
- Ошибки компиляции показываются до сохранения.
- Исключения и время выполнения учтены.
- Контекст загрузки выгружается, есть тест на это.
- Перехватчик сохраняет поведение исходного метода.

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Interceptors](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)
