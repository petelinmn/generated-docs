---
title: "Blazor: данные и HTTP — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: данные и HTTP — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом: два разных `HttpClient`

На сервере `HttpClient` — обычный .NET-клиент. В WebAssembly запросы выполняет браузер через `fetch`: действуют CORS и cookie браузера, а настройки обработчика вроде прокси или своих сертификатов не работают.

## Откуда брать данные

| Режим | Как | Замечание |
|---|---|---|
| Static SSR, Interactive Server | прямо из сервисов и БД | без лишнего HTTP |
| WebAssembly | HTTP или gRPC-Web к API | секретов в клиенте нет |
| Auto | интерфейс, две реализации | регистрируются в обоих проектах |

## EF Core в Blazor Server

`DbContext` не потокобезопасен, а circuit живёт долго. Регистрируют `AddDbContextFactory<T>()` и создают контекст на одну операцию: `await using var db = await factory.CreateDbContextAsync(token);`.

## Подвохи

### Подвох: параллельные операции на одном контексте

Два обработчика, перемежающиеся на `await`, обращаются к одному `DbContext` — исключение «A second operation was started…».

### Подвох: свой API по HTTP с сервера

Серверный компонент, вызывающий собственный API по HTTP, не передаёт cookie пользователя автоматически и делает лишний сетевой круг. Вызывайте сервис напрямую.

### Подвох: потоковая отрисовка и заголовки

После начала потокового ответа нельзя изменить статус и заголовки: перенаправления и `NotFound` выполняются уже средствами скрипта. Решения, влияющие на ответ, принимайте до первого `await`.

### Подвох: пререндеринг запрашивает дважды

См. `[PersistentState]` в [модуле 09](../09-dependency-injection-and-state/advanced.ru.md).

## Справочник

| Средство | Назначение |
|---|---|
| `AddHttpClient<TClient>` | типизированный клиент |
| `GetFromJsonAsync`, `PostAsJsonAsync` | JSON-запросы |
| `HttpValidationProblemDetails` | ошибки проверки от API |
| `[StreamRendering]` | поэтапный статический ответ |
| `CancellationTokenSource` | отмена |
| `IDbContextFactory<T>` | контекст на операцию |

## Компромиссы и альтернативы

- **Прямой доступ или API.** API нужен, если есть другие клиенты или WebAssembly; иначе это лишний слой.
- **REST или gRPC-Web.** gRPC-Web даёт контракт и компактность, REST проще отлаживать.

## Вопросы с собеседований

**1. Чем отличается `HttpClient` в WebAssembly?**

<details><summary>Ответ</summary>

Использует `fetch` браузера со всеми его ограничениями.

</details>

**2. Как не держать строку подключения в клиенте?**

<details><summary>Ответ</summary>

Клиент обращается только к API.

</details>

**3. Что делает `[StreamRendering]`?**

<details><summary>Ответ</summary>

Отдаёт заглушку сразу, а готовую разметку — потом в том же ответе.

</details>

**4. Зачем отменять запросы?**

<details><summary>Ответ</summary>

Освободить ресурсы и не получить устаревший ответ.

</details>

**5. Что такое debounce?**

<details><summary>Ответ</summary>

Ожидание паузы перед действием.

</details>

**6. Как работать с EF Core в Interactive Server?**

<details><summary>Ответ</summary>

Фабрика контекстов.

</details>

**7. Как показать ошибки проверки API?**

<details><summary>Ответ</summary>

Прочитать `ValidationProblemDetails`.

</details>

**8. Нужен ли HTTP серверному компоненту?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Что видно в браузере из WebAssembly?**

<details><summary>Ответ</summary>

Весь код и конфигурация клиента.

</details>

**10. Какие состояния должен иметь экран?**

<details><summary>Ответ</summary>

Загрузка, ошибка, пусто, данные.

</details>

## Связанные материалы

- Дальше: 11 · JavaScript interop — в [дорожной карте](../../overview.ru.md)
- [gRPC-сервис](../../../csharp/recipes/grpc-service/overview.ru.md)

## Источники

- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
- [Blazor with EF Core](https://learn.microsoft.com/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-11.0)
