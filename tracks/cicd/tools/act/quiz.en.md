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
updated: 2026-12-07
---

# Quiz: act

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to run pull request handling?

- A) Impossible
- B) `act pull_request`
- C) `act -pr`
- D) `act push --pr`

<details><summary>Answer</summary>

**B.** The argument is the event name.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `-n` do?

- A) No network
- B) A new image
- C) A dry run
- D) Job number

<details><summary>Answer</summary>

**C.** Steps are not executed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is `Stage` in `act -l`?

- A) The staging environment
- B) Runner number
- C) A branch
- D) The wave order from `needs`

<details><summary>Answer</summary>

**D.** Waves follow one another.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 How does act show a secret in the log?

- A) `***`
- B) In plain text
- C) As base64
- D) It drops the line

<details><summary>Answer</summary>

**A.** Masking.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What is `env.ACT` under act?

- A) The version
- B) Truthy
- C) Always empty
- D) The image name

<details><summary>Answer</summary>

**B.** It marks a local run.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which file is read for secrets by default?

- A) `secrets.yml`
- B) `.actrc`
- C) `.secrets`
- D) `.env`

<details><summary>Answer</summary>

**C.** `.env` is for environment variables.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens after a failed step?

- A) Everything continues
- B) The job restarts
- C) The container dies at once
- D) Only `failure()`/`always()` steps run

<details><summary>Answer</summary>

**D.** As on GitHub.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A green act run means:

- A) Scripts passed in the local image
- B) GitHub will surely pass
- C) Permissions are right
- D) OIDC works

<details><summary>Answer</summary>

**A.** The environment differs.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why is running a third-party workflow risky?

- A) It is not
- B) It is arbitrary code in Docker
- C) act is paid
- D) It pushes to git

<details><summary>Answer</summary>

**B.** Especially with the daemon socket.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is the risk of `-b`?

- A) It disables secrets
- B) It deletes the image
- C) Steps modify your folder
- D) It slows Docker

<details><summary>Answer</summary>

**C.** It is a bind mount.
→ [Expert theory](expert.en.md)

</details>
