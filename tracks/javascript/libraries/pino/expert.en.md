---
title: "Pino: expert"
lang: en
track: javascript
kind: library
doc: expert
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Pino: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15, pino 10.4.0.

## Reference

| Area | Features |
|---|---|
| Creation | `pino(options, destination)`, `pino.destination`, `pino.transport`, `pino.multistream` |
| Write methods | `trace`, `debug`, `info`, `warn`, `error`, `fatal`, `silent` |
| Options | `level`, `base`, `timestamp`, `messageKey`, `formatters`, `serializers`, `redact`, `mixin`, `customLevels`, `useOnlyCustomLevels`, `transport` |
| Logger | `child`, `bindings`, `setBindings`, `isLevelEnabled`, `level`, `levelVal`, `flush` |
| Utilities | `pino.levels`, `pino.stdSerializers`, `pino.symbols` |

```js
import pino from "pino";
console.log(["child", "bindings", "flush", "isLevelEnabled", "setBindings"].filter((n) => typeof pino()[n] !== "function"));
console.log(["destination", "transport", "multistream", "stdSerializers", "levels", "symbols"].map((n) => [n, n in pino]).filter(([, ok]) => !ok));
```

```text
[]
[]
```

Empty arrays — all the listed members exist in version 10.4.0.

## Internals

The logger builds the record as a string directly (without first formatting the object into a tree) and writes it to the destination. The level is checked before building: disabled methods are replaced with empty functions, so `log.debug(...)` at level `info` costs almost nothing. Transports run in a `worker_threads` thread: the main thread hands over the string and keeps working.

## Gotchas

- **Arguments are evaluated before the call.** `log.debug(expensive())` computes `expensive()` even when the level is off; check `isLevelEnabled` or pass a function through `mixin`.
- **An error not under the key `err`** will not get `stack`: pass `{ err }`.
- **`redact` hides only the listed paths**: a secret in another field or in the message text stays in the record.
- **Asynchronous writing** (a transport, a non-blocking destination) on abrupt termination may lose the last records: wait for the write (`flush`) before exiting.
- **The numeric level** is not a string: for humans use `formatters.level`.
- **`pino-pretty` in production** slows the application and breaks machine processing.

## Trade-offs and alternatives

- **Winston** — more flexible in formats and transports but slower; **Bunyan** — a predecessor with a similar idea; **`console`** — no levels or structure.
- **OpenTelemetry logs** — the standard for linking logs with traces; pino can be connected through an integration.
- **Collecting without a logger**: writing `console.log(JSON.stringify(...))` is simple, but has no levels, `redact` or speed.

## Interview questions

<details><summary>1. In what format does pino write records?</summary>

One line — one JSON object: `level`, `time`, `pid`, `hostname`, `msg` and your fields.

→ [basics](basics.en.md#writing-and-the-format)

</details>

<details><summary>2. What are the numeric level values?</summary>

`trace` 10, `debug` 20, `info` 30, `warn` 40, `error` 50, `fatal` 60; a record is printed if its level ≥ the logger level.

→ [basics](basics.en.md#levels)

</details>

<details><summary>3. How do you add fields to all records of a request?</summary>

`child({ reqId })`: the `bindings` fields go into every record of the child logger.

→ [basics](basics.en.md#child-loggers)

</details>

<details><summary>4. How do you keep passwords out of the log?</summary>

The `redact` option with paths (`password`, `user.token`, `headers.*.secret`); `remove: true` deletes the key rather than masking.

→ [advanced](advanced.en.md#redacting-secrets)

</details>

<details><summary>5. How do you log an error correctly?</summary>

Under the key `err`: `log.error({ err }, "msg")` — the standard serializer adds `type`, `message`, `stack`.

→ [advanced](advanced.en.md#errors)

</details>

<details><summary>6. Why is pino fast?</summary>

Minimal work on the main thread: serializing a string without formatting; heavy things (pretty output, shipping) go to a transport — a separate thread or process.

→ [expert](expert.en.md#internals)

</details>

<details><summary>7. How does `pino-pretty` differ from production output?</summary>

It reads JSON and prints it nicely for development; in production you write raw JSON and process it with an external collector.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>8. What does `formatters.level` do?</summary>

Changes the shape of the level field (for example a string instead of a number); the number by default is handy for comparison.

→ [advanced](advanced.en.md#formatting-and-mixin)

</details>

<details><summary>9. What does `mixin` do?</summary>

A function whose fields are added to every record (for example a trace id); it is called for each record.

→ [advanced](advanced.en.md#formatting-and-mixin)

</details>

<details><summary>10. What about `console.log("%s", x)`-style templates?</summary>

Pino supports `%s`, `%d`, `%j`, `%o` in the message, but structured fields are preferable.

→ [basics](basics.en.md#writing-and-the-format)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- Analogues: [Python: structlog](../../../python/libraries/structlog/overview.en.md), [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)

## Sources

- [Pino: API](https://getpino.io/#/docs/api)
- [Pino: Best practices](https://getpino.io/#/docs/help)
- [Node.js: worker_threads](https://nodejs.org/api/worker_threads.html)
