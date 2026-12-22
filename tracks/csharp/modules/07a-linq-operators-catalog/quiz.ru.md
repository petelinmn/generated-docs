---
title: "Квиз: каталог операторов LINQ"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, deferred-execution, aggregation, sorting, group-join]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: каталог операторов LINQ

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернёт `new int[0].All(x => x > 0)`?

<details><summary>Ответ</summary>

**`true`**: нет элемента, нарушающего условие. → [Базовая теория](basics.ru.md#проверки)

</details>

## 2. 🟢 Какой оператор бросит исключение, если совпадений два?

- A. `First`
- B. `FirstOrDefault`
- C. `SingleOrDefault`
- D. `Any`

<details><summary>Ответ</summary>

**C.** `SingleOrDefault` допускает ноль или один элемент. → [Базовая теория](basics.ru.md#один-элемент)

</details>

## 3. 🟢 Что вернут `new int[0].Sum()` и `new int[0].Max()`?

<details><summary>Ответ</summary>

`0` и `InvalidOperationException`. → [Базовая теория](basics.ru.md#агрегирование)

</details>

## 4. 🟢 Что выведет код?

```csharp
var list = new List<int> { 1, 2 };
var query = list.Where(x => x > 0);
list.Add(3);
Console.WriteLine(query.Count());
```

<details><summary>Ответ</summary>

**3**: запрос выполняется при вызове `Count`. → [Базовая теория](basics.ru.md#материализация)

</details>

## 5. 🟡 Чем `Union` отличается от `Concat`?

<details><summary>Ответ</summary>

`Union` убирает дубликаты, `Concat` сохраняет всё. → [Продвинутая теория](advanced.ru.md#множества)

</details>

## 6. 🟡 Какой оператор соединения сохранит людей без заказов, если люди слева?

- A. `Join`
- B. `LeftJoin`
- C. `RightJoin`
- D. `Intersect`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md#соединения)

</details>

## 7. 🟡 Что принимает `ExceptBy` вторым аргументом?

<details><summary>Ответ</summary>

Последовательность **ключей**, а не элементов. → [Продвинутая теория](advanced.ru.md#множества)

</details>

## 8. 🟡 Что вернёт `Enumerable.Sequence(0, 10, 3)`?

<details><summary>Ответ</summary>

`0, 3, 6, 9`: конец включён, но 10 не входит в прогрессию. → [Продвинутая теория](advanced.ru.md#генерация)

</details>

## 9. 🟡 Устойчива ли сортировка LINQ?

<details><summary>Ответ</summary>

Да: равные ключи сохраняют исходный порядок. → [Продвинутая теория](advanced.ru.md#сортировка)

</details>

## 10. 🔴 Сколько элементов из 100 прочитают `source.First()` и `source.GroupBy(x => x % 2).First()`?

<details><summary>Ответ</summary>

**1 и 100**: `GroupBy` буферизует источник. → [Экспертная теория](expert.ru.md#поток-и-буфер)

</details>

## 11. 🔴 Какие операторы читают вторую последовательность целиком до первого результата? (несколько ответов)

- A. `Except`
- B. `Zip`
- C. `Join`
- D. `Concat`

<details><summary>Ответ</summary>

**A и C.** → [Экспертная теория](expert.ru.md#справочник-все-операторы-enumerable)

</details>

## 12. 🔴 Почему `OrderBy().First()` может сортировать всё в `dotnet run app.cs`?

<details><summary>Ответ</summary>

File-based приложения по умолчанию собираются с `PublishAot=true`, что включает size-оптимизированный LINQ. → [Экспертная теория](expert.ru.md#два-варианта-systemlinq)

</details>
