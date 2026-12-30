---
title: "Quiz: Caching and service workers"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Caching and service workers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `max-age=60` mean?

- A) delete after 60 s
- B) the response is fresh for 60 s
- C) repeat the request every 60 s
- D) wait 60 s for a response

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What to do with HTML?

<details><summary>Answer</summary>

`no-cache`.

</details>

## 3. 🟢 Where does a service worker work?

<details><summary>Answer</summary>

Over HTTPS and on `localhost`.

</details>

## 4. 🟢 What does `immutable` with a hashed name give?

<details><summary>Answer</summary>

No repeated checks.

</details>

## 5. 🟡 What status does `fetch` see on a 304 revalidation?

<details><summary>Answer</summary>

200 with the body from the cache.

</details>

## 6. 🟡 What does a user see with cache first after a price change?

<details><summary>Answer</summary>

The old price.

</details>

## 7. 🟡 Select the correct statements

- [ ] A) `no-cache` forbids storing.
- [ ] B) `private` forbids shared caches.
- [ ] C) A worker always keeps global variables.
- [ ] D) Offline work needs resources cached in advance.

<details><summary>Answer</summary>

**B, D.**

</details>

## 8. 🟡 Find the mistake: `cache.put(req, res); return res;`

<details><summary>Answer</summary>

`res.clone()` is needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a new `sw.js` not take effect at once?

<details><summary>Answer</summary>

It waits for controlled pages to close.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A broken worker was released. What to do?

<details><summary>Key points of a good answer</summary>

- release an "empty" worker with `skipWaiting`, cache clearing and unregistration;
- do not cache `sw.js` for long.

</details>
