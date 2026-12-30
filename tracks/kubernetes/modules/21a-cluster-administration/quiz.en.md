---
title: "Quiz: Cluster administration"
lang: en
track: kubernetes
kind: module
doc: quiz
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Quiz: Cluster administration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are static pod manifests with `kubeadm`?

<details><summary>Answer</summary>

`/etc/kubernetes/manifests`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Who talks to etcd directly?

- A) kubelet
- B) scheduler
- C) kube-apiserver
- D) kube-proxy

<details><summary>Answer</summary>

**C.**

</details>

## 3. 🟢 Default lifetime of the apiserver certificate?

<details><summary>Answer</summary>

A year.

</details>

## 4. 🟢 Why is a node `NotReady` after `init`?

<details><summary>Answer</summary>

There is no network plugin.

</details>

## 5. 🟡 What to do before upgrading `kubelet` on a node?

<details><summary>Answer</summary>

`kubectl drain`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) A restore writes into a new directory.
- [ ] B) You can upgrade from 1.35 straight to 1.37.
- [ ] C) `drain` honours PodDisruptionBudget.
- [ ] D) kubelet may be newer than apiserver.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 Find the bug: restoring etcd without stopping the API server.

<details><summary>Answer</summary>

Stop all API servers first, otherwise they work with stale data.

</details>

## 8. 🟡 What is needed after `kubeadm certs renew all`?

<details><summary>Key points of a good answer</summary>

- restart the static pods;
- update the copy of `admin.conf`;
- repeat on all control plane nodes.

</details>

## 9. 🔴 How many failures do 4 etcd members survive?

<details><summary>Answer</summary>

One.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 apiserver 1.37. Is kubelet 1.34 allowed?

<details><summary>Answer</summary>

Yes: at most three minors older.

</details>
