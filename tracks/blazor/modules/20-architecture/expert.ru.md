---
title: "Blazor: архитектура — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: архитектура — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Всё перечисленное опирается на два механизма платформы: контейнер зависимостей и рендеринг по типу. `DynamicComponent` строит компонент по `Type`, поэтому оболочка может показывать то, о чём не знала при компиляции.

## Модульная оболочка

Фича сама регистрирует свой виджет:

**Код:** [`Ex04_Features.cs`](code/Examples/Ex04_Features.cs), [`Ex04_Shell.razor`](code/Examples/Ex04_Shell.razor)

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed record Feature(string Title, Type Widget);

public static class FeatureRegistration
{
    public static IServiceCollection AddFeature<TWidget>(this IServiceCollection services, string title)
        where TWidget : Microsoft.AspNetCore.Components.IComponent =>
        services.AddSingleton(new Feature(title, typeof(TWidget)));
}
```

```razor
@inject IEnumerable<Feature> Features

@foreach (var feature in Features)
{
    <section @key="feature.Title">
        <h2>@feature.Title</h2>
        <ErrorBoundary>
            <DynamicComponent Type="feature.Widget" />
        </ErrorBoundary>
    </section>
}
```

```csharp
builder.Services.AddFeature<Ex01_OrderList>("Recent orders");
builder.Services.AddFeature<Ex03_Cart>("Cart");
```

Граница ошибок вокруг каждого виджета не даёт одной фиче обрушить остальные. Страницы из отдельной библиотеки подключают через `AdditionalAssemblies` маршрутизатора и `AddAdditionalAssemblies` на сервере.

## Архитектура и режимы рендеринга

- Компоненты, работающие в двух режимах, зависят только от контрактов из общего проекта.
- Scoped-сервис на сервере живёт circuit, в WebAssembly — всё приложение: состояние не должно предполагать «один запрос».
- Данные prerendering сохраняют через `[PersistentState]`, чтобы не загружать дважды.
- Интерактивные «острова» не разделяют состояние в памяти со статической частью: передавайте параметры или храните на сервере.

## Справочник

| Приём | Решает | Цена |
|---|---|---|
| Интерфейс доступа к данным | два режима, тесты | ещё один слой |
| View model | тестируемая логика экрана | ручное уведомление об изменениях |
| Контейнер состояния | общее состояние | подписки и отписки |
| Действия и reducer | предсказуемые изменения | больше кода |
| Razor class library | повторное использование | отдельные ресурсы и версии |
| Реестр фич | независимые модули | связи не видны компилятору |
| Вертикальные срезы | изменения в одном месте | возможны повторы |

## Подвохи

### Подвох: статическое поле как хранилище

Статическое поле на сервере общее для всех пользователей.

### Подвох: сервис приложения, доступный только серверу

Компонент, которому он нужен напрямую, нельзя переключить на WebAssembly.

### Подвох: singleton с состоянием пользователя

На сервере это утечка данных между людьми.

### Подвох: DTO равны сущностям

Наружу уходят лишние поля, а форма позволяет изменить то, что не должна.

## Компромиссы и альтернативы

- **Слои или вертикальные срезы.** Слои привычны, срезы уменьшают число файлов, затрагиваемых одной задачей.
- **MVVM или состояние в компоненте.** Для простого экрана второй вариант честнее.
- **Один проект или несколько.** Несколько проектов запрещают лишние ссылки силами компилятора.

## Вопросы с собеседований

**1. Почему компонент не должен обращаться к базе напрямую?**

<details><summary>Ответ</summary>

Теряются тестируемость и возможность смены режима рендеринга.

</details>

**2. Что такое view model?**

<details><summary>Ответ</summary>

Класс с состоянием и логикой экрана без разметки.

</details>

**3. Почему view model регистрируют как transient?**

<details><summary>Ответ</summary>

Scoped жил бы весь circuit.

</details>

**4. Что даёт неизменяемое состояние?**

<details><summary>Ответ</summary>

Изменение определяется по ссылке, старые версии не портятся.

</details>

**5. Как показать компонент, тип которого известен только во время работы?**

<details><summary>Ответ</summary>

`DynamicComponent`.

</details>

**6. Где объявлять контракты для Server и WebAssembly?**

<details><summary>Ответ</summary>

В общем проекте без серверных зависимостей.

</details>

**7. Почему опасны статические поля?**

<details><summary>Ответ</summary>

Они общие для всех пользователей сервера.

</details>

**8. Как изолировать сбой одного модуля?**

<details><summary>Ответ</summary>

`ErrorBoundary` вокруг него.

</details>

**9. Нужен ли Flux-подход всегда?**

<details><summary>Ответ</summary>

Нет: он окупается при многих источниках изменений.

</details>

**10. Как подключить страницы из библиотеки?**

<details><summary>Ответ</summary>

`AdditionalAssemblies` у `Router` и `AddAdditionalAssemblies` на сервере.

</details>

## Связанные материалы

- Дальше: библиотеки, рецепты и проект — в [дорожной карте](../../overview.ru.md)
- [C#: архитектура](../../../csharp/modules/21-architecture/expert.ru.md)

## Источники

- [Class libraries](https://learn.microsoft.com/aspnet/core/blazor/components/class-libraries?view=aspnetcore-11.0)
- [Dynamically-rendered components](https://learn.microsoft.com/aspnet/core/blazor/components/dynamiccomponent?view=aspnetcore-11.0)
