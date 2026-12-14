---
title: "Blazor: ошибки и логирование — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: ошибки и логирование — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Рендерер Blazor знает дерево компонентов. Когда исключение возникает в жизненном цикле, рендеринге или обработчике события, он идёт вверх по родителям и ищет компонент, умеющий принимать ошибки (`IErrorBoundary`). Если такой есть, тот переключается на `ErrorContent`. Если нет, ошибка считается необработанной: при Interactive Server circuit завершается.

Что видно при запуске такого приложения в браузере и в логе сервера:

| Где исключение | Консоль браузера | Категория в логе сервера | Circuit |
|---|---|---|---|
| внутри `ErrorBoundary` | пусто | `Microsoft.AspNetCore.Components.Web.ErrorBoundary` (warn) | жив |
| вне границы | «There was an unhandled exception on the current circuit…» | `...Server.Circuits.RemoteRenderer` (warn) и `...Server.Circuits.CircuitHost` (fail) | завершён |

Без `DetailedErrors` браузер получает только общий текст — даже в окружении Development, если настройка не включена. С ключом конфигурации `DetailedErrors=true` в консоли появляются тип, сообщение и стек.

## Наблюдение за circuit

`CircuitHandler` получает события открытия, потери соединения и закрытия:

**Код:** [`Ex05_CircuitLogger.cs`](code/Examples/Ex05_CircuitLogger.cs)

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed class Ex05_CircuitLogger(ILogger<Ex05_CircuitLogger> logger) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogInformation("Circuit {CircuitId} opened", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogWarning("Circuit {CircuitId} lost its connection", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogInformation("Circuit {CircuitId} closed", circuit.Id);
        return Task.CompletedTask;
    }
}
```

Регистрация:

```csharp
builder.Services.AddScoped<CircuitHandler, Ex05_CircuitLogger>();
```

## Метрики и трассировка

Blazor публикует измерители (`Meter`) и источники активностей (`ActivitySource`), которые подхватывает OpenTelemetry. Имена, полученные от запущенного приложения на .NET 11:

| Источник | Инструменты и активности |
|---|---|
| `Microsoft.AspNetCore.Components` | `aspnetcore.components.navigate`, `aspnetcore.components.handle_event.duration`; активности `Navigate`, `HandleEvent` |
| `Microsoft.AspNetCore.Components.Lifecycle` | `update_parameters.duration`, `render_diff.duration`, `render_diff.size` (с префиксом `aspnetcore.components.`) |
| `Microsoft.AspNetCore.Components.Server.Circuits` | `circuit.active`, `circuit.connected`, `circuit.duration` (с тем же префиксом); активность `StartCircuit` |

## Справочник

| Средство | Назначение |
|---|---|
| `ErrorBoundary`: `ChildContent`, `ErrorContent`, `MaximumErrorCount`, `Recover()` | граница ошибок |
| `ErrorBoundaryBase.OnErrorAsync` | своя реакция на пойманное исключение |
| `ComponentBase.DispatchExceptionAsync` | передать ошибку фоновой работы |
| `CircuitOptions.DetailedErrors` | подробности ошибок circuit в браузере |
| `RazorComponentsServiceOptions.DetailedErrors` | подробности ошибок static SSR (по умолчанию `false`) |
| `UseExceptionHandler`, `UseStatusCodePagesWithReExecute` | ошибки HTTP-запросов |
| `CircuitHandler` | события circuit |
| `ILogger<T>`, `LoggerMessage` | записи в лог |
| `builder.Logging.SetMinimumLevel` (WebAssembly) | уровень лога в браузере |

`MaximumErrorCount` — сколько ошибок подряд граница обработает, прежде чем считать ситуацию фатальной; по умолчанию 100.

## Подвохи

### Подвох: ошибка до появления компонента

Исключение в конструкторе или в сеттере `[Inject]`-свойства не даёт создать компонент. Без границы выше это фатально для circuit.

### Подвох: prerendering

Во время prerendering circuit ещё нет: исключение обрывает HTTP-запрос, и пользователь видит страницу ошибки или статус 500, а не `blazor-error-ui`.

### Подвох: граница не сбрасывается сама

После ошибки она продолжает показывать `ErrorContent`, даже если родитель передал новые данные. Нужен явный `Recover()`.

### Подвох: сообщения исключений раскрывают внутренности

`@exception.Message` может содержать имена таблиц, пути и адреса. `ErrorContent` по умолчанию этого не показывает, свой — тоже не должен.

## Компромиссы и альтернативы

- **Много мелких границ или одна большая.** Мелкие сохраняют больше интерфейса, но добавляют разметку и состояния, которые надо проверить.
- **Граница или результат операции.** Ожидаемый отказ удобнее возвращать значением, чем бросать исключение и ловить его в интерфейсе.
- **Файл или централизованный сбор.** Blazor не требует своего: подойдёт любой поставщик `ILogger` и экспортёр OpenTelemetry.

## Вопросы с собеседований

**1. Что происходит после необработанного исключения при Interactive Server?**

<details><summary>Ответ</summary>

Circuit завершается; нужна перезагрузка страницы, состояние в памяти теряется.

</details>

**2. Почему граница не поймала ошибку кнопки, нарисованной внутри неё?**

<details><summary>Ответ</summary>

Обработчик принадлежит компоненту, который объявил границу, а не её потомку.

</details>

**3. Как обработать ошибку задачи без `await`?**

<details><summary>Ответ</summary>

Поймать внутри задачи и передать в `DispatchExceptionAsync`.

</details>

**4. Как добавить логирование в границу?**

<details><summary>Ответ</summary>

Унаследовать `ErrorBoundary` и переопределить `OnErrorAsync`.

</details>

**5. Когда вызывать `Recover()`?**

<details><summary>Ответ</summary>

По действию пользователя или при смене параметров, устраняющей причину; не из разметки.

</details>

**6. Где пишутся логи WebAssembly?**

<details><summary>Ответ</summary>

В консоль браузера; на сервер они не попадают без отдельной отправки.

</details>

**7. Чем опасен `DetailedErrors` в production?**

<details><summary>Ответ</summary>

Браузер получает тип, сообщение и стек исключения.

</details>

**8. Ловит ли граница на статической странице ошибки интерактивного острова?**

<details><summary>Ответ</summary>

Ошибки его обработчиков — нет: в circuit этой границы нет.

</details>

**9. Как узнать, сколько circuit-ов сейчас открыто?**

<details><summary>Ответ</summary>

По метрике `aspnetcore.components.circuit.active` или своим `CircuitHandler`.

</details>

**10. Завершает ли circuit исключение из `[JSInvokable]`?**

<details><summary>Ответ</summary>

Нет: вызывающий JavaScript получает отклонённый Promise.

</details>

## Связанные материалы

- Дальше: 14 · Тестирование — в [дорожной карте](../../overview.ru.md)
- [Interactive Server: подробности режимов](../08-render-modes/expert.ru.md)

## Источники

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [ASP.NET Core metrics](https://learn.microsoft.com/aspnet/core/log-mon/metrics/built-in?view=aspnetcore-11.0)
