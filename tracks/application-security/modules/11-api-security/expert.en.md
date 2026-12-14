---
title: "API security: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# API security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

API authorization is three independent questions: may the function be called, may this object be used, may this field be seen or changed. Skipping any of them gives its own class of vulnerabilities.

```mermaid
flowchart LR
    R[Request] --> A[Authenticate] --> L[Rate limit] --> F[Function] --> O[Object] --> P[Properties] --> S[Response]
```

## Reference

### API styles and their specifics

| Style | Particular risk | Measure |
|---|---|---|
| REST | identifier enumeration | object check |
| GraphQL | expensive nested queries, batches and aliases | depth and complexity limits, permissions in resolvers |
| gRPC | large messages, open reflection | size limit, permissions in an interceptor |
| WebSocket | check only on connect | check every action, `Origin` |
| webhooks | forged sender, replay | signature, timestamp |

In gRPC for .NET the received message size is limited to 4 MB by default.

## Gotchas

### A limit per request, not per operation

GraphQL allows a hundred `login` aliases in one HTTP request. A request-count limit does not see this: count operations.

### Different checks in different versions

The mobile app moved to `/v2`, while `/v1` stayed without the new permission check.

### A webhook signature

```python
import hashlib, hmac

def verify(secret, body, timestamp, signature, now):
    expected = hmac.new(secret, f"{timestamp}.".encode() + body, hashlib.sha256).hexdigest()
    return abs(now - timestamp) <= 300 and hmac.compare_digest(expected, signature)

s = b"whsec"
sig = hmac.new(s, b"1000." + b'{"paid":true}', hashlib.sha256).hexdigest()
print(verify(s, b'{"paid":true}', 1000, sig, 1100),
      verify(s, b'{"paid": true}', 1000, sig, 1100),
      verify(s, b'{"paid":true}', 1000, sig, 2000))
```

```text
True False False
```

The exact sequence of bytes is signed: parsed and re-serialized JSON will not pass. The timestamp limits replay.

### Documentation open to all

Swagger UI in production hands the attacker a ready map.

## Trade-offs and alternatives

- A gateway with common rules is easier to run, but it does not know object owners.
- A strict request schema cuts off extras but makes evolving versions harder.
- Strict limits protect but hinder legitimate integrations: you need different plans and headers with the remaining quota.
- mTLS identifies services reliably but complicates issuing and rotating certificates.

## Interview questions

**1. What is BOLA?**

<details><summary>Answer</summary>

Access to someone else's object through an API because object permissions are not checked; the same as IDOR.

</details>

**2. How does BFLA differ from BOLA?**

<details><summary>Answer</summary>

BFLA is access to a function the role must not have; BOLA is access to someone else's object.

</details>

**3. How do you protect an API against password guessing?**

<details><summary>Answer</summary>

Limits per account and address, delays, MFA, alerts.

</details>

**4. What is excessive data exposure?**

<details><summary>Answer</summary>

The response contains fields the client neither needs nor may see.

</details>

**5. Where does the limit key come from?**

<details><summary>Answer</summary>

From the verified identity; for anonymous users from the address received from a trusted proxy.

</details>

**6. What is dangerous in GraphQL?**

<details><summary>Answer</summary>

The client builds the query: depth, complexity, aliases and permissions in every resolver.

</details>

**7. How do you verify a webhook?**

<details><summary>Answer</summary>

HMAC over body and time, constant-time comparison, a time window and replay tracking.

</details>

**8. Does an internal API need protection?**

<details><summary>Answer</summary>

Yes: an internal network does not guarantee trust.

</details>

**9. What to do with old versions?**

<details><summary>Answer</summary>

Announce a date, watch usage and switch them off.

</details>

**10. API key or OAuth?**

<details><summary>Answer</summary>

A key identifies an application; acting on behalf of a user needs OAuth with limited rights.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| objects | owner check |
| fields | input and output DTOs |
| resources | limits and paging |
| versions | inventory and retirement |
| foreign data | schema, timeout, size |

## Related materials

- [API design and idempotency](../../../system-design/modules/05-api-design/overview.en.md)
- [gRPC service](../../../csharp/recipes/grpc-service/overview.en.md)

## Sources

- [OWASP: GraphQL Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/GraphQL_Cheat_Sheet.html)
- [gRPC for .NET: configuration](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)
- [OWASP API Security Project](https://owasp.org/www-project-api-security/)
