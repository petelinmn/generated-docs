---
title: "Квиз: OpenAPI и версионированию"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: OpenAPI и версионированию

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 По какому пути по умолчанию выдаётся документ?

<details><summary>Ответ</summary>

`/openapi/v1.json`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что задаёт `WithName`?

<details><summary>Ответ</summary>

`operationId`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Входит ли Swagger UI в `Microsoft.AspNetCore.OpenApi`?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какие коды ответов увидит документ для `Results<Ok<string>, NotFound>`?

<details><summary>Ответ</summary>

200 и 404. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что ломает клиентов?

- A) новое необязательное поле в ответе
- B) переименование поля
- C) новая конечная точка

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
app.MapGet("/report", () => (object)BuildReport());
```

<details><summary>Ответ</summary>

Тип `object` не даёт схемы: клиент не знает формат ответа. → [Базовая теория](basics.ru.md)

</details>

## 7. 🟡 Чем изменить заголовок документа?

<details><summary>Ответ</summary>

Преобразователем документа. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Простейший способ версий без пакетов?

<details><summary>Ответ</summary>

Группы `/v1`, `/v2`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что делает `[Obsolete]` на обработчике в .NET 11?

<details><summary>Ответ</summary>

Помечает операцию `deprecated`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Доступна ли конечная точка с `ExcludeFromDescription`?

<details><summary>Ответ</summary>

Да. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему настройки JSON влияют на документ?

<details><summary>Ответ</summary>

Схемы строятся через `System.Text.Json`. → [Экспертная теория](expert.ru.md)

</details>
