---
title: "Квиз: 03 · Семантическая модель"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · Семантическая модель

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое символ?

- A) буква в исходном тексте
- B) тип, метод или переменная как сущность
- C) узел дерева
- D) строка с именем

<details>
<summary>Ответ</summary>

**B.** Все упоминания одного метода ведут к одному символу. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Каким методом узнать, что вызывает `Save(order)`?

- A) `GetDeclaredSymbol`
- B) `GetSymbolInfo`
- C) `GetTypeInfo`
- D) `ToString`

<details>
<summary>Ответ</summary>

**B.** Вызов — это использование. A нужен для объявления, C вернёт тип результата. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Правило сравнивает `symbol.Name == "Now"`. Чем плохо?

- A) медленно
- B) сработает на любом свойстве с именем `Now`
- C) не компилируется
- D) не найдёт `DateTime.Now`

<details>
<summary>Ответ</summary>

**B.** Нужно сравнивать символ целиком. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Есть ли символ у `List<T>.Add`, исходника которого в проекте нет?

- A) нет
- B) да, он прочитан из сборки
- C) только в отладке
- D) только с PDB

<details>
<summary>Ответ</summary>

**B.** Поэтому и нужны ссылки на сборки. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 `gift.GetMembers()` не вернул свойство предка. Почему?

<details>
<summary>Ответ</summary>

Метод возвращает только объявленное в самом типе; унаследованное собирают, поднимаясь по `BaseType`. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 `double ratio = count / 2;` Что покажет модель для `count / 2`?

- A) `double` и `double`
- B) `Type` — `int`, `ConvertedType` — `double`
- C) `int` и `int`
- D) `null`

<details>
<summary>Ответ</summary>

**B.** Деление целочисленное, преобразование — после него. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Правило «не вызывать `Count()` у списка» должно ловить и `Enumerable.Count(list)`. Что выбрать?

- A) регулярное выражение
- B) `IInvocationOperation` и `TargetMethod`
- C) `MemberAccessExpressionSyntax`
- D) обходчик

<details>
<summary>Ответ</summary>

**B.** Обе записи — одна операция. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что означает `DataFlowsOut` при выделении метода?

<details>
<summary>Ответ</summary>

Переменные, изменённые внутри и нужные после участка: их придётся вернуть. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 `SymbolEqualityComparer.Default` для `string` и `string?` даёт…

- A) `true`
- B) `false`
- C) исключение
- D) зависит от версии языка

<details>
<summary>Ответ</summary>

**A.** Пометка `null` не учитывается; для неё есть `IncludeNullability`. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Сравнение `List<int>.Add` с `List<T>.Add` ложно. Как поправить?

- A) сравнить имена
- B) взять `OriginalDefinition`
- C) взять `ReducedFrom`
- D) взять `ContainingType`

<details>
<summary>Ответ</summary>

**B.** Он возвращает объявление без подстановки типов. `ReducedFrom` — для методов расширения. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `GetTypeByMetadataName("Shop.Cart.Line")` для вложенного класса вернул `null`. Почему?

<details>
<summary>Ответ</summary>

В метаданных вложенность обозначает плюс: `Shop.Cart+Line`. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему нельзя хранить `ISymbol` в статическом словаре?

<details>
<summary>Ответ</summary>

Символ удерживает компиляцию в памяти, а символы новой компиляции не равны старым. Хранят строку: `ToDisplayString()` или идентификатор документации. → [Экспертная теория](expert.ru.md)

</details>
