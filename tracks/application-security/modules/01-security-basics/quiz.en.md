---
title: "Quiz: security basics and threat modelling"
lang: en
track: application-security
kind: module
doc: quiz
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: security basics and threat modelling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where must input be checked?

- A) in the browser
- B) on the server that receives the data
- C) only in the database
- D) nowhere, if the client is our own

<details><summary>Answer</summary>

**B.** A browser check is bypassed with a direct request (A), a check only in the database is too late (C), our own client can be replaced (D). → [Basics](basics.en.md)

</details>

## 2. 🟢 A user changed the price of a product in a request. Which STRIDE letter is it?

- A) S
- B) T
- C) I
- D) D

<details><summary>Answer</summary>

**B**, tampering: data is altered. S is spoofing, I is disclosure, D is denial of service. → [Basics](basics.en.md)

</details>

## 3. 🟢 Select all correct statements

- [ ] A) An allowlist is more reliable than a denylist
- [ ] B) A hidden address replaces authorization
- [ ] C) An application should get minimal rights in the database
- [ ] D) Input validation replaces parameterized queries

<details><summary>Answer</summary>

**A, C.** An address will leak (B); valid data contains quotes too (D). → [Basics](basics.en.md)

</details>

## 4. 🟡 What does this code print?

```csharp
Console.WriteLine(Regex.IsMatch("admin\n", "^[a-z]+$"));
Console.WriteLine(Regex.IsMatch("admin\n", @"\A[a-z]+\z"));
```

<details><summary>Answer</summary>

```text
True
False
```

`$` matches before a trailing newline, `\z` only at the very end. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Find the bug

```csharp
var allowed = true;
try { allowed = permissions.Check(user, action); }
catch (TimeoutException) { logger.LogWarning("permission service is down"); }
if (allowed) Execute(action);
```

<details><summary>Answer</summary>

When the service fails, `allowed` stays `true`: fail open. The initial value must be `false`, and an error must lead to a refusal. → [Basics](basics.en.md)

</details>

## 6. 🟡 What is mass assignment?

- A) many requests in a row
- B) a client fills object fields it must not change
- C) a memory overflow
- D) copying a database

<details><summary>Answer</summary>

**B.** The defence is a separate request type with the allowed fields. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A vulnerability got CVSS 9.8. What does it mean?

- A) you have already been broken into
- B) the vulnerability is severe; the risk for your system must be assessed separately
- C) the likelihood of an attack is 98%
- D) it is a type of weakness from the CWE catalogue

<details><summary>Answer</summary>

**B.** CVSS is a severity scale from 0 to 10, not a probability and not a type. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does this code print?

```csharp
Console.WriteLine(Enum.TryParse<Role>("42", out var r) + " " + r + " " + Enum.IsDefined(r));

enum Role { User, Admin }
```

<details><summary>Answer</summary>

```text
True 42 False
```

`TryParse` accepts any number that fits the underlying type. → [Expert](expert.en.md)

</details>

## 9. 🔴 Why is a permission check through `assert` in Python dangerous?

<details><summary>Key points of a good answer</summary>

- `python -O` removes every `assert`;
- the check disappears without errors;
- an `if` with an exception or a refusal is needed.

→ [Expert](expert.en.md)

</details>

## 10. 🟡 Open question: name three threats for an avatar upload form

<details><summary>Key points of a good answer</summary>

- D: a huge file or many of them — limits;
- T/E: executable content disguised as a picture — content checks, storage outside the code;
- T: a file name with `../` — your own name on the server;
- I: someone else's avatar by guessing the identifier — permission check.

→ [Advanced](advanced.en.md)

</details>
