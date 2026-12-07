---
title: "Quiz: A fast development loop"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Quiz: A fast development loop

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `kind load docker-image` do?

- A) Builds the image
- B) Copies the image onto the kind cluster nodes
- C) Publishes it to Docker Hub
- D) Runs a pod

<details><summary>Answer</summary>

**B.** No registry is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why are pods old after a rebuild with the same tag?

- A) The Service was not updated
- B) A new Service is needed
- C) The Deployment template did not change
- D) Docker caches the response

<details><summary>Answer</summary>

**C.** `apply` reports `unchanged`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to make pods take the new image with the same tag?

- A) `kubectl refresh`
- B) `docker restart`
- C) Delete the Service
- D) `kubectl rollout restart`

<details><summary>Answer</summary>

**D.** New pods take the loaded image.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which pull policy does a local image need?

- A) `IfNotPresent`
- B) `Always`
- C) Any
- D) `Latest`

<details><summary>Answer</summary>

**A.** `Always` goes to a registry.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What changes after `kubectl cp` of code?

- A) The image is updated
- B) Only the file: the process runs the old code
- C) The answer is new at once
- D) The pod restarts

<details><summary>Answer</summary>

**B.** Code reload is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does the `latest` tag cause for a local image?

- A) Auto-update
- B) Nothing special
- C) An attempt to pull from a registry
- D) A faster start

<details><summary>Answer</summary>

**C.** The default policy is `Always`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where does `port-forward svc/web` go?

- A) To all pods in turn
- B) To the API server
- C) To the node
- D) To one pod of the service

<details><summary>Answer</summary>

**D.** There is no balancing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What makes a Deployment create new pods?

- A) A change of the pod template
- B) A change of the image content
- C) A new `kind load`
- D) Restarting Docker

<details><summary>Answer</summary>

**A.** The specification is compared.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why pin `--context` in the loop script?

- A) For port-forward
- B) So another cluster is not touched
- C) It speeds up the build
- D) kind requires it

<details><summary>Answer</summary>

**B.** The current context is shared state.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does development outside the cluster not show?

- A) Function logic
- B) Test results
- C) Probes, resources and cluster network rules
- D) Syntax errors

<details><summary>Answer</summary>

**C.** These are Kubernetes specifics.
→ [Expert theory](expert.en.md)

</details>
