---
title: "Элементы и события: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и события: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как хранятся события

`Control` не заводит поле на каждое событие: подписчики лежат в общем списке `Events` (`EventHandlerList`), унаследованном от `Component`. Так сотня неиспользуемых событий не занимает память. Событие поднимает виртуальный метод `OnXxx`: в наследнике переопределяют его, а не подписываются на себя.

```mermaid
flowchart LR
    W["WndProc"] --> O["OnClick"] --> L["Events list"] --> H1["handler 1"] --> H2["handler 2"]
```

Подписчики вызываются по порядку подписки, синхронно, в потоке интерфейса. Исключение в одном прерывает остальных.

## Справочник

| Последовательность | События |
|---|---|
| фокус | `Enter` → `GotFocus` → `Leave` → `Validating` → `Validated` → `LostFocus` |
| щелчок мышью | `MouseDown` → `Click` → `MouseClick` → `MouseUp` |
| клавиша | `KeyDown` → `KeyPress` → `KeyUp` |

| Приём | Когда |
|---|---|
| `PerformClick()` | выполнить логику щелчка у видимой включённой кнопки |
| `Tag` | прикрепить данные к элементу |
| `Controls.Find(name, true)` | найти элемент по `Name` |
| `ProcessCmdKey` | перехватить сочетания клавиш в форме |
| `[DefaultEvent]` | какой обработчик создаёт двойной щелчок в дизайнере |

## Подвохи

1. `PerformClick` у невидимой или отключённой кнопки ничего не делает.
2. Изменение значения из кода тоже поднимает событие: в двусторонней синхронизации нужен флаг, иначе цикл.
3. Дважды подписанный обработчик выполняется дважды.
4. Подписка на событие долгоживущего объекта удерживает форму в памяти.
5. `Enter` и `AcceptButton`: многострочное поле с `AcceptsReturn` забирает клавишу себе.
6. Удалённый из `Controls` элемент не освобождается.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| лямбда | коротко, рядом с элементом | трудно отписать, захватывает переменные |
| метод | имеет имя, переиспользуется | приходится прыгать по файлу |
| дизайнер | быстро, наглядно | конфликты слияния в `Designer.cs` |

## Чек-лист code review

- Обработчики тонкие, логика вынесена.
- Нет двойных подписок.
- Подписки на долгоживущие объекты снимаются.
- Динамические элементы освобождаются.
- В `Designer.cs` нет ручной логики.
- У элементов осмысленные имена.

## Вопросы с собеседований

**1. Что такое `sender`?**

<details><summary>Ответ</summary>

Объект, поднявший событие.

</details>

**2. Где дизайнер хранит расположение элементов?**

<details><summary>Ответ</summary>

В коде `InitializeComponent` и файлах ресурсов.

</details>

**3. Подписаться или переопределить `OnClick`?**

<details><summary>Ответ</summary>

Внутри наследника — переопределить.

</details>

**4. Порядок клавиатурных событий?**

<details><summary>Ответ</summary>

`KeyDown`, `KeyPress`, `KeyUp`.

</details>

**5. Что делает `KeyPreview`?**

<details><summary>Ответ</summary>

Отдаёт клавиши форме раньше элемента.

</details>

**6. Подвох: сработает ли `TextChanged` при присваивании из кода?**

<details><summary>Ответ</summary>

Да, если текст изменился.

</details>

**7. Кто освобождает элементы формы?**

<details><summary>Ответ</summary>

Форма — те, что в `Controls`.

</details>

**8. Подвох: лямбды в цикле `for` печатают одно число. Почему?**

<details><summary>Ответ</summary>

Захвачена одна переменная цикла.

</details>

**9. Как отписать лямбду?**

<details><summary>Ответ</summary>

Сохранить делегат и использовать `-=`.

</details>

**10. Что такое `EventHandlerList`?**

<details><summary>Ответ</summary>

Общий список подписчиков компонента.

</details>

## Шпаргалка

```text
control.Event += Handler(object? sender, EventArgs e)
for custom: public event EventHandler<TArgs>? Name; Name?.Invoke(this, args)
```

## Связанные материалы

- [C#: делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)

## Источники

- [Order of events in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/order-of-events-in-windows-forms)
- [Component.Events](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.component.events)
