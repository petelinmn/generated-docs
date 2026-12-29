---
title: "DPI и темы оформления: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI и темы оформления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

Режим осведомлённости о DPI — свойство процесса и потока в Windows. Неосведомлённое приложение получает «виртуальные» 96 DPI и растягивается системой. WinForms при `AutoScaleMode.Dpi` сравнивает `AutoScaleDimensions` с текущим значением и умножает координаты и размеры элементов на коэффициент.

## Справочник

| `HighDpiMode` | Поведение |
|---|---|
| `DpiUnaware` | растягивается Windows |
| `SystemAware` | DPI основного монитора при старте (по умолчанию) |
| `PerMonitor` | получает уведомления об изменениях |
| `PerMonitorV2` | масштабирует ещё рамку окна и диалоги |
| `DpiUnawareGdiScaled` | не знает о DPI, но текст GDI чётче |

| `AutoScaleMode` | Масштабирует по |
|---|---|
| `Font` | размеру шрифта (по умолчанию в дизайнере) |
| `Dpi` | DPI экрана |
| `Inherit` | как родитель |
| `None` | не масштабирует |

## Подвохи

1. Элементы, добавленные после масштабирования, сами не пересчитываются, если размеры заданы для 96 DPI.
2. `AutoScaleDimensions` без `SuspendLayout`/`ResumeLayout` может примениться не ко всему.
3. Явные цвета не следуют теме.
4. `SetColorMode` после создания окна не перекрашивает его полностью.
5. В `SystemAware` на втором мониторе с другим масштабом окно размыто.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| масштаб по `Font` | следует за шрифтом | два фактора сразу, труднее предсказать |
| масштаб по `Dpi` | предсказуемо | не учитывает шрифт |
| тёмная тема | удобство пользователя | двойная проверка каждой формы |

## Чек-лист code review

- Нет жёстких цветов там, где нужен системный.
- Нет пиксельных констант в рисовании без пересчёта.
- Режим DPI задан в проекте, а не в манифесте вразнобой.
- Значки есть в нескольких размерах.

## Вопросы с собеседований

**1. Что означает 144 DPI?**

<details><summary>Ответ</summary>

Масштаб 150 %.

</details>

**2. Почему приложение выглядит размытым?**

<details><summary>Ответ</summary>

Не объявило поддержку DPI, и его растягивает Windows.

</details>

**3. `SystemAware` против `PerMonitorV2`?**

<details><summary>Ответ</summary>

Второй реагирует на смену монитора.

</details>

**4. Где задать режим DPI?**

<details><summary>Ответ</summary>

`ApplicationHighDpiMode` / `Application.SetHighDpiMode`.

</details>

**5. Что делает `AutoScaleDimensions`?**

<details><summary>Ответ</summary>

Указывает, под какой DPI или шрифт рассчитаны размеры.

</details>

**6. Как включить тёмную тему?**

<details><summary>Ответ</summary>

`Application.SetColorMode`.

</details>

**7. Подвох: тема тёмная, а панель белая. Почему?**

<details><summary>Ответ</summary>

Цвет задан явно.

</details>

**8. Зачем `LogicalToDeviceUnits`?**

<details><summary>Ответ</summary>

Перевести размер для 96 DPI в пиксели текущего экрана.

</details>

**9. Как узнать, включена ли тёмная тема?**

<details><summary>Ответ</summary>

`Application.IsDarkModeEnabled`.

</details>

**10. Что делать со значками при смене DPI?**

<details><summary>Ответ</summary>

Подобрать нужный размер и заново присвоить.

</details>

## Шпаргалка

```text
<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
AutoScaleMode = Dpi; AutoScaleDimensions = 96,96
Application.SetColorMode(SystemColorMode.System); SystemColors.Window
```

## Связанные материалы

- [03 · Компоновка](../03-layout/expert.ru.md)

## Источники

- [Automatic scaling](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/autoscale)
- [HighDpiMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.highdpimode)
