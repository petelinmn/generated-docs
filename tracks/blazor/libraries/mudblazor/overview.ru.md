---
title: "MudBlazor: набор компонентов"
lang: ru
track: blazor
kind: library
doc: overview
slug: mudblazor
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor: набор компонентов

🌐 **Русский** · [English](overview.en.md)

## Коротко

MudBlazor — сторонняя библиотека компонентов в стиле Material Design: поля, кнопки, таблицы, диалоги, уведомления, темы. Компоненты написаны в основном на C#, своего JavaScript писать не нужно.

## Ключевые идеи

- Подключение: `AddMudServices()`, стиль, скрипт и провайдеры.
- Провайдеры должны быть интерактивными и присутствовать по одному.
- Формы — `MudForm` (или обычный `EditForm`).
- Таблицы — `MudDataGrid` и `MudTable`.
- Диалоги и snackbar вызываются из кода через сервисы.
- Оформление задаёт `MudTheme`.

## Минимальный пример

```razor
<MudTextField @bind-Value="name" Label="Name" />
<MudButton Variant="Variant.Filled" Color="Color.Primary" OnClick="Save">Save</MudButton>
```

`name` и `Save` — ваше поле и метод.

## Когда применять, а когда нет

- ✅ Админки и внутренние приложения, где нужен готовый согласованный вид.
- ✅ Команда без дизайнера и без желания писать CSS и JavaScript.
- ❌ Свой уникальный дизайн, далёкий от Material.
- ❌ Static SSR страницы без интерактивности: большинству компонентов она нужна.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, провайдеры, поля |
| [2. Продвинутая теория](advanced.ru.md) | формы, таблицы, диалоги |
| [3. Экспертная теория](expert.ru.md) | темы, режимы, тесты, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor mudblazor level 6` |

## Связанные материалы

- [QuickGrid](../quickgrid/overview.ru.md)
- [07 · Формы](../../modules/07-forms-and-validation/overview.ru.md)
- [08 · Режимы рендеринга](../../modules/08-render-modes/overview.ru.md)
