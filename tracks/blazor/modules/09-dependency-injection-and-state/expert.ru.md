---
title: "Blazor: DI и состояние — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI и состояние — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Keyed-сервисы

Несколько реализаций одного интерфейса различают ключом:

```csharp
builder.Services.AddKeyedScoped<IGreeter, CasualGreeter>("casual");
```

**Код:** [`Greeters.cs`](code/Examples/Greeters.cs), [`Ex05_Keyed.razor`](code/Examples/Ex05_Keyed.razor)

```csharp
namespace Examples;

public interface IGreeter
{
    string Greet(string name);
}

public sealed class FormalGreeter : IGreeter
{
    public string Greet(string name) => $"Good day, {name}";
}

public sealed class CasualGreeter : IGreeter
{
    public string Greet(string name) => $"Hi, {name}";
}
```

```razor
<p>@Greeter.Greet("Ann")</p>

@code {
    [Inject(Key = "casual")] private IGreeter Greeter { get; set; } = default!;
}
```

## Где хранить состояние

| Место | Переживает перерисовку | F5 | Другую вкладку | Примечание |
|---|---|---|---|---|
| поле компонента | да | нет | нет | уходит вместе с компонентом |
| scoped-сервис | да | нет | нет | на circuit |
| адрес страницы | да | да | по ссылке | только несекретное |
| `ProtectedLocalStorage`, `ProtectedSessionStorage` | да | да | local — да | Interactive Server, через JS |
| `localStorage` через interop | да | да | да | пользователь видит и меняет |
| сессия, TempData (static SSR, .NET 11) | да | да | да | `[SupplyParameterFromSession]`, `ITempData` |
| база данных | да | да | да | надёжно |

Хранилища браузера недоступны при пререндеринге: обращайтесь к ним из `OnAfterRenderAsync`.

## Подвохи

### Подвох: singleton и статика — общие для всех

Статическое поле или singleton на сервере видят все пользователи. Утечка данных между пользователями — самая дорогая ошибка Blazor Server.

### Подвох: scope circuit-а не равен запросу

`HttpContext`, который был при открытии страницы, позже недоступен. Нужные сведения (пользователь, культура) берите из сервисов Blazor, а не из `IHttpContextAccessor`.

### Подвох: transient с `IDisposable`

Такие экземпляры удерживаются scope до его конца: в долгоживущем circuit это накопление.

### Подвох: событие из другого пользователя

Если singleton уведомляет компоненты разных circuit-ов, обработчик вызывается в чужом потоке — нужен `InvokeAsync`, как в `Ex01_CartBadge`.

## Компромиссы и альтернативы

- **Контейнер с событием или каскадное значение.** Контейнер явнее и не зависит от дерева.
- **Flux-библиотеки (например, Fluxor).** Полезны при сложных переходах состояния, для малых приложений избыточны.

## Вопросы с собеседований

**1. Сколько живёт scoped-сервис в Blazor Server?**

<details><summary>Ответ</summary>

Всё время circuit-а.

</details>

**2. Чем опасен singleton с данными пользователя?**

<details><summary>Ответ</summary>

Они видны всем.

</details>

**3. Как перерисовать компонент при изменении сервиса?**

<details><summary>Ответ</summary>

Подписаться на событие и вызвать `InvokeAsync(StateHasChanged)`.

</details>

**4. Зачем `[PersistentState]`?**

<details><summary>Ответ</summary>

Чтобы не загружать данные повторно после пререндеринга.

</details>

**5. Что делает `OwningComponentBase`?**

<details><summary>Ответ</summary>

Создаёт scope на время жизни компонента.

</details>

**6. Почему не scoped `DbContext`?**

<details><summary>Ответ</summary>

Он живёт слишком долго и не потокобезопасен.

</details>

**7. Как пережить перезагрузку страницы?**

<details><summary>Ответ</summary>

Адрес, хранилище браузера, сессия или сервер.

</details>

**8. Когда недоступно хранилище браузера?**

<details><summary>Ответ</summary>

Пока нет JS interop: пререндеринг и статика.

</details>

**9. Что такое keyed-сервис?**

<details><summary>Ответ</summary>

Регистрация под ключом; `[Inject(Key = …)]`.

</details>

**10. Где `Scoped` и `Singleton` совпадают по поведению?**

<details><summary>Ответ</summary>

В WebAssembly: один экземпляр на вкладку.

</details>

## Связанные материалы

- Дальше: 10 · Данные и HTTP — в [дорожной карте](../../overview.ru.md)
- [Кэширование в ASP.NET Core](../../../csharp/recipes/caching/overview.ru.md)

## Источники

- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
