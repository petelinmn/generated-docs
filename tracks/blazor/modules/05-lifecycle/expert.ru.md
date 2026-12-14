---
title: "Blazor: жизненный цикл — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: жизненный цикл — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Всё начинается с `SetParametersAsync(ParameterView)`. Базовая реализация присваивает свойства и запускает остальные методы. Переопределив её, можно посмотреть параметры **до** присваивания (как в `Ex01_Lifecycle`) или не присваивать их вовсе.

## Справочник

| Метод | Когда | Асинхронная пара |
|---|---|---|
| `SetParametersAsync` | при каждой передаче параметров | сама асинхронная |
| `OnInitialized` | один раз на экземпляр | `OnInitializedAsync` |
| `OnParametersSet` | после каждой передачи | `OnParametersSetAsync` |
| `ShouldRender` | перед повторной отрисовкой (не первой) | — |
| `OnAfterRender(firstRender)` | после отрисовки, только интерактивно | `OnAfterRenderAsync` |
| `StateHasChanged` | просьба отрисовать | — |
| `Dispose` / `DisposeAsync` | компонент удалён | — |

## Статическая отрисовка

При серверной отрисовке в HTML тот же компонент даёт:

```text
SetParametersAsync | OnInitialized | OnInitializedAsync start | OnInitializedAsync end | OnParametersSet Value=0 | ShouldRender
```

`OnAfterRender` не вызывается: DOM не существует. Отрисовщик дожидается асинхронных методов, поэтому в итоговый HTML попадают данные, а не «Loading» (кроме потоковой отрисовки, модуль 10). При пререндеринге интерактивного компонента инициализация выполнится **дважды** — на сервере и в интерактивном экземпляре.

## `ShouldRender`

**Код:** [`Ex06_ShouldRender.razor`](code/Examples/Ex06_ShouldRender.razor)

```razor
<p>@Value (@renders)</p>

@code {
    [Parameter] public int Value { get; set; }

    private int? shown;
    private int renders;

    protected override bool ShouldRender() => shown != Value;

    protected override void OnAfterRender(bool firstRender) => shown = Value;

    protected override void OnParametersSet()
    {
        if (shown != Value)
        {
            renders++;
        }
    }
}
```

Возврат `false` пропускает построение дерева. На первую отрисовку не влияет. Применяйте только после измерения: неверное условие даёт «зависший» интерфейс.

## Подвохи

### Подвох: `StateHasChanged` после `Dispose`

Фоновая задача может закончиться, когда компонента уже нет. Отменяйте её токеном и проверяйте его перед записью в состояние.

### Подвох: исключение в методе жизненного цикла

В Interactive Server необработанное исключение обрывает circuit: пользователь видит панель ошибки. Перехватывайте ожидаемые ошибки (как в `S01_Loader`) или оборачивайте часть интерфейса в `ErrorBoundary` (модуль 13).

### Подвох: `firstRender` и условная разметка

Элемент внутри `@if (data is not null)` может ещё не существовать при `firstRender`. Проверяйте ссылку или используйте отдельный флаг.

## Компромиссы и альтернативы

- **`OnInitializedAsync` или `OnParametersSetAsync`.** Первый — для данных, не зависящих от параметров.
- **`Dispose` или `DisposeAsync`.** Второй нужен, когда уборка сама асинхронна, например освобождение JS-модуля.
- **`SetParametersAsync`.** Даёт полный контроль и выигрыш в производительности, но легко нарушить ожидания.

## Вопросы с собеседований

**1. Назовите методы в порядке вызова.**

<details><summary>Ответ</summary>

`SetParametersAsync`, `OnInitialized[Async]`, `OnParametersSet[Async]`, отрисовка, `OnAfterRender[Async]`, в конце `Dispose`.

</details>

**2. Чем `OnInitialized` отличается от `OnParametersSet`?**

<details><summary>Ответ</summary>

Первый вызывается один раз, второй — после каждой передачи параметров.

</details>

**3. Почему компонент отрисовывается до окончания `OnInitializedAsync`?**

<details><summary>Ответ</summary>

На незавершённой задаче Blazor рисует промежуточное состояние, чтобы интерфейс не ждал.

</details>

**4. Почему JS interop нельзя в `OnInitialized`?**

<details><summary>Ответ</summary>

DOM ещё нет, а при пререндеринге нет и связи с браузером: будет исключение.

</details>

**5. Почему инициализация выполняется дважды?**

<details><summary>Ответ</summary>

Пререндеринг и интерактивная отрисовка — разные экземпляры компонента.

</details>

**6. Когда вызывается `Dispose`?**

<details><summary>Ответ</summary>

Когда компонент удаляется из дерева или закрывается circuit.

</details>

**7. Что делает `ShouldRender`?**

<details><summary>Ответ</summary>

Может отменить повторную отрисовку; первую не отменяет.

</details>

**8. Вызывается ли `OnAfterRender` на сервере при статической отрисовке?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Как не допустить, чтобы старый ответ перезаписал новый?**

<details><summary>Ответ</summary>

Отменять предыдущий запрос и проверять токен перед присваиванием.

</details>

**10. Когда нужен `StateHasChanged`?**

<details><summary>Ответ</summary>

Когда состояние меняется вне обработчика события и методов жизненного цикла, между `await` или в `OnAfterRender`.

</details>

## Связанные материалы

- Дальше: [06 · Маршрутизация](../06-routing-and-navigation/expert.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
