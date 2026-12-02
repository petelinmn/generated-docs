---
title: "Quiz: data access patterns"
lang: en
track: software-design
kind: module
doc: quiz
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: data access patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a Repository?

- A) A way to serialize objects
- B) An abstraction that gives access to domain objects as a collection and hides the storage method
- C) A class that contains all SQL queries of the application
- D) An in-memory object cache

<details><summary>Answer</summary>

**B.** Business code depends on an interface, not on a database.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a Unit of Work guarantee?

- A) That queries run faster
- B) That objects do not change
- C) Atomic application of a group of changes: all or nothing
- D) That every record will be read exactly once

<details><summary>Answer</summary>

**C.** In EF Core this role is played by `DbContext`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is a DTO for?

- A) Storing business rules
- B) Replacing a repository
- C) Executing transactions
- D) Passing only the needed data across a boundary without exposing an entity

<details><summary>Answer</summary>

**D.** In the example the password hash did not get into the response thanks to the DTO.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a Service Layer describe?

- A) The boundary of application scenarios: a method is one scenario and one transaction
- B) A way to map tables to classes
- C) Caching queries
- D) A format for passing data over the network

<details><summary>Answer</summary>

**A.** Controllers stay thin as a result.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is the essence of Data Mapper?

- A) Each query runs on a separate thread
- B) A separate mapper translates between an object and a row, the domain does not know the storage
- C) The object saves itself to the database
- D) All data is kept in one dictionary

<details><summary>Answer</summary>

**B.** The opposite is Active Record.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is the N+1 problem?

- A) A lack of N+1 connections in the pool
- B) An error with N+1 simultaneous transactions
- C) One query for a list and N more queries for the related records
- D) A query that returns N+1 rows instead of N

<details><summary>Answer</summary>

**C.** Cured with eager loading or a batch query by a set of keys.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why must a repository return materialized collections?

- A) Materialized collections take less memory
- B) Lazy sequences cannot be serialized
- C) The language forbids returning lazy sequences
- D) A lazy sequence runs on enumeration, possibly after the connection is closed

<details><summary>Answer</summary>

**D.** In the example the error appeared on enumeration outside the connection.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When is Active Record reasonable?

- A) When objects almost repeat the tables and the logic is simple (CRUD)
- B) When a complex domain with rich rules is needed
- C) When independence from the database is needed
- D) Never: it is an anti-pattern

<details><summary>Answer</summary>

**A.** For a complex domain Data Mapper is chosen.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Is your own repository needed over EF Core for simple CRUD?

- A) No, but then a service locator is needed
- B) Usually not: `DbContext` and `DbSet` already play this role
- C) Yes, mandatory in any project
- D) Yes, otherwise tests cannot be written

<details><summary>Answer</summary>

**B.** A repository is justified for complex aggregates and tests without a database.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What must a Specification look like for the ORM to run it on the database side?

- A) As a stored SQL string concatenated by hand
- B) As a class with virtual methods
- C) As an expression tree that the ORM will translate into SQL
- D) As an ordinary `Func<T,bool>` delegate

<details><summary>Answer</summary>

**C.** A delegate would run in memory after all rows were fetched.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why is a repository that returns `IQueryable` considered a leaky abstraction?

- A) `IQueryable` cannot be used with interfaces
- B) `IQueryable` always loads the whole table into memory
- C) `IQueryable` is forbidden in .NET 11
- D) The caller completes the query: storage details get into business code and execution happens at an unexpected moment

<details><summary>Answer</summary>

**D.** So a repository returns a concrete result or accepts a specification.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is N+1 often not noticed during development?

- A) With a small volume of test data the difference in the number of queries is small; it shows under load
- B) Because the ORM hides all queries from the logs
- C) Because N+1 occurs only in Python
- D) Because databases cache all queries forever

<details><summary>Answer</summary>

**A.** So queries are counted in tests, as in the example with a counter.
→ [Expert theory](expert.en.md)

</details>
