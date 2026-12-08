---
title: "Quiz: virtualization and containers"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: virtualization and containers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a container share with the host?

- A) nothing
- B) the kernel
- C) all processes see each other

<details><summary>Answer</summary>

**B.** There is no separate kernel. Processes are still separated by namespaces.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What limits a container's memory?

- A) namespaces
- B) cgroups
- C) overlayfs

<details><summary>Answer</summary>

**B.** Namespaces define visibility, overlayfs files.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from collections import ChainMap

m = ChainMap({}, {"x": 1})
m["x"] = 2
print(m["x"], m.maps[1]["x"])
```

<details><summary>Answer</summary>

```text
2 1
```

The write goes to the top mapping, the lower stays.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which Intel technology provides hardware virtualization?

<details><summary>Answer</summary>

VT-x.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why virtio?

<details><summary>Answer</summary>

Efficient devices without emulating full hardware.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem: a secret is removed by a separate `RUN rm` in a Dockerfile

<details><summary>Answer</summary>

It stays in the earlier layer. Never add it (use build secrets).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a service with low average usage throttled?

<details><summary>Answer</summary>

A burst spends the period's quota early.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `--privileged` do?

<details><summary>Answer</summary>

Removes most isolation restrictions.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are nested table walks costlier?

<details><summary>Answer</summary>

Every guest table address itself needs translation through the host table.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you run users' code on your platform safely?

<details><summary>Key points of a good answer</summary>

- A separate lightweight VM per job.
- No network or strict rules.
- CPU, memory, time and disk limits.
- No secrets inside.
- Disposable environment and monitoring.

→ [Expert](expert.en.md)

</details>
