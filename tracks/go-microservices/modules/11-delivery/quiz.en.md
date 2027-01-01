---
title: "Quiz: 11 · Delivery"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Delivery

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is in the final image?

- A) a compiler and code
- B) the built file and a minimal base
- C) a shell and the file
- D) only code

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why `CGO_ENABLED=0`?

- A) the build is quicker
- B) the file does not depend on system libraries
- C) less memory
- D) for debugging

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The image was checked in the test environment. What goes to production?

<details>
<summary>Answer</summary>


The same image with other settings: nobody checked a rebuilt one. → [Basics](basics.en.md)


</details>

## 4. 🟢 `maxUnavailable: 0, maxSurge: 1` with three copies. How many copies work during an update?

- A) at least two
- B) at least three
- C) one
- D) six

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What is bad about `ENTRYPOINT orders` as a string?

<details>
<summary>Answer</summary>


It starts through a shell: distroless has none, and where there is one, it gets the signal. → [Basics](basics.en.md)


</details>

## 6. 🟡 The database is unavailable for a minute. Which probe must not look at it?

- A) readiness
- B) liveness
- C) none
- D) both

<details>
<summary>Answer</summary>


**B.** A restart does not cure the database. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why a pause before a stop?

- A) to save the log
- B) load balancers have to learn that the pod is leaving
- C) to wait for the database
- D) for nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A pause of 5 s, `Shutdown` of 30 s, a term of 30 s. What happens?

<details>
<summary>Answer</summary>


The system kills the process in 30 s, before the end of `Shutdown`: more than 35 s is needed. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why can a column not be renamed in one release?

<details>
<summary>Answer</summary>


Both versions work during an update, and one of them does not find its column. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The container limit is 128 MiB, live data are 70, `GOMEMLIMIT` is not set. What threatens?

- A) nothing
- B) the heap grows to 140 MiB, the pod is killed
- C) a slow start
- D) a leak

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A canary got 50 requests without errors. May it be released to everyone?

<details>
<summary>Answer</summary>


Too early: an error in 1% of requests goes unnoticed this way with a probability of about 61%. → [Expert](expert.en.md)


</details>

## 12. 🔴 After an update new gRPC pods stand empty. Why?

- A) they are not ready
- B) clients keep long connections with the old ones
- C) little memory
- D) the wrong port

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
