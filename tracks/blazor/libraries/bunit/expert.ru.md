---
title: "bUnit — экспертная теория"
lang: ru
track: blazor
kind: library
doc: expert
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

bUnit реализует собственный рендерер Blazor. Результат каждого рендера превращается в HTML и разбирается в дерево DOM, по которому работают CSS-селекторы и семантическое сравнение. Обновления происходят в диспетчере рендерера, поэтому асинхронные результаты ждут методами `WaitFor…`.

## Семантическое сравнение

`MarkupMatches` не считает значимыми пробелы и порядок атрибутов и классов. Сравнением управляют атрибуты в ожидаемой разметке:

| Приём | Действие |
|---|---|
| `id:ignore` | не сравнивать значение атрибута |
| `diff:ignore` | пропустить элемент целиком |
| `diff:ignoreChildren` | не сравнивать содержимое |
| `diff:ignoreAttributes` | не сравнивать атрибуты элемента |

## Справочник

| Средство | Назначение |
|---|---|
| `Render<T>`, `Render(RenderFragment)` | отрисовать компонент или разметку |
| `AddCascadingValue`, `AddChildContent`, `AddUnmatched` | параметры |
| `WaitForAssertion`, `WaitForElement(s)`, `WaitForState` | ожидание |
| `JSInterop` | подделка JavaScript и список вызовов |
| `AddAuthorization()` | пользователь и права |
| `AddBunitPersistentComponentState()` | сохранённое состояние |
| `SetRendererInfo` | режим рендеринга |
| `ComponentFactories` | подмена дочерних компонентов |
| `DisposeComponentsAsync` | удаление компонентов |

## Подвохи

### Подвох: `Instance` после удаления

Обращение к `cut.Instance` после `DisposeComponentsAsync` бросает `ComponentDisposedException`; сохраните ссылку заранее.

### Подвох: сервисы после первого рендера

Контейнер фиксируется при первом обращении к нему; поздняя регистрация — исключение.

### Подвох: ключ у `[PersistentState]`

Атрибут вычисляет ключ сам, поэтому из теста удобнее проверять компоненты, использующие `PersistentComponentState` с явным ключом.

### Подвох: миграция с первой версии

В bUnit 2 переименованы базовые классы и методы (`TestContext` → `BunitContext`, `RenderComponent` → `Render`): старые примеры из сети не компилируются.

## Компромиссы и альтернативы

- **bUnit или Playwright** — скорость против настоящего браузера; обычно нужны оба.
- **Тесты в `.cs` или `.razor`** — первые привычнее инструментам, вторые читаются как разметка.
- **Подделка `HttpClient` или сервиса.** Подменять сервис проще и устойчивее; обработчик нужен, когда проверяется сам HTTP.

## Вопросы с собеседований

**1. Что такое `BunitContext`?**

<details><summary>Ответ</summary>

Изолированное окружение теста: DI, рендерер, JavaScript.

</details>

**2. Как передать каскадное значение?**

<details><summary>Ответ</summary>

`p.AddCascadingValue(value)` или `CascadingValue` в тесте на Razor.

</details>

**3. Что значит семантическое сравнение?**

<details><summary>Ответ</summary>

Игнорируются несущественные различия разметки.

</details>

**4. Как пропустить случайный `id`?**

<details><summary>Ответ</summary>

`id:ignore` в ожидаемой разметке.

</details>

**5. Как подменить HTTP?**

<details><summary>Ответ</summary>

Свой `HttpMessageHandler` или подмена сервиса над ним.

</details>

**6. Как проверить вызов JavaScript?**

<details><summary>Ответ</summary>

Через `JSInterop.Invocations` или `VerifyInvoke`.

</details>

**7. Как проверить `Dispose`?**

<details><summary>Ответ</summary>

Сохранить экземпляр, вызвать `DisposeComponentsAsync`, проверить эффект.

</details>

**8. Нужен ли отдельный контекст на тест?**

<details><summary>Ответ</summary>

Да, чтобы тесты не влияли друг на друга.

</details>

**9. Что не проверит bUnit?**

<details><summary>Ответ</summary>

Стили, макет и настоящий JavaScript.

</details>

**10. Почему пример из интернета с `RenderComponent` не компилируется?**

<details><summary>Ответ</summary>

Он написан для bUnit 1.

</details>

## Связанные материалы

- [14 · Тестирование](../../modules/14-testing-bunit/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [Semantic HTML comparison](https://bunit.dev/docs/verification/semantic-html-comparison.html)
- [Migrations](https://bunit.dev/docs/migrations/)
