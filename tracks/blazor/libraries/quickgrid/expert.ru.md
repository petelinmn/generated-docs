---
title: "QuickGrid — экспертная теория"
lang: ru
track: blazor
kind: library
doc: expert
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Колонки — это дочерние компоненты, которые регистрируются в таблице; она собирает их и рисует заголовок и строки. Для `IQueryable<T>` таблица добавляет к запросу сортировку, `Skip` и `Take`.

## Сортировка и страницы в URL

В .NET 11 заголовки сортируемых колонок и кнопки пагинатора — это ссылки. Приложение из примеров в браузере даёт такие адреса:

```text
/ssr?sort=Salary&direction=asc
/ssr?sort=Salary&direction=asc&page=2
```

Поэтому `Ex01_Basic` сортируется и листается даже на static SSR странице, без circuit-а, а состояние можно сохранить в закладке. Имена параметров меняет `QueryParameterNameOptions` — это нужно, когда на странице две таблицы. Прежнее поведение возвращает переключатель `AppContext` `Microsoft.AspNetCore.Components.QuickGrid.EnableUrlBasedQuickGridNavigationAndSorting`.

## Виртуализация

**Код:** [`Ex04_Virtualized.razor`](code/Examples/Ex04_Virtualized.razor)

```razor
<div style="height: 300px; overflow-y: auto">
    <QuickGrid Items="people" Virtualize="true" ItemSize="40" ItemKey="@(p => p.Id)">
        <PropertyColumn Property="@(p => p.Name)" />
        <PropertyColumn Property="@(p => p.City)" />
    </QuickGrid>
</div>

@code {
    private readonly IQueryable<Person> people = People.Make(10_000).AsQueryable();
}
```

Из 10 000 строк в DOM оказывается несколько десятков. `ItemKey` задаёт устойчивый ключ строки, `ItemSize` — ожидаемую высоту.

## Справочник

| Параметр `QuickGrid` | Назначение |
|---|---|
| `Items`, `ItemsProvider` | источник данных (один из двух) |
| `Pagination` | состояние страниц |
| `Virtualize`, `ItemSize`, `OverscanCount` | виртуализация |
| `InitialItemIndex`, `AnchorMode` | положение прокрутки |
| `ItemKey`, `ItemComparer` | сопоставление строк |
| `OnRowClick`, `RowClass` | клик и стиль строки |
| `QueryParameterNameOptions` | имена параметров URL |
| `Theme`, `Class` | оформление |

| Колонка | Параметры |
|---|---|
| `PropertyColumn` | `Property`, `Format`, `Title`, `Sortable`, `Align` |
| `TemplateColumn` | `ChildContent`, `SortBy`, `Title`, `Sortable` |

## Подвохи

### Подвох: в `tbody` есть пустые строки

При постраничном выводе на последней или неполной странице таблица дополняет строки до размера страницы. Тест, считающий `tbody tr`, получит 10 при семи найденных записях.

### Подвох: `ColumnOptions` не отрисованы

Содержимое появляется только после открытия панели. В bUnit сначала нажмите кнопку `.col-options-button`.

### Подвох: страница после фильтра

Если после фильтрации страниц стало меньше, верните пагинатор на первую (`SetCurrentPageIndexAsync(0)`), см. [упражнение 1](exercises.ru.md).

### Подвох: сторонний параметр `page` или `sort`

Таблица использует эти имена в URL; конфликтующие параметры приложения переименуйте.

## Компромиссы и альтернативы

- **Своя таблица.** Полный контроль, но сортировка и виртуализация на вас.
- **MudBlazor, Radzen и коммерческие таблицы.** Больше возможностей, тяжелее и со своим оформлением.
- **`Virtualize` без таблицы** — для списков карточек.

## Вопросы с собеседований

**1. Чем `Items` отличается от `ItemsProvider`?**

<details><summary>Ответ</summary>

`Items` — запрос, который таблица дополняет сама; `ItemsProvider` — ваш метод, получающий диапазон и сортировку.

</details>

**2. Как сделать шаблонную колонку сортируемой?**

<details><summary>Ответ</summary>

Задать `SortBy` типа `GridSort<T>`.

</details>

**3. Есть ли встроенная фильтрация?**

<details><summary>Ответ</summary>

Нет: есть место для элементов фильтра (`ColumnOptions`), запрос меняете вы.

</details>

**4. Что изменилось в .NET 11 с навигацией?**

<details><summary>Ответ</summary>

Сортировка и страницы по умолчанию идут через URL и работают в static SSR.

</details>

**5. Как две таблицы на странице не мешают друг другу?**

<details><summary>Ответ</summary>

Разными именами параметров через `QueryParameterNameOptions`.

</details>

**6. Почему `DbSet` требует адаптера?**

<details><summary>Ответ</summary>

Чтобы запросы выполнялись асинхронно средствами Entity Framework.

</details>

**7. Что даёт `ItemKey`?**

<details><summary>Ответ</summary>

Устойчивое сопоставление строк с данными.

</details>

**8. Когда включать `Virtualize`?**

<details><summary>Ответ</summary>

Когда строк много и нужна прокрутка вместо страниц.

</details>

**9. Как проверить, что сортируется на сервере?**

<details><summary>Ответ</summary>

Посмотреть запросы: порядок и диапазон должны приходить в провайдер и в SQL.

</details>

**10. Как отреагировать на клик по строке?**

<details><summary>Ответ</summary>

`OnRowClick` или кнопка в шаблонной колонке.

</details>

## Связанные материалы

- [15 · Производительность рендеринга](../../modules/15-rendering-performance/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
