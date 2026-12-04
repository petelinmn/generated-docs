---
title: "Quiz: Pino"
lang: en
track: javascript
kind: library
doc: quiz
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Pino

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In what format does pino write a record?

- A) Multi-line YAML
- B) One JSON line
- C) Space-separated text
- D) XML

<details><summary>Answer</summary>

**B.** That is how programs read the log.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `log.debug("x")` print at `level: "info"`?

- A) A warning
- B) An error
- C) Nothing
- D) A record `x`

<details><summary>Answer</summary>

**C.** A record below the threshold is not printed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is `child({ reqId })` for?

- A) A new level
- B) A new file
- C) A copy without fields
- D) A field in all records of the child logger

<details><summary>Answer</summary>

**D.** That is how request context is passed on.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What number is the `error` level?

- A) 50
- B) 30
- C) 40
- D) 60

<details><summary>Answer</summary>

**A.** `warn` is 40, `fatal` 60.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you hide the `password` field?

- A) Impossible
- B) `redact: ["password"]`
- C) `hide: true`
- D) `level: "silent"`

<details><summary>Answer</summary>

**B.** `remove: true` removes the key entirely.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Under which key do you log an error to get `stack`?

- A) `e`
- B) Any
- C) `err`
- D) `error`

<details><summary>Answer</summary>

**C.** The standard serializer is bound to `err`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `mixin` do?

- A) Mixes levels
- B) Enables a transport
- C) Hides secrets
- D) Adds fields to every record

<details><summary>Answer</summary>

**D.** It is called for each record.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where does a transport run?

- A) In a separate thread (`worker_threads`)
- B) On the main thread
- C) In the browser
- D) In another container

<details><summary>Answer</summary>

**A.** The main thread does not spend time on formatting.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why can `log.debug(expensive())` be costly with `debug` off?

- A) Because of `redact`
- B) The argument is evaluated before the call
- C) Pino writes it anyway
- D) Because of the transport

<details><summary>Answer</summary>

**B.** Check `isLevelEnabled`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `pino-pretty` not for production?

- A) It does not support Node.js
- B) It hides errors
- C) It slows things down and breaks machine processing
- D) It is paid

<details><summary>Answer</summary>

**C.** In production raw JSON is written.
→ [Expert theory](expert.en.md)

</details>
