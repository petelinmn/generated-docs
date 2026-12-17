---
title: "Pino"
lang: en
track: javascript
kind: library
doc: overview
slug: pino
part: 2
levels: [1, 2, 3, 4, 5]
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# Pino

🌐 [Русский](overview.ru.md) · **English**

> Pino is a fast Node.js logger: it writes each record as one JSON line and moves heavy processing into transports.

## In short

A log that programs read must be structured. Pino writes a JSON line per record: level, time, message and arbitrary fields. Child loggers add request context, `redact` hides secrets, transports ship records onward.

## Key ideas

- A record is JSON: `log.info({ port }, "listening")`.
- Levels are numeric: `trace` 10 … `fatal` 60; the threshold is set by `level`.
- `child({ ... })` adds fields to all records.
- `redact` hides secrets by paths.
- Errors are logged under the key `err`.
- Pretty output is for development only (`pino-pretty`), in production — raw JSON.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| A service whose logs a collection system gathers | pino |
| A five-line script | `console.log` |
| You need text logs with templates | another logger or `pino-pretty` in development |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | levels, the JSON line format, an object and a message, child loggers |
| [2. Advanced theory](advanced.en.md) | redacting secrets, error serializers, level formatting, mixin, custom levels, transports |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript pino level 6` |

## Related materials

- [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md)
- [13 · The event loop and concurrency](../../modules/13-event-loop-and-concurrency/overview.en.md)
- Analogues: [Python: structlog](../../../python/libraries/structlog/overview.en.md), [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)
- [19 · Performance and memory](../../modules/19-performance-and-memory/overview.en.md)
