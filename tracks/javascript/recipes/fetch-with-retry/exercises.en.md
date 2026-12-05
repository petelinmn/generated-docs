---
title: "Exercises: Fetch with retries"
lang: en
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

# Exercises: Fetch with retries

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 Status check

**Task:** write `getJson(url)` that throws an `HTTP <status>` error on `!res.ok`, otherwise returns the JSON.

**Expected result:** the error `HTTP 500` for a failing server and an object for a good one.

<details><summary>Hint</summary>

`res.ok`, `res.json()`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A Retry-After pause

**Task:** extend the retry: on status 429 with `Retry-After: 1` wait the given second and show that at least 1000 ms passed between attempts (check `>= 900`).

**Expected result:** `true`.

<details><summary>Hint</summary>

read `res.headers.get("retry-after")`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Do not retry POST

**Task:** make `POST` without an `idempotency-key` header not be retried on 503 and be retried with it. Show the number of server hits in both cases.

**Expected result:** `1` and `2`.

<details><summary>Hint</summary>

check `method` and the header before deciding on a retry.

</details>

<details><summary>Solution</summary>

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
