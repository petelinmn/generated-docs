---
title: "Упражнения: 10 · Инструменты диагностики"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Инструменты диагностики

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Кто выделяет память

**Задача:** внутри программы узнайте, какие типы выделяются чаще всего, не меняя код, который выделяет.

<details>
<summary>Подсказка</summary>


Событие `GCAllocationTick`, уровень `Verbose`, маска GC.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

using var watch = new AllocationWatch();
for (var i = 0; i < 20_000; i++) _ = new byte[200];
for (var i = 0; i < 2_000; i++) _ = new string('x', 1000);
Thread.Sleep(300);
foreach (var (type, size) in watch.Sizes.OrderByDescending(pair => pair.Value).Take(2))
    Console.WriteLine($"{type}: about {Math.Round(size / 1_000_000.0)} MB");

sealed class AllocationWatch : EventListener
{
    public System.Collections.Concurrent.ConcurrentDictionary<string, long> Sizes { get; } = new();
    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(source, EventLevel.Verbose, (EventKeywords)0x1);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName!.StartsWith("GCAllocationTick"))
            Sizes.AddOrUpdate((string)e.Payload![5]!, Convert.ToInt64(e.Payload[3]), (_, sum) => sum + Convert.ToInt64(e.Payload[3]));
    }
}
```

```text
System.Byte[]: about 5 MB
System.String: about 4 MB
```

Настоящие числа — 4,5 и 4 МБ: образец ошибается немного. В рабочей системе слушатель включают на минуту, а не навсегда.


</details>

## 2. Прочитать счётчики

**Задача:** поставьте предварительный диагноз каждому сервису.

| | A | B | C |
|---|---|---|---|
| процессор, ядер из 8 | 7,9 | 0,3 | 2 |
| потоков пула | 9 | 140, растёт | 10 |
| очередь пула | 0 | 900 | 0 |
| выделения | 20 МБ/с | 5 МБ/с | 1,8 ГБ/с |
| паузы сборки | 0,1% | 0,1% | 21% |

<details>
<summary>Подсказка</summary>


Какой ресурс кончился у каждого?


</details>

<details>
<summary>Решение</summary>

- **A** — вычисления. Дальше `dotnet-trace`: найти горячий метод.
- **B** — голодание: потоки ждут. Дальше `dotnet-stack`: где стоят.
- **C** — мусор: пятая часть времени в паузах. Дальше `dotnet-trace --profile gc-verbose`: кто выделяет.

</details>

## 3. Диагностика в Kubernetes

**Задача:** образ без оболочки, под с пределом 512 МБ. Опишите, как команда снимет дамп, не меняя образ.

<details>
<summary>Подсказка</summary>


Что должно быть общим у двух контейнеров?


</details>

<details>
<summary>Решение</summary>

1. В поде общий том для `/tmp` у обоих контейнеров и `shareProcessNamespace: true`.
2. Соседний контейнер — `dotnet-monitor` или образ с инструментами, тот же номер пользователя.
3. Том под дампы не меньше предела памяти, с ограничением размера.
4. Доступ к `dotnet-monitor` — только изнутри кластера и по ключу.
5. Дамп скачивают и удаляют: в нём данные покупателей.

Проверить порядок заранее на тестовом поде, а не во время аварии.

</details>
