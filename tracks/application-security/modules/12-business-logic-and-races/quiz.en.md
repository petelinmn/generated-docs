---
title: "Quiz: business logic and races"
lang: en
track: application-security
kind: module
doc: quiz
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: business logic and races

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where should the final price be computed?

- A) in the browser
- B) on the server from its own data
- C) in a cookie
- D) in the address

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
print(sum(500 * q for q in [3, -2]))
```

<details><summary>Answer</summary>

```text
500
```

Without a range check a negative quantity reduces the total. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you forbid shipping an unpaid order?

<details><summary>Answer</summary>

Check on the server that the state transition is allowed. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Find the error

```python
if get_balance(user) >= amount:
    subtract(user, amount)
```

<details><summary>Answer</summary>

A race between the check and the change. A conditional `UPDATE` or a lock is needed. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What guarantees "at most one" most reliably?

- A) a `SELECT` check before `INSERT`
- B) a unique index
- C) a button disabled after a click
- D) a `lock` in the app

<details><summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why an idempotency key?

<details><summary>Answer</summary>

So that repeating a request does not perform the action a second time. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `WHERE id = 1 AND balance >= 80` check?

<details><summary>Answer</summary>

That funds are sufficient at the moment of the change; the number of changed rows tells the result. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Does `lock` help with several instances? Choose the right one

- A) yes
- B) no

<details><summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `unchecked(500 * 8_589_935)` give for `int`?

<details><summary>Answer</summary>

```text
204
```

→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is write skew?

<details><summary>Answer</summary>

Transactions change different rows based on a common stale condition. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is money not stored in `float`?

<details><summary>Answer</summary>

A binary fraction cannot represent decimal amounts exactly. → [Expert theory](expert.en.md)

</details>
