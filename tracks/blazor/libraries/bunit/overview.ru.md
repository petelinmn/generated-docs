---
title: "bUnit: библиотека для тестов компонентов"
lang: ru
track: blazor
kind: library
doc: overview
slug: bunit
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit: библиотека для тестов компонентов

🌐 **Русский** · [English](overview.en.md)

## Коротко

bUnit рендерит компоненты Blazor в тестовом процессе и даёт инструменты для поиска, событий, сравнения разметки и подмены окружения. Введение в тестирование есть в [модуле 14](../../modules/14-testing-bunit/overview.ru.md); здесь — сама библиотека подробнее.

## Ключевые идеи

- Работает с любым тестовым фреймворком.
- `BunitContext` — изолированный «мини-хост» с DI, рендерером и поддельным JavaScript.
- Разметка сравнивается по смыслу; различия можно точечно игнорировать.
- Тест можно писать в синтаксисе Razor.
- Окружение подменяется: авторизация, навигация, сохранённое состояние, режим рендеринга.

## Минимальный пример

```csharp
public sealed class GreetingTests : BunitContext
{
    [Fact]
    public void Greets() => Render<Greeting>(p => p.Add(c => c.Name, "Ann"))
        .MarkupMatches("<p>Hello, Ann</p>");
}
```

`Greeting` здесь — ваш компонент с параметром `Name`.

## Когда применять, а когда нет

- ✅ Поведение и разметка компонентов.
- ✅ Быстрая проверка веток, которые трудно воспроизвести в браузере.
- ❌ Стили, вёрстка, настоящий JavaScript.
- ❌ Логика, которую проще проверить обычным тестом класса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, каскады, шаблоны, тесты на Razor |
| [2. Продвинутая теория](advanced.ru.md) | HTTP, сохранённое состояние |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | тесты (`dotnet test`) и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor bunit level 6` |

## Связанные материалы

- [14 · Тестирование](../../modules/14-testing-bunit/overview.ru.md)
- [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)
