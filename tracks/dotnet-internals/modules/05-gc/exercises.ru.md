---
title: "Упражнения: 05 · Сборщик мусора"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Сборщик мусора

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Три способа собрать строку

**Задача:** сравните память, которую выделяют `+=`, `StringBuilder` и буфер на стеке для 2000 кусков.

<details>
<summary>Подсказка</summary>


`GC.GetAllocatedBytesForCurrentThread` до и после.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
using System.Text;

Measure("plus", () => { var text = ""; for (var i = 0; i < 2000; i++) text += "x,"; return text.Length; });
Measure("builder", () => { var text = new StringBuilder(); for (var i = 0; i < 2000; i++) text.Append("x,"); return text.Length; });
Measure("span", () => { Span<char> text = stackalloc char[4000]; for (var i = 0; i < 2000; i++) "x,".CopyTo(text[(i * 2)..]); return text.Length; });

static void Measure(string title, Func<int> action)
{
    action();
    long before = GC.GetAllocatedBytesForCurrentThread();
    int count = GC.CollectionCount(0);
    for (var i = 0; i < 100; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 100} bytes per call, collections {GC.CollectionCount(0) - count}");
}
```

```text
plus: 8055982 bytes per call, collections 64
builder: 8840 bytes per call, collections 0
span: 0 bytes per call, collections 0
```

`+=` копирует всю строку на каждом шаге: 8 МБ ради 8 КБ. Буфер на стеке не выделяет ничего, но подходит только для малых известных размеров.


</details>

## 2. Посчитать память

**Задача:** сервис держит 200 000 корзин по 2 КБ и выделяет 400 МБ/с короткоживущих объектов. Бюджет поколения 0 — 64 МБ. Сколько сборок в секунду? От чего зависит пауза каждой?

<details>
<summary>Подсказка</summary>


Сборка поколения 0 начинается, когда бюджет израсходован.


</details>

<details>
<summary>Решение</summary>

400 / 64 ≈ 6 сборок в секунду. Пауза зависит не от 400 МБ, а от живого в этот момент: данных текущих запросов и молодых объектов, на которые ссылаются старые. 400 МБ корзин лежат в поколении 2 и в этих сборках не участвуют, но каждая полная сборка обходит их все.

Если запросы длинные (ждут базу), их данные переживают две сборки и уходят в поколение 2 — тогда растёт число полных сборок.

</details>

## 3. Контейнер

**Задача:** у контейнера предел 512 МБ, два ядра. Сервис раз в день убивает система, исключений нет. Куча по метрикам — не больше 350 МБ. Предложите проверки и исправление.

<details>
<summary>Подсказка</summary>


75% от 512 — это сколько? Что ещё занимает память?


</details>

<details>
<summary>Решение</summary>

Предел кучи — 384 МБ, остаётся 128 МБ на всё остальное. 350 МБ кучи и 170 МБ прочего уже больше предела.

Проверить: память процесса против кучи, число потоков (у каждого стек), родные библиотеки (картинки, сжатие), сетевые буферы. Исправить: предел кучи 60% (`System.GC.HeapHardLimitPercent`), режим рабочей станции, найти рост вне кучи, затем при нужде поднять предел контейнера.

</details>
