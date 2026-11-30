---
title: "Упражнения: файловое хранилище"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Упражнения: файловое хранилище

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Объём

**Задача:** петабайты при заданных пользователях, объёме, числе копий и доле экономии.

<details><summary>Решение</summary>

```csharp
// Exercise 1: petabytes (10^15 bytes) of physical storage.
public static double Petabytes(long users, double gigabytesEach, double replicationFactor, double dedupSaving) =>
    users * gigabytesEach * 1e9 * replicationFactor * (1 - dedupSaving) / 1e15;
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 2. 🟡 Что перезагрузить

**Задача:** посчитайте новые части после изменения файла.

<details><summary>Решение</summary>

```csharp
// Exercise 2: how many chunks of the new file are not in the old one?
public static int NewChunks(byte[] before, byte[] after, int chunkSize)
{
    var known = before.Chunk(chunkSize).Select(c => Convert.ToHexString(SHA256.HashData(c))).ToHashSet();
    return after.Chunk(chunkSize).Count(c => !known.Contains(Convert.ToHexString(SHA256.HashData(c))));
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

Для 40 байт и частей по 4: добавление в конец — 1 часть, в начало — 11.

</details>

## 3. 🔴 Подписанная ссылка

**Задача:** ссылка, привязанная к пути и сроку.

<details><summary>Решение</summary>

```csharp
// Exercise 3: a download link that expires and cannot be altered.
public static string Sign(byte[] key, string path, DateTimeOffset expires)
{
    var payload = $"{path}\n{expires.ToUnixTimeSeconds()}";
    return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(payload)));
}

public static bool Verify(byte[] key, string path, DateTimeOffset expires, string signature, DateTimeOffset now) =>
    now <= expires && CryptographicOperations.FixedTimeEquals(
        Encoding.ASCII.GetBytes(Sign(key, path, expires)), Encoding.ASCII.GetBytes(signature));
```

[Exercises.cs](code/Solutions/Exercises.cs)

`FixedTimeEquals` не выдаёт по времени, сколько символов совпало.

</details>
