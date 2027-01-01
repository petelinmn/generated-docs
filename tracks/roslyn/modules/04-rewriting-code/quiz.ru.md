---
title: "Квиз: 04 · Изменение кода"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 04 · Изменение кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `root.ReplaceNode(a, b)`?

- A) меняет `root`
- B) возвращает новое дерево, `root` прежний
- C) пишет файл
- D) меняет `a`

<details>
<summary>Ответ</summary>

**B.** Деревья неизменяемы. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем сохранить комментарий у заменяемого выражения?

- A) ничем
- B) `WithTriviaFrom(original)`
- C) `NormalizeWhitespace()`
- D) `ToFullString()`

<details>
<summary>Ответ</summary>

**B.** Комментарий — trivia старого узла, новому её нужно передать. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Переписчик меняет только внешнее сравнение. Что забыто?

- A) `WithTriviaFrom`
- B) `base.Visit…(node)`
- C) `ToFullString`
- D) модель

<details>
<summary>Ответ</summary>

**B.** Он обходит вложенные узлы. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Самый понятный способ получить узел `a.Save(b)`?

- A) собрать из токенов
- B) `SyntaxFactory.ParseExpression("a.Save(b)")`
- C) найти в другом файле
- D) рефлексия

<details>
<summary>Ответ</summary>

**B.** Разбор текста читается как сам код. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Нужно, чтобы DTO всегда соответствовал классу. Правка дерева или генератор?

<details>
<summary>Ответ</summary>

Генератор: он выполняется при каждой сборке. Правка — разовое действие, и копия устареет. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 В цикле заменены десять узлов, в файле изменён один. Почему?

- A) ошибка Roslyn
- B) после первой правки остальные узлы принадлежат старому дереву
- C) не вызван `Commit`
- D) нужен `async`

<details>
<summary>Ответ</summary>

**B.** Лечат `ReplaceNodes` или `TrackNodes`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Узел из `SyntaxFactory` печатается как `publicdecimalPrice`. Что сделать?

- A) добавить `NormalizeWhitespace()` к этому узлу
- B) вызвать `NormalizeWhitespace()` на весь файл
- C) добавить пробелы в имена
- D) ничего

<details>
<summary>Ответ</summary>

**A.** B исправит и это, но перепишет оформление чужого кода. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой вызов удалит поле вместе с комментарием над ним?

- A) `KeepExteriorTrivia`
- B) `KeepNoTrivia`
- C) `KeepDirectives`
- D) `KeepEndOfLine`

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Где в переписчике спрашивать модель о символе?

<details>
<summary>Ответ</summary>

До `base.Visit…`, об исходном узле: изменённого узла в дереве модели нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Узел умножения собран из `a + b` и `c`. Что напечатается?

- A) `(a + b) * c`
- B) `a + b*c`
- C) ошибка
- D) `a * c + b * c`

<details>
<summary>Ответ</summary>

**B.** Скобки — отдельный узел, его добавляют сами. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Пометка на узле пропала. Какой шаг её потерял?

- A) `ReplaceNode` соседнего узла
- B) `NormalizeWhitespace`
- C) запись в строку и повторный разбор
- D) `WithTriviaFrom`

<details>
<summary>Ответ</summary>

**C.** В тексте пометок нет. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Как узнать тип выражения в изменённом дереве?

<details>
<summary>Ответ</summary>

Создать дерево `WithRootAndOptions`, заменить его в компиляции `ReplaceSyntaxTree` и взять новую модель. → [Экспертная теория](expert.ru.md)

</details>
