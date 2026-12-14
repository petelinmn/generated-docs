---
title: "Secure development: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Secure development: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

SAST builds the data flow from an input source to a dangerous call and looks for sanitizing on the way. Hence errors in both directions: it does not recognise unfamiliar sanitizing and loses a path through reflection or a queue.

```mermaid
flowchart LR
    S[Source] --> V{Sanitizer on path?}
    V -->|no| K[Sink: report]
    V -->|yes| OK[No finding]
```

## Reference

### ASVS 5.0

OWASP Application Security Verification Standard is a list of verifiable requirements by chapter (encoding and sanitization, validation, authentication, sessions, authorization and more). Three levels: basic for any app, middle for most, highest for critical systems. It serves as requirements, a review checklist and the basis of a verification contract.

### Kinds of manual verification

| Kind | What the tester knows |
|---|---|
| black box | only the outside |
| grey box | accounts and part of the design |
| white box | code and architecture |

A penetration test, code review and bug bounty complement each other. Any testing needs written permission and a scope.

### How vulnerabilities are reported

The file `/.well-known/security.txt` (RFC 9116) tells researchers where to write. Coordinated disclosure allows time for a fix before publication.

## Gotchas

### Coverage is not security

Tests may execute the permission check line without ever trying a stranger.

### Priority by one CVSS score

CVSS does not know whether the vulnerability is reachable in your system. Consider reachability, the value of the data and signs of exploitation.

### Suppressions pile up

A `#pragma warning disable` without a reason gets copied into new files. Look for them in review.

### Security without an owner

If "everyone is responsible" for the threat model, nobody updates it.

## Trade-offs and alternatives

- Blocking the build on findings is reliable, but with a noisy tool it teaches people to bypass the check.
- A central security team goes deeper but is slower; "champions" in teams react faster.
- A yearly penetration test gives depth but cannot keep up with changes.
- A safe framework with right defaults works better than teaching every mistake.

## Interview questions

**1. How does SAST differ from DAST?**

<details><summary>Answer</summary>

SAST reads code, DAST tests the running app from outside.

</details>

**2. What is SCA?**

<details><summary>Answer</summary>

Composition analysis: dependencies, their vulnerabilities and licences.

</details>

**3. What does shift left mean?**

<details><summary>Answer</summary>

Moving checks to earlier stages of development.

</details>

**4. When should threat modelling be done?**

<details><summary>Answer</summary>

During design and on every significant change of trust boundaries.

</details>

**5. What is fuzzing?**

<details><summary>Answer</summary>

Feeding many random and mutated inputs in search of failures.

</details>

**6. What is ASVS?**

<details><summary>Answer</summary>

A standard of verifiable application security requirements with three levels.

</details>

**7. What to do with false positives?**

<details><summary>Answer</summary>

Tune rules, suppress with an explanation, do not switch everything off.

</details>

**8. How do you set priorities?**

<details><summary>Answer</summary>

Reachability, impact, value of the data, known exploitation.

</details>

**9. What to do after fixing a vulnerability?**

<details><summary>Answer</summary>

Add a test, find similar places, notify if needed and analyse the cause.

</details>

**10. Why `security.txt`?**

<details><summary>Answer</summary>

So that whoever finds a vulnerability knows where to report it.

</details>

## Cheat sheet

| Stage | Minimum |
|---|---|
| design | a one-page threat model |
| code | analyzers, review with attacker's questions |
| build | refusal tests, package audit, secrets |
| release | DAST on a test stand |
| operation | alerts and a reporting channel |

## Related materials

- [13 · Logging and error handling](../13-logging-and-errors/overview.en.md)
- [Integration tests in C#](../../../csharp/modules/17-testing-integration/overview.en.md)

## Sources

- [OWASP ASVS](https://asvs.owasp.org/)
- [RFC 9116: security.txt](https://www.rfc-editor.org/rfc/rfc9116)
- [OWASP: Code Review Guide](https://owasp.org/www-project-code-review-guide/)
