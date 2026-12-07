---
title: "Упражнения: 07 · Обмен сообщениями"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 07 · Обмен сообщениями

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Выбор сервиса

**Задача:** по признакам «нужна транзакционная команда» и «поток большого объёма» верните название сервиса.

**Ожидаемый результат:** `Service Bus, Event Hubs, Event Grid`.

<details><summary>Подсказка</summary>

`switch` по кортежу.

</details>

<details><summary>Решение</summary>

```csharp
static string Choose(bool command, bool stream) => (command, stream) switch
{
    (true, _) => "Service Bus",
    (_, true) => "Event Hubs",
    _ => "Event Grid",
};
Console.WriteLine(string.Join(", ", Choose(true, false), Choose(false, true), Choose(false, false)));
```

```text
Service Bus, Event Hubs, Event Grid
```

</details>

## 2. Outbox

**Задача:** отправьте неотправленные записи; на второй отправке «упадите» до пометки и запустите снова.

**Ожидаемый результат:** `m1 m2 m2 m3`.

<details><summary>Подсказка</summary>

Помечайте после отправки.

</details>

<details><summary>Решение</summary>

```csharp
var outbox = new List<(string Id, bool Sent)> { ("m1", false), ("m2", false), ("m3", false) };
var wire = new List<string>();
Publish(crashOn: "m2");
Publish(crashOn: null);
Console.WriteLine(string.Join(" ", wire));

void Publish(string? crashOn)
{
    for (var i = 0; i < outbox.Count; i++)
    {
        if (outbox[i].Sent) continue;
        wire.Add(outbox[i].Id);
        if (outbox[i].Id == crashOn) return;
        outbox[i] = (outbox[i].Id, true);
    }
}
```

```text
m1 m2 m2 m3
```

</details>

## 3. Порядок по сессиям

**Задача:** сгруппируйте сообщения по `SessionId`, сохранив порядок внутри группы.

**Ожидаемый результат:** `a: 1 3; b: 2 4`.

<details><summary>Подсказка</summary>

`GroupBy` сохраняет порядок.

</details>

<details><summary>Решение</summary>

```csharp
var messages = new[] { (Session: "a", Body: 1), (Session: "b", Body: 2), (Session: "a", Body: 3), (Session: "b", Body: 4) };
Console.WriteLine(string.Join("; ", messages.GroupBy(m => m.Session)
    .Select(g => $"{g.Key}: {string.Join(" ", g.Select(m => m.Body))}")));
```

```text
a: 1 3; b: 2 4
```

</details>
