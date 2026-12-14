---
title: "Quiz: access control"
lang: en
track: application-security
kind: module
doc: quiz
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: access control

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A user changes `id` in the address and sees someone else's invoice. This is

- A) XSS
- B) IDOR
- C) CSRF
- D) injection

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where should the current user's identifier come from?

- A) a request parameter
- B) a hidden form field
- C) a verified session or token
- D) `localStorage`

<details><summary>Answer</summary>

**C.** The client can change the rest at will. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Find the error

```csharp
app.MapDelete("/posts/{id}", (int id, Db db) => db.Delete(id)).RequireAuthorization();
```

<details><summary>Answer</summary>

Only sign-in is checked: any user can delete any post. An author check is needed. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What happens to an endpoint with no attributes under a "sign-in required" fallback policy?

<details><summary>Answer</summary>

An anonymous request gets `401`. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does the handler return for the body `{"name":"eve","isAdmin":true}`?

```csharp
app.MapPost("/users", (User u) => $"name={u.Name} admin={u.IsAdmin}");
```

<details><summary>Answer</summary>

```text
name=eve admin=True
```

This is mass assignment. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is the main defence against mass assignment?

- A) a separate DTO with the allowed fields
- B) client-side validation
- C) HTTPS
- D) CORS

<details><summary>Answer</summary>

**A.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which models take the particular object into account? Choose all

- [ ] A) ABAC
- [ ] B) ReBAC
- [ ] C) pure RBAC

<details><summary>Answer</summary>

**A, B.** RBAC looks only at the role. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where should a user's list of objects be filtered?

<details><summary>Answer</summary>

In the database query itself, so that other people's data does not leave the store and paging does not break. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does an EF Core global filter protect against every bypass?

<details><summary>Answer</summary>

No: `IgnoreQueryFilters` turns it off, and code that goes around the ORM does not see it. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is caching by URL dangerous for personal data?

<details><summary>Answer</summary>

One user's response reaches another; `Cache-Control: private` or `no-store` is needed. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does a UUIDv7 reveal besides the identifier itself?

<details><summary>Answer</summary>

The time the object was created. → [Expert theory](expert.en.md)

</details>
