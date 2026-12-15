---
title: "Exercises: kubernetes security"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
status: draft
updated: 2026-12-15
---

# Exercises: kubernetes security

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Validation

Run kubeconform on the manifests and explain why the "bad" Pod is valid.

<details><summary>Hint</summary>

Schema, not policy.

</details>

<details><summary>Solution</summary>

`kubeconform -strict -summary *.yaml`: all valid, since `privileged` is a valid schema field; security is checked by policies.

</details>

## 2. Fix

Fix `pod-bad.yaml` until the model gives no findings.

<details><summary>Hint</summary>

Nine findings.

</details>

<details><summary>Solution</summary>

Remove `hostNetwork`, `hostPath`, `privileged`; add `allowPrivilegeEscalation: false`, `runAsNonRoot`, `drop: [ALL]`, seccomp, a pinned image and limits.

</details>

## 3. RBAC

Write a Role granting only read of `configmaps` in one namespace.

<details><summary>Hint</summary>

`get`, `list`, `watch`.

</details>

<details><summary>Solution</summary>

`rules: [{apiGroups: [""], resources: [configmaps], verbs: [get, list, watch]}]` in a `Role` with the needed namespace.

</details>

## 4. Network

Describe a policy allowing ingress to `db` only from `api` on port 5432.

<details><summary>Hint</summary>

Following `allow-web-to-app`.

</details>

<details><summary>Solution</summary>

`podSelector: {matchLabels: {app: db}}`, `from: podSelector app=api`, `ports: TCP 5432`, plus `default-deny`.

</details>
