---
title: "Quiz: cert-manager"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# Quiz: cert-manager

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which resource describes the desired certificate?

- A) `ConfigMap`
- B) `Certificate`
- C) `Secret`
- D) `Ingress`

<details><summary>Answer</summary>

**B.** The Secret is the result.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How does a `ClusterIssuer` differ from an `Issuer`?

- A) It is only for ACME
- B) It has no status
- C) It is cluster-wide
- D) It works without a CA

<details><summary>Answer</summary>

**C.** An `Issuer` is namespaced.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where does the issued certificate go?

- A) Into a ConfigMap
- B) Into the pod image
- C) Straight into etcd without an object
- D) Into the Secret named by `secretName`

<details><summary>Answer</summary>

**D.** A `kubernetes.io/tls` Secret.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `Ready=True` on a `Certificate` mean?

- A) The certificate is issued and the Secret filled
- B) The Ingress is configured
- C) Pods are ready
- D) Clients trust the CA

<details><summary>Answer</summary>

**A.** Client trust is a separate matter.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which challenge is needed for `*.example.com`?

- A) TLS-ALPN-02
- B) DNS-01
- C) HTTP-01
- D) None

<details><summary>Answer</summary>

**B.** A wildcard needs DNS-01.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to renew a certificate out of turn?

- A) `openssl renew`
- B) You cannot
- C) `cmctl renew`
- D) `kubectl renew`

<details><summary>Answer</summary>

**C.** `cmctl` is the cert-manager CLI.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does the `cert-manager.io/cluster-issuer` annotation on an Ingress create?

- A) A new Ingress
- B) A DNS record
- C) A Service
- D) A `Certificate` for the hosts in `tls`

<details><summary>Answer</summary>

**D.** The Secret name comes from `tls.secretName`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does cainjector do?

- A) Injects the CA into webhook and CRD configurations
- B) Issues ACME certificates
- C) Mounts Secrets into pods
- D) Encrypts etcd

<details><summary>Answer</summary>

**A.** Issuing is done by the controller.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Who processes a `CertificateRequest`?

- A) The API server signs it itself
- B) The issuer controller
- C) The kubelet
- D) The scheduler

<details><summary>Answer</summary>

**B.** The issuer type determines the controller.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is deleting cert-manager CRDs dangerous?

- A) The API server stops
- B) All cluster Secrets are deleted
- C) All `Certificate`s and issuers are deleted
- D) It is harmless

<details><summary>Answer</summary>

**C.** Objects of a type go with the CRD.
→ [Expert theory](expert.en.md)

</details>
