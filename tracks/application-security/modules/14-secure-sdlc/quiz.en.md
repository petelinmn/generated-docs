---
title: "Quiz: secure development"
lang: en
track: application-security
kind: module
doc: quiz
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Quiz: secure development

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When is a design mistake cheapest to fix?

- A) after a breach
- B) during design
- C) before release
- D) in operation

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which test matters more for access control?

- A) the owner reads their object
- B) a stranger is refused
- C) the page opens
- D) the button is visible

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What will a scanner usually not find?

<details><summary>Answer</summary>

Business logic and object permission mistakes: it does not know the rules. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Which analyses code without running it?

- A) DAST
- B) SAST
- C) fuzzing
- D) penetration test

<details><summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How are the .NET analyzer security rules turned on?

<details><summary>Answer</summary>

The `AnalysisModeSecurity=All` property. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why a fixed seed in fuzzing?

<details><summary>Answer</summary>

So that a finding can be reproduced. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Find the error

```python
length = data[0]
checksum = data[1 + length]
```

<details><summary>Answer</summary>

The length field is trusted without checking the data size. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is SCA? Choose the right one

- A) dependency checking
- B) style checking
- C) port scanning

<details><summary>Answer</summary>

**A.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 How many levels does ASVS have?

<details><summary>Answer</summary>

Three. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Is CVSS enough for priority?

<details><summary>Answer</summary>

No: reachability, value of the data and signs of exploitation are needed. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Where does a researcher look for a contact to report a vulnerability?

<details><summary>Answer</summary>

In `/.well-known/security.txt`. → [Expert theory](expert.en.md)

</details>
