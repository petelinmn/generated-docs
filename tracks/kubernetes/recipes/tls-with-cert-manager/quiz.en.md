---
title: "Quiz: HTTPS with cert-manager"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# Quiz: HTTPS with cert-manager

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which keys does a TLS secret have?

- A) `password`
- B) `tls.crt` and `tls.key`
- C) `cert` and `key`
- D) `ca.pem`

<details><summary>Answer</summary>

**B.** The type is `kubernetes.io/tls`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a TLS client check?

- A) The server IP
- B) The service key size
- C) Trust in the CA and a matching name
- D) Only expiry

<details><summary>Answer</summary>

**C.** Both conditions are required.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where in the certificate must the name be?

- A) Only in the CN
- B) In the `Issuer`
- C) In the `serialNumber`
- D) In the SAN

<details><summary>Answer</summary>

**D.** Modern clients do not use the CN.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does cert-manager do?

- A) Issues and renews certificates
- B) Balances traffic
- C) Encrypts etcd
- D) Scans images

<details><summary>Answer</summary>

**A.** The result goes into a Secret.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How does a `ClusterIssuer` differ from an `Issuer`?

- A) No difference
- B) It is available to all namespaces
- C) It works only with ACME
- D) It needs no configuration

<details><summary>Answer</summary>

**B.** An `Issuer` lives in its namespace.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which challenge does an ACME wildcard certificate need?

- A) TCP-01
- B) None
- C) DNS-01
- D) HTTP-01

<details><summary>Answer</summary>

**C.** HTTP-01 cannot cover `*`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why experiment on Let's Encrypt staging?

- A) Staging issues trusted certificates
- B) It is 10 times faster
- C) Production costs money
- D) Because of the production limits

<details><summary>Answer</summary>

**D.** Staging certificates are untrusted.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What is the resource chain of ACME issuance?

- A) Certificate → CertificateRequest → Order → Challenge
- B) Secret → Pod → Service
- C) Issuer → Ingress → Node
- D) Order → Certificate

<details><summary>Answer</summary>

**A.** Debugging follows it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 When does renewal happen by default?

- A) Never
- B) After 2/3 of the lifetime
- C) On the day of expiry
- D) Once a day

<details><summary>Answer</summary>

**B.** `renewBefore` changes it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why may a server serve the old certificate after renewal?

- A) The client caches the CA
- B) Because of DNS
- C) It did not reread the files
- D) A Secret never changes

<details><summary>Answer</summary>

**C.** A configuration reload is needed.
→ [Expert theory](expert.en.md)

</details>
