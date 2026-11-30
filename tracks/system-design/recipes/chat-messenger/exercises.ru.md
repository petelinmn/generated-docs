---
title: "Упражнения: мессенджер"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Упражнения: мессенджер

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Идентификатор личного чата

**Задача:** один и тот же идентификатор, кто бы ни написал первым.

<details><summary>Решение</summary>

```csharp
// Exercise 1: the same direct conversation id whoever writes first.
public static string DirectChatId(string a, string b) =>
    string.CompareOrdinal(a, b) <= 0 ? $"{a}:{b}" : $"{b}:{a}";
```

[Exercises.cs](code/Solutions/Exercises.cs)

Разделитель не должен встречаться в идентификаторах пользователей.

</details>

## 2. 🟡 Маршрутизация по gateway

**Задача:** сгруппируйте получателей по gateway и отдельно соберите офлайн.

<details><summary>Решение</summary>

```csharp
// Exercise 2: group the recipients of a message by gateway - one call per gateway.
public static IReadOnlyDictionary<string, List<string>> Route(
    IEnumerable<string> members, Func<string, IReadOnlyList<string>> gatewaysOf, out List<string> offline)
{
    var routes = new Dictionary<string, List<string>>();
    offline = [];
    foreach (var member in members)
    {
        var gateways = gatewaysOf(member);
        if (gateways.Count == 0) offline.Add(member);
        foreach (var gateway in gateways)
        {
            if (!routes.TryGetValue(gateway, out var users)) routes[gateway] = users = [];
            users.Add(member);
        }
    }
    return routes;
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🟢 Объём хранения

**Задача:** терабайты в год при заданных сообщениях, размере и числе копий.

<details><summary>Решение</summary>

```csharp
// Exercise 3: storage per year, in terabytes (10^12 bytes).
public static double TerabytesPerYear(long messagesPerDay, int bytesPerMessage, int replicas) =>
    messagesPerDay * 365.0 * bytesPerMessage * replicas / 1e12;
```

[Exercises.cs](code/Solutions/Exercises.cs)

Для 1 млрд сообщений по 20 байт в трёх копиях — около 21,9 ТБ.

</details>
