---
title: "Рисование GDI+: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Рисование GDI+: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

`Invalidate` добавляет прямоугольник в область обновления окна. Когда очередь не содержит других сообщений, Windows присылает `WM_PAINT`; несколько пометок объединяются в одну отрисовку. `OnPaintBackground` отвечает за фон и соответствует `WM_ERASEBKGND`.

```mermaid
sequenceDiagram
    participant C as code
    participant W as Windows
    participant Ctl as control
    C->>W: Invalidate (mark)
    W->>Ctl: WM_PAINT
    Ctl->>Ctl: OnPaintBackground
    Ctl->>Ctl: OnPaint
```

## Справочник

| Метод | Действие |
|---|---|
| `Invalidate()` | пометить область |
| `Update()` | выполнить ожидающую отрисовку сейчас |
| `Refresh()` | `Invalidate` + `Update` для элемента и дочерних |

| `ControlStyles` | |
|---|---|
| `OptimizedDoubleBuffer` | рисование через буфер |
| `AllPaintingInWmPaint` | без отдельной очистки фона |
| `UserPaint` | элемент рисует себя сам |
| `ResizeRedraw` | полная перерисовка при изменении размера |

## Подвохи

1. `Invalidate` не рисует сразу.
2. Нарисованное вне `OnPaint` пропадает.
3. Исключение в `OnPaint` может оставить на месте элемента красный крест.
4. `GetHbitmap` и `GetHicon` требуют ручного освобождения.
5. `DoubleBuffered` у формы не действует на дочерние элементы.
6. `DrawString` и `TextRenderer` дают разную ширину текста: измеряют тем же, чем рисуют.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| кэшировать картинку в `Bitmap` | дешёвая перерисовка сложной графики | память и инвалидация кэша |
| рисовать каждый раз | просто и всегда актуально | дорого при сложной картинке |

## Чек-лист code review

- Свои GDI+ объекты в `using` или освобождаются в `Dispose`.
- Общие `Brushes`/`Pens` не освобождаются.
- В `OnPaint` нет ввода-вывода и изменения свойств, вызывающих новую отрисовку.
- После изменения данных есть `Invalidate`.
- Дескрипторы из `GetHbitmap`/`GetHicon` освобождены.

## Вопросы с собеседований

**1. `Invalidate` против `Refresh`?**

<details><summary>Ответ</summary>

Первый помечает, второй перерисовывает немедленно.

</details>

**2. Почему рисуют в `OnPaint`?**

<details><summary>Ответ</summary>

Система вызывает его всякий раз, когда картинку надо восстановить.

</details>

**3. Что такое двойная буферизация?**

<details><summary>Ответ</summary>

Рисование в память и перенос готового кадра.

</details>

**4. Нужно ли освобождать `e.Graphics`?**

<details><summary>Ответ</summary>

Нет, им владеет вызывающий.

</details>

**5. Подвох: сто `Invalidate` подряд — сто отрисовок?**

<details><summary>Ответ</summary>

Нет, они объединяются.

</details>

**6. Что освобождает `DeleteObject`?**

<details><summary>Ответ</summary>

Системный объект GDI, например `HBITMAP`.

</details>

**7. Сколько объектов GDI доступно процессу?**

<details><summary>Ответ</summary>

По умолчанию 10 000.

</details>

**8. Как проверить рисование тестом?**

<details><summary>Ответ</summary>

`DrawToBitmap` + `GetPixel`.

</details>

**9. Подвох: `DoubleBuffered` включён у формы, а панель мерцает. Почему?**

<details><summary>Ответ</summary>

Настройка не распространяется на дочерние элементы.

</details>

**10. `Graphics.DrawString` или `TextRenderer.DrawText`?**

<details><summary>Ответ</summary>

Для вида как у стандартных элементов — `TextRenderer`; для преобразований и печати — `DrawString`.

</details>

## Шпаргалка

```text
protected override void OnPaint(PaintEventArgs e) { using var pen = new Pen(Color.Black); e.Graphics.DrawLine(pen, 0, 0, 10, 10); }
data changed -> Invalidate(); DoubleBuffered = true
```

## Связанные материалы

- [11 · Свои элементы управления](../11-custom-controls/expert.ru.md)

## Источники

- [Double buffered graphics](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/double-buffered-graphics)
- [ControlStyles](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.controlstyles)
