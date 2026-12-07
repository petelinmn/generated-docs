---
title: "Quiz: YARP"
lang: en
track: system-design
kind: library
doc: quiz
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: YARP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a route point to?

- A) A database
- B) A cluster
- C) Directly a destination
- D) A controller

<details><summary>Answer</summary>

**B.** Destinations belong to clusters.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 With `PathRemovePrefix: /shop`, `/shop/items` reaches the backend as:

- A) `/`
- B) `/shop`
- C) `/items`
- D) `/shop/items`

<details><summary>Answer</summary>

**C.** The prefix is removed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Is a restart needed to change configuration from `IConfiguration`?

- A) Yes
- B) Only for destinations
- C) Only on Linux
- D) No, it is reloaded

<details><summary>Answer</summary>

**D.** Changes apply live.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The client sent `X-Forwarded-For`. By default the backend gets:

- A) The address of the connection to the proxy
- B) The client's value
- C) Both, always
- D) Nothing

<details><summary>Answer</summary>

**A.** The value is replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 All destinations are unhealthy; the status?

- A) 301
- B) 503
- C) 404
- D) 200

<details><summary>Answer</summary>

**B.** Nowhere to send.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `ActivityTimeout` limits:

- A) DNS time
- B) Cookie lifetime
- C) Time without activity
- D) Total request duration

<details><summary>Answer</summary>

**C.** A long active stream is not cut.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Session affinity guarantees:

- A) State is never lost
- B) Always the same node
- C) The node never fails
- D) Nothing strictly: it is a preference

<details><summary>Answer</summary>

**D.** The node may become unavailable.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `MapReverseProxy(p => p.Use(…))` without `UseLoadBalancing`:

- A) Load balancing does not happen
- B) It is added automatically
- C) It does not compile
- D) The proxy does not start

<details><summary>Answer</summary>

**A.** The delegate replaces the pipeline.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why are retries not built in?

- A) Because of TLS
- B) Bodies stream and operations may be non-idempotent
- C) HTTP forbids them
- D) They are built in

<details><summary>Answer</summary>

**B.** Replaying is unsafe by default.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A limit of 100 per window with three proxy replicas:

- A) About 33
- B) The limit is disabled
- C) Up to 300 in total
- D) Exactly 100

<details><summary>Answer</summary>

**C.** Each replica counts on its own.
→ [Expert theory](expert.en.md)

</details>
