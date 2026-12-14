---
title: "08 · Отправка уведомлений с повторами"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 08-notification-retry
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 08 · Отправка уведомлений с повторами 🟡

🌐 **Русский** · [English](08-notification-retry.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет отправку уведомлений во внешний сервис: `POST notifications`.

- Всего не более **3 попыток**, паузы между ними — 1 и 2 секунды.
- Повторять только при временных сбоях: сетевая ошибка, таймаут, статусы 408, 429 и 5xx.
- При остальных 4xx сразу вернуть `false`.
- Если не удались все попытки, вернуть `false`.
- Ошибки программы и настройки не должны выдаваться за неудачную отправку.
- Отмена вызывающим кодом приводит к `OperationCanceledException`.
- Сервис отличает повторы по идентификатору в тексте, дубликаты не проблема. `HttpClient` настроен при старте.

## Код

`Notifier.cs`:

```csharp
using System.Net.Http.Json;

namespace Shop.Notifications;

public sealed record Notification(string UserId, string Text);

public sealed class Notifier(HttpClient http, TimeProvider time)
{
    private const int MaxAttempts = 3;

    public async Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "notifications")
        {
            Content = JsonContent.Create(notification),
        };

        for (var attempt = 0; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                var response = await http.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(attempt), time, ct);
        }

        return false;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · блокер · один `HttpRequestMessage` на все попытки**

Объект запроса можно отправить только один раз. Вторая попытка бросает `InvalidOperationException`, пустой `catch` её прячет, и ни один повтор не доходит до сервиса.

Исправление: создавать новый запрос внутри цикла (или использовать `PostAsJsonAsync`).

**Комментарий к PR:** «Блокер: повторная отправка того же `HttpRequestMessage` всегда падает, повторы не работают».

</details>

<details><summary>Проблема 2</summary>

**Строка 18 · важно · четыре попытки вместо трёх**

`attempt = 0; attempt <= MaxAttempts` выполняется при 0, 1, 2 и 3.

Исправление: `attempt < MaxAttempts` или нумерация с 1 и условие `<=`.

**Комментарий к PR:** «Цикл делает 4 попытки при `MaxAttempts = 3`».

</details>

<details><summary>Проблема 3</summary>

**Строки 22–27 · важно · повторяются и постоянные ошибки**

Любой неуспешный статус ведёт к повтору. `400` или `401` от повтора не исправятся: лишняя нагрузка и задержка для вызывающего кода.

Исправление: повторять только 408, 429 и 5xx, на остальном возвращать `false`.

**Комментарий к PR:** «Повторяем даже 400 и 401. Нужна проверка, временный ли это сбой».

</details>

<details><summary>Проблема 4</summary>

**Строки 29–31 · важно · пустой `catch (Exception)`**

Он скрывает всё: неверный `BaseAddress`, ошибку сериализации, повторную отправку запроса. Метод возвращает `false`, и в логах нет ни следа. Из-за этого блокер выше и остался бы незамеченным.

Исправление: перехватывать `HttpRequestException` и таймаут (`OperationCanceledException`, когда `ct` не отменён), остальное пропускать наверх; перехваченное — логировать.

**Комментарий к PR:** «Пустой `catch` прячет ошибки настройки и кода. Лови только сетевые сбои и пиши их в лог».

</details>

<details><summary>Проблема 5</summary>

**Строка 33 · важно · паузы не те**

Первая пауза равна `TimeSpan.FromSeconds(0)`, то есть повтор идёт немедленно. А после последней неудачной попытки метод ещё несколько секунд ждёт впустую.

Исправление: паузы 1 и 2 секунды только **между** попытками.

**Комментарий к PR:** «Первый повтор без паузы, а после последней попытки лишнее ожидание».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 24.** Проверка `IsSuccessStatusCode` вместо `EnsureSuccessStatusCode` правильна: неуспешный статус здесь ожидаемый исход, а не исключение.
- **Строка 33.** `Task.Delay` с параметром `TimeProvider` нужен не для красоты: в тестах паузы проходят мгновенно.

</details>

<details><summary>Замечания вне счёта</summary>

Ответы и запрос не освобождаются (`using`). У `429` и `503` бывает заголовок `Retry-After`, его стоит учитывать. Свой цикл повторов лучше заменить готовым обработчиком: `Microsoft.Extensions.Http.Resilience` или Polly, с разбросом пауз (jitter).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/Notifier.cs](code/Fixed/Notifier.cs), [code/Tests/NotifierTests.cs](code/Tests/NotifierTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~NotifierTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Устойчивый HttpClient](../recipes/http-client-resilience/overview.ru.md)
- [Polly](../libraries/polly/overview.ru.md)
- [08 · Исключения](../modules/08-exceptions/overview.ru.md)
- [10 · Async/await](../modules/10-async-await/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [HttpRequestMessage](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestmessage)
- [HttpClient.SendAsync](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.sendasync)
- [Build resilient HTTP apps](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)

</details>
