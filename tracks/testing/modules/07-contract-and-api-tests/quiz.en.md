---
title: "Quiz: contract and API tests"
lang: en
track: testing
kind: module
doc: quiz
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
status: draft
updated: 2026-12-16
---

# Quiz: contract and API tests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a contract describe?

- A) The database structure
- B) Coverage
- C) What the consumer expects from the provider
- D) How to deploy

<details><summary>Answer</summary>

**C.** The exchange format.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does the extra `note` field break the contract in the example?

- A) Yes, the test fails
- B) Only in CI
- C) Only for POST
- D) No

<details><summary>Answer</summary>

**D.** Extra fields are allowed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What breaks the consumer?

- A) Renaming `status`
- B) A new field
- C) A faster response
- D) A new endpoint

<details><summary>Answer</summary>

**A.** The field disappeared.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Who finally verifies a Pact contract?

- A) The browser
- B) The provider
- C) The user
- D) The database

<details><summary>Answer</summary>

**B.** It replays the interactions.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the Pact Broker give?

- A) It balances load
- B) It mocks DNS
- C) It stores contracts and results
- D) It runs the database

<details><summary>Answer</summary>

**C.** And it answers `can-i-deploy`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A new required request field?

- A) Is compatible
- B) Has no effect
- C) Speeds up
- D) Breaks old clients

<details><summary>Answer</summary>

**D.** They do not send it.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 A protobuf compatibility tool?

- A) `buf breaking`
- B) `pytest -k`
- C) `npm audit`
- D) `kubectl diff`

<details><summary>Answer</summary>

**A.** It compares schemas.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does consumer-driven mean?

- A) There is no schema
- B) The consumer sets the requirements
- C) The server decides all
- D) The client tests by hand

<details><summary>Answer</summary>

**B.** What is really needed is checked.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `additionalProperties: false` bad at the consumer?

- A) It speeds up validation
- B) It forbids types
- C) Any new field breaks the test
- D) JSON does not support it

<details><summary>Answer</summary>

**C.** Extensibility is lost.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does a contract not check?

- A) Field names
- B) Types
- C) Status codes
- D) Business rules and performance

<details><summary>Answer</summary>

**D.** That is the job of other tests.
→ [Expert](expert.en.md)

</details>
