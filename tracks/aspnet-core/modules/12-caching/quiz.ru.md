---
title: "Квиз: кэшированию"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: кэшированию

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранит данные `IMemoryCache`?

<details><summary>Ответ</summary>

В памяти процесса. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что кэширует output caching?

<details><summary>Ответ</summary>

Ответ целиком. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```csharp
cache.Set("profile", currentUserProfile);
```

<details><summary>Ответ</summary>

Ключ общий для всех пользователей и нет срока жизни. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Сколько раз `HybridCache` построит значение для 20 одновременных запросов?

<details><summary>Ответ</summary>

Один. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернёт запрос с совпавшим `If-None-Match`?

- A) `200`
- B) `304`
- C) `412`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как убрать ответы из output cache после изменения?

<details><summary>Ответ</summary>

`EvictByTagAsync`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой заголовок для персональных данных?

<details><summary>Ответ</summary>

`Cache-Control: private` или `no-store`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что станет вторым уровнем `HybridCache`?

<details><summary>Ответ</summary>

Зарегистрированный `IDistributedCache`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Кэшируется ли по умолчанию запрос с `Authorization`?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Защищает ли `IMemoryCache.GetOrCreateAsync` от stampede?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `no-cache` запрещает хранить?

<details><summary>Ответ</summary>

Нет, требует перепроверки. → [Экспертная теория](expert.ru.md)

</details>
