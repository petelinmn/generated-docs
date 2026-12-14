---
title: "Quiz: dependencies and supply chain"
lang: en
track: application-security
kind: module
doc: quiz
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: dependencies and supply chain

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a CVE?

- A) a build tool
- B) an identifier of a vulnerability
- C) an SBOM format
- D) a signature algorithm

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `NU1903` mean?

<details><summary>Answer</summary>

A package with a known high severity vulnerability. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 There is no fixed version of a package. What is sensible?

- A) do nothing
- B) assess whether the vulnerability is reachable, then restrict or replace
- C) remove the scanner
- D) use `latest`

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Which CI command installs exactly what `package-lock.json` says?

<details><summary>Answer</summary>

`npm ci`. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does a matching hash guarantee? Choose all

- [ ] A) the file is the same as when pinned
- [ ] B) it has no vulnerabilities
- [ ] C) it was not substituted on the way

<details><summary>Answer</summary>

**A, C.** → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A package with your internal one's name appeared in a public registry. What is the attack called?

<details><summary>Answer</summary>

Dependency confusion. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why an SBOM when a new vulnerability is announced?

<details><summary>Answer</summary>

To find quickly where the affected component is used. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why pin an image by digest?

<details><summary>Answer</summary>

A tag can be reassigned; a digest is determined by the content. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does a signature protect against a stolen publisher key?

<details><summary>Answer</summary>

No: the signature will be valid. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does Package Source Mapping give?

<details><summary>Answer</summary>

A package with a given name is taken only from the stated source. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Does the absence of a CVE mean a package is safe?

<details><summary>Answer</summary>

No: vulnerabilities may not have been found, or the package is abandoned. → [Expert theory](expert.en.md)

</details>
