---
title: "Квиз: формы и валидация"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: формы и валидация

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что будет без `DataAnnotationsValidator`?

<details><summary>Ответ</summary>

Атрибуты модели не проверяются, `OnValidSubmit` сработает с любыми данными. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем показать ошибки одного поля?

<details><summary>Ответ</summary>

`<ValidationMessage For="() => model.Name" />`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой класс получает поле с ошибкой?

<details><summary>Ответ</summary>

`invalid` (и `aria-invalid="true"`). → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Чем добавить ошибку «даты заняты»?

<details><summary>Ответ</summary>

`ValidationMessageStore`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Сообщение асинхронной проверки появилось дважды. Почему?

<details><summary>Ответ</summary>

Сервис не учитывает `CancellationToken`: отменённая проверка тоже дописала сообщение. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Можно ли задать `Model` и `EditContext` сразу?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Зачем `FormName`?

<details><summary>Ответ</summary>

Для выбора формы при статической отправке. → [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что получит POST с чужого сайта в .NET 11?

<details><summary>Ответ</summary>

400: автоматическая защита от CSRF. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найди ошибку

```csharp
[SupplyParameterFromForm] private Feedback? Input { get; set; }
protected override void OnInitialized() => Input = new();
```

<details><summary>Ответ</summary>

Присланные данные затираются; нужно `Input ??= new();`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: форма заказа со списком позиций принимает пустое название позиции. Почему?

<details><summary>Ключевые пункты ответа</summary>

- `DataAnnotationsValidator` без дополнительной настройки не заходит во вложенные элементы.
- `AddValidation()` и `[ValidatableType]` или своя проверка через `ValidationMessageStore`.

</details>
