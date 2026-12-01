---
title: "Квиз: примитивы синхронизации"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: draft
updated: 2026-12-01
---

# Квиз: примитивы синхронизации

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем защитить асинхронную критическую секцию?

- A) `lock`
- B) `SemaphoreSlim(1, 1)`
- C) `Mutex`
- D) `volatile`

<details><summary>Ответ</summary>

**B.** `await` внутри `lock` не компилируется, `Mutex` привязан к потоку. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Найдите ошибку

```csharp
try
{
    await semaphore.WaitAsync(token);
    await WorkAsync();
}
finally { semaphore.Release(); }
```

<details><summary>Ответ</summary>

При отмене ожидания `finally` освободит неполученное разрешение. `WaitAsync` должен стоять до `try`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `WaitAsync(timeout)` не дождался. Что вернётся?

- A) Исключение `TimeoutException`
- B) `false`
- C) `null`
- D) Зависнет

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько задач одновременно пропустит `new SemaphoreSlim(3)`?

<details><summary>Ответ</summary>

Три, пока никто не вызвал лишний `Release`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Кто может освободить `Mutex`?

- A) Любой поток
- B) Только захвативший поток
- C) Только главный
- D) Сборщик мусора

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что отличает `AutoResetEvent` от `ManualResetEventSlim`?

<details><summary>Ответ</summary>

Первый освобождает одного и сбрасывается сам, второй пропускает всех до `Reset`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем счётчик пользователей в блокировке по ключу?

<details><summary>Ответ</summary>

Чтобы удалить запись только когда она никому не нужна. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Отметьте то, что нельзя держать через `await`

- [ ] A) `Mutex`
- [ ] B) `ReaderWriterLockSlim`
- [ ] C) `SemaphoreSlim`
- [ ] D) `lock`

<details><summary>Ответ</summary>

**A, B, D.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет код?

```csharp
var s = new SemaphoreSlim(1);
s.Release();
Console.WriteLine(s.CurrentCount);
```

<details><summary>Ответ</summary>

`2`: максимум не задан. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Гарантирует ли `SemaphoreSlim` порядок FIFO?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: сервис вызывает внешний API, у которого лимит 10 одновременных запросов, а у сервиса 4 экземпляра. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- Семафор действует только в одном процессе.
- Поделить лимит между экземплярами или использовать общий (распределённый) лимитер.
- Очередь с ограничением и отказ при перегрузке; повторы с паузой.

→ [Экспертная теория](expert.ru.md)

</details>
