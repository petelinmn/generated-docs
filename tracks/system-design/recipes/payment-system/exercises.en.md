---
title: "Exercises: payment system"
lang: en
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

# Exercises: payment system

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Split without losing a cent

**Task:** 100 among three.

<details><summary>Solution</summary>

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

Result: 34, 33, 33.

</details>

## 2. 🟢 Partial refunds

**Task:** never refund more than was paid.

<details><summary>Solution</summary>

```csharp
// Exercise 2: partial refunds must never exceed what was paid.
public static bool CanRefund(long paidCents, IEnumerable<long> refundedCents, long requestedCents) =>
    requestedCents > 0 && refundedCents.Sum() + requestedCents <= paidCents;
```

[Exercises.cs](code/Solutions/Exercises.cs)

With concurrent refunds the check and the write must be in one transaction.

</details>

## 3. 🟡 A webhook signature

**Task:** accept only a signed notification.

<details><summary>Solution</summary>

```csharp
// Exercise 3: accept a notification only if it was signed with the shared secret.
public static string Sign(byte[] secret, string body) =>
    Convert.ToHexStringLower(HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes(body)));

public static bool IsGenuine(byte[] secret, string body, string signature) =>
    CryptographicOperations.FixedTimeEquals(
        Encoding.ASCII.GetBytes(Sign(secret, body)), Encoding.ASCII.GetBytes(signature));
```

[Exercises.cs](code/Solutions/Exercises.cs)

See your provider's documentation for its signature format; it usually includes a timestamp to stop replays.

</details>
