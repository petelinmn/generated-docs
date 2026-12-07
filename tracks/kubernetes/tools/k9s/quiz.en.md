---
title: "Quiz: k9s"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Quiz: k9s

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you open the list of Deployments?

- A) `ctrl-d`
- B) `:deploy` ⏎
- C) `/deploy` ⏎
- D) `d`

<details><summary>Answer</summary>

**B.** `/` filters, `d` describes, `ctrl-d` deletes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which key opens pod logs?

- A) `y`
- B) `s`
- C) `l`
- D) `d`

<details><summary>Answer</summary>

**C.** `d` is describe, `y` is YAML, `s` is a shell.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `/` do in a table?

- A) Runs a command
- B) Opens help
- C) Quits k9s
- D) Filters rows

<details><summary>Answer</summary>

**D.** Regular expressions are supported.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you quit k9s?

- A) `:q` or `ctrl-c`
- B) Only `esc`
- C) `ctrl-d`
- D) `/quit`

<details><summary>Answer</summary>

**A.** `esc` goes back.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `--readonly` do?

- A) Makes the cluster immutable
- B) Disables modifying commands in k9s
- C) Changes RBAC permissions
- D) Forbids logs

<details><summary>Answer</summary>

**B.** It is a client setting.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How does `ctrl-k` differ from `ctrl-d`?

- A) It opens an editor
- B) They are synonyms
- C) It deletes without a confirmation
- D) It only copies the name

<details><summary>Answer</summary>

**C.** Equivalent to `kubectl delete --now`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where do you define your own resource alias?

- A) In the `kubeconfig`
- B) In a `Deployment`
- C) You cannot
- D) In `aliases.yaml`

<details><summary>Answer</summary>

**D.** `k9s info` shows the path.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `dangerous: true` in a plugin for?

- A) Disables the plugin in read-only mode
- B) Runs it as root
- C) Skips confirmation
- D) Does nothing

<details><summary>Answer</summary>

**A.** Confirmation is set by `confirm`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why might you lack permission for `s` (shell) in k9s?

- A) Shell always works
- B) The user's RBAC does not allow `pods/exec`
- C) k9s has no shell
- D) Only the kubelet does it

<details><summary>Answer</summary>

**B.** k9s acts as the kubeconfig user.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens to an `e` edit in a GitOps cluster?

- A) k9s forbids the edit
- B) The cluster deletes the resource
- C) The controller restores the state from Git
- D) The change lands in Git

<details><summary>Answer</summary>

**C.** Change the manifest in the repository.
→ [Expert theory](expert.en.md)

</details>
