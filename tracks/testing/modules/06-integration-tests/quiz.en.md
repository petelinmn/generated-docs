---
title: "Quiz: integration tests"
lang: en
track: testing
kind: module
doc: quiz
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
status: draft
updated: 2026-12-16
---

# Quiz: integration tests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Does `TestClient` open a network port?

- A) Yes, always 80
- B) Yes, a random one
- C) Only on Linux
- D) No, it calls the app in process

<details><summary>Answer</summary>

**D.** The request is passed directly.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the duplicate email test check?

- A) A database constraint
- B) A mock
- C) The network
- D) The UI

<details><summary>Answer</summary>

**A.** The DBMS provides uniqueness.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does Testcontainers do?

- A) Deploys to production
- B) Runs throwaway containers for tests
- C) Replaces Docker
- D) Mocks SQL

<details><summary>Answer</summary>

**B.** And removes them afterwards.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does status 201 mean?

- A) A server error
- B) A redirect
- C) A resource was created
- D) Not found

<details><summary>Answer</summary>

**C.** That is what `POST /users` answers.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why `scope="module"` for the container?

- A) It does not work otherwise
- B) For parallelism
- C) For coverage
- D) Starting a container is expensive

<details><summary>Answer</summary>

**D.** Rollback gives isolation.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is a transaction rollback unfit?

- A) The code commits itself
- B) The table is empty
- C) psycopg is used
- D) There are more than two tests

<details><summary>Answer</summary>

**A.** The changes are already committed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to replace a dependency in ASP.NET Core tests?

- A) The `PATH` variable
- B) `ConfigureTestServices`
- C) `Assert.Replace`
- D) By editing `Program.cs`

<details><summary>Answer</summary>

**B.** The registration in the test wins.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is bad about SQLite instead of PostgreSQL?

- A) It is paid
- B) It does not work in CI
- C) Behaviour and dialect differ
- D) It cannot SELECT

<details><summary>Answer</summary>

**C.** Some errors will not show up.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `TestServer` not check?

- A) Routing
- B) Middleware
- C) Serialization
- D) TLS and Kestrel

<details><summary>Answer</summary>

**D.** There are no sockets.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why the Ryuk helper container?

- A) To remove containers after a crash
- B) To speed up builds
- C) To store data
- D) To proxy HTTP

<details><summary>Answer</summary>

**A.** Even if the test process is killed.
→ [Expert](expert.en.md)

</details>
