---
title: "Quiz: supply chain and artifacts"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
status: draft
updated: 2026-12-15
---

# Quiz: supply chain and artifacts

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is more reliable for referencing an image?

- A) tag `latest`
- B) digest
- C) repository name
- D) date

<details><summary>Answer</summary>

**B.** A content hash.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is an SBOM?

- A) a password
- B) a certificate
- C) a log
- D) a list of software components

<details><summary>Answer</summary>

**D.** CycloneDX, SPDX.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an artifact's signature confirm?

- A) who released it and that it is unchanged
- B) that there are no vulnerabilities
- C) that it is fast
- D) that it is free

<details><summary>Answer</summary>

**A.** The source, not the quality.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What will one space in an artifact change?

- A) nothing
- B) only the size
- C) the whole digest
- D) only the name

<details><summary>Answer</summary>

**C.** Verified.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is a lock file for?

- A) speed up the network
- B) pin dependency versions
- C) encryption
- D) a log

<details><summary>Answer</summary>

**B.** With hashes — the content too.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does a policy check in provenance?

- A) colour
- B) size
- C) the builder, source and digest
- D) language

<details><summary>Answer</summary>

**C.** `laptop` rejected.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to defend against internal dependency confusion?

- A) bind internal names to the internal registry
- B) take the highest version
- C) disable lock files
- D) publish everything publicly

<details><summary>Answer</summary>

**A.** `safe: internal`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is SLSA?

- A) a language
- B) a vulnerability database
- C) a network protocol
- D) build maturity levels for artifacts

<details><summary>Answer</summary>

**D.** The basis is provenance.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where to verify an image signature?

- A) only at the developer
- B) at cluster admission
- C) never
- D) in the log

<details><summary>Answer</summary>

**B.** An admission policy.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Why an isolated build?

- A) pretty
- B) speeds up
- C) so that compromising one build does not affect others and the result is reproducible
- D) not needed

<details><summary>Answer</summary>

**C.** An ephemeral environment.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What ensures the authenticity of provenance?

- A) file size
- B) file name
- C) date
- D) the builder's signature

<details><summary>Answer</summary>

**D.** Not the content itself.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why can an SBOM miss a component?

- A) transitive, statically linked and system packages
- B) it is always complete
- C) because of size
- D) because of the signature

<details><summary>Answer</summary>

**A.** Depends on the tool.
→ [Expert](expert.en.md)

</details>
