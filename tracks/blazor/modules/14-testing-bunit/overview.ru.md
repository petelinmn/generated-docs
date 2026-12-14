---
title: "Blazor: тестирование"
lang: ru
track: blazor
kind: module
doc: overview
slug: 14-testing-bunit
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Компоненты Blazor проверяют двумя способами. bUnit рендерит компонент в памяти и позволяет нажимать кнопки и читать разметку за миллисекунды. Сквозной тест (end-to-end) запускает приложение целиком и управляет настоящим браузером.

## Ключевые идеи

- Тест bUnit: отрендерить, найти элемент, вызвать событие, проверить результат.
- Зависимости заменяют подделками через `Services`.
- Асинхронный результат ждут через `WaitForAssertion`, а не паузами.
- JavaScript, авторизацию и тяжёлые дочерние компоненты заменяют тестовыми двойниками.
- bUnit не запускает браузер: CSS и JavaScript проверяют сквозными тестами.

## Минимальный пример

```csharp
public sealed class CounterTests : BunitContext
{
    [Fact]
    public void Click_increments_the_value()
    {
        var cut = Render<Counter>();

        cut.Find("button").Click();

        cut.Find("#count").MarkupMatches("<p id=\"count\">Count: 1</p>");
    }
}
```

## Когда применять, а когда нет

- ✅ bUnit для состояний, событий и ветвлений разметки.
- ✅ Немного сквозных тестов для главных сценариев.
- ❌ Проверять всю разметку целиком там, где важен один текст.
- ❌ Тестировать через компонент бизнес-логику, которую можно вынести в класс.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | первый тест bUnit |
| [2. Продвинутая теория](advanced.ru.md) | сервисы, асинхронность, двойники |
| [3. Экспертная теория](expert.ru.md) | подвохи bUnit, сквозные тесты |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | тесты, запускаются `dotnet test`, и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 14 level 6` |

## Связанные материалы

- Пререквизиты: [09 · DI и состояние](../09-dependency-injection-and-state/overview.ru.md), [11 · JavaScript interop](../11-js-interop/overview.ru.md)
- Дальше: [15 · Производительность рендеринга](../15-rendering-performance/overview.ru.md)
- [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md), [C#: интеграционное тестирование](../../../csharp/modules/17-testing-integration/overview.ru.md)
- [bUnit](../../libraries/bunit/overview.ru.md)
