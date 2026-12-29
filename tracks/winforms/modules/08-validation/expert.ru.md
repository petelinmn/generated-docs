---
title: "Проверка ввода: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Порядок событий

При уходе фокуса с клавиатуры: `Leave` → `Validating` → `Validated`. Отмена в `Validating` возвращает фокус (в режиме по умолчанию). Закрытие формы тоже запускает проверку активного поля, и отмена передаётся в `FormClosing` как `e.Cancel = true`.

```mermaid
sequenceDiagram
    participant F as field
    participant Fo as Form
    Fo->>F: Validating
    F-->>Fo: e.Cancel = true
    Fo->>Fo: FormClosing with Cancel = true
```

## Справочник

| `AutoValidate` | Поведение |
|---|---|
| `Inherit` | как у родительского контейнера |
| `Disable` | автоматической проверки нет |
| `EnablePreventFocusChange` | по умолчанию у формы: фокус остаётся в неверном элементе |
| `EnableAllowFocusChange` | проверка выполняется, фокус уходит |

| Член | Смысл |
|---|---|
| `ValidateChildren(ValidationConstraints)` | проверить только видимые, включённые, по `TabStop` |
| `Validate()` | проверить текущее поле |
| `errors.SetIconAlignment` | где показать значок |

## Подвохи

1. Неверное поле не даёт закрыть форму крестиком.
2. `ValidateChildren` при щелчке проверяет поле с фокусом дважды: обработчик не должен иметь побочных эффектов.
3. Значок `ErrorProvider` рисуется справа от элемента: у края формы для него нужно место.
4. Меню и кнопки `ToolStrip` не забирают фокус, поэтому `Validating` не приходит: перед действием вызывают `Validate()`.
5. Поле, не получавшее фокус, само не проверяется.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| держать фокус | ошибка не останется незамеченной | раздражает, мешает отмене |
| отпускать фокус | свободный ввод | обязательна проверка при сохранении |

## Чек-лист code review

- Перед сохранением вызывается `ValidateChildren`.
- У отмены `CausesValidation = false`.
- `Validating` без побочных эффектов и долгих запросов.
- Сообщения конкретные.
- Те же правила проверяются в модели или на сервере.

## Вопросы с собеседований

**1. Когда приходит `Validating`?**

<details><summary>Ответ</summary>

При уходе фокуса к элементу с `CausesValidation = true`.

</details>

**2. Что означает `e.Cancel = true`?**

<details><summary>Ответ</summary>

Значение не прошло проверку.

</details>

**3. Как проверить всю форму?**

<details><summary>Ответ</summary>

`ValidateChildren()`.

</details>

**4. Зачем `CausesValidation = false`?**

<details><summary>Ответ</summary>

Чтобы элемент срабатывал при неверном поле.

</details>

**5. Подвох: форма не закрывается крестиком. Причина?**

<details><summary>Ответ</summary>

Поле с фокусом не проходит проверку.

</details>

**6. Как показать ошибку без окна?**

<details><summary>Ответ</summary>

`ErrorProvider.SetError`.

</details>

**7. Подвох: сохранение из меню пропускает проверку поля с фокусом. Почему?**

<details><summary>Ответ</summary>

Меню не забирает фокус.

</details>

**8. Где держать бизнес-правила?**

<details><summary>Ответ</summary>

В модели или сервисе; форма только показывает результат.

</details>

**9. Как связать `ErrorProvider` с моделью?**

<details><summary>Ответ</summary>

`IDataErrorInfo` / `INotifyDataErrorInfo` + `DataSource`.

</details>

**10. Что делает `AutoValidate.Disable`?**

<details><summary>Ответ</summary>

Отключает автоматическую проверку; остаётся явная.

</details>

## Шпаргалка

```text
Validating: e.Cancel = !ok; errors.SetError(control, ok ? "" : msg)
Save: if (!ValidateChildren()) return;
Cancel.CausesValidation = false; AutoValidate = AutoValidate.EnableAllowFocusChange
```

## Связанные материалы

- [02 · Элементы и события](../02-controls-and-events/expert.ru.md)

## Источники

- [User input validation](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/input-keyboard/validation)
- [AutoValidate enum](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.autovalidate)
