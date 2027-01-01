---
title: "Упражнения: 03 · Типы в памяти"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Типы в памяти

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Строка заказа

**Задача:** уменьшите структуру, не меняя типов полей: `bool Gift; decimal Price; short Count; long Product; byte Discount`.

<details>
<summary>Подсказка</summary>


Расставьте по убыванию выравнивания.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Runtime.CompilerServices;

Console.WriteLine($"before {Unsafe.SizeOf<LineBefore>()}, after {Unsafe.SizeOf<LineAfter>()}");

struct LineBefore { public bool Gift; public decimal Price; public short Count; public long Product; public byte Discount; }
struct LineAfter { public decimal Price; public long Product; public short Count; public byte Discount; public bool Gift; }
```

```text
before 48, after 32
```

48 → 32: 28 байт полезных и 4 пустых в конце. На миллионе строк это 16 МБ.


</details>

## 2. Память словаря

**Задача:** оцените, сколько займут 1 000 000 объектов `class Customer { int Id; string Name; }` с именами по 10 букв и массив ссылок на них.

<details>
<summary>Подсказка</summary>


Отдельно посчитайте объект, строку и ссылку.


</details>

<details>
<summary>Решение</summary>

- `Customer`: 16 + 8 (ссылка) + 4 + 4 пустых = 32.
- Строка: 16 + 4 + 20 + 2 = 42 → 48.
- Ссылка в массиве: 8.

Итого 88 байт на покупателя, 88 МБ на миллион. Больше половины — строки: если имена повторяются, их можно сделать общими.

</details>

## 3. Испорченный класс

**Задача:** сервис после запуска без сети сутки отвечал `TypeInitializationException`, хотя сеть появилась через минуту. Найдите причину и исправьте.

```csharp
static class Rates
{
    public static readonly decimal Euro = decimal.Parse(new HttpClient().GetStringAsync("http://rates/eur").Result);
}
```

<details>
<summary>Подсказка</summary>


Сколько раз выполняется статический инициализатор?


</details>

<details>
<summary>Решение</summary>

Один раз. Ошибка запоминается до конца процесса. Кроме того, `.Result` держит поток под блокировкой инициализации типа, и остальные потоки ждут. Исправление: обычный класс-служба с асинхронным методом, кэшем на время и повтором; в статических полях — только вычисления без внешнего мира.

</details>
