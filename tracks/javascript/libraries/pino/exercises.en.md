---
title: "Exercises: Pino"
lang: en
track: javascript
kind: library
doc: exercises
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: Pino

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A record with context

**Task:** create a logger without the time and `pid`, write an `info` with the field `port: 3000` and the message `ready`; then a child logger with `reqId: "r1"` and a `handled` record.

**Expected result:** two JSON lines: `{"level":30,"port":3000,"msg":"ready"}` and `{"level":30,"reqId":"r1","msg":"handled"}`.

<details><summary>Hint</summary>

`base: null`, `timestamp: false`, `child`.

</details>

<details><summary>Solution</summary>

```js
import pino from "pino";

const out = [];
const log = pino({ base: null, timestamp: false }, { write: (s) => out.push(s.trimEnd()) });
log.info({ port: 3000 }, "ready");
log.child({ reqId: "r1" }).info("handled");
console.log(out.join("\n"));
```

```text
{"level":30,"port":3000,"msg":"ready"}
{"level":30,"reqId":"r1","msg":"handled"}
```

</details>

## 2. 🟡 No secrets

**Task:** log the object `{ user: "ann", password: "p", card: { number: "1234" } }` so that `password` and `card.number` do not get into the record (removed, not masked).

**Expected result:** `{"level":30,"user":"ann","card":{},"msg":"payment"}`.

<details><summary>Hint</summary>

`redact: { paths: [...], remove: true }`.

</details>

<details><summary>Solution</summary>

```js
import pino from "pino";

const out = [];
const log = pino(
  { base: null, timestamp: false, redact: { paths: ["password", "card.number"], remove: true } },
  { write: (s) => out.push(s.trimEnd()) },
);
log.info({ user: "ann", password: "p", card: { number: "1234" } }, "payment");
console.log(out[0]);
```

```text
{"level":30,"user":"ann","card":{},"msg":"payment"}
```

</details>

## 3. 🔴 An error with request context

**Task:** in a child logger with `reqId: "r9"` write the error `new Error("db down")` with the message `request failed`; show that the record has `reqId`, `err.message`, `err.type` and that the line parses back with `JSON.parse`.

**Expected result:** `r9 db down Error 50`.

<details><summary>Hint</summary>

`{ err }` and the standard serializer.

</details>

<details><summary>Solution</summary>

```js
import pino from "pino";

const out = [];
const log = pino({ base: null, timestamp: false }, { write: (s) => out.push(s) });
log.child({ reqId: "r9" }).error({ err: new Error("db down") }, "request failed");

const rec = JSON.parse(out[0]);
console.log(rec.reqId, rec.err.message, rec.err.type, rec.level);
```

```text
r9 db down Error 50
```

</details>
