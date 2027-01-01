---
title: "Квиз: 05 · Анализаторы"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Анализаторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто запускает анализатор?

- A) магазин при старте
- B) компилятор при сборке и в редакторе
- C) отдельная служба
- D) NuGet

<details>
<summary>Ответ</summary>

**B.** В готовую программу он не попадает. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой `TargetFramework` у проекта с правилом?

- A) `net11.0`
- B) `net48`
- C) `netstandard2.0`
- D) любой

<details>
<summary>Ответ</summary>

**C.** Его загружают компиляторы на разных платформах. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что задаёт `DiagnosticDescriptor`?

- A) место ошибки
- B) код, текст и важность правила
- C) способ исправления
- D) список файлов

<details>
<summary>Ответ</summary>

**B.** Место передают при создании `Diagnostic`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как сделать правило ошибкой сборки, не меняя его код?

<details>
<summary>Ответ</summary>

В `.editorconfig`: `dotnet_diagnostic.SHOP002.severity = error`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Правило собрано, но молчит. В `.csproj` магазина обычный `ProjectReference`. Чего не хватает?

- A) `Version`
- B) `OutputItemType="Analyzer"`
- C) `LangVersion`
- D) `PackageId`

<details>
<summary>Ответ</summary>

**B.** Иначе это просто ссылка на библиотеку. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какую подписку выбрать для правила о вызовах `Count()`?

- A) `RegisterSyntaxTreeAction`
- B) `RegisterOperationAction`
- C) `RegisterSymbolAction`
- D) `RegisterCompilationEndAction`

<details>
<summary>Ответ</summary>

**B.** Вызов — операция, разные записи приводятся к одной. C вызывается для объявлений. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где создать словарь, в который правило собирает типы?

- A) в статическом поле
- B) в поле экземпляра
- C) внутри `RegisterCompilationStartAction`
- D) в файле

<details>
<summary>Ответ</summary>

**C.** Тогда у каждой компиляции свой словарь. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как у тестов поднять предел числа параметров до восьми?

<details>
<summary>Ответ</summary>

Раздел для тестов в `.editorconfig`, например `[tests/**.cs]` с `shop.max_parameters = 8`; правило читает настройки для файла через `GetOptions(tree)`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Для чего `GeneratedCodeAnalysisFlags.None`?

- A) ускорить генераторы
- B) не проверять сгенерированный код
- C) запретить генерацию
- D) скрыть ошибки компилятора

<details>
<summary>Ответ</summary>

**B.** Его нельзя исправить руками. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 В правиле `NullReferenceException`. Что со сборкой?

- A) упадёт
- B) пройдёт с `AD0001`, правило отключится
- C) пройдёт молча
- D) повторит вызов

<details>
<summary>Ответ</summary>

**B.** Поэтому `AD0001` в CI делают ошибкой. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем опасно поле `private SemanticModel? model;`?

<details>
<summary>Ответ</summary>

Гонка между потоками, данные от чужого файла и удержание всей компиляции в памяти. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Правило на `SymbolKind.Method` не видит `async void` в локальной функции. Почему?

<details>
<summary>Ответ</summary>

Действие символа вызывается для членов типов. Для локальных функций нужна операция `LocalFunction`. → [Экспертная теория](expert.ru.md)

</details>
