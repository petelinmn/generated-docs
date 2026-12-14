---
title: "MudBlazor — экспертная теория"
lang: ru
track: blazor
kind: library
doc: expert
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Всплывающие элементы (списки, подсказки, меню) рисует не сам компонент, а `MudPopoverProvider` в корне: так они не обрезаются родительским контейнером. Диалоги и snackbar так же выводятся своими провайдерами, а сервисы передают им, что показать.

## Тема

`MudTheme` задаёт палитры для светлого и тёмного режима, типографику и размеры. Цвет верхней панели — отдельная настройка `AppbarBackground`: смена только `Primary` панель не перекрашивает.

## Тестирование

В bUnit зарегистрируйте сервисы, переведите JavaScript в нестрогий режим и отрисуйте провайдер:

```csharp
JSInterop.Mode = JSRuntimeMode.Loose;
Services.AddMudServices();
var popover = Render<MudPopoverProvider>();
```

## Справочник

| Группа | Компоненты и сервисы |
|---|---|
| Поля | `MudTextField`, `MudNumericField`, `MudSelect`, `MudAutocomplete`, `MudDatePicker`, `MudCheckBox`, `MudSwitch` |
| Формы | `MudForm`, `For`, `Validation` |
| Данные | `MudDataGrid`, `MudTable`, `MudList`, `MudTreeView` |
| Разметка | `MudLayout`, `MudAppBar`, `MudDrawer`, `MudGrid`, `MudStack` |
| Обратная связь | `IDialogService`, `ISnackbar`, `MudAlert`, `MudProgressCircular` |
| Провайдеры | `MudThemeProvider`, `MudPopoverProvider`, `MudDialogProvider`, `MudSnackbarProvider` |

## Подвохи

### Подвох: два `MudPopoverProvider`

Второй провайдер приводит к исключению `There is already a subscriber to the content with the given section ID`. Держите один в layout.

### Подвох: у `MudNumericField` есть свои кнопки

Стрелки счётчика — тоже кнопки с классом `mud-button-root`. Тест, берущий «первую кнопку», нажмёт не ту.

### Подвох: статическая страница

Разметка отрисуется, но выпадающие списки, диалоги и привязка не работают без интерактивности.

### Подвох: тип у обобщённых компонентов

`MudCheckBox`, `MudList` и другие обобщены; когда тип нельзя вывести, укажите `T="bool"` или `T="string"`.

## Компромиссы и альтернативы

- **MudBlazor или QuickGrid и свой CSS.** Библиотека быстрее даёт вид, но добавляет зависимость и вес.
- **Другие библиотеки** — Radzen, Fluent UI Blazor, коммерческие наборы.
- **CSS-фреймворк без компонентов** гибче, но поведение придётся писать самим.

## Вопросы с собеседований

**1. Что нужно подключить для MudBlazor?**

<details><summary>Ответ</summary>

Сервисы, CSS, скрипт и провайдеры.

</details>

**2. Почему диалог не открывается?**

<details><summary>Ответ</summary>

Нет `MudDialogProvider` или он не интерактивен.

</details>

**3. Как диалог возвращает результат?**

<details><summary>Ответ</summary>

`Dialog.Close(DialogResult.Ok(…))`, вызывающий ждёт `dialog.Result`.

</details>

**4. Зачем `For` у поля?**

<details><summary>Ответ</summary>

Чтобы найти свойство модели и его атрибуты проверки.

</details>

**5. Что делает `Immediate`?**

<details><summary>Ответ</summary>

Обновляет значение при каждом вводе.

</details>

**6. Как грузить таблицу с сервера?**

<details><summary>Ответ</summary>

Через `ServerData`.

</details>

**7. Почему провайдер всплывающих элементов один?**

<details><summary>Ответ</summary>

Он заполняет общую секцию; второй подписчик запрещён.

</details>

**8. Как изменить основной цвет?**

<details><summary>Ответ</summary>

Палитрой `MudTheme`, переданной в `MudThemeProvider`.

</details>

**9. Что нужно тесту bUnit?**

<details><summary>Ответ</summary>

`AddMudServices`, нестрогий JSInterop и провайдер.

</details>

**10. В чём риск сторонней библиотеки?**

<details><summary>Ответ</summary>

Несовместимые изменения между крупными версиями и зависимость от сопровождения.

</details>

## Связанные материалы

- [Тестирование с bUnit](../../modules/14-testing-bunit/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [MudBlazor: theming](https://mudblazor.com/customization/overview)
- [MudBlazor на GitHub](https://github.com/MudBlazor/MudBlazor)
