---
title: "Quiz: logging and error handling"
lang: en
track: application-security
kind: module
doc: quiz
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: logging and error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What must not be written to a log? Choose all

- [ ] A) a password
- [ ] B) a session token
- [ ] C) the event time
- [ ] D) a connection string with a password

<details><summary>Answer</summary>

**A, B, D.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What should the user get on an internal error?

- A) a stack trace
- B) a generic text and an identifier
- C) the SQL text
- D) `200`

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Find the error

```python
try:
    return check(user)
except Exception:
    return True
```

<details><summary>Answer</summary>

When the check fails, access opens. It must refuse. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Why structured logs?

<details><summary>Answer</summary>

Fields can be searched and masked, and input cannot forge records. → [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is in a ProblemDetails body in production by default?

<details><summary>Answer</summary>

`type`, `title`, `status`, `traceId` — without the exception message. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a "3 events in 60 seconds" rule print for times 0, 10, 20, 100?

<details><summary>Answer</summary>

```text
[False, False, True, False]
```

→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is a local log file not enough?

<details><summary>Answer</summary>

It can be erased or lost together with the machine. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to do when the authorization service times out?

- A) let the request through
- B) refuse
- C) grant administrator rights

<details><summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a difference between "no such user" and "wrong password" dangerous?

<details><summary>Answer</summary>

It allows accounts to be enumerated. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Can viewing logs lead to XSS?

<details><summary>Answer</summary>

Yes, if the interface prints values without encoding. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What must not be sampled away?

<details><summary>Answer</summary>

Security and audit events. → [Expert theory](expert.en.md)

</details>
