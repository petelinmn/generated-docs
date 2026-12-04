---
title: "Упражнения: Pino"
lang: ru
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

# Упражнения: Pino

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Запись с контекстом

**Задача:** создайте логгер без времени и `pid`, запишите `info` с полем `port: 3000` и сообщением `ready`; затем дочерний логгер с `reqId: "r1"` и запись `handled`.

**Ожидаемый результат:** две JSON-строки: `{"level":30,"port":3000,"msg":"ready"}` и `{"level":30,"reqId":"r1","msg":"handled"}`.

<details><summary>Подсказка</summary>

`base: null`, `timestamp: false`, `child`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Без секретов

**Задача:** залогируйте объект `{ user: "ann", password: "p", card: { number: "1234" } }` так, чтобы `password` и `card.number` не попали в запись (удалены, а не замаскированы).

**Ожидаемый результат:** `{"level":30,"user":"ann","card":{},"msg":"payment"}`.

<details><summary>Подсказка</summary>

`redact: { paths: [...], remove: true }`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Ошибка с контекстом запроса

**Задача:** в дочернем логгере с `reqId: "r9"` запишите ошибку `new Error("db down")` с сообщением `request failed`; покажите, что в записи есть `reqId`, `err.message`, `err.type` и что строка читается обратно через `JSON.parse`.

**Ожидаемый результат:** `r9 db down Error 50`.

<details><summary>Подсказка</summary>

`{ err }` и стандартный сериализатор.

</details>

<details><summary>Решение</summary>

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
