---
title: "Quiz: 06 · Errors"
lang: en
track: rest
kind: module
doc: quiz
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · Errors

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The content type of Problem Details:

- A) `application/json`
- B) `application/problem+json`
- C) `text/error`
- D) `application/error+json`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Which field does a client branch on?

- A) `detail`
- B) `title`
- C) `type`
- D) `instance`

<details><summary>Answer</summary>

**C.** It is stable; texts may change. → [Basics](basics.en.md)

</details>

## 3. 🟢 What will the learning server answer on a fresh start?

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 4}'
```

<details><summary>Answer</summary>

```text
HTTP/1.1 409 Conflict
```

The type is `out-of-stock`, `available` equals 3. → [Basics](basics.en.md)

</details>

## 4. 🟢 The request body is unfinished JSON. Code?

- A) `400`
- B) `409`
- C) `422`
- D) `500`

<details><summary>Answer</summary>

**A.** The body cannot be parsed. → [Basics](basics.en.md)

</details>

## 5. 🟡 What is appropriate in a 500 response?

- A) a stack trace
- B) SQL text
- C) an identifier for searching the log
- D) the server version

<details><summary>Answer</summary>

**C.** The rest reveals the structure of the system. → [Basics](basics.en.md)

</details>

## 6. 🟡 Select the responses after which a retry with a pause is appropriate

- [ ] A) `429`
- [ ] B) `503`
- [ ] C) `422`
- [ ] D) `404`

<details><summary>Answer</summary>

**A, B.** The others will not change without a new request. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 When to introduce a new type?

<details><summary>Answer</summary>

When a client has to behave differently. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a client do with an unfamiliar extension?

- A) crashes
- B) ignores it
- C) repeats the request
- D) considers it success

<details><summary>Answer</summary>

**B.** RFC 9457 requires this. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```python
if body.get("sku") not in catalogue:  # catalogue is a dict
    return problem(422)
```

<details><summary>Answer</summary>

If `sku` is a list or an object, there will be `TypeError` and `500`. Check the type first. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does a type equal to about:blank mean?

<details><summary>Answer</summary>

The problem describes nothing beyond the status code. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: why do errors come in different formats although there is one handler?

<details><summary>Key points of a good answer</summary>

- Some responses are built by the framework, a proxy or a gateway.
- They do not pass through the application handler.
- Every layer has to be configured and the client checked against a foreign `Content-Type`.

</details>
