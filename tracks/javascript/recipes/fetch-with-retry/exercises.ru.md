---
title: "Упражнения: Fetch с повторами"
lang: ru
track: javascript
kind: recipe
doc: exercises
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Упражнения: Fetch с повторами

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Проверка статуса

**Задача:** напишите `getJson(url)`, которая бросает ошибку `HTTP <статус>` при `!res.ok`, иначе возвращает JSON.

**Ожидаемый результат:** ошибка `HTTP 500` для сбойного сервера и объект для успешного.

<details><summary>Подсказка</summary>

`res.ok`, `res.json()`.

</details>

<details><summary>Решение</summary>

```js
import http from "node:http";

async function getJson(url) {
  const res = await fetch(url, { signal: AbortSignal.timeout(2000) });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  return res.json();
}

const server = http.createServer((req, res) => {
  if (req.url === "/bad") return res.writeHead(500).end();
  res.writeHead(200, { "content-type": "application/json" }).end('{"a":1}');
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const base = `http://127.0.0.1:${server.address().port}`;
console.log(await getJson(`${base}/good`));
await getJson(`${base}/bad`).catch((e) => console.log(e.message));
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
{ a: 1 }
HTTP 500
```

</details>

## 2. 🟡 Пауза по Retry-After

**Задача:** расширьте повтор: при статусе 429 с заголовком `Retry-After: 1` дождитесь указанной секунды и покажите, что между попытками прошло не менее 1000 мс (проверка `>= 900`).

**Ожидаемый результат:** `true`.

<details><summary>Подсказка</summary>

прочитайте `res.headers.get("retry-after")`.

</details>

<details><summary>Решение</summary>

```js
import http from "node:http";

let n = 0;
const server = http.createServer((req, res) => {
  if (n++ === 0) return res.writeHead(429, { "retry-after": "1" }).end();
  res.end("ok");
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}`;

const t0 = Date.now();
let res = await fetch(url);
if (res.status === 429) {
  await new Promise((r) => setTimeout(r, Number(res.headers.get("retry-after")) * 1000));
  res = await fetch(url);
}
console.log(res.status, Date.now() - t0 >= 900);
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
200 true
```

</details>

## 3. 🔴 Не повторять POST

**Задача:** сделайте так, чтобы `POST` без заголовка `idempotency-key` не повторялся при 503, а с ним — повторялся. Покажите число обращений к серверу в обоих случаях.

**Ожидаемый результат:** `1` и `2`.

<details><summary>Подсказка</summary>

проверка `method` и заголовка до решения о повторе.

</details>

<details><summary>Решение</summary>

```js
import http from "node:http";

let hits = 0;
const server = http.createServer((req, res) => res.writeHead(++hits === 2 ? 200 : 503).end());
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}`;

async function post(headers) {
  hits = 0;
  let res = await fetch(url, { method: "POST", headers });
  if (res.status === 503 && headers["idempotency-key"]) res = await fetch(url, { method: "POST", headers });
  return hits;
}
console.log(await post({}), await post({ "idempotency-key": "k1" }));
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
1 2
```

</details>
