---
title: "Quiz: stern"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Quiz: stern

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `stern` take as its first argument?

- A) A kubeconfig path
- B) A regular expression for the pod name
- C) The exact Deployment name
- D) A node name

<details><summary>Answer</summary>

**B.** All pods whose name matches the expression are selected.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you read the logs of pods by the label `app=api`?

- A) `stern label api`
- B) `stern -c app=api`
- C) `stern -l app=api`
- D) `stern --app api`

<details><summary>Answer</summary>

**C.** `-c` refers to containers.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `--no-follow` do?

- A) Turns off colours
- B) Hides prefixes
- C) Reads only new lines
- D) Prints and exits

<details><summary>Answer</summary>

**D.** Without it stern waits for new lines.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where does stern write the `+`/`-` attach lines?

- A) To stderr
- B) To stdout
- C) To a log file
- D) Nowhere

<details><summary>Answer</summary>

**A.** So `2>/dev/null` keeps only the logs.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `-i` filter?

- A) Namespaces
- B) Log lines by a regular expression
- C) Containers
- D) Pods

<details><summary>Answer</summary>

**B.** For containers use `-c` and `-E`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you get the message without prefixes?

- A) `--no-color`
- B) `-q`
- C) `--only-log-lines` or `-o raw`
- D) `--quiet`

<details><summary>Answer</summary>

**C.** stern has no `--quiet` or `-q` flags.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is the exit code of `stern x --no-follow` if no pods match?

- A) `1`
- B) `2`
- C) `124`
- D) `0`

<details><summary>Answer</summary>

**D.** An empty result is not an error.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens with `stern api` if the namespace has `my-api-2`?

- A) It matches too: the expression is a substring
- B) It will not match
- C) An error
- D) Only the first pod matches

<details><summary>Answer</summary>

**A.** Anchor the expression: `^api-`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 How does stern pick up new pods?

- A) It does not
- B) Through a watch on pods
- C) It polls once a minute
- D) Through a webhook

<details><summary>Answer</summary>

**B.** Each container gets a separate log request.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is the order of lines from different pods not guaranteed?

- A) The logs are written with a delay
- B) A terminal limit
- C) The streams are read in parallel and independently
- D) It is the default setting

<details><summary>Answer</summary>

**C.** For order use timestamps and sorting.
→ [Expert theory](expert.en.md)

</details>
