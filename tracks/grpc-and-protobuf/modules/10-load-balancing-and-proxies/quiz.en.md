---
title: "Quiz: load balancing and proxies"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
status: draft
updated: 2026-12-16
---

# Quiz: load balancing and proxies

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did `pick_first` print?

- A) All three in turn
- B) Errors
- C) A random order
- D) One server six times

<details><summary>Answer</summary>

**D.** One subchannel.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did `round_robin` print?

- A) All three servers in turn
- B) One server six times
- C) Only two servers
- D) Nothing

<details><summary>Answer</summary>

**A.** Alternation; which server starts the cycle depends on the order of connecting.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does L4 spread?

- A) Fields
- B) Connections
- C) Calls
- D) Messages

<details><summary>Answer</summary>

**B.** It does not see HTTP/2.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a browser need?

- A) mTLS
- B) Reflection
- C) gRPC-Web or transcoding
- D) `round_robin`

<details><summary>Answer</summary>

**C.** Plain gRPC is not available.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which balancer sees separate calls?

- A) L4
- B) A DNS server
- C) A switch
- D) L7

<details><summary>Answer</summary>

**D.** It parses HTTP/2.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a headless service give?

- A) The addresses of all pods
- B) One virtual IP
- C) TLS
- D) Retries

<details><summary>Answer</summary>

**A.** For client-side balancing.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a resolver do?

- A) Logs
- B) Gives addresses
- C) Encrypts
- D) Serializes

<details><summary>Answer</summary>

**B.** The first step of a channel.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why are new pods idle?

- A) No `.proto`
- B) A short deadline
- C) Connections are already established to old ones
- D) They do not support HTTP/2

<details><summary>Answer</summary>

**C.** Long-lived connections.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where does a stream stay?

- A) It alternates by messages
- B) On the balancer
- C) On all at once
- D) On one server

<details><summary>Answer</summary>

**D.** Chosen on opening.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What helps redistribute connections?

- A) Limiting their lifetime on the server
- B) Raising the deadline
- C) Switching health off
- D) Adding fields

<details><summary>Answer</summary>

**A.** Clients reconnect.
→ [Expert](expert.en.md)

</details>
