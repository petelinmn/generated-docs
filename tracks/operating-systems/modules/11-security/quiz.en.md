---
title: "Quiz: OS protection and security"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: OS protection and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does mode `640` mean?

- A) owner rw, group r, others nothing
- B) everyone can read
- C) owner may only execute

<details><summary>Answer</summary>

**A.** 6 = rw, 4 = r, 0 = nothing. B needs the read bit for others, C the value 1.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which model stops an owner from weakening rules?

- A) DAC
- B) MAC
- C) никакая

<details><summary>Answer</summary>

**B.** The policy is mandatory. Under DAC the owner hands out rights.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import stat

print(stat.filemode(0o040755))
```

<details><summary>Answer</summary>

```text
drwxr-xr-x
```

A directory with mode 755.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is default deny?

<details><summary>Answer</summary>

Everything not explicitly allowed is forbidden.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why should a service drop privileges?

<details><summary>Answer</summary>

So that a vulnerability yields no extra rights.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the weakness: `subprocess.run("convert " + name, shell=True)`

<details><summary>Answer</summary>

Command injection. Pass an argument list without `shell`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a secret in an environment variable not fully hidden?

<details><summary>Answer</summary>

Child processes inherit it, and it may end up in dumps and logs.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is seccomp?

<details><summary>Answer</summary>

A filter on a process's system calls.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does a confused deputy appear?

<details><summary>Answer</summary>

A broadly privileged service reads or changes what the requester cannot.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you set up permissions for a web service accepting uploads?

<details><summary>Key points of a good answer</summary>

- A dedicated non-root user.
- Write access only to an upload directory without execute.
- Generate file names yourself.
- Check size and type.
- Isolate file processing.

→ [Expert](expert.en.md)

</details>
