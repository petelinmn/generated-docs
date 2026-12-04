---
title: "Pino: basics"
lang: en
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

# Pino: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Node.js 24.15, pino 10.4.0 (ESM).

## Installation

```console
npm install pino
```

## Writing and the format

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

Here and below the output is captured into an array (`sink`), and `base: null, timestamp: false` remove `pid`, `hostname` and the time — otherwise the output would change from run to run. In an ordinary program `const log = pino()` is enough: the record goes to `stdout`.

The signature: `log.info([object], [message, ...substitutions])`. The message goes into the `msg` field, the object — into the record root. The substitutions `%s`, `%d`, `%j`, `%o` are supported:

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

## Levels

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

The levels: `trace` 10, `debug` 20, `info` 30, `warn` 40, `error` 50, `fatal` 60 (and `silent`). A record is printed if its level is not lower than `log.level`; the level can be changed on the fly.

## Child loggers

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

`child` returns a new logger: the passed fields (`bindings`) are added to all its records. Child loggers nest.

## The output destination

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

The second argument accepts any object with `write`, or a stream; the default is `stdout`.

## Related materials

- [Advanced theory](advanced.en.md)
- [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md)
- Analogues: [Python: structlog](../../../python/libraries/structlog/overview.en.md)

## Sources

- [Pino: API documentation](https://getpino.io/#/docs/api)
- [Pino: Child loggers](https://getpino.io/#/docs/child-loggers)
- [Pino: Redaction](https://getpino.io/#/docs/redaction)
