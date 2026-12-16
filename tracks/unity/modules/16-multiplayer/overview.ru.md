---
title: "Сетевая игра"
lang: ru
track: unity
kind: module
doc: overview
slug: 16-multiplayer
part: 3
levels: [1, 2, 3, 4]
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Сетевая игра

🌐 **Русский** · [English](overview.en.md)

## Коротко

Чаще всего **сервер авторитетен**: клиенты шлют ввод, сервер решает. Чтобы не чувствовать задержку, клиент **предсказывает** свои действия и исправляется по ответу сервера.

## Ключевые идеи

- Сервер авторитетен
- Состояние и события различны
- Предсказывайте и согласуйте
- Клиенту не доверяют
- Тестируйте с плохой сетью

## Минимальный пример

```csharp
// Client-side prediction with server reconciliation, one axis, latency of 3 ticks.
const int Latency = 3;
var toServer = new Queue<(int Seq, int Move, int Arrives)>();
var toClient = new Queue<(int Seq, int Position, int Arrives)>();
var pending = new List<(int Seq, int Move)>();
int server = 0, client = 0;

for (var tick = 1; tick <= 12; tick++)
{
    if (tick <= 5)                                   // the player presses "right" for 5 ticks
    {
        client += 1;                                 // predict immediately
        pending.Add((tick, 1));
        toServer.Enqueue((tick, 1, tick + Latency));
    }
    while (toServer.TryPeek(out var input) && input.Arrives == tick)
    {
        toServer.Dequeue();
        server += input.Seq == 3 ? 0 : input.Move;   // the server says: a wall blocked move 3
        toClient.Enqueue((input.Seq, server, tick + Latency));
    }
    while (toClient.TryPeek(out var state) && state.Arrives == tick)
    {
        toClient.Dequeue();
        pending.RemoveAll(p => p.Seq <= state.Seq);
        var corrected = state.Position + pending.Sum(p => p.Move);   // replay unconfirmed input
        if (corrected != client) Console.WriteLine($"tick {tick}: correction {client} -> {corrected}");
        client = corrected;
    }
    Console.WriteLine($"tick {tick,2}: client {client}, server {server}");
}
```

```text
tick  1: client 1, server 0
tick  2: client 2, server 0
tick  3: client 3, server 0
tick  4: client 4, server 1
tick  5: client 5, server 2
tick  6: client 5, server 2
tick  7: client 5, server 3
tick  8: client 5, server 4
tick 9: correction 5 -> 4
tick  9: client 4, server 4
tick 10: client 4, server 4
tick 11: client 4, server 4
tick 12: client 4, server 4
```

## Когда это нужно

- **Нужно:** игра по сети.
- **Заранее:** сетевую архитектуру трудно добавить позже.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | роли и Netcode |
| [2. Продвинутая](advanced.ru.md) | предсказание, интерполяция, доверие |
| [3. Экспертная](expert.ru.md) | тики, задержка, транспорт |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: сборка и CI](../17-build-and-ci/overview.ru.md)
- [Физика](../04-physics/overview.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
