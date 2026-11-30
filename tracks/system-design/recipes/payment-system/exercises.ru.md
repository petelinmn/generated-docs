---
title: "Упражнения: платёжная система"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Упражнения: платёжная система

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Разделить без потери копейки

**Задача:** 100 на троих.

<details><summary>Решение</summary>

```csharp
// Exercise 1: split an amount into shares without losing or inventing a cent.
public static long[] Split(long amountCents, int parts)
{
    var share = amountCents / parts;
    var rest = amountCents % parts;
    return Enumerable.Range(0, parts).Select(i => share + (i < rest ? 1 : 0)).ToArray();
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

Результат: 34, 33, 33.

</details>

## 2. 🟢 Частичные возвраты

**Задача:** не дайте вернуть больше оплаченного.

<details><summary>Решение</summary>

```csharp
// Exercise 2: partial refunds must never exceed what was paid.
public static bool CanRefund(long paidCents, IEnumerable<long> refundedCents, long requestedCents) =>
    requestedCents > 0 && refundedCents.Sum() + requestedCents <= paidCents;
```

[Exercises.cs](code/Solutions/Exercises.cs)

При одновременных возвратах проверка и запись должны быть в одной транзакции.

</details>

## 3. 🟡 Подпись webhook

**Задача:** принять только подписанное уведомление.

<details><summary>Решение</summary>

```csharp
// Exercise 3: accept a notification only if it was signed with the shared secret.
public static string Sign(byte[] secret, string body) =>
    Convert.ToHexStringLower(HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes(body)));

public static bool IsGenuine(byte[] secret, string body, string signature) =>
    CryptographicOperations.FixedTimeEquals(
        Encoding.ASCII.GetBytes(Sign(secret, body)), Encoding.ASCII.GetBytes(signature));
```

[Exercises.cs](code/Solutions/Exercises.cs)

Формат подписи конкретного провайдера смотрите в его документации; обычно в неё входит и время, чтобы отсечь повторы.

</details>
