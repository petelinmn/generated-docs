---
title: "Quiz: secrets and configuration"
lang: en
track: application-security
kind: module
doc: quiz
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: secrets and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A key was committed and removed by the next commit. What comes first?

- A) nothing: the file is gone
- B) revoke and replace the key
- C) rename the repository
- D) add the file to `.gitignore`

<details><summary>Answer</summary>

**B.** The value stays in history and may have been read. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where to keep a secret during .NET development?

- A) in `appsettings.json` in git
- B) in user secrets
- C) in a constant
- D) in the branch name

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is the `Development` environment dangerous on a production server?

<details><summary>Answer</summary>

Error pages show internal messages and the stack. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `config.GetDebugView()` print for the key `Db:Password`?

<details><summary>Answer</summary>

The value in plain text together with the provider name. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does a managed identity give?

<details><summary>Answer</summary>

Temporary tokens without storing long-lived secrets. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where does a secret stay visible? Choose all

- [ ] A) in `ENV` of an image
- [ ] B) in process arguments
- [ ] C) in frontend JavaScript
- [ ] D) in a secret store with permission checks

<details><summary>Answer</summary>

**A, B, C.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `nosniff`?

<details><summary>Answer</summary>

It forbids the browser to guess the content type. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you replace a key without downtime?

<details><summary>Answer</summary>

Accept two keys for a while and switch the clients. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is wrong?

```python
import os
key = os.environ.get("JWT_KEY", "dev-secret")
```

<details><summary>Answer</summary>

Without the variable the app silently signs tokens with a known key. Use `os.environ["JWT_KEY"]`. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why must a token not be passed in the query string?

<details><summary>Answer</summary>

The URL gets into logs, history and `Referer`. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does OWASP say about `X-XSS-Protection`?

<details><summary>Answer</summary>

Do not set it, or turn it off explicitly with `0`. → [Expert theory](expert.en.md)

</details>
