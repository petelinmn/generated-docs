---
title: "Quiz: Access and security"
lang: en
track: graphql
kind: module
doc: quiz
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Access and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is authentication?

<details><summary>Answer</summary>

Identifying the user.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where to keep the request user?

<details><summary>Answer</summary>

In the context.

</details>

## 3. 🟢 At which stage was the deep query rejected?

<details><summary>Answer</summary>

Validation.

</details>

## 4. 🟢 What did Bob get instead of the email?

<details><summary>Answer</summary>

`null` and an error.

</details>

## 5. 🟡 The depth of the second query?

<details><summary>Answer</summary>

5.

</details>

## 6. 🟡 Why is a check in `Query.user` not enough?

<details><summary>Answer</summary>

There are other paths.

</details>

## 7. 🟡 What does a depth limit miss?

<details><summary>Answer</summary>

Aliases and big lists.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: rights by operation name

<details><summary>Answer</summary>

The client sets the name.

</details>

## 9. 🔴 The strongest defence for your own mobile client?

<details><summary>Answer</summary>

Trusted documents.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why may "forbidden" reveal data?

<details><summary>Answer</summary>

It confirms existence.

</details>
