---
title: "Квиз: запросы LINQ"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable]
status: draft
updated: 2026-12-15
---

# Квиз: запросы LINQ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда уходит запрос в базу?

```csharp
IQueryable<Product> q = context.Products.Where(p => p.Price > 10);   // 1
q = q.OrderBy(p => p.Name);                                           // 2
List<Product> list = q.ToList();                                      // 3
```

- A) на строке 1
- B) на строке 2
- C) на строке 3
- D) на всех трёх

<details><summary>Ответ</summary>

**C.** `Where` и `OrderBy` над `IQueryable` только строят описание; SQL уходит при `ToList()`. Проверено подсчётом команд: «построить» — `0`, «перечислить» — `1`.
→ [Базовая теория](basics.ru.md#отложенное-выполнение)

</details>

## 2. 🟢 Что вернёт `SingleOrDefault(p => p.Price > 0)` при шести подходящих строках?

- A) первую строку
- B) `null`
- C) `InvalidOperationException`
- D) список из шести строк

<details><summary>Ответ</summary>

**C.** `Single`/`SingleOrDefault` допускают не более одной строки. Для нуля строк `SingleOrDefault` вернёт `null`. Нужна «любая» строка — `FirstOrDefault` с `OrderBy`.
→ [Базовая теория](basics.ru.md#операторы-которые-выполняют-запрос)

</details>

## 3. 🟢 Что выведет код?

```csharp
decimal limit = 10m;
IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
int first = query.Count();
limit = 40m;
int second = query.Count();
Console.WriteLine((first, second));
```

<details><summary>Ответ</summary>

```text
(5, 2)
```

Переменная из замыкания читается при каждом выполнении запроса. При `10` подходят пять товаров, при `40` — два.
→ [Базовая теория](basics.ru.md#отложенное-выполнение)

</details>

## 4. 🟢 Выберите верные утверждения

- [ ] A) `Select` в DTO читает только нужные столбцы
- [ ] B) `ToList()` до `Where` не влияет на объём загруженных данных
- [ ] C) значение `maxPrice` уходит в SQL параметром
- [ ] D) `First()` без `OrderBy` гарантирует «самую раннюю» строку

<details><summary>Ответ</summary>

**A, C.** B неверно: `ToList()` загружает всю таблицу (в примере 6 строк ради 4). D неверно: без сортировки «первая» строка не определена.
→ [Базовая теория](basics.ru.md#типичные-ошибки-новичков)

</details>

## 5. 🟡 Что произойдёт?

```csharp
static bool IsRound(decimal price) => price % 10 == 0;
context.Products.Where(p => IsRound(p.Price)).ToList();
```

- A) вернутся товары с круглой ценой
- B) `InvalidOperationException ... could not be translated`
- C) `NullReferenceException`
- D) фильтр выполнится в памяти без ошибки

<details><summary>Ответ</summary>

**B.** EF Core не молчит и не переходит на клиентскую оценку в `Where`. Решения: переписать условие на переводимое (`p.Price % 10 == 0` переводится) или сузить выборку и вызвать `AsEnumerable()`.
→ [Продвинутая теория](advanced.ru.md#что-переводится-а-что-нет)

</details>

## 6. 🟡 Что вернёт запрос?

```csharp
context.Products
    .Where(p => p.Stock > 0)
    .AsEnumerable()
    .Where(p => IsRound(p.Price))
    .Select(p => p.Name)
    .ToList();
```

<details><summary>Ответ</summary>

```text
["Chess"]
```

В базе выбираются товары на складе, остальное — в памяти. Круглые цены `50` и `30`, но товар за `50` (`EF Core in Action`) не на складе.
→ [Продвинутая теория](advanced.ru.md#что-переводится-а-что-нет)

</details>

## 7. 🟡 Зачем в постраничности `ThenBy(p => p.Id)`?

- A) без него `Skip` не работает
- B) чтобы порядок был стабильным при равных значениях основного ключа
- C) чтобы запрос кэшировался
- D) это обязательное требование SQLite

<details><summary>Ответ</summary>

**B.** При равных значениях сортировки база может вернуть строки в разном порядке, и страницы будут пересекаться или терять строки.
→ [Продвинутая теория](advanced.ru.md#постраничность)

</details>

## 8. 🟡 Выберите верные утверждения

- [ ] A) `ids.Contains(p.Id)` переводится в `IN`
- [ ] B) `EF.Functions.Like` даёт `LIKE` в SQL
- [ ] C) `Count() > 0` лучше `Any()`
- [ ] D) условие по агрегату после `GroupBy` превращается в `HAVING`

<details><summary>Ответ</summary>

**A, B, D.** C неверно: `Any()` переводится в `EXISTS` и останавливается на первой строке.
→ [Продвинутая теория](advanced.ru.md#contains-like-и-сравнение-строк)

</details>

## 9. 🔴 Найдите проблему

```csharp
var list = context.Orders.ToList();
var big = list.Where(o => o.Lines.Count > 5).ToList();
```

<details><summary>Ответ</summary>

`ToList()` загружает все заказы в память, и только потом применяется фильтр. К тому же `Lines` не загружены (нет `Include`), поэтому условие всегда ложно. Правильно фильтровать в запросе: `context.Orders.Where(o => o.Lines.Count > 5).ToList()` — EF Core переведёт `Count` в подзапрос, без загрузки всех заказов.
→ [Экспертная теория](expert.ru.md#подвох-3-tolist-перед-where)

</details>

## 10. 🔴 Открытый вопрос

Опишите, что происходит с запросом EF Core от лямбды до объектов.

<details><summary>Ключевые пункты ответа</summary>

- Лямбда компилируется в дерево выражений, `IQueryable` накапливает операторы.
- При перечислении значения замыканий извлекаются в параметры.
- Раскрываются навигации, дерево переводится в реляционные выражения, провайдер генерирует SQL.
- Скомпилированный запрос кэшируется по форме дерева.
- Шейпер читает `DbDataReader` и материализует объекты; внешняя проекция может выполняться на клиенте.

→ [Экспертная теория](expert.ru.md#под-капотом)

</details>
