---
title: "Blazor: тестирование — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: тестирование — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

bUnit содержит свой рендерер: он строит то же дерево компонентов и те же пакеты изменений, что и Blazor, но вместо DOM получает разметку в виде дерева AngleSharp. Событие `Click()` — это прямой вызов обработчика через рендерер. Отсюда и границы: нет браузера, CSS, макета, JavaScript и сети.

## Сквозной тест

Для проверки того, чего bUnit не видит, приложение запускают на настоящем порту и управляют браузером через Playwright. В .NET 10 и новее `WebApplicationFactory` умеет поднимать Kestrel:

```csharp
public sealed class CounterE2ETests
{
    [Fact]
    public async Task Counter_reacts_in_a_real_browser()
    {
        using var factory = new WebApplicationFactory<Program>();
        factory.UseKestrel(0);
        factory.StartServer();

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(new Uri(factory.ClientOptions.BaseAddress, "counter").ToString());
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.ClickAsync("#count");

        await Assertions.Expect(page.Locator("#count")).ToHaveTextAsync("1");
    }
}
```

`Program` — точка входа тестируемого приложения; нужны пакеты `Microsoft.AspNetCore.Mvc.Testing` и `Microsoft.Playwright`, а на странице `/counter` — кнопка `#count` со счётчиком. `Channel = "msedge"` использует установленный Edge; без него браузеры скачивают скриптом `playwright.ps1 install`. Ожидание загрузки перед кликом нужно потому, что после prerendering кнопка видна раньше, чем заработает.

| | bUnit | Playwright |
|---|---|---|
| Скорость | миллисекунды | секунды |
| CSS, JavaScript, фокус | нет | да |
| Режимы рендеринга | имитируются | настоящие |
| Подмена зависимостей | полная | на стороне сервера |

## Справочник

| Средство | Назначение |
|---|---|
| `BunitContext` | контекст теста |
| `Render<T>`, `cut.Render(…)` | отрисовка и новые параметры |
| `Find`, `FindAll`, `FindComponent<T>` | поиск |
| `Click`, `Change`, `Input`, `Submit`, `KeyDown` | события |
| `MarkupMatches` | семантическое сравнение разметки |
| `WaitForAssertion`, `WaitForElement`, `WaitForState` | ожидание |
| `Services` | DI |
| `JSInterop.Setup`, `SetupVoid`, `SetupModule`, `Mode` | поддельный JavaScript |
| `AddAuthorization()` | поддельный пользователь |
| `ComponentFactories.AddStub<T>()` | заглушка компонента |
| `BunitNavigationManager` | проверка навигации |
| `SetRendererInfo(…)` | режим рендеринга для `RendererInfo` |

## Подвохи

### Подвох: отключённая кнопка нажимается

```razor
<button disabled @onclick="() => count++">+</button>
```

`cut.Find("button").Click()` вызовет обработчик, и `count` станет 1: браузера, который запретил бы клик, нет. Проверяйте сам атрибут `disabled`.

### Подвох: результаты `FindAll` не обновляются

Элемент из `Find` после рендера показывает новое содержимое. Элементы из `FindAll` остаются снимком: после клика вызовите `FindAll` снова.

### Подвох: `RendererInfo` не задан

Компонент, читающий `RendererInfo`, падает с `MissingRendererInfoException`, пока тест не вызовет `SetRendererInfo(new RendererInfo("Server", isInteractive: true))`.

### Подвох: `AuthorizeView` без `AddAuthorization`

Без него тест падает из-за незарегистрированного `IAuthorizationPolicyProvider`, а не показывает разметку для гостя.

### Подвох: событие без обработчика

`Click()` по элементу без `@onclick` бросает `MissingEventHandlerException`.

## Компромиссы и альтернативы

- **Много bUnit, мало сквозных.** Сквозные тесты медленнее и чаще ломаются из-за окружения.
- **Заглушка или настоящий дочерний компонент.** Заглушка изолирует, но перестаёт проверять связку.
- **Снимки разметки.** Быстро пишутся, но падают от любой правки и быстро утверждаются не глядя.

## Вопросы с собеседований

**1. Чем bUnit отличается от Playwright?**

<details><summary>Ответ</summary>

bUnit рендерит компонент в памяти без браузера, Playwright управляет настоящим браузером.

</details>

**2. Как передать сервис компоненту?**

<details><summary>Ответ</summary>

Зарегистрировать в `Services` до первого `Render`.

</details>

**3. Как проверить состояние загрузки?**

<details><summary>Ответ</summary>

Подделкой с `TaskCompletionSource`, которую тест завершает позже.

</details>

**4. Зачем `WaitForAssertion`?**

<details><summary>Ответ</summary>

Асинхронный рендер происходит позже клика; метод повторяет проверку после рендеров.

</details>

**5. Что такое режим `Strict` у JSInterop?**

<details><summary>Ответ</summary>

Незапланированный вызов JavaScript — ошибка.

</details>

**6. Как проверить навигацию?**

<details><summary>Ответ</summary>

Прочитать `Uri` у `BunitNavigationManager`.

</details>

**7. Как изолировать тяжёлый дочерний компонент?**

<details><summary>Ответ</summary>

`ComponentFactories.AddStub<T>()`.

</details>

**8. Поймает ли bUnit ошибку в CSS?**

<details><summary>Ответ</summary>

Нет: стили не применяются.

</details>

**9. Как тестировать debounce без ожидания?**

<details><summary>Ответ</summary>

Внедрить `TimeProvider` и подменить `FakeTimeProvider`.

</details>

**10. Почему сквозной тест иногда кликает «в пустоту»?**

<details><summary>Ответ</summary>

Кнопка уже отрисована prerendering-ом, а интерактивность ещё не подключилась.

</details>

## Связанные материалы

- Дальше: [15 · Производительность рендеринга](../15-rendering-performance/expert.ru.md)
- [Интеграционное тестирование в C#](../../../csharp/modules/17-testing-integration/expert.ru.md)

## Источники

- [Test Razor components](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-11.0)
- [Integration tests in ASP.NET Core](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-11.0)
- [Playwright for .NET](https://playwright.dev/dotnet/docs/intro)
