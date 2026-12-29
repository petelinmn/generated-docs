---
title: "Производительность: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Где тратится время

```mermaid
flowchart LR
    D["data change"] --> B["binding"] --> L["measure / arrange"] --> R["OnRender"] --> C["composition"] 
```

Чем правее начинается изменение, тем дешевле кадр: трансформация меняет только композицию, новый размер проходит весь путь для элемента и часто для предков.

## Справочник

| Приём | Что даёт |
|---|---|
| `VirtualizingPanel.VirtualizationMode="Recycling"` | fewer containers |
| `VirtualizingPanel.ScrollUnit="Pixel"` | smooth scroll, more work |
| `ScrollViewer.IsDeferredScrollingEnabled` | redraw after the thumb is released |
| `Freeze()` / `po:Freeze="True"` | shareable, cheaper resources |
| `Binding.Delay` | fewer source updates while typing |
| `Binding.IsAsync` | slow getters off the UI thread |
| `BitmapCache` | cache a complex static visual |
| `BitmapImage.DecodePixelWidth` | less memory for images |
| `RenderOptions.BitmapScalingMode="LowQuality"` | faster scaling |

## Уровни рендера

Уровень 0 — программный рендер (например, по удалённому рабочему столу без ускорения), 1 — частичное ускорение, 2 — полное. При низком уровне отключают эффекты и анимации.

## Подвохи

1. Лямбду в `+=` нечем отписать: сохраните делегат.
2. Привязка к объекту без уведомлений удерживает его.
3. `AddValueChanged` удерживает объект.
4. Коллекция без `INotifyCollectionChanged`, привязанная к списку, тоже даёт удержание.
5. `BitmapCache` на часто меняющемся содержимом замедляет.
6. Отладочный режим и включённый отладчик искажают замеры.

## Компромиссы

| Приём | Выигрыш | Цена |
|---|---|---|
| recycling | allocations | row state must live in data |
| deferred scrolling | smoothness | content lags the thumb |
| `BitmapCache` | redraw time | video memory |
| `IsAsync` binding | free UI | values appear later |

## Чек-лист code review

- Каждой подписке есть отписка.
- Таймеры останавливаются.
- Источники привязок реализуют уведомления.
- Нет долгих геттеров в привязках.
- Списки виртуализированы, шаблоны строк лёгкие.
- Заявленное ускорение подтверждено замером.

## Вопросы с собеседований

**1. Откуда утечки в WPF?**

<details><summary>Ответ</summary>

События, статические ссылки, таймеры, дескрипторы, привязки без уведомлений.

</details>

**2. Что такое слабое событие?**

<details><summary>Ответ</summary>

Подписка, не удерживающая подписчика.

</details>

**3. Зачем `Freeze`?**

<details><summary>Ответ</summary>

Дешевле и доступно из любого потока.

</details>

**4. Что такое виртуализация?**

<details><summary>Ответ</summary>

Элементы только для видимых строк.

</details>

**5. `Hidden` или `Collapsed`?**

<details><summary>Ответ</summary>

`Collapsed` не занимает места и не участвует в компоновке.

</details>

**6. Как найти утечку?**

<details><summary>Ответ</summary>

Повторить сценарий, сравнить дампы, найти путь удержания.

</details>

**7. Что такое render tier?**

<details><summary>Ответ</summary>

Уровень аппаратного ускорения.

</details>

**8. Подвох: привязка к POCO и память.**

<details><summary>Ответ</summary>

Объект удерживается из-за `PropertyDescriptor`.

</details>

**9. Как проверить утечку тестом?**

<details><summary>Ответ</summary>

`WeakReference`, сборка мусора, `IsAlive`.

</details>

**10. Подвох: поможет ли `GC.Collect`?**

<details><summary>Ответ</summary>

Нет: достижимый объект не собирается.

</details>

## Шпаргалка

```text
unsubscribe · WeakEventManager · RemoveValueChanged · INotifyPropertyChanged
Freeze · virtualize · transforms · measure first
```

## Связанные материалы

- [18 · Тестирование](../18-testing/expert.ru.md)

## Источники

- [WeakEventManager](https://learn.microsoft.com/en-us/dotnet/api/system.windows.weakeventmanager)
- [Optimizing layout and design](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-layout-and-design)
