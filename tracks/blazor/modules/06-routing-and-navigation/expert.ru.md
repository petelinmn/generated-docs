---
title: "Blazor: маршрутизация — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: маршрутизация — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

В Blazor Web App маршрутов два уровня: `MapRazorComponents<App>()` регистрирует серверные endpoint-ы для каждой `@page`, а `Router` выбирает компонент внутри приложения. Если интерактивность задана на уровне страниц, переходы выполняет **улучшенная навигация** (enhanced navigation): браузерный скрипт получает новый HTML запросом и подменяет изменившиеся части. При глобальной интерактивности переходы обрабатывает интерактивный `Router` без обращения за страницей.

## Отсутствующие страницы и записи

**Код:** [`Ex05_NotFound.razor`](code/Examples/Ex05_NotFound.razor), [`Ex05_Order.razor`](code/Examples/Ex05_Order.razor)

```razor
@page "/not-found"

<h1>Nothing at this address</h1>
```

```razor
@page "/orders/{Id:int}"
@inject NavigationManager Navigation

<h1>Order @Id</h1>

@code {
    [Parameter] public int Id { get; set; }

    protected override void OnParametersSet()
    {
        if (Id > 100)
        {
            Navigation.NotFound();
        }
    }
}
```

- `NotFoundPage` у `Router` — что показать для неизвестного адреса.
- `Navigation.NotFound()` — «такой записи нет»: при статической отрисовке даёт ответ 404, интерактивно — показывает ту же страницу.
- Чтобы сервер тоже отдавал страницу для неизвестных адресов, шаблон проекта подключает `UseStatusCodePagesWithReExecute("/not-found", …)`.

## События навигации

**Код:** [`Ex06_Location.razor`](code/Examples/Ex06_Location.razor)

```razor
@implements IDisposable
@inject NavigationManager Navigation

<p id="location">@Navigation.ToBaseRelativePath(current)</p>

@code {
    private string current = "";

    protected override void OnInitialized()
    {
        current = Navigation.Uri;
        Navigation.LocationChanged += Changed;
    }

    private void Changed(object? sender, LocationChangedEventArgs e)
    {
        current = e.Location;
        _ = InvokeAsync(StateHasChanged);
    }

    public void Dispose() => Navigation.LocationChanged -= Changed;
}
```

`LocationChanged` — событие долгоживущего объекта, поэтому отписка обязательна.

## Справочник

| Средство | Назначение |
|---|---|
| `@page` | маршрут; можно несколько на компонент |
| `{Id:int}`, `:bool`, `:guid`, `:long`, `:datetime`, `:decimal`, `:double`, `:float`, `:nonfile` | ограничения |
| `{Name?}`, `{*Path}` | необязательный сегмент, остаток пути |
| `@layout` | макет страницы |
| `[SupplyParameterFromQuery]` | параметр запроса |
| `NavigationManager.Uri`, `BaseUri`, `ToBaseRelativePath` | текущий адрес |
| `NavigateTo(uri, forceLoad, replace)` | переход |
| `LocationChanged`, `RegisterLocationChangingHandler` | после и до перехода |
| `NavigationLock` | декларативная блокировка |
| `AdditionalAssemblies` | страницы из других сборок |

## Подвохи

### Подвох: блокировка действует на всё приложение

Обработчик `NavigationLock` отменяет **любой** переход, пока компонент на экране, включая переходы, начатые другими компонентами. Страница «зависает», если условие блокировки никогда не снимается.

### Подвох: ограничение — не валидация

`{Id:int}` пропустит `-1` и несуществующий номер. Проверяйте значение и права в коде.

### Подвох: страницы из библиотеки не находятся

Маршрутизатор и `MapRazorComponents` смотрят только указанные сборки: добавьте `AdditionalAssemblies` и `AddAdditionalAssemblies`.

### Подвох: `NavigateTo` при статической отрисовке

На сервере переход во время отрисовки превращается в HTTP-перенаправление, а код после вызова продолжает выполняться — не полагайтесь на то, что метод прерван.

## Компромиссы и альтернативы

- **Маршрут или строка запроса.** Сегмент пути — для идентичности ресурса, запрос — для настроек вида.
- **`NavigationLock` или автосохранение.** Черновики часто удобнее, чем вопросы при уходе.

## Вопросы с собеседований

**1. Что делает `@page`?**

<details><summary>Ответ</summary>

Добавляет компоненту атрибут маршрута.

</details>

**2. Как получить параметр из строки запроса?**

<details><summary>Ответ</summary>

`[SupplyParameterFromQuery]`.

</details>

**3. Пересоздаётся ли компонент при смене параметра маршрута?**

<details><summary>Ответ</summary>

Нет, вызывается `OnParametersSet`.

</details>

**4. Чем `forceLoad: true` отличается от обычного перехода?**

<details><summary>Ответ</summary>

Выполняется полная загрузка с сервера, минуя маршрутизатор на клиенте.

</details>

**5. Как предупредить о несохранённых изменениях?**

<details><summary>Ответ</summary>

`NavigationLock` с обработчиком и `ConfirmExternalNavigation`.

</details>

**6. Что такое enhanced navigation?**

<details><summary>Ответ</summary>

Переход без полной перезагрузки: HTML получается запросом и накладывается на текущий DOM.

</details>

**7. Как вернуть 404 из компонента?**

<details><summary>Ответ</summary>

`Navigation.NotFound()`.

</details>

**8. Зачем `NavLinkMatch.All`?**

<details><summary>Ответ</summary>

Чтобы ссылка была активна только при полном совпадении адреса.

</details>

**9. Как подключить страницы из Razor class library?**

<details><summary>Ответ</summary>

`AdditionalAssemblies` у `Router` и `AddAdditionalAssemblies` на сервере.

</details>

**10. Заменяет ли маршрутизатор проверку прав?**

<details><summary>Ответ</summary>

Нет: нужны `[Authorize]` и проверки на сервере.

</details>

## Связанные материалы

- Дальше: [07 · Формы и валидация](../07-forms-and-validation/expert.ru.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [Routing](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-11.0)
- [Navigation](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0)
