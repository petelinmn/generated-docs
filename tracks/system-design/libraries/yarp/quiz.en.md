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
updated: 2026-12-08
---

# Quiz: YARP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is YARP?

- A) A message broker
- B) A library for ASP.NET Core
- C) A standalone daemon written in C
- D) A database

<details><summary>Answer</summary>

**B.** The proxy lives in your application.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a route point to?

- A) A controller
- B) A database
- C) A cluster
- D) Directly a destination

<details><summary>Answer</summary>

**C.** Destinations belong to clusters.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 With `PathRemovePrefix: /shop`, `/shop/items` reaches the backend as:

- A) `/shop/items`
- B) `/`
- C) `/shop`
- D) `/items`

<details><summary>Answer</summary>

**D.** The prefix is removed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is a restart needed to change configuration from `IConfiguration`?

- A) No, it is reloaded
- B) Yes
- C) Only for destinations
- D) Only on Linux

<details><summary>Answer</summary>

**A.** Changes apply live.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The client sent `X-Forwarded-For`. By default the backend gets:

- A) Nothing
- B) The address of the connection to the proxy
- C) The client's value
- D) Both, always

<details><summary>Answer</summary>

**B.** The value is replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 All destinations are unhealthy; the status?

- A) 200
- B) 301
- C) 503
- D) 404

<details><summary>Answer</summary>

**C.** Nowhere to send.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `ActivityTimeout` limits:

- A) Total request duration
- B) DNS time
- C) Cookie lifetime
- D) Time without activity

<details><summary>Answer</summary>

**D.** A long active stream is not cut.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Session affinity guarantees:

- A) Nothing strictly: it is a preference
- B) State is never lost
- C) Always the same node
- D) The node never fails

<details><summary>Answer</summary>

**A.** The node may become unavailable.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `MapReverseProxy(p => p.Use(…))` without `UseLoadBalancing`:

- A) The proxy does not start
- B) Load balancing does not happen
- C) It is added automatically
- D) It does not compile

<details><summary>Answer</summary>

**B.** The delegate replaces the pipeline.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why are retries not built in?

- A) They are built in
- B) Because of TLS
- C) Bodies stream and operations may be non-idempotent
- D) HTTP forbids them

<details><summary>Answer</summary>

**C.** Replaying is unsafe by default.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A limit of 100 per window with three proxy replicas:

- A) Exactly 100
- B) About 33
- C) The limit is disabled
- D) Up to 300 in total

<details><summary>Answer</summary>

**D.** Each replica counts on its own.
→ [Expert theory](expert.en.md)

</details>
