---
title: "Проверка ввода"
lang: ru
track: wpf
kind: module
doc: overview
slug: 12-validation
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проверка ввода в WPF — часть привязки: правила не пускают плохое значение в модель, а `INotifyDataErrorInfo` сообщает об ошибках view model.

## Ключевые идеи

- `ValidationRule` — проверка до записи.
- `INotifyDataErrorInfo` — ошибки view model.
- `Validation.HasError` — состояние элемента.
- `ErrorTemplate` — вид ошибки.
- `BindingGroup` — несколько полей вместе.
- Ошибки преобразования не видны view model.

## Минимальный пример

```xml
<TextBox Text="{Binding Quantity, ValidatesOnExceptions=True}" />
```

## Когда применять, а когда нет

- ✅ Любая форма ввода.
- ❌ Как единственная защита данных: сервер проверяет сам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ValidationRule, INotifyDataErrorInfo, показ ошибки |
| [2. Продвинутая теория](advanced.ru.md) | исключения, ErrorTemplate, BindingGroup |
| [3. Экспертная теория](expert.ru.md) | конвейер проверки, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 12-validation level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 12-validation level 6` |

## Связанные материалы

- Пререквизиты: [05 · Привязка данных](../05-data-binding/overview.ru.md)
- Дальше: [13 · Потоки и async](../13-threading-and-async/overview.ru.md)
