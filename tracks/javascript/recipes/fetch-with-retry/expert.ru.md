---
title: "Fetch с повторами: масштаб и граничные случаи"
lang: ru
track: javascript
kind: recipe
doc: expert
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Fetch с повторами: масштаб и граничные случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимальное](basics.ru.md) и [продакшен-решение](advanced.ru.md). Версия: Node.js 24.15.

## Справочник

| Элемент | Что делает |
|---|---|
| `res.ok` | `true` для статусов 200–299 |
| `AbortSignal.timeout(ms)` | сигнал, срабатывающий через `ms`; ошибка — `TimeoutError` |
| `AbortSignal.any([...])` | объединяет сигналы: срабатывает первый |
| `AbortController.abort(reason)` | ручная отмена с причиной |
| `res.body.cancel()` | отбрасывает тело ответа |
| `Retry-After` | пауза в секундах или дата HTTP |
| Идемпотентные методы | GET, HEAD, PUT, DELETE, OPTIONS |
| Ключ идемпотентности | заголовок `Idempotency-Key`: сервер возвращает прежний результат для повтора |
| Статусы для повтора | 408, 425, 429, 500, 502, 503, 504 |
| Параметры решения | `retries`, `baseMs`, `maxMs`, `timeoutMs`, `signal`, `onRetry` |

> ⚠️ Проверить: заголовок `Idempotency-Key` не стандартизирован окончательно: сверьтесь с документацией конкретного API.

## Масштаб и ограничения

- **Retry storm:** при повторах на нескольких уровнях (клиент → шлюз → сервис) нагрузка умножается: 3 попытки на каждом из трёх уровней дают до 27 запросов. Повторяйте на одном уровне.
- **Circuit breaker** прекращает вызовы к заведомо сбойному сервису на время и защищает его от перегрузки.
- **Бюджет повторов**: ограничивайте долю повторных запросов, а не только число попыток на запрос.
- **Общий дедлайн**: помимо таймаута попытки задавайте предел на всю операцию.
- **Наблюдаемость**: счётчики попыток и причин (`onRetry`) нужны для метрик.

## Подвохи

- **Дубликаты при повторе POST:** клиент оборвал ожидание, а сервер запрос выполнил:

```js
import http from "node:http";

// answers with the given statuses in order, then 200
function flaky(statuses, extraHeaders = {}) {
  let n = 0;
  const server = http.createServer((req, res) => {
    const status = statuses[n++] ?? 200;
    res.writeHead(status, status === 200 ? {} : extraHeaders);
    res.end(status === 200 ? "ok" : "fail");
  });
  return {
    get calls() { return n; },
    start: () => new Promise((r) => server.listen(0, "127.0.0.1", () => r(`http://127.0.0.1:${server.address().port}`))),
    stop: () => new Promise((r) => (server.closeAllConnections(), server.close(r))),
  };
}
// why POST is not retried blindly: the server may have processed the first request
let created = 0;
const server = http.createServer((req, res) => {
  created++;
  setTimeout(() => res.end("created"), 300);                 // slow answer
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}`;
for (let i = 0; i < 2; i++) {
  try {
    await fetch(url, { method: "POST", signal: AbortSignal.timeout(100) });
  } catch (e) {
    console.log("attempt", i + 1, e.name);
  }
}
await new Promise((r) => setTimeout(r, 50));
console.log("server created:", created);
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
attempt 1 TimeoutError
attempt 2 TimeoutError
server created: 2
```

Клиент дважды получил `TimeoutError`, а сервер выполнил два запроса. Повторять POST можно только с ключом идемпотентности.

- **`fetch` не бросает на 5xx**: без проверки статуса «успешный» повтор может вернуть ошибку.
- **Незакрытое тело** держит соединение: отменяйте его перед повтором.
- **Таймаут на всё тело:** `AbortSignal.timeout` ограничивает и чтение тела, а не только заголовки.
- **`Retry-After` в прошлом** даёт отрицательную паузу: ограничивайте снизу нулём.

## Компромиссы и альтернативы

- **Своя функция** — прозрачна и без зависимостей.
- **Библиотеки** (`p-retry`, `undici` с интерцепторами) — готовые политики.
- **Сервис-меш и шлюзы** — повторы вне кода приложения.

## Вопросы с собеседований

<details><summary>1. Бросает ли `fetch` исключение при статусе 500?</summary>

Нет: промис отклоняется только при сетевых сбоях и отмене. HTTP-ошибки нужно проверять через `res.ok`.

→ [basics](basics.ru.md#проверка-ответа)

</details>

<details><summary>2. Как задать таймаут запроса?</summary>

`fetch(url, { signal: AbortSignal.timeout(ms) })`; по истечении выбрасывается `TimeoutError`.

→ [basics](basics.ru.md#таймаут)

</details>

<details><summary>3. Зачем нужен jitter в повторах?</summary>

Без случайности клиенты, сбойнувшие одновременно, повторят запросы одновременно и снова перегрузят сервер; случайная задержка разносит их во времени.

→ [advanced](advanced.ru.md#backoff-с-jitter)

</details>

<details><summary>4. Какие статусы стоит повторять?</summary>

Временные: 408, 425, 429, 500, 502, 503, 504. Клиентские ошибки (400, 401, 404) повтор не исправит.

→ [advanced](advanced.ru.md#что-повторять)

</details>

<details><summary>5. Что такое `Retry-After`?</summary>

Заголовок, в котором сервер сообщает паузу: число секунд или дату HTTP. Клиент должен ему следовать.

→ [advanced](advanced.ru.md#retry-after)

</details>

<details><summary>6. Почему POST нельзя повторять без оглядки?</summary>

Первый запрос мог выполниться, а ответ потеряться: повтор создаст дубликат. Нужен ключ идемпотентности.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>7. Зачем `res.body.cancel()` перед повтором?</summary>

Неиспользованное тело держит соединение; отмена освобождает его.

→ [advanced](advanced.ru.md#что-повторять)

</details>

<details><summary>8. Как объединить отмену пользователя и таймаут?</summary>

`AbortSignal.any([userSignal, AbortSignal.timeout(ms)])`.

→ [advanced](advanced.ru.md#отмена)

</details>

<details><summary>9. Что такое retry storm?</summary>

Каскад повторов на разных уровнях, умножающий нагрузку на уже перегруженный сервис. Помогают лимит попыток, backoff и circuit breaker.

→ [expert](expert.ru.md#масштаб-и-ограничения)

</details>

<details><summary>10. Когда повтор вредит?</summary>

При постоянных ошибках, при неидемпотентных операциях и при перегрузке сервера без backoff.

→ [expert](expert.ru.md#масштаб-и-ограничения)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Python: tenacity](../../../python/libraries/tenacity/overview.ru.md)
- [C#: Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [MDN: Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [MDN: AbortSignal](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal)
- [RFC 9110: идемпотентные методы](https://www.rfc-editor.org/rfc/rfc9110#name-idempotent-methods)
