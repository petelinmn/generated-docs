---
title: "Logging and error handling: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Logging and error handling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An event travels from the application to a person. A loss at any stage makes the earlier ones useless.

```mermaid
flowchart LR
    E[Event] --> C[Collector] --> S[Store] --> R[Rules] --> A[Alert] --> P[Person or playbook]
```

## Reference

### Events from the OWASP cheat sheet

Input and output validation failures, authentication successes and failures, authorization failures, session management failures, application errors, start-up and shut-down, higher-risk actions (administration, access to sensitive data, import and export, uploads, deserialization).

### How journals are protected

| Threat | Measure |
|---|---|
| forged records | structured format, escaping |
| deletion | shipping out, append only |
| reading by outsiders | permissions, encryption, masking |
| overflow | quotas, rotation, length limits |

## Gotchas

### Masking by field name

A filter on `password` will not see a secret inside a connection string, a URL or an exception message. Writing only allowed fields is safer.

### An exception in the error handler

If the handler itself fails, the client may get details or an empty answer, and the record is lost. Keep it simple and test it.

### Different answers to different errors

"User not found" and "wrong password" reveal who is registered. So does a noticeable difference in response time.

### The log as a vector

Logs are viewed in a web interface: values from them must be encoded, or the administrator gets XSS.

## Trade-offs and alternatives

- Detailed logs help investigations but are costly and risky for personal data.
- Sampling saves money, but security events must not be sampled.
- Failing closed is safer but lowers availability: decide deliberately for each case.
- Immutable storage protects against forgery but complicates erasing personal data on request.

## Interview questions

**1. Which events must be logged?**

<details><summary>Answer</summary>

Sign-ins and failures, access refusals, administrator actions, rejected input.

</details>

**2. What must not be logged?**

<details><summary>Answer</summary>

Passwords, tokens, session identifiers, keys, card data, unneeded personal data.

</details>

**3. What does fail closed mean?**

<details><summary>Answer</summary>

When a check fails, access is denied.

</details>

**4. Why not show the stack to the user?**

<details><summary>Answer</summary>

It reveals versions, paths and sometimes data.

</details>

**5. How do you link a user's response to a log record?**

<details><summary>Answer</summary>

By a request or trace identifier.

</details>

**6. What is log injection?**

<details><summary>Answer</summary>

Input with line breaks forges records.

</details>

**7. Why ship logs elsewhere?**

<details><summary>Answer</summary>

Whoever breaks into the server cannot erase the traces.

</details>

**8. What is wrong with too frequent alerts?**

<details><summary>Answer</summary>

People stop reading them.

</details>

**9. How do you avoid revealing that an account exists?**

<details><summary>Answer</summary>

The same answer and similar timing in all cases.

</details>

**10. How do you notice identifier enumeration?**

<details><summary>Answer</summary>

By a spike of `403` and `404` from one user or address.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| format | structured, UTC, request identifier |
| secrets | do not record |
| check failure | refuse |
| response to client | generic with an identifier |
| reaction | alerts and a response plan |

## Related materials

- [Logging setup in Python](../../../python/recipes/logging-setup/overview.en.md)
- [Observability in the cloud](../../../cloud/modules/12-observability/overview.en.md)

## Sources

- [OWASP: Logging Vocabulary Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Vocabulary_Cheat_Sheet.html)
- [OWASP: Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
