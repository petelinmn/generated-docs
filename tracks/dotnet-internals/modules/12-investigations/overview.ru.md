---
title: "12 · Разбор инцидентов"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 12-investigations
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Разбор инцидентов

🌐 **Русский** · [English](overview.en.md)

> Разбор аварии — не озарение, а порядок действий: измерить, сузить, найти место, проверить догадку, исправить и измерить снова.

## Коротко

Модуль сводит трек вместе: три частых беды работающего сервиса — занятый процессор, растущая память, зависание — и путь от жалобы до строки кода.

## Ключевые идеи

- Сначала признак по счётчикам, потом инструмент.
- Сначала улики, потом перезапуск.
- Одна догадка — одна проверка.
- Исправление доказано, когда тот же счётчик вернулся к норме.

## Минимальный пример

Одна программа с тремя бедами:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Text;

Console.WriteLine($"ready {Environment.ProcessId}");
var stop = DateTime.UtcNow.AddSeconds(40);
switch (args[0])
{
    case "cpu": while (DateTime.UtcNow < stop) Cpu.Discount(3000); break;
    case "memory": while (DateTime.UtcNow < stop) { for (var i = 0; i < 50; i++) Memory.Login(); Thread.Sleep(1); } break;
    case "hang":
        ThreadPool.SetMinThreads(4, 4);                                            // as on a server with four cores
        while (DateTime.UtcNow < stop) { ThreadPool.QueueUserWorkItem(_ => Hang.Rate()); Thread.Sleep(20); }
        break;
}

static class Cpu
{
    public static int Discount(int orders)
    {
        List<int> used = [];
        for (var i = 0; i < orders; i++) if (!used.Contains(i)) used.Add(i);      // walks the whole list every time
        return used.Count;
    }
}
static class Memory
{
    private static readonly List<Session> Sessions = [];
    public static void Login() { lock (Sessions) Sessions.Add(new Session(Guid.NewGuid(), new byte[2000])); }
}
record Session(Guid Id, byte[] Data);
static class Hang
{
    public static int Rate() => Load().Result;                                     // holds a thread
    private static async Task<int> Load() { await Task.Delay(5000); return 90; }
}
```

Её запускают с параметром `cpu`, `memory` или `hang`; разбор каждой — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Признак | Куда идти |
|---|---|
| процессор занят | трасса |
| память растёт | два снимка кучи |
| процессор свободен, ответа нет | стеки потоков, затем ожидающие async-методы |
| всё в норме, но медленно | соседи: база, сеть, [распределённая трасса](../../../observability/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | порядок действий: процессор, память, зависание |
| [2. Продвинутая теория](advanced.ru.md) | чтение признаков, ложные следы, что собрать до перезапуска |
| [3. Экспертная теория](expert.ru.md) | подготовка сервиса, редкие случаи, отчёт, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 12-investigations level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 12-investigations level 6` |

## Связанные материалы

- [Инструменты диагностики](../10-diagnostics-tools/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
