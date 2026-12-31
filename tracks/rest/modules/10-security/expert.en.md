---
title: "10 · Security: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 10 · Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

The server looks a user up by the SHA-256 of the presented token. For long random tokens a fast hash is enough; for passwords it is not, those need slow algorithms. The scheme name `Bearer` is compared case-insensitively, as RFC 9110 requires. `Vary: Origin` is always sent: the response depends on `Origin`, and a cache must not hand a permission to another origin.

## Reference: OWASP API Security Top 10 (2023)

| No. | Risk |
|---|---|
| 1 | Broken Object Level Authorization |
| 2 | Broken Authentication |
| 3 | Broken Object Property Level Authorization |
| 4 | Unrestricted Resource Consumption |
| 5 | Broken Function Level Authorization |
| 6 | Unrestricted Access to Sensitive Business Flows |
| 7 | Server Side Request Forgery |
| 8 | Security Misconfiguration |
| 9 | Improper Inventory Management |
| 10 | Unsafe Consumption of APIs |

## Pitfalls

### One forgotten check

Orders are protected, invoices are not, although the code is next door. A check written anew in every handler will be skipped one day. A function "find this user's object", without which the object cannot be obtained, is safer.

### A preflight without a token

`OPTIONS` arrives without `Authorization`. If authentication stands before CORS, the preflight gets `401`, and the browser reports a CORS error although the real request would be allowed.

### An error without a CORS header

If `401` or `500` leaves without `Access-Control-Allow-Origin`, the script sees neither status nor body. The training server adds the header in every response of `reply`.

### 404 versus 403 and response time

Equal text does not help if "no object" and "someone else's object" take noticeably different time or differ in headers.

## Code review checklist

- [ ] Every access by identifier checks the owner.
- [ ] Writable fields are listed explicitly.
- [ ] Returned fields are listed explicitly.
- [ ] Administrative functions check the role.
- [ ] `OPTIONS` requires no authentication.
- [ ] CORS origins come from a whitelist.
- [ ] No tokens in addresses or logs.

## Trade-offs and alternatives

A JWT is verified without contacting a server but is hard to revoke. An opaque token is revoked at once and needs the network. `404` instead of `403` hides existence and complicates debugging. Checks at a gateway are convenient for authentication but do not know the object's owner — authorization stays in the service.

## Interview questions

**1. Authentication and authorization?**

<details><summary>Answer</summary>

Who it is and what they may do.

</details>

**2. 401 or 403?**

<details><summary>Answer</summary>

`401` — not identified, `403` — identified but forbidden.

</details>

**3. What is BOLA?**

<details><summary>Answer</summary>

Access to another's object by substituting the identifier.

</details>

**4. Do UUIDs save us?**

<details><summary>Answer</summary>

Only from enumeration; a permission check is still needed.

</details>

**5. What is mass assignment?**

<details><summary>Answer</summary>

A client changes fields it must not, because the body is copied into the object as a whole.

</details>

**6. What is PKCE for?**

<details><summary>Answer</summary>

So that an intercepted authorization code cannot be exchanged without a secret known only to whoever started the flow.

</details>

**7. Is a JWT encrypted?**

<details><summary>Answer</summary>

An ordinary signed JWT is not.

</details>

**8. Trick question: does CORS protect an API from foreign requests?**

<details><summary>Answer</summary>

No. It restricts reading the response in a browser.

</details>

**9. Where to check permissions — at the gateway or in the service?**

<details><summary>Answer</summary>

Object permissions belong where the data about the object is.

</details>

**10. How to store API keys?**

<details><summary>Answer</summary>

A hash, a prefix for lookup, a lifetime and revocation.

</details>

## Cheat sheet

```text
HTTPS → 401 (who?) → 404/403 (this object?) → allowed fields only
```

## Related materials

- [Application security](../../../application-security/overview.en.md)

## Sources

- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/)
- [RFC 9110: Authentication](https://www.rfc-editor.org/rfc/rfc9110.html#name-http-authentication)
