---
title: "Упражнения: 01 · Среда выполнения и IL"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Среда выполнения и IL

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Стек на бумаге

**Задача:** запишите инструкции IL для `price * count - discount` и состояние стека после каждой.

<details>
<summary>Подсказка</summary>


Сначала кладутся оба множителя.


</details>

<details>
<summary>Решение</summary>

| Инструкция | Стек |
|---|---|
| `ldarg.0` | price |
| `ldarg.1` | price, count |
| `mul` | p·c |
| `ldarg.2` | p·c, discount |
| `sub` | результат |
| `ret` | пусто |

Глубина стека — два, `.maxstack` не меньше 2.

</details>

## 2. Чтение полей по имени

**Задача:** напишите метод, который для любого типа возвращает словарь «имя свойства → быстрое чтение». Рефлексия разрешена один раз, при создании.

<details>
<summary>Подсказка</summary>


`Expression.Property` и `Expression.Convert` к `object`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:property PublishAot=false
using System.Linq.Expressions;
using System.Reflection;

var order = new Order { Number = 1001, City = "Omsk" };
foreach (var (name, get) in Readers<Order>())
    Console.WriteLine($"{name} = {get(order)}");

static Dictionary<string, Func<T, object?>> Readers<T>() => typeof(T).GetProperties().ToDictionary(p => p.Name, p =>
{
    var item = Expression.Parameter(typeof(T));
    return Expression.Lambda<Func<T, object?>>(Expression.Convert(Expression.Property(item, p), typeof(object)), item).Compile();
});

class Order { public int Number { get; init; } public string City { get; init; } = ""; }
```

```text
Number = 1001
City = Omsk
```

`Expression.Convert` для `Number` даёт в IL инструкцию `box`: число возвращается как `object`. Без неё выражение не скомпилируется.


</details>

## 3. Обновление библиотеки

**Задача:** в общей библиотеке магазина есть `public const int FreeDeliveryFrom = 2000;`. Порог изменили на 3000 и разложили новую библиотеку на серверы, но сайт считает по-старому. Объясните и предложите исправление.

<details>
<summary>Подсказка</summary>


Где лежит число 2000 после сборки сайта?


</details>

<details>
<summary>Решение</summary>

Компилятор подставил 2000 в IL сайта; к библиотеке он за числом не обращается. Сейчас поможет пересборка сайта. Надолго — `public static int FreeDeliveryFrom => 3000;` или `static readonly`, а лучше настройка: порог меняет бизнес, а не программист.

</details>
