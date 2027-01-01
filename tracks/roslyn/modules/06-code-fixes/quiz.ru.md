---
title: "Квиз: 06 · Исправления кода"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 06 · Исправления кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что связывает исправление с правилом?

- A) имя класса
- B) код диагностики в `FixableDiagnosticIds`
- C) одна и та же сборка
- D) `.editorconfig`

<details>
<summary>Ответ</summary>

**B.** Поэтому исправить можно и диагностику компилятора. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что возвращает исправление?

- A) текст разницы
- B) новый `Document`
- C) ничего, оно пишет файл
- D) `Diagnostic`

<details>
<summary>Ответ</summary>

**B.** Файл меняет редактор. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Когда выполняется функция внутри `CodeAction.Create`?

- A) при открытии файла
- B) при появлении лампочки
- C) когда пользователь выбрал действие или смотрит разницу
- D) при сборке

<details>
<summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем полное имя типа и `Simplifier.Annotation`?

<details>
<summary>Ответ</summary>

Код соберётся при любых `using`, а лишнее сократится, если это возможно. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какому правилу исправление не нужно?

- A) «замените `Count() == 0` на `Any()`»
- B) «класс делает слишком много»
- C) «добавьте `sealed`»
- D) «уберите неиспользуемую переменную»

<details>
<summary>Ответ</summary>

**B.** Как разделить класс, решает человек. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 После исправления отступы нового оператора сбиты. Что добавить?

- A) `NormalizeWhitespace` на файл
- B) `Formatter.Annotation` на новый узел
- C) пробелы в строку
- D) `Simplifier`

<details>
<summary>Ответ</summary>

**B.** A перепишет весь файл, D сокращает имена. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 «Исправить всё» потеряло часть правок в одной строке. Почему?

<details>
<summary>Ответ</summary>

`BatchFixer` сливает независимые правки, а пересекающиеся соединить нельзя. Нужен свой `FixAllProvider`, который правит документ за один проход. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем удобен `DocumentEditor`?

- A) быстрее компилирует
- B) собирает правки по исходным узлам и применяет разом
- C) пишет на диск
- D) ищет ошибки

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 У двух вариантов исправления одинаковый `equivalenceKey`. Чем грозит?

- A) ничем
- B) «исправить всё» не различит их
- C) не скомпилируется
- D) пропадёт лампочка

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Какой вызов обновит имя метода во всех файлах, включая `nameof`?

- A) `ReplaceNodes`
- B) `editor.SetName`
- C) `Renamer.RenameSymbolAsync`
- D) замена по тексту

<details>
<summary>Ответ</summary>

**C.** Он ищет упоминания символа по всему решению. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Исправление удаляет `int id = Next();`, так как `id` не читается. В чём ошибка?

<details>
<summary>Ответ</summary>

Пропадёт вызов `Next()` с возможным побочным эффектом. Оставляют `Next();` или исправляют только литералы. → [Продвинутая теория](advanced.ru.md)

</details>

## 12. 🔴 Правило в той же сборке, что исправление, и `dotnet build` пишет `CS8032`. Причина?

<details>
<summary>Ответ</summary>

Сборка ссылается на Workspaces, которого нет в компиляторе командной строки. Исправления выносят отдельно. → [Экспертная теория](expert.ru.md)

</details>
