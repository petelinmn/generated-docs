---
title: "Контроллеры и MVC"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 05-controllers-and-mvc
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Контроллеры и MVC

🌐 **Русский** · [English](overview.en.md)

## Коротко

Контроллер — это класс, методы которого (действия) обрабатывают запросы. MVC добавляет к этому привязку и валидацию моделей, фильтры и представления Razor. Этот подход старше Minimal API, его много в существующих приложениях.

## Ключевые идеи

- `AddControllers` + `MapControllers` — для API, `AddControllersWithViews` — с HTML.
- `[ApiController]` включает удобства для API: автоматический `400`, вывод источников.
- Действие возвращает `ActionResult<T>`.
- Фильтры оборачивают действие на разных этапах.
- Контроллер создаётся заново на каждый запрос.

## Минимальный пример

```csharp
[ApiController]
[Route("todos")]
public class TodosController : ControllerBase
{
    [HttpGet("{id:int}")]
    public ActionResult<string> Get(int id) => id == 1 ? "learn" : NotFound();
}
```

## Когда применять, а когда нет

- ✅ Приложения с представлениями, большие API с общими фильтрами и соглашениями, поддержка существующего кода.
- ❌ Небольшой новый API или Native AOT: MVC не поддерживает AOT, бери [Minimal API](../04-minimal-apis/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | контроллеры, действия, атрибуты маршрутов |
| [2. Продвинутая теория](advanced.ru.md) | ApiController, фильтры, представления |
| [3. Экспертная теория](expert.ru.md) | конвейер фильтров, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 05-controllers-and-mvc level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 05-controllers-and-mvc level 6` |

## Связанные материалы

- Пререквизиты: [03 · Маршрутизация](../03-routing/overview.ru.md), [04 · Minimal API](../04-minimal-apis/overview.ru.md)
- Паттерны: [проектирование ПО](../../../software-design/overview.ru.md)
- Следующий шаг: [06 · Привязка и валидация](../06-binding-and-validation/overview.ru.md)
