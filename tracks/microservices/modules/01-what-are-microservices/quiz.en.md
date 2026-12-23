---
title: "Quiz: what microservices are"
lang: en
track: microservices
kind: module
doc: quiz
slug: 01-what-are-microservices
part: 1
tags: [microservices, monolith, quiz]
status: draft
updated: 2026-12-23
---

# Quiz: what microservices are

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What primarily defines a microservice?

- A) The number of lines of code: no more than a thousand
- B) A business capability, its own data and independent deployment
- C) Using HTTP and JSON
- D) A separate repository

<details><summary>Answer</summary>

**B.** Size in lines of code does not define a service (A), HTTP/JSON is just one way of communicating (C), and a repository is a matter of organization (D). The key properties: boundaries of responsibility, data ownership, independent release.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What disappears when a monolith is cut into services with separate databases?

- A) The ability to write code in one language
- B) One ACID transaction across all parts of an operation
- C) The ability to run tests
- D) Access rights

<details><summary>Answer</summary>

**B.** A transaction works within one database; between services sagas and compensations replace it. The other items do not go anywhere.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Five sequential services, each 99.9 % available. What is the chain's availability?

- A) 99.9 %
- B) About 99.5 %
- C) About 99.99 %
- D) 95 %

<details><summary>Answer</summary>

**B.** Availabilities multiply: `0.999^5 ≈ 0.995`. A ignores the chain, C overestimates (redundancy does not appear by itself), D underestimates by a factor of ten.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Select all situations where it is wiser to start with a modular monolith

- [ ] A) One team of 6 people, the product is looking for a market
- [ ] B) The domain boundaries are still unclear
- [ ] C) Thirty teams get in each other's way in one release
- [ ] D) There is no automated deployment or monitoring

<details><summary>Answer</summary>

**A, B, D.** In C the price of microservices is justified: organizational independence is needed. In the other cases services increase cost without a gain.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a distributed monolith?

- A) A monolith deployed on several servers as identical copies
- B) A system of services that cannot be deployed or changed separately
- C) A monolith with a shared cache
- D) Microservices with asynchronous exchange

<details><summary>Answer</summary>

**B.** These are tightly coupled services: the price of the network is paid, but there are no independent releases. A is just horizontal scaling of a monolith, C and D are not about deployment coupling.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the code print?

```python
GRAPH = {"a": ["b"], "b": ["c"], "c": []}
depth = lambda n: 1 + max((depth(m) for m in GRAPH[n]), default=0)
print(depth("a"))
```

- A) 1
- B) 2
- C) 3
- D) 0

<details><summary>Answer</summary>

```text
3
```

**C.** The depth of the chain `a → b → c` is three nodes: `depth(c)=1`, `depth(b)=2`, `depth(a)=3`. The same metric is called `longest_chain` in the module and shows how much latency and the risk of unavailability grow.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does Conway's law predict for three teams "interface", "logic", "data"?

- A) Vertical services by business capability
- B) Horizontal layers by the number of teams, with changes passing through all three
- C) A perfect monolith
- D) Nothing, the law is about compilers

<details><summary>Answer</summary>

**B.** The system structure copies the communication structure. To get vertical services, cross-functional teams must be organized first (the inverse Conway maneuver).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Select all signs of a distributed monolith

- [ ] A) Releases are coordinated between teams
- [ ] B) Several services read one table
- [ ] C) Each service has its own database and a versioned contract
- [ ] D) A cycle of synchronous calls between three services

<details><summary>Answer</summary>

**A, B, D.** C is a sign of a healthy cut.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 100 services are called in parallel, each with 1 % of answers slower than the threshold. What is the probability that the request is slow?

- A) 1 %
- B) About 10 %
- C) About 63 %
- D) 100 %

<details><summary>Answer</summary>

**C.** `1 − 0.99^100 ≈ 0.634`. The simulation in the expert level gave 63.5 %. A forgets the number of calls, B is the value for 10 calls.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why do "different schemas in one DBMS" not make services independent?

<details><summary>Answer</summary>

If a service still reads or joins tables of another schema, the data is coupled: a schema change by the owner breaks the consumer, and independent deployment is impossible. What matters is data ownership and access only through a contract, not physical placement.
→ [Expert](expert.en.md)

</details>
