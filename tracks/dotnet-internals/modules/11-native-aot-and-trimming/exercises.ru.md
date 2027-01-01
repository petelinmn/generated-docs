---
title: "Упражнения: 11 · Native AOT и обрезка"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Native AOT и обрезка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Скидка из настроек

**Задача:** замените `Type.GetType` и `Activator` так, чтобы предупреждений не было, а неизвестное имя давало понятную ошибку.

<details>
<summary>Подсказка</summary>


Словарь «имя → как создать».


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
IDiscount discount = Discounts.Create("winter");
Console.WriteLine(discount.Apply(900));

static class Discounts
{
    private static readonly Dictionary<string, Func<IDiscount>> Known = new() { ["winter"] = () => new Winter(), ["summer"] = () => new Summer() };
    public static IDiscount Create(string name) =>
        Known.TryGetValue(name, out var create) ? create() : throw new ArgumentException($"unknown discount {name}");
}
interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```text
800
```

`() => new Winter()` — явное упоминание: класс и конструктор останутся.


</details>

## 2. Разобрать предупреждения

**Задача:** что делать с каждым?

1. IL2026 в `JsonSerializer.Serialize(order)`.
2. IL3050 в `typeof(Repository<>).MakeGenericType(type)`.
3. IL2070 в собственном `Describe(Type type)`, который читает свойства.
4. IL2104 «сборка OldMapper выдала предупреждения».

<details>
<summary>Подсказка</summary>


Исправить, пообещать, предупредить, заменить.


</details>

<details>
<summary>Решение</summary>

1. Исправить: `JsonSerializerContext` с `[JsonSerializable(typeof(Order))]`.
2. Убрать рефлексию: зарегистрировать `Repository<Order>`, `Repository<Customer>` явно. Если типы — только классы, код общий, но гарантии анализатор не даёт.
3. Пообещать: `[DynamicallyAccessedMembers(PublicProperties)]` на параметре.
4. Заменить библиотеку или написать преобразование руками; подавлять нельзя — код чужой и непроверенный.

</details>

## 3. Выбрать способ сборки

**Задача:** выберите для (1) функции, которую вызывают 50 раз в сутки; (2) сервиса заказов с EF Core под постоянной нагрузкой; (3) программы для касс без .NET; (4) кассового приложения на WPF.

<details>
<summary>Подсказка</summary>


Что важнее: запуск, скорость через час, размер, совместимость?


</details>

<details>
<summary>Решение</summary>

1. Native AOT: почти каждый вызов — холодный запуск.
2. Обычная сборка: JIT с профилем, вся диагностика, EF Core без ограничений. Запуск ускорит ReadyToRun.
3. Native AOT или обрезанный один файл; второй проще, если есть предупреждения.
4. Self-contained без обрезки: WPF обрезку не поддерживает.

</details>
