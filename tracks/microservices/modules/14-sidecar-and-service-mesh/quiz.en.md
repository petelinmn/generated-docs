---
title: "Quiz: Sidecar and service mesh"
lang: en
track: microservices
kind: module
doc: quiz
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Sidecar and service mesh

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a sidecar?

- A) A database type
- B) A proxy process beside a service instance for cross-cutting concerns
- C) A library
- D) A broker

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a service mesh consist of?

- A) A database and a queue
- B) A data plane (proxies) and a control plane
- C) A gateway and a cache
- D) Only a gateway

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is the main benefit of a mesh?

- A) Lower latency
- B) A policy (mTLS, retries, routes) is changed centrally without rebuilding services
- C) Less memory
- D) No tests needed

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What costs does a mesh have?

- [ ] A) Extra latency
- [ ] B) Memory for proxies
- [ ] C) Operational complexity
- [ ] D) Inability to encrypt

<details><summary>Answer</summary>

**A, B, C.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which traffic does the gateway handle and which the mesh?

- A) The same
- B) The gateway external into the system, the mesh between services
- C) The gateway between services, the mesh external
- D) The gateway only databases

<details><summary>Answer</summary>

**B.** North-south and east-west.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does an ambassador differ from a sidecar?

- A) It does not
- B) An ambassador represents the client for outgoing calls
- C) It is a protocol
- D) It is an image type

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does a proxy not replace passing the trace context by the application?

- A) The proxy is slow
- B) The proxy does not know which incoming request produced an outgoing one
- C) No TLS
- D) The broker interferes

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What must be set in one place to avoid a storm?

- A) The image size
- B) The retry policy
- C) The language version
- D) The log colour

<details><summary>Answer</summary>

**B.** Retries in the proxy and in code multiply.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens when the control plane fails?

- A) Everything stops at once
- B) Proxies work with the last configuration, but new policies and certificates are not handed out
- C) Services are deleted
- D) Traffic is re-encrypted

<details><summary>Answer</summary>

**B.** Expired certificates will eventually stop communication.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 When is a library preferable to a service mesh?

<details><summary>Answer</summary>

With a small number of services and one or two languages, with strict latency and resource requirements, or when the team is not ready to operate a mesh.

→ [Expert](expert.en.md)

</details>
