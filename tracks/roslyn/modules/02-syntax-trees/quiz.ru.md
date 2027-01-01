---
title: "Квиз: 02 · Синтаксические деревья"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Синтаксические деревья

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое токен?

- A) любая конструкция языка
- B) слово, знак или литерал — лист дерева
- C) пробел или комментарий
- D) тип переменной

<details>
<summary>Ответ</summary>

**B.** Конструкция — это узел, пробел — trivia, а о типах дерево не знает. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где хранится комментарий?

- A) нигде, он теряется
- B) в отдельном узле
- C) в trivia соседнего токена
- D) в диагностиках

<details>
<summary>Ответ</summary>

**C.** Дерево полное, но комментарий — не узел, а часть оформления. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как найти все вызовы методов?

- A) `OfType<MethodDeclarationSyntax>()`
- B) `OfType<InvocationExpressionSyntax>()`
- C) `OfType<MemberAccessExpressionSyntax>()`
- D) поиском `(`

<details>
<summary>Ответ</summary>

**B.** A — объявления, C — любые обращения через точку, в том числе к свойствам. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Программа сообщает строку 0 для ошибки в первой строке. Почему?

<details>
<summary>Ответ</summary>

`GetLineSpan()` считает строки с нуля; для показа прибавляют 1. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какой вопрос дереву не по силам?

- A) пуст ли `catch`
- B) сколько у метода параметров
- C) какой тип у `var total = Sum();`
- D) есть ли комментарий `TODO`

<details>
<summary>Ответ</summary>

**C.** Тип следует из объявления `Sum`, возможно в другом файле. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Обходчик находит `if` только на верхнем уровне. Что забыто?

<details>
<summary>Ответ</summary>

Вызов `base.VisitIfStatement(node)`: без него обход не идёт внутрь. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 В коде пропущена `)`. Что с деревом?

- A) `null`
- B) исключение
- C) построено, скобка — токен с `IsMissing`
- D) построено до места ошибки

<details>
<summary>Ответ</summary>

**C.** Разбор восстанавливается и продолжает. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Правило для классов пропускает `record`. Как исправить?

- A) искать `class` в тексте
- B) использовать `TypeDeclarationSyntax`
- C) искать токены
- D) никак

<details>
<summary>Ответ</summary>

**B.** Это общий предок класса, структуры, записи и интерфейса. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что подсветить при замечании о длинном методе?

- A) весь метод
- B) имя метода
- C) файл
- D) последнюю строку

<details>
<summary>Ответ</summary>

**B.** Место понятно, текст остаётся читаемым. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему у зелёного узла нет позиции?

- A) забыли
- B) чтобы переиспользовать его в новой версии файла
- C) позиция секретна
- D) ради безопасности

<details>
<summary>Ответ</summary>

**B.** Сдвиг текста не меняет узел, меняется только обёртка. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Правило «нет отрицательных чисел» ищет `LiteralExpressionSyntax` со значением меньше нуля. Что найдёт?

<details>
<summary>Ответ</summary>

Ничего: `-5` — это `UnaryMinusExpression` над литералом `5`. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `a.ToString() == b.ToString()` для `x+1` и `x + 1` даёт `false`. Чем заменить?

<details>
<summary>Ответ</summary>

`SyntaxFactory.AreEquivalent(a, b)`: сравнивает структуру без trivia. → [Экспертная теория](expert.ru.md)

</details>
