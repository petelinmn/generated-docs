---
title: "Quiz: API security"
lang: en
track: application-security
kind: module
doc: quiz
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Quiz: API security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What comes first in OWASP API Security Top 10?

- A) injection
- B) Broken Object Level Authorization
- C) XSS
- D) weak encryption

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Find the error

```python
return user_row   # id, name, password_hash, is_admin
```

<details><summary>Answer</summary>

The whole database row goes out. An explicit field list is needed. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does an API key identify?

- A) a user
- B) an application
- C) a browser
- D) an object

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does the code print?

```python
print(max(1, min(1000000, 100)))
```

<details><summary>Answer</summary>

```text
100
```

The server limits the page size itself. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which status code is returned over the limit?

<details><summary>Answer</summary>

`429 Too Many Requests`. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What should be limited? Choose all

- [ ] A) request rate
- [ ] B) body size
- [ ] C) page size
- [ ] D) execution time

<details><summary>Answer</summary>

**A, B, C, D.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why does a limit key from a client header not work?

<details><summary>Answer</summary>

The client changes the header and gets a new limit. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How should a third-party API answer be treated?

<details><summary>Answer</summary>

As external input: check, limit, encode. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a request limit not enough for GraphQL?

<details><summary>Answer</summary>

One request may hold many operations through aliases. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is a webhook signature computed over the body bytes?

<details><summary>Answer</summary>

Re-serialization changes the bytes and the signature will not match. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What message size does gRPC .NET accept by default?

<details><summary>Answer</summary>

4 MB. → [Expert theory](expert.en.md)

</details>
