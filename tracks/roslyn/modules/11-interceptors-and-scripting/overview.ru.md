---
title: "11 · Перехватчики и скрипты"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 11-interceptors-and-scripting
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Перехватчики и скрипты

🌐 **Русский** · [English](overview.en.md)

> Компилятор может работать внутри программы и выполнять код из строки. А генератор может подменить уже написанный вызов, не трогая исходный файл.

## Коротко

Модуль о двух крайних возможностях Roslyn: Scripting API и компиляция в памяти — код появляется во время работы; перехватчики — вызов заменяется во время сборки.

## Ключевые идеи

- `CSharpScript` компилирует и выполняет строку C#; данные передаются объектом `globals`.
- Скрипт компилируют один раз, а выполняют много раз.
- Скрипт имеет все права программы: чужой код так запускать нельзя.
- `Emit` и `AssemblyLoadContext` дают сборку в памяти, которую можно выгрузить.
- Перехватчик — созданный метод с `InterceptsLocation`, который заменяет один конкретный вызов.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;

Console.WriteLine(await CSharpScript.EvaluateAsync<int>("var prices = new[] { 300, 450 }; int sum = 0; foreach (var p in prices) sum += p; return sum;"));
```

```text
750
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| формулы, которые меняют свои администраторы | Scripting API |
| плагины из исходного кода | `Emit` и выгружаемый контекст |
| формулы от посторонних | свой маленький язык или готовый вычислитель выражений |
| ускорить вызов библиотеки без изменений в коде | перехватчик в генераторе |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | формулы из строки во время работы и замена вызова при сборке |
| [2. Продвинутая теория](advanced.ru.md) | состояние скрипта, сборка в памяти, выгрузка, цена запуска |
| [3. Экспертная теория](expert.ru.md) | безопасность, правила перехвата, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 11-interceptors-and-scripting level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 11-interceptors-and-scripting level 6` |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
