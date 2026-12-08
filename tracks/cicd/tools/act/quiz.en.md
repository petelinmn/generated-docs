---
title: "Quiz: act"
lang: en
track: cicd
kind: library
doc: quiz
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# Quiz: act

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does act need?

- A) Kubernetes
- B) Docker
- C) Git only
- D) A GitHub account

<details><summary>Answer</summary>

**B.** Jobs run in containers.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to run pull request handling?

- A) `act push --pr`
- B) Impossible
- C) `act pull_request`
- D) `act -pr`

<details><summary>Answer</summary>

**C.** The argument is the event name.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `-n` do?

- A) Job number
- B) No network
- C) A new image
- D) A dry run

<details><summary>Answer</summary>

**D.** Steps are not executed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `Stage` in `act -l`?

- A) The wave order from `needs`
- B) The staging environment
- C) Runner number
- D) A branch

<details><summary>Answer</summary>

**A.** Waves follow one another.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How does act show a secret in the log?

- A) It drops the line
- B) `***`
- C) In plain text
- D) As base64

<details><summary>Answer</summary>

**B.** Masking.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is `env.ACT` under act?

- A) The image name
- B) The version
- C) Truthy
- D) Always empty

<details><summary>Answer</summary>

**C.** It marks a local run.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which file is read for secrets by default?

- A) `.env`
- B) `secrets.yml`
- C) `.actrc`
- D) `.secrets`

<details><summary>Answer</summary>

**D.** `.env` is for environment variables.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens after a failed step?

- A) Only `failure()`/`always()` steps run
- B) Everything continues
- C) The job restarts
- D) The container dies at once

<details><summary>Answer</summary>

**A.** As on GitHub.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A green act run means:

- A) OIDC works
- B) Scripts passed in the local image
- C) GitHub will surely pass
- D) Permissions are right

<details><summary>Answer</summary>

**B.** The environment differs.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is running a third-party workflow risky?

- A) It pushes to git
- B) It is not
- C) It is arbitrary code in Docker
- D) act is paid

<details><summary>Answer</summary>

**C.** Especially with the daemon socket.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What is the risk of `-b`?

- A) It slows Docker
- B) It disables secrets
- C) It deletes the image
- D) Steps modify your folder

<details><summary>Answer</summary>

**D.** It is a bind mount.
→ [Expert theory](expert.en.md)

</details>
