---
title: "Access control: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Access control: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Any permission check is a function of three arguments: who, does what, to what. It is called at one point (policy enforcement point), and a separate part decides (policy decision point). The further the check is from the data, the easier it is to find a way around.

```mermaid
flowchart LR
    R[Request] --> A[Authentication] --> P[Endpoint policy] --> L[Load object] --> O[Object check] --> D[Data]
```

## Reference

### Where to check

| Layer | What it checks | What it does not see |
|---|---|---|
| reverse proxy, gateway | sign-in, coarse rights by path | the object |
| endpoint | role, scope | the object |
| service or handler | object and operation | bypasses through other code |
| database | rows (RLS) | business rules outside the row |

### Multitenancy

The tenant identifier is taken from the token and added to all queries: with ORM global filters or row-level security in the database. An ORM filter is turned off by an explicit call (`IgnoreQueryFilters` in EF Core) and does not apply to raw SQL that goes around it, so RLS is more reliable. Cache and queue keys must include the tenant too.

### Identifiers

| Kind | Guessable | Note |
|---|---|---|
| auto-increment | yes | also shows the number of objects |
| UUIDv7 | hard | contains the creation time |
| UUIDv4 | practically no | still not a secret |

## Gotchas

### Checking only the first operation

The order list is filtered by user, but `PUT /orders/{id}`, export and print are not. Check every path to the object, including batch operations and nested references: the request body can also carry someone else's identifiers.

### Different reading of the path

The proxy forbids `/admin`, while the app treats `/Admin` or `/admin/` as the same route. Check permissions in the app, not only by the path string on the proxy.

### The method that was forgotten

The rule is written for `POST`, but the handler also answers `PUT`. A deny-by-default policy closes such holes.

### Cache

A response with personal data is cached by URL alone and reaches another user. Mark such responses `Cache-Control: private` or `no-store`.

## Trade-offs and alternatives

- Roles are simple, but as requirements grow their number explodes; then you move to attribute policies or relations.
- An external authorization service gives uniform rules and audit but adds a network call and a point of failure.
- Permissions in a token are fast but go stale; a database check is exact but more expensive.
- RLS protects even against code mistakes, but the rules are harder to debug and test.

## Interview questions

**1. How does authentication differ from authorization?**

<details><summary>Answer</summary>

The first establishes identity, the second decides what that identity may do.

</details>

**2. What is IDOR?**

<details><summary>Answer</summary>

Access to someone else's object by swapping the identifier, because the owner is not checked.

</details>

**3. Does a GUID solve the problem?**

<details><summary>Answer</summary>

No: it only makes enumeration harder, while addresses end up in logs, history and links.

</details>

**4. `403` or `404` for someone else's object?**

<details><summary>Answer</summary>

`404` does not reveal that the object exists; `403` fits when the object is visible anyway.

</details>

**5. What are vertical and horizontal privilege escalation?**

<details><summary>Answer</summary>

Vertical is gaining the rights of a higher role; horizontal is access to the data of another user with the same role.

</details>

**6. What is mass assignment?**

<details><summary>Answer</summary>

The client sets model fields it must not change, because the request body is bound as a whole.

</details>

**7. Why a fallback policy?**

<details><summary>Answer</summary>

So that a forgotten attribute means refusal rather than open access.

</details>

**8. Is checking permissions at the gateway enough?**

<details><summary>Answer</summary>

No: the gateway does not know the object's owner, and internal calls may go around it.

</details>

**9. What is a confused deputy?**

<details><summary>Answer</summary>

A privileged component performs an action at the request of someone without rights, using its own rights. CSRF and SSRF are examples.

</details>

**10. How do you test access control?**

<details><summary>Answer</summary>

For every operation: not signed in, another user, insufficient role, the rightful user.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a user's object | owner in the query condition |
| all endpoints | fallback policy |
| input | DTO with allowed fields |
| tenants | filter plus RLS |
| personal responses | `Cache-Control: private` |

## Related materials

- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- [SQL Server: security](../../../mssql/modules/13-security/overview.en.md)

## Sources

- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [EF Core: Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
- [OWASP: Multi-Tenant Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Multi_Tenant_Security_Cheat_Sheet.html)
