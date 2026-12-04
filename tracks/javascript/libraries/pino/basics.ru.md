---
title: "Pino: базовая теория"
lang: ru
track: javascript
kind: library
doc: basics
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Pino: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Node.js 24.15, pino 10.4.0 (ESM).

## Установка

```console
npm install pino
```

## Запись и формат

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false }, sink);

log.info("server started");
log.info({ port: 8080 }, "listening");
log.warn({ user: "ann" }, "slow request");
log.error({ code: 500 }, "failed");
show();
```

```text
{"level":30,"msg":"server started"}
{"level":30,"port":8080,"msg":"listening"}
{"level":40,"user":"ann","msg":"slow request"}
{"level":50,"code":500,"msg":"failed"}
```

Здесь и далее запись перехватывается в массив (`sink`), а `base: null, timestamp: false` убирают `pid`, `hostname` и время — иначе вывод менялся бы от запуска к запуску. В обычной программе достаточно `const log = pino()`: запись уходит в `stdout`.

Сигнатура: `log.info([объект], [сообщение, ...подстановки])`. Сообщение попадает в поле `msg`, объект — в корень записи. Поддерживаются подстановки `%s`, `%d`, `%j`, `%o`:

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false }, sink);
log.info("user %s has %d items", "ann", 3);
log.info({ a: 1 }, "with object %s", "x");
log.info("%j", { b: 2 });
show();
```

```text
{"level":30,"msg":"user ann has 3 items"}
{"level":30,"a":1,"msg":"with object x"}
{"level":30,"msg":"{\"b\":2}"}
```

## Уровни

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false, level: "warn" }, sink);
log.info("hidden");
log.warn("shown");
console.log(log.level, log.levelVal, log.isLevelEnabled("debug"));
console.log(pino.levels.values);
log.level = "debug";
log.debug("now shown");
show();
```

```text
warn 40 false
{ trace: 10, debug: 20, info: 30, warn: 40, error: 50, fatal: 60 }
{"level":40,"msg":"shown"}
{"level":20,"msg":"now shown"}
```

Уровни: `trace` 10, `debug` 20, `info` 30, `warn` 40, `error` 50, `fatal` 60 (и `silent`). Запись выводится, если её уровень не ниже `log.level`; уровень можно менять на ходу.

## Дочерние логгеры

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false }, sink);
const req = log.child({ reqId: "r-1" });
req.info("start");
req.child({ step: "db" }).info("query");
log.info("outside");
show();
```

```text
{"level":30,"reqId":"r-1","msg":"start"}
{"level":30,"reqId":"r-1","step":"db","msg":"query"}
{"level":30,"msg":"outside"}
```

`child` возвращает новый логгер: переданные поля (`bindings`) добавляются ко всем его записям. Дочерние логгеры вкладываются.

## Назначение вывода

```js
import pino from "pino";
import { Writable } from "node:stream";
const chunks = [];
const w = new Writable({ write(c, _e, cb) { chunks.push(c.toString().trim()); cb(); } });
const log = pino({ base: null, timestamp: false }, w);
log.info("to a stream");
console.log(chunks);
```

```text
[ '{"level":30,"msg":"to a stream"}' ]
```

Вторым аргументом принимается любой объект с `write` или поток; по умолчанию — `stdout`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md)
- Аналоги: [Python: structlog](../../../python/libraries/structlog/overview.ru.md)

## Источники

- [Pino: документация](https://getpino.io/#/docs/api)
- [Pino: Child loggers](https://getpino.io/#/docs/child-loggers)
- [Pino: Redaction](https://getpino.io/#/docs/redaction)
