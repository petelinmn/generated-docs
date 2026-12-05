---
title: "Рецепт: fetch с повторами"
lang: ru
track: javascript
kind: recipe
doc: overview
slug: fetch-with-retry
part: 2
levels: [1, 2, 3, 4]
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Рецепт: fetch с повторами

🌐 **Русский** · [English](overview.en.md)

> Рецепт: надёжный HTTP-запрос из Node.js — проверка статуса, таймаут, повторы с экспоненциальной паузой и учётом `Retry-After`.

## Коротко

Сеть ненадёжна: сервер может ответить 503, соединение — оборваться. `fetch` не бросает исключение на HTTP-ошибки и без таймаута может ждать бесконечно. Поэтому запрос оборачивают: проверяют `res.ok`, задают таймаут, повторяют временные сбои с растущей случайной паузой и не повторяют то, что повторять опасно.

## Ключевые идеи

- `fetch` отклоняется только при сетевой ошибке, статус нужно проверять самому.
- Таймаут — `AbortSignal.timeout(ms)`.
- Повторяют временные ошибки (5xx, 429) и только идемпотентные запросы.
- Экспоненциальная пауза с jitter разносит повторы во времени.
- `Retry-After` от сервера важнее собственной паузы.
- Отмена пользователем прерывает и запрос, и ожидание.
- Число попыток ограничено.

## Минимальное решение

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
async function fetchRetry(url, attempts = 3) {
  let lastError;
  for (let i = 1; i <= attempts; i++) {
    try {
      const res = await fetch(url, { signal: AbortSignal.timeout(2000) });
      if (res.ok) return res;
      lastError = new Error(`HTTP ${res.status}`);
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

const s = flaky([500, 503]);
const base = await s.start();
const res = await fetchRetry(base);
console.log(res.status, await res.text(), "calls:", s.calls);

const dead = flaky([500, 500, 500, 500]);
const base2 = await dead.start();
try {
  await fetchRetry(base2);
} catch (e) {
  console.log(e.message, "calls:", dead.calls);
}
await s.stop(); await dead.stop();
```

```text
200 ok calls: 3
HTTP 500 calls: 3
```

## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| Вызов внешнего API со временными сбоями | повторы с backoff |
| Неидемпотентная операция без ключа | не повторять |
| Постоянная ошибка (404, 401) | не повторять |
| Много сервисов и общая политика | библиотека или сервис-меш |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение: проверка `res.ok`, таймаут, простой повтор |
| [2. Продвинутая теория](advanced.ru.md) | готовое к продакшену: backoff с jitter, `Retry-After`, идемпотентность, отмена, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn javascript recipes/fetch-with-retry level 5` |
| 6. Тесты | пока не создан — `/learn javascript recipes/fetch-with-retry level 6` |

## Связанные материалы

- [12 · Промисы и async/await](../../modules/12-promises-and-async-await/overview.ru.md)
- [21 · HTTP-сервис на Node.js](../../modules/21-http-service/overview.ru.md)
- Аналоги: [Python: tenacity](../../../python/libraries/tenacity/overview.ru.md), [C#: Polly](../../../csharp/libraries/polly/overview.ru.md), [C#: устойчивый HTTP-клиент](../../../csharp/recipes/http-client-resilience/overview.ru.md)
