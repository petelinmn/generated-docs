---
title: "Quiz: kubectx and kubens"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Quiz: kubectx and kubens

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `kubectx` with no arguments do (without fzf)?

- A) Prints the version
- B) Lists the contexts
- C) Deletes the current one
- D) Switches to the first

<details><summary>Answer</summary>

**B.** `-c` prints only the current one.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you return to the previous namespace?

- A) `kubens -u`
- B) `kubens --back`
- C) `kubens -`
- D) `kubens -c`

<details><summary>Answer</summary>

**C.** `-u` sets `default`, `-c` shows the current one.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `kubens dev` change?

- A) The context
- B) The cluster
- C) Only a shell variable
- D) The namespace in the current context

<details><summary>Answer</summary>

**D.** The change is written into the kubeconfig.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where is the selected context stored?

- A) In the kubeconfig file
- B) In the cluster
- C) In the terminal's memory
- D) In the `PATH` variable

<details><summary>Answer</summary>

**A.** So it is shared by all terminals using that file.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `kubectx new=old` do?

- A) Switches to `old`
- B) Renames a context
- C) Copies a cluster
- D) Creates a shell alias

<details><summary>Answer</summary>

**B.** `new=.` renames the current one.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What remains after `kubectx -d dev`?

- A) Only the context
- B) A backup of the context
- C) The cluster and user entries
- D) Nothing

<details><summary>Answer</summary>

**C.** Only the context entry is removed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you run a command in another context without switching?

- A) `kubectx other get pods`
- B) `kubens other`
- C) You cannot
- D) `kubectl --context other get pods`

<details><summary>Answer</summary>

**D.** The flag applies to one call.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When is `kubens name --force` needed?

- A) To write the name without checking it exists
- B) To create the namespace
- C) To delete it
- D) To get admin rights

<details><summary>Answer</summary>

**A.** The namespace is not created.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is switching in one window dangerous for another?

- A) It is not dangerous
- B) Both read the same kubeconfig file
- C) They share process memory
- D) The API server stores the user's choice

<details><summary>Answer</summary>

**B.** Isolate through `KUBECONFIG`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does the context name `dev` guarantee?

- A) Read-only permissions
- B) A separate namespace
- C) Nothing: it is only a label
- D) That the cluster is a test one

<details><summary>Answer</summary>

**C.** Check the cluster and user of the context.
→ [Expert theory](expert.en.md)

</details>
