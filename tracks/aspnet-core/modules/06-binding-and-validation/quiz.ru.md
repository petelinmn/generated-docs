---
title: "Квиз: привязке и валидации"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: привязке и валидации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что произойдёт с `[Required]` в Minimal API без `AddValidation()`?

<details><summary>Ответ</summary>

Атрибут не проверяется. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вызовется ли обработчик при неверных данных с `AddValidation()`?

<details><summary>Ответ</summary>

Нет, клиент получит `400`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Достаточно ли проверки в браузере?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Где описать правило «From не больше To»?

- A) `[Range]`
- B) `IValidatableObject`
- C) `[Required]`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Для чего `AsyncValidationAttribute`?

<details><summary>Ответ</summary>

Для проверок с асинхронным вводом-выводом. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
public record UpdateProfile(string Name, bool IsAdmin);
app.MapPut("/me", (UpdateProfile p) => users.Update(currentUserId, p));
```

<details><summary>Ответ</summary>

Клиент может назначить себя администратором. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что такое `ProblemDetails`?

<details><summary>Ответ</summary>

Стандартный формат ошибки. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Защищает ли валидатор уникальности от гонки?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Есть ошибка свойства и нарушено правило `Validate`. Что увидит клиент?

<details><summary>Ответ</summary>

Только ошибку свойства. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Пройдёт ли пустое тело `{}` с `[Range(0, 100)] int Amount`?

<details><summary>Ответ</summary>

Да, `Amount` будет 0. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как отключить проверку для одной конечной точки?

<details><summary>Ответ</summary>

`.DisableValidation()`. → [Экспертная теория](expert.ru.md)

</details>
