---
title: "Упражнения: HTTP-сервис на Node.js"
lang: ru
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

# Упражнения: HTTP-сервис на Node.js

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Эхо-сервер

**Задача:** поднимите сервер на свободном порту, который на `GET /echo?text=hi` отвечает JSON `{ "text": "hi" }`; проверьте запросом и закройте сервер.

**Ожидаемый результат:** `200 {"text":"hi"}`.

<details><summary>Подсказка</summary>

`new URL(req.url, "http://localhost")`, `searchParams.get`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Приём JSON

**Задача:** добавьте `POST /sum`: тело `{ "a": 1, "b": 2 }` → `{ "sum": 3 }`; неверный JSON → `400`, тело больше 100 байт → `413`.

**Ожидаемый результат:** `200`, `400`, `413`.

<details><summary>Подсказка</summary>

собирайте чанки, считайте размер, `try/catch` вокруг `JSON.parse`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Корректная остановка

**Задача:** сервер отвечает на `/slow` через 100 мс. Запустите запрос, во время его выполнения вызовите остановку (`close` + `closeIdleConnections`) и покажите, что медленный запрос завершился успешно, а новый запрос после остановки получает ошибку соединения.

**Ожидаемый результат:** `slow ok` и `refused`.

<details><summary>Подсказка</summary>

`server.close(cb)` ждёт активные запросы.

</details>

<details><summary>Решение</summary>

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
