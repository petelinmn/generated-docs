---
title: "Pino: advanced"
lang: en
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

# Pino: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15, pino 10.4.0.

## Redacting secrets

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

`redact` takes a list of paths (with `*` for any key at a level) or an object `{ paths, censor, remove }`. By default the value is replaced with `[Redacted]`; `remove: true` deletes the key. Only the listed paths are hidden — this does not replace the discipline of "do not log secrets".

## Errors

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

Log an error object under the key `err`: the standard serializer turns it into `type`, `message`, `stack`. If you pass an `Error` as the first argument, it is serialized too.

## Serializers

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

`serializers: { user: fn }` transforms the `user` field before writing — keep only what is needed.

## Formatting and mixin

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

- `formatters.level` changes the level's shape; `base` — constant fields (by default `pid` and `hostname`); `messageKey` — the name of the message field.
- `timestamp` is a function returning a JSON fragment; `timestamp: false` turns the time off.
- `mixin()` is called for each record and its fields are added to the record (for example a trace id).

## Bindings and custom levels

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

If a child logger repeats a key of the base fields, the line will contain **two identical keys**; `JSON.parse` keeps the last one. Custom levels are set with `customLevels`.

## Transports

`pino.transport({ target: "pino-pretty" })` runs the handler in a **separate thread** (`worker_threads`) so the main thread does not spend time on formatting and network output; `pino.multistream` writes to several destinations. For development use `pino-pretty`, for production — write to `stdout` and collect with an external agent.

> ⚠️ Check: the specific transport targets (`pino-pretty`, `pino/file`, `pino-roll`) and their parameters were not run in this material; check the transport documentation before use.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [Python: structlog](../../../python/libraries/structlog/overview.en.md)

## Sources

- [Pino: API](https://getpino.io/#/docs/api)
- [Pino: Redaction](https://getpino.io/#/docs/redaction)
- [Pino: Transports](https://getpino.io/#/docs/transports)
