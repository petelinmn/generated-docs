---
title: "Pino: продвинутая теория"
lang: ru
track: javascript
kind: library
doc: advanced
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Pino: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15, pino 10.4.0.

## Скрытие секретов

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false, redact: ["password", "user.token", "headers.*.secret"] }, sink);
log.info({ password: "p", user: { token: "t", name: "ann" }, headers: { a: { secret: "s" } } }, "login");
show();

const censored = pino({ base: null, timestamp: false, redact: { paths: ["password"], remove: true } }, sink);
censored.info({ password: "p", ok: 1 }, "removed");
show();
```

```text
{"level":30,"password":"[Redacted]","user":{"token":"[Redacted]","name":"ann"},"headers":{"a":{"secret":"[Redacted]"}},"msg":"login"}
{"level":30,"ok":1,"msg":"removed"}
```

`redact` принимает список путей (с `*` для любого ключа на уровне) или объект `{ paths, censor, remove }`. По умолчанию значение заменяется на `[Redacted]`; `remove: true` удаляет ключ. Скрываются только перечисленные пути — это не замена дисциплине «не логировать секреты».

## Ошибки

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false }, sink);
try {
  throw new RangeError("out of range");
} catch (e) {
  log.error({ err: e }, "parse failed");
}
const o = JSON.parse(lines[0]);
console.log(Object.keys(o.err), o.err.type, o.err.message);
```

```text
[ 'type', 'message', 'stack' ] RangeError out of range
```

Объект ошибки логируйте под ключом `err`: стандартный сериализатор превращает его в `type`, `message`, `stack`. Если передать `Error` первым аргументом, он тоже сериализуется.

## Сериализаторы

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino(
  { base: null, timestamp: false, serializers: { user: (u) => ({ id: u.id }) } },
  sink,
);
log.info({ user: { id: 7, password: "secret" } }, "who");
show();
```

```text
{"level":30,"user":{"id":7},"msg":"who"}
```

`serializers: { user: fn }` преобразует поле `user` перед записью — оставьте только нужное.

## Форматирование и mixin

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino(
  {
    base: { service: "api" },
    timestamp: () => ',"time":"T"',
    formatters: { level: (label) => ({ level: label }) },
    messageKey: "message",
    mixin: () => ({ pid_hint: "x" }),
  },
  sink,
);
log.info({ a: 1 }, "hello");
show();
```

```text
{"level":"info","time":"T","service":"api","pid_hint":"x","a":1,"message":"hello"}
```

- `formatters.level` меняет форму уровня; `base` — постоянные поля (по умолчанию `pid` и `hostname`); `messageKey` — имя поля сообщения.
- `timestamp` — функция, возвращающая фрагмент JSON; `timestamp: false` отключает время.
- `mixin()` вызывается на каждую запись, и её поля добавляются в запись (например, идентификатор трассы).

## Привязки и свои уровни

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: { hostname: "h" }, timestamp: false }, sink);
const kid = log.child({ hostname: "other" });
kid.info("b");
console.log(lines[0]);
console.log(JSON.parse(lines[0]).hostname);   // JSON.parse keeps the last duplicate key
```

```text
{"level":30,"hostname":"h","hostname":"other","msg":"b"}
other
```

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false, customLevels: { audit: 35 }, useOnlyCustomLevels: false }, sink);
log.audit("user deleted");
console.log(log.levels.values.audit, typeof log.audit);
show();
```

```text
35 function
{"level":35,"msg":"user deleted"}
```

Если дочерний логгер повторяет ключ базовых полей, в строке окажутся **два одинаковых ключа**; `JSON.parse` оставит последний. Свои уровни задают через `customLevels`.

## Транспорты

`pino.transport({ target: "pino-pretty" })` запускает обработчик в **отдельном потоке** (`worker_threads`), чтобы основной поток не тратил время на форматирование и сетевой вывод; `pino.multistream` пишет в несколько приёмников. Для разработки используют `pino-pretty`, для продакшена — запись в `stdout` и сбор внешним агентом.

> ⚠️ Проверить: конкретные цели транспортов (`pino-pretty`, `pino/file`, `pino-roll`) и их параметры в этом материале не запускались; сверьте с документацией транспортов перед использованием.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [Python: structlog](../../../python/libraries/structlog/overview.ru.md)

## Источники

- [Pino: API](https://getpino.io/#/docs/api)
- [Pino: Redaction](https://getpino.io/#/docs/redaction)
- [Pino: Transports](https://getpino.io/#/docs/transports)
