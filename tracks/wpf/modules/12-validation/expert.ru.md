---
title: "Проверка ввода: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Конвейер проверки

У правила есть `ValidationStep`: на каком шаге записи в источник оно вызывается.

| Шаг | Что получает правило |
|---|---|
| `RawProposedValue` (по умолчанию) | текст из элемента, до конвертера |
| `ConvertedProposedValue` | значение после преобразования |
| `UpdatedValue` | выражение привязки после записи в источник |
| `CommittedValue` | выражение привязки после фиксации |

`BindingGroup.ValidationRules` получают саму группу. Первая же не прошедшая проверка останавливает цепочку. `INotifyDataErrorInfo` и `IDataErrorInfo` читаются после записи; ошибок у свойства может быть несколько, а объекты ошибок — любого типа, не только строки.

## Справочник

| Средство | Что делает |
|---|---|
| `ValidatesOnExceptions` | setter exceptions become errors |
| `ValidatesOnDataErrors` | `IDataErrorInfo` |
| `ValidatesOnNotifyDataErrors` | `INotifyDataErrorInfo`, `True` by default |
| `NotifyOnValidationError` | raises the `Validation.Error` routed event |
| `Validation.HasError`, `Validation.Errors` | state of an element |
| `Validation.ErrorTemplate` | adorner look |
| `UpdateSourceExceptionFilter` | custom error object for an exception |

## Подвохи

1. Ошибка преобразования не попадает в `HasErrors` view model.
2. `INotifyDataErrorInfo` не запрещает запись значения.
3. Правило не срабатывает, пока значение не менял пользователь.
4. Свой шаблон окна без `AdornerDecorator` прячет рамки ошибок.
5. Изменение источника из кода не запускает правила без `ValidatesOnTargetUpdated`.
6. `Validation.Errors[0]` в триггере без ошибок порождает сообщения в выводе привязки, если обращаться напрямую вне `HasError`.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| правила привязки | значение не портит модель | не тестируются вместе с view model |
| `INotifyDataErrorInfo` | testable, async | the model holds invalid values |
| исключения | мало кода | поток управления через исключения |

## Чек-лист code review

- Сохранение блокируется и при ошибках преобразования.
- Сообщения понятны пользователю.
- `ErrorsChanged` вызывается в UI-потоке.
- Устаревшие асинхронные ответы отбрасываются.
- Есть серверная проверка.
- Правила view model покрыты тестами.

## Вопросы с собеседований

**1. Какие способы проверки есть в WPF?**

<details><summary>Ответ</summary>

`ValidationRule`, исключения, `IDataErrorInfo`, `INotifyDataErrorInfo`, `BindingGroup`.

</details>

**2. `IDataErrorInfo` и `INotifyDataErrorInfo`?**

<details><summary>Ответ</summary>

Второй асинхронный, с несколькими ошибками и событием.

</details>

**3. Дойдёт ли значение до модели при ошибке правила?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Что такое `ErrorTemplate`?**

<details><summary>Ответ</summary>

Шаблон украшения поверх элемента с ошибкой.

</details>

**5. Зачем `BindingGroup`?**

<details><summary>Ответ</summary>

Проверить несколько полей и записать вместе.

</details>

**6. Подвох: `HasErrors` равен `false`, а поле красное. Почему?**

<details><summary>Ответ</summary>

Ошибка преобразования или правила привязки, о которых view model не знает.

</details>

**7. Когда вызывается правило?**

<details><summary>Ответ</summary>

При записи в источник, по `UpdateSourceTrigger`.

</details>

**8. Как проверить два связанных поля во view model?**

<details><summary>Ответ</summary>

В обоих сеттерах пересчитать ошибки и вызвать `ErrorsChanged` для каждого.

</details>

**9. Что делает `ValidatesOnExceptions`?**

<details><summary>Ответ</summary>

Делает исключение сеттера ошибкой проверки.

</details>

**10. Подвох: почему при открытии формы нет ошибки у пустого поля?**

<details><summary>Ответ</summary>

Правило ещё не вызывалось; нужен `ValidatesOnTargetUpdated` или проверка во view model.

</details>

## Шпаргалка

```text
ValidationRule → keeps model clean
INotifyDataErrorInfo → HasErrors, GetErrors, ErrorsChanged
BindingGroup → BeginEdit / CommitEdit
```

## Связанные материалы

- [18 · Тестирование](../18-testing/expert.ru.md)

## Источники

- [ValidationStep](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.validationstep)
- [Binding.ValidatesOnNotifyDataErrors](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.binding.validatesonnotifydataerrors)
