---
title: "Производительность и ресурсы: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность и ресурсы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как искать

Растёт память — снимают дампы до и после сценария и сравнивают: `dotnet-gcdump`, профилировщик памяти Visual Studio. Для каждой лишней формы смотрят путь от корня (`gcroot` в `dotnet-dump`). Растут объекты USER или GDI — это неосвобождённые элементы и ресурсы.

```mermaid
flowchart TD
    A["slow or growing"] --> B{"what grows?"}
    B -->|managed memory| C["gcdump, gcroot: who holds it"]
    B -->|USER or GDI| D["Dispose of controls and resources"]
    B -->|nothing| E["CPU profiler: UI thread"]
```

## Справочник

| Что держит форму | Пример |
|---|---|
| статическое событие | `SystemEvents.UserPreferenceChanged` |
| работающий таймер | `System.Threading.Timer` с замыканием на форму |
| незавершённая задача | продолжение после `await` ссылается на форму |
| кэш или синглтон | список открытых карточек |
| немодальная форма не закрыта | `Hide()` вместо `Close()` |

## Подвохи

1. Освобождённая форма может оставаться в памяти из-за подписки.
2. `Controls.Remove` и `Clear` не уничтожают окна.
3. Освобождение элементов внутри `foreach` по `Controls` пропускает часть.
4. Модальная форма после `ShowDialog` не освобождена.
5. `ToolTip`, `ContextMenuStrip`, `Timer`, созданные без контейнера, сами не освободятся.
6. Рост числа объектов до 10 000 приводит к исключению «Error creating window handle».

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| переиспользовать форму (`Hide`) | быстрое открытие | держит память и старое состояние |
| создавать заново | чистое состояние | дороже открытие |

## Чек-лист code review

- Подписки на долгоживущие объекты сняты.
- Убираемые элементы освобождаются.
- Модальные формы в `using`.
- Массовые изменения под `SuspendLayout`/`BeginUpdate`.
- Нет долгой работы в конструкторе и `Load`.

## Вопросы с собеседований

**1. Как в .NET возникает утечка памяти?**

<details><summary>Ответ</summary>

Ссылка из живого объекта на ненужный.

</details>

**2. Спасает ли `Dispose` от утечки через событие?**

<details><summary>Ответ</summary>

Нет.

</details>

**3. Что такое объекты USER?**

<details><summary>Ответ</summary>

Окна, меню, курсоры и другие объекты подсистемы окон.

</details>

**4. Зачем `SuspendLayout`?**

<details><summary>Ответ</summary>

Не пересчитывать компоновку после каждого добавления.

</details>

**5. Подвох: `Controls.Clear()` освобождает элементы?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Как найти, кто держит форму?**

<details><summary>Ответ</summary>

Дамп памяти и путь от корня.

</details>

**7. Чем опасен `SystemEvents`?**

<details><summary>Ответ</summary>

События статические; подписчик живёт до отписки.

</details>

**8. Подвох: освобождали элементы в `foreach`, а половина осталась. Почему?**

<details><summary>Ответ</summary>

`Dispose` убирает элемент из коллекции во время обхода.

</details>

**9. Нужен ли `GC.Collect`?**

<details><summary>Ответ</summary>

Нет, он не освободит то, на что есть ссылки.

</details>

**10. С чего начинать оптимизацию?**

<details><summary>Ответ</summary>

С измерения профилировщиком.

</details>

## Шпаргалка

```text
event of a long-lived object: += in ctor, -= in FormClosed
remove a control: control.Dispose()
bulk: SuspendLayout/ResumeLayout, BeginUpdate/EndUpdate
```

## Связанные материалы

- [05 · Окна и диалоги](../05-forms-and-dialogs/expert.ru.md)

## Источники

- [dotnet-gcdump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-gcdump)
- [Debug a memory leak](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-memory-leak)
