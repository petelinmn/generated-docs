---
title: "Quiz: httpx"
lang: en
track: python
kind: library
doc: quiz
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: httpx

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `client.get(...)` return on a 404 response?

- A) Raises `ConnectError`
- B) A `Response` with `status_code == 404`
- C) Raises `HTTPStatusError`
- D) `None`

<details><summary>Answer</summary>

**B.** `raise_for_status()` turns it into an error.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is httpx's default timeout?

- A) 30 seconds
- B) 1 second
- C) 5 seconds per phase
- D) No timeout

<details><summary>Answer</summary>

**C.** `Timeout(5.0)`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you pass `?q=python&page=2`?

- A) `json={...}`
- B) `data={...}`
- C) `headers={...}`
- D) `params={"q": "python", "page": 2}`

<details><summary>Answer</summary>

**D.** `params` is the query string.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is a `Client` better than `httpx.get` in a loop?

- A) A connection pool and shared settings
- B) `httpx.get` is async
- C) `httpx.get` does not support JSON
- D) No difference

<details><summary>Answer</summary>

**A.** Connection reuse.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you download a 2 GB file?

- A) Increase the timeout
- B) `client.stream(...)` and `iter_bytes()`
- C) `r.content`
- D) `r.json()`

<details><summary>Answer</summary>

**B.** The body is read in chunks.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What replaces the network in tests?

- A) A local server is required
- B) There is no way
- C) `httpx.MockTransport`
- D) `unittest.mock.patch("socket")`

<details><summary>Answer</summary>

**C.** The transport is the only I/O point.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you limit to 5 simultaneous requests in asyncio?

- A) `timeout=5`
- B) `retries=5`
- C) `http2=True`
- D) `asyncio.Semaphore(5)` around the request

<details><summary>Answer</summary>

**D.** Or `Limits(max_connections=5)`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does `HTTPTransport(retries=3)` retry?

- A) Only failed connections
- B) 5xx responses
- C) Read timeouts
- D) Everything

<details><summary>Answer</summary>

**A.** For 5xx — tenacity.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Does `except httpx.HTTPError` catch an error from `httpx2`?

- A) Only in async
- B) No, the classes are distinct
- C) Yes, it is one package
- D) Only with `alias_httpx()`

<details><summary>Answer</summary>

**B.** Different packages and imports.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why a 301 response with an empty body?

- A) HTTP/2 is needed
- B) A timeout
- C) Redirects are not followed by default
- D) The server is broken

<details><summary>Answer</summary>

**C.** `follow_redirects=True`.
→ [Expert theory](expert.en.md)

</details>
