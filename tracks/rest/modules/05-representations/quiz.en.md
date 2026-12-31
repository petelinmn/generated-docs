---
title: "Quiz: 05 · Representations"
lang: en
track: rest
kind: module
doc: quiz
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Representations

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 With which header does a client ask for a response format?

- A) `Content-Type`
- B) `Accept`
- C) `Allow`
- D) `Vary`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 The server cannot return XML. Code?

- A) `404`
- B) `406`
- C) `415`
- D) `501`

<details><summary>Answer</summary>

**B.** `415` is about the request body. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does this code print?

```javascript
console.log(JSON.parse('{"id": 9007199254740993}').id);
```

<details><summary>Answer</summary>

```text
9007199254740992
```

An integer above 2^53 − 1 is not stored exactly. → [Basics](basics.en.md)

</details>

## 4. 🟢 The best notation of an amount:

- A) `1290.00`
- B) `"1290 rub."`
- C) `{"amount": "1290.00", "currency": "RUB"}`
- D) `{"amount": 1290.0000001}`

<details><summary>Answer</summary>

**C.** An exact value and a currency. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does Accept: text/csv;q=0, */* mean?

- A) CSV only
- B) anything but CSV
- C) nothing
- D) CSV preferred

<details><summary>Answer</summary>

**B.** A specific range with `q=0` excludes the format. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which changes break clients?

- [ ] A) a number became a string
- [ ] B) a new optional field was added
- [ ] C) a top-level array was replaced with an object
- [ ] D) a field was renamed

<details><summary>Answer</summary>

**A, C, D.** Clients must ignore a new field. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is Vary: Accept-Language for?

<details><summary>Answer</summary>

So that a cache does not serve a response in one language to a client that asked for another. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does Content-Encoding: br change?

- A) the content type
- B) compression of the transferred bytes
- C) the language
- D) the character encoding

<details><summary>Answer</summary>

**B.** `Content-Type` stays the same. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does Python print?

```python
import json
print(json.dumps(float("nan")))
```

<details><summary>Answer</summary>

```text
NaN
```

The result is not JSON; `allow_nan=False` is needed. → [Expert](expert.en.md)

</details>

## 10. 🔴 Why are duplicate keys dangerous?

<details><summary>Answer</summary>

Different parsers take different values, and a check at a gateway can be bypassed. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: when to add a second format?

<details><summary>Key points of a good answer</summary>

- There is a real consumer.
- The format is covered by tests.
- It is decided what to do with nesting and with `406`.

</details>
