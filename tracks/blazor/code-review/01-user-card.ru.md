---
title: "01 · Карточка пользователя"
lang: ru
track: blazor
kind: code-review
doc: task
slug: 01-user-card
part: 1
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · Карточка пользователя 🟢

🌐 **Русский** · [English](01-user-card.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Компонент показывает карточку пользователя по `UserId`. Службы проекта (их менять не нужно):

```csharp
public sealed record User(int Id, string Name, string Bio);

public interface IUserApi
{
    Task<User> GetAsync(int id, CancellationToken cancellationToken = default);
}
```

Требования:

- Имя и биография показываются как **обычный текст**; биографию вводит сам пользователь.
- Пока данные грузятся — «Loading…»; при сбое — «Failed to load».
- Страница с карточкой остаётся на месте, а `UserId` меняется (переход между пользователями): карточка загружает нового пользователя и не показывает прежнего.

## Код

`UserCard.razor`:

```razor
@inject IUserApi Api

@if (_user is null)
{
    <p class="loading">Loading…</p>
}
else
{
    <h2>@_user.Name</h2>
    <div class="bio">@((MarkupString)_user.Bio)</div>
}

@code {
    private User? _user;

    [Parameter]
    public int UserId { get; set; }

    protected override async Task OnInitializedAsync()
    {
        _user = await Api.GetAsync(UserId);
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · блокер · текст пользователя выводится как разметка (XSS)**

`MarkupString` отключает экранирование: биография `<img src=x onerror=…>` превращается в живой элемент, и скрипт выполняется в браузере посетителя. Обычное `@_user.Bio` экранируется автоматически. `MarkupString` допустим только для проверенного или очищенного HTML.

**Комментарий к PR:** «Блокер: XSS через `MarkupString`»

</details>

<details><summary>Проблема 2</summary>

**Строка 19 · блокер · данные грузятся только при создании компонента**

`OnInitializedAsync` вызывается один раз. Когда страница меняет `UserId`, Blazor оставляет тот же экземпляр и лишь вызывает `SetParametersAsync`/`OnParametersSetAsync`: на экране остаётся прежний пользователь. Загрузку при смене параметра делают в `OnParametersSetAsync`, запоминая, для какого значения она выполнена. Ответ на устаревший запрос не должен перекрыть актуальный.

**Комментарий к PR:** «Блокер: нужен `OnParametersSetAsync`»

</details>

<details><summary>Проблема 3</summary>

**Строка 21 · важно · сбой запроса не обрабатывается**

Исключение из `GetAsync` уходит в рендерер: на сервере это обрыв цепи, в WebAssembly — ошибка приложения. Нужны перехват и состояние «ошибка».

**Комментарий к PR:** «Нужно состояние ошибки»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 16.** Автосвойство с `[Parameter]` и `{ get; set; }` — обычная запись параметра. Присваивать ему значение из самого компонента нельзя, но здесь оно только читается.

</details>

<details><summary>Замечания вне счёта</summary>

Для запросов, которые должны отменяться, `CancellationToken` связывают с жизненным циклом компонента (`IDisposable` и `CancellationTokenSource`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/UserCard.razor](code/Fixed/UserCard.razor), [code/Tests/UserCardTests.cs](code/Tests/UserCardTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~UserCardTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Blazor: жизненный цикл компонента](../modules/05-lifecycle/overview.ru.md)
- [Blazor: безопасность](../modules/18-security/overview.ru.md)
- [Blazor: ошибки и логирование](../modules/13-error-handling-and-logging/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [ASP.NET Core Razor component lifecycle](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle)
- [Prevent cross-site scripting (XSS)](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/server/interactive-server-side-rendering)
- [MarkupString](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.components.markupstring)

</details>
