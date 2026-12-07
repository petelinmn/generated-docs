---
title: "Quiz: Canary and blue-green"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Quiz: Canary and blue-green

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why does traffic go to both stable and canary pods?

- A) Because the names are equal
- B) The Service selector matches the shared `app` label
- C) The Deployment does it itself
- D) Ingress configures it

<details><summary>Answer</summary>

**B.** A Service knows nothing about Deployments.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you increase the canary share in this scheme?

- A) Rename the Deployment
- B) Add a Service
- C) Increase canary replicas
- D) Change the port

<details><summary>Answer</summary>

**C.** The share equals the share of pods.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What performs the switch in blue-green?

- A) Deleting pods
- B) Restarting kube-proxy
- C) Changing the image
- D) Changing the Service selector

<details><summary>Answer</summary>

**D.** Both versions already run.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Roughly how many `v2` answers with 4 stable and 4 canary?

- A) About half
- B) All
- C) About 4
- D) None

<details><summary>Answer</summary>

**A.** The pods are equal in number.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does `sessionAffinity: ClientIP` distort shares?

- A) It changes DNS
- B) All requests of a client go to one pod
- C) It disables the canary
- D) It doubles traffic

<details><summary>Answer</summary>

**B.** The share depends on clients.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to send 1% of traffic to the new version without a hundred pods?

- A) A `weight` label on a pod
- B) `maxSurge: 1%`
- C) Weights in the Gateway API or a mesh
- D) `replicas: 0.01`

<details><summary>Answer</summary>

**C.** A Service has no weights.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What about already open connections after a selector change?

- A) They switch instantly
- B) They are cut with an error at once
- C) They are duplicated
- D) They keep going to the old pods

<details><summary>Answer</summary>

**D.** The choice is made when the connection is established.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Who picks the pod for a connection to a Service?

- A) Rules on the node programmed by kube-proxy
- B) The API server
- C) The scheduler
- D) The Deployment

<details><summary>Answer</summary>

**A.** The API server is not in the traffic path.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why is the share over 200 requests not exactly 20%?

- A) Because of probes
- B) The choice is random
- C) kube-proxy counts wrongly
- D) Because of DNS

<details><summary>Answer</summary>

**B.** The sample is small.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which of these gives automatic metric analysis and rollback?

- A) A Service
- B) A ConfigMap
- C) Argo Rollouts or Flagger
- D) A Deployment

<details><summary>Answer</summary>

**C.** The built-in Deployment does not analyse metrics.
→ [Expert theory](expert.en.md)

</details>
