---
title: "Blazor: формы и валидация"
lang: ru
track: blazor
kind: module
doc: overview
slug: 07-forms-and-validation
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: формы и валидация

🌐 **Русский** · [English](overview.en.md)

## Коротко

`EditForm` связывает модель, поля ввода и проверку. `EditContext` хранит, что изменено и какие есть ошибки. Те же формы работают и без интерактивности — обычной отправкой HTML.

## Ключевые идеи

- `EditForm` + `InputText`, `InputNumber`, `InputSelect`, `InputCheckbox`, `InputDate`.
- `DataAnnotationsValidator` проверяет атрибуты модели; `ValidationSummary` и `ValidationMessage` показывают ошибки.
- `ValidationMessageStore` — свои ошибки: между полями или от сервера.
- Асинхронная валидация (`AsyncValidationAttribute`) поддерживается с .NET 11.
- Свой элемент ввода — наследник `InputBase<T>`.
- Статическая форма: `FormName` и `[SupplyParameterFromForm]`.

## Минимальный пример

```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <InputText @bind-Value="model.Name" />
    <ValidationMessage For="() => model.Name" />
    <button type="submit">Save</button>
</EditForm>
```

## Когда применять, а когда нет

- ✅ `EditForm` — для любого ввода с проверкой.
- ✅ Повторять проверки на сервере: клиентская проверка защищает только удобство.
- ❌ Привязывать форму прямо к сущности базы данных.
- ❌ Писать свой элемент ввода, когда хватает встроенных.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `EditForm`, встроенные поля, DataAnnotations |
| [2. Продвинутая теория](advanced.ru.md) | `EditContext`, свои ошибки, асинхронная проверка |
| [3. Экспертная теория](expert.ru.md) | `InputBase`, статические формы, справочник, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 07 level 6` |

## Связанные материалы

- Пререквизиты: [03 · Привязка данных и события](../03-data-binding-and-events/overview.ru.md)
- Дальше: [08 · Режимы отрисовки](../08-render-modes/overview.ru.md)
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md) — проверки на сервере
- [React: формы](../../../react/modules/05-forms/overview.ru.md)
- [MudBlazor](../../libraries/mudblazor/overview.ru.md)
