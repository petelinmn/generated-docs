---
title: "Упражнения: 09 · Исключения и стек"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Исключения и стек

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Разбор файла

**Задача:** в файле из 20 000 строк каждая десятая испорчена. Сравните `Parse` с `catch` и `TryParse`.

<details>
<summary>Подсказка</summary>


Прогрейте оба варианта перед замером.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
using System.Diagnostics;

string[] lines = [.. Enumerable.Range(0, 20_000).Select(i => i % 10 == 0 ? "bad" : $"{i}")];
foreach (var (title, sum) in new (string, Func<string[], long>)[] { ("warm-up", WithCatch), ("catch", WithCatch), ("warm-up", WithTry), ("TryParse", WithTry) })
{
    long start = Stopwatch.GetTimestamp();
    long result = sum(lines);
    if (title != "warm-up") Console.WriteLine($"{title}: {result}, {Stopwatch.GetElapsedTime(start).TotalMilliseconds:0.0} ms");
}

static long WithCatch(string[] lines) { long sum = 0; foreach (string line in lines) try { sum += int.Parse(line); } catch (FormatException) { } return sum; }
static long WithTry(string[] lines) { long sum = 0; foreach (string line in lines) if (int.TryParse(line, out int value)) sum += value; return sum; }
```

```text
catch: 180000000, 7.1 ms
TryParse: 180000000, 0.2 ms
```

2000 исключений заняли почти всё время. Если строки портятся редко, разница незаметна, но `TryParse` всё равно честнее: испорченная строка здесь ожидаема.


</details>

## 2. Исправить обработчик

**Задача:** найдите четыре проблемы.

```csharp
try { await bank.PayAsync(order); }
catch (Exception e)
{
    logger.LogError(e.Message);
    throw e;
}
```

<details>
<summary>Подсказка</summary>


Отмена, журнал, трасса, смысл.


</details>

<details>
<summary>Решение</summary>

1. `OperationCanceledException` попадёт в журнал как ошибка: `catch (Exception e) when (e is not OperationCanceledException)`.
2. `LogError(e.Message)` теряет тип и трассу: `LogError(e, "Payment of order {Order} failed", order.Id)`.
3. `throw e;` стирает место: `throw;`.
4. Ошибку запишет и тот, кто выше: либо журнал здесь, либо `throw`, но не оба. Если нужен номер заказа — завернуть в своё исключение без записи.

</details>

## 3. Сервис исчезает

**Задача:** контейнер перезапускается раз в день, в журнале ничего нет, код 134. Составьте план.

<details>
<summary>Подсказка</summary>


Чего не было в журнале и почему?


</details>

<details>
<summary>Решение</summary>

134 — процесс прервал себя: необработанное исключение, `FailFast` или переполнение стека. Запись могла остаться только в потоке ошибок (stderr): проверить журнал самого контейнера.

Дальше: включить `DOTNET_DbgEnableMiniDump=1` с файлом на томе, добавить `UnhandledException` с немедленной записью. После следующего падения — `dotnet-dump analyze`, `pe`, `clrstack`. Частые находки: исключение в `async void`, в своём потоке, рекурсия по вложенным данным.

</details>
