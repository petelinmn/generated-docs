---
title: "Упражнения: 04 · JIT-компиляция"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · JIT-компиляция

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Увидеть прогрев

**Задача:** измерьте среднее время вызова маленького метода пятью кругами с паузами. Объясните первый круг.

<details>
<summary>Подсказка</summary>


Пауза нужна, чтобы фоновый поток успел.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
using System.Diagnostics;

for (var round = 1; round <= 5; round++)
{
    long start = Stopwatch.GetTimestamp();
    for (var i = 0; i < 20_000; i++) Parser.Number("1001");
    Console.WriteLine($"round {round}: {Stopwatch.GetElapsedTime(start).TotalNanoseconds / 20_000:0} ns per call");
    Thread.Sleep(200);
}

static class Parser
{
    public static int Number(ReadOnlySpan<char> text)
    {
        int value = 0;
        foreach (char c in text) value = value * 10 + (c - '0');
        return value;
    }
}
```

```text
round 1: 377 ns per call
round 2: 7 ns per call
round 3: 8 ns per call
round 4: 2 ns per call
round 5: 3 ns per call
```

Первый круг включает компиляцию `Number`, код уровня 0 и замену в цикле. Колебания в остальных — шум: для настоящего сравнения берут BenchmarkDotNet.


</details>

## 2. Прочитать ассемблер

**Задача:** в примере с границами замените условие `i != count` на `i < count` и добавьте перед циклом `items = items.AsSpan(0, count).ToArray();`. Какой из двух шагов убирает проверку и чем плох второй?

<details>
<summary>Подсказка</summary>


Что JIT знает о длине после каждого шага?


</details>

<details>
<summary>Решение</summary>

`i < count` сам по себе не связывает `count` с длиной, но позволяет сделать две версии цикла: проверить `count <= items.Length` один раз и выбрать быструю. Второй шаг выделяет новый массив, и условие всё равно ссылается на `count`.

Правильно: `var span = items.AsSpan(0, count); foreach (int x in span) …` — срез проверяет длину один раз и ничего не копирует.

</details>

## 3. План прогрева

**Задача:** сервис заказов после выкладки отвечает за 400 мс вместо 80 в первые 40 секунд. Предложите план из трёх шагов и способ проверить каждый.

<details>
<summary>Подсказка</summary>


Что происходит до первого запроса, во время и после?


</details>

<details>
<summary>Решение</summary>

1. ReadyToRun для своих сборок. Проверка: `JitInfo.GetCompiledMethodCount()` при старте и время первого ответа.
2. Прогрев до готовности: сервис сам вызывает 200–300 раз главные запросы разных видов и только потом отвечает «готов» балансировщику. Проверка: 95-й процентиль в первую минуту.
3. Убрать лишнее: соединения с базой, чтение настроек, загрузка кэша — до готовности, а не в первом запросе. Проверка: трасса первого запроса.

Отключать уровни не нужно: компиляция всего сразу удлинит запуск.

</details>
