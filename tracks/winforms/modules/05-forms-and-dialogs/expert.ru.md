---
title: "Окна и диалоги: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна и диалоги: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

`ShowDialog` отключает окна потока средствами Windows и запускает вложенный цикл сообщений, который крутится, пока у формы не появится `DialogResult`. Поэтому во время диалога таймеры и перерисовка работают. Закрытие модальной формы скрывает её, а не уничтожает объект.

## Справочник

| Свойство или метод | Смысл |
|---|---|
| `Show(owner)` | немодально, с владельцем |
| `ShowDialog(owner)` | модально, возвращает `DialogResult` |
| `ShowAsync`, `ShowDialogAsync` | то же для `await` (.NET 10 — без пометки experimental) |
| `FormBorderStyle` | `Sizable` (по умолчанию), `FixedDialog`, `FixedSingle`, `None`, `FixedToolWindow`, `SizableToolWindow` |
| `StartPosition` | `WindowsDefaultLocation` (по умолчанию), `CenterScreen`, `CenterParent`, `Manual` |
| `OwnedForms`, `Owner` | связи владелец — дочернее окно |
| `TopMost` | поверх всех окон |

| `DialogResult` | `None`, `OK`, `Cancel`, `Abort`, `Retry`, `Ignore`, `Yes`, `No`, `TryAgain`, `Continue` |
|---|---|
| Диалоги | `OpenFileDialog`, `SaveFileDialog`, `FolderBrowserDialog`, `ColorDialog`, `FontDialog`, `PrintDialog`, `TaskDialog`, `MessageBox` |

## Подвохи

1. Модальная форма после закрытия не освобождается.
2. `Enabled` владельца не становится `False`.
3. Закрытая немодальная форма повторно не показывается.
4. `DialogResult` у `CancelButton` без обработчика всё равно закрывает диалог.
5. Диалог из фонового потока открывается без владельца и может оказаться под окном.
6. Файловые диалоги требуют потока STA.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `ShowDialog` | линейный код | вложенный цикл сообщений |
| `ShowDialogAsync` | плоский стек, сочетается с `async` | метод и вызывающий код становятся `async` |
| `MessageBox` | одна строка | стандартные кнопки |
| `TaskDialog` | свои кнопки и содержимое | больше кода |

## Чек-лист code review

- Модальные формы в `using`.
- Диалогу передан владелец.
- Проверяется `DialogResult`.
- Диалог не лезет в элементы других форм.
- Немодальные окна не плодятся.
- Подписки на долгоживущие объекты снимаются при закрытии.

## Вопросы с собеседований

**1. Чем `Show` отличается от `ShowDialog`?**

<details><summary>Ответ</summary>

Второй блокирует остальные окна и возвращается после закрытия.

</details>

**2. Нужно ли вызывать `Dispose` после `ShowDialog`?**

<details><summary>Ответ</summary>

Да.

</details>

**3. Как закрыть диалог кнопкой без обработчика?**

<details><summary>Ответ</summary>

Задать кнопке `DialogResult`.

</details>

**4. Как не дать закрыть диалог с неверными данными?**

<details><summary>Ответ</summary>

`e.Cancel = true` в `FormClosing`.

</details>

**5. Что даёт владелец?**

<details><summary>Ответ</summary>

Дочернее окно поверх, сворачивается и закрывается вместе с ним.

</details>

**6. Подвох: почему форма отзывчива, пока открыт `ShowDialog`?**

<details><summary>Ответ</summary>

Крутится вложенный цикл сообщений.

</details>

**7. Как вернуть данные из немодального окна?**

<details><summary>Ответ</summary>

Событием или общим объектом модели.

</details>

**8. Подвох: что вернёт диалог, закрытый крестиком?**

<details><summary>Ответ</summary>

`Cancel`.

</details>

**9. Зачем `TaskDialog`, если есть `MessageBox`?**

<details><summary>Ответ</summary>

Свои подписи кнопок, значки, флажок, расширяемый текст.

</details>

**10. Что такое `WFO1000`?**

<details><summary>Ответ</summary>

Ошибка анализатора: у свойства формы или элемента не настроена сериализация дизайнером.

</details>

## Шпаргалка

```text
using var d = new MyDialog { Value = x };
if (d.ShowDialog(this) == DialogResult.OK) x = d.Value;
modeless: if (w is null || w.IsDisposed) { w = new(); w.Show(this); } w.Activate();
```

## Связанные материалы

- [01 · Первое приложение](../01-first-app/expert.ru.md)

## Источники

- [Form.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showdialog)
- [Form.Owner](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.owner)
