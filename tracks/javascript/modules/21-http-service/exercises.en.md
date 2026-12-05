---
title: "Exercises: An HTTP service on Node.js"
lang: en
track: javascript
kind: module
doc: exercises
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: An HTTP service on Node.js

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 An echo server

**Task:** start a server on a free port that answers `GET /echo?text=hi` with the JSON `{ "text": "hi" }`; check with a request and close the server.

**Expected result:** `200 {"text":"hi"}`.

<details><summary>Hint</summary>

`new URL(req.url, "http://localhost")`, `searchParams.get`.

</details>

<details><summary>Solution</summary>

```js
import http from "node:http";

const server = http.createServer((req, res) => {
  const url = new URL(req.url, "http://localhost");
  res.writeHead(200, { "content-type": "application/json" });
  res.end(JSON.stringify({ text: url.searchParams.get("text") }));
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const r = await fetch(`http://127.0.0.1:${server.address().port}/echo?text=hi`);
console.log(r.status, await r.text());
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
200 {"text":"hi"}
```

</details>

## 2. 🟡 Accepting JSON

**Task:** add `POST /sum`: the body `{ "a": 1, "b": 2 }` → `{ "sum": 3 }`; invalid JSON → `400`, a body bigger than 100 bytes → `413`.

**Expected result:** `200`, `400`, `413`.

<details><summary>Hint</summary>

collect chunks, count the size, `try/catch` around `JSON.parse`.

</details>

<details><summary>Solution</summary>

```js
import http from "node:http";

async function readJson(req, limit = 100) {
  const chunks = [];
  let size = 0;
  for await (const c of req) {
    size += c.length;
    if (size > limit) throw Object.assign(new Error("too large"), { status: 413 });
    chunks.push(c);
  }
  try {
    return JSON.parse(Buffer.concat(chunks).toString());
  } catch {
    throw Object.assign(new Error("bad json"), { status: 400 });
  }
}

const server = http.createServer(async (req, res) => {
  try {
    const { a, b } = await readJson(req);
    res.writeHead(200, { "content-type": "application/json" }).end(JSON.stringify({ sum: a + b }));
  } catch (e) {
    res.writeHead(e.status ?? 500).end(e.message);
  }
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}/sum`;
const status = async (body) => (await fetch(url, { method: "POST", body })).status;
console.log(await status('{"a":1,"b":2}'), await status("{x"), await status(JSON.stringify({ a: "x".repeat(200) })));
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
200 400 413
```

</details>

## 3. 🔴 Graceful shutdown

**Task:** the server answers `/slow` after 100 ms. Start a request, trigger shutdown during it (`close` + `closeIdleConnections`) and show that the slow request finished successfully while a new request after the shutdown gets a connection error.

**Expected result:** `slow ok` and `refused`.

<details><summary>Hint</summary>

`server.close(cb)` waits for active requests.

</details>

<details><summary>Solution</summary>

```js
import http from "node:http";

const server = http.createServer((req, res) => setTimeout(() => res.end("slow ok"), 100));
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const base = `http://127.0.0.1:${server.address().port}`;

const pending = fetch(`${base}/slow`).then((r) => r.text());
await new Promise((r) => setTimeout(r, 20));                       // the request is now in flight
const closed = new Promise((r) => server.close(r));
server.closeIdleConnections();

console.log(await pending);
await closed;
try {
  await fetch(base);
} catch {
  console.log("refused");
}
```

```text
slow ok
refused
```

</details>
