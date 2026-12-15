---
title: "Authentication and authorization: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4"
status: draft
updated: 2026-12-15
---

# Authentication and authorization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Three outcomes of authentication.** A handler in ASP.NET Core returns `Success` (identity established), `NoResult` (no credentials — not its case) or `Fail` (credentials present but invalid). In the example from the advanced level there is no header, the handler returns `NoResult`, the principal is anonymous, and an endpoint with `RequireAuthorization` answers `401`. Separating `NoResult` from `Fail` lets several schemes coexist: each tries its own credentials.

**Challenge and forbid.** When authorization fails, the framework chooses between two actions: *challenge* (demand authentication — `401` or a redirect to sign-in) and *forbid* (authenticated but not allowed — `403`). Verified: an anonymous caller on `/admin` got `401`, an ordinary user got `403`.

**Sign-in state.** A session identifier is an opaque reference to a record on the server; a token is a self-contained statement with a signature. Revoking a session is immediate, revoking a token is limited by its lifetime unless the server keeps a revocation list. This difference is covered by [module 03](../03-sessions-and-cookies/overview.en.md) and [module 04](../04-tokens-and-jwt/overview.en.md).

## Reference

| Situation | Response | Header |
|---|---|---|
| no credentials or they are invalid | `401` | `WWW-Authenticate` is required |
| identity known, rights insufficient | `403` | — |
| the existence of the resource is not revealed | `404` | — |
| too many failed attempts | `429` | `Retry-After` when possible |

## Gotchas

### Gotcha 1. `401` instead of `403` and the other way round

If the server answers `403` to an unknown caller, the client does not know it has to sign in; if it answers `401` to a known but disallowed caller, the client keeps asking to sign in. Verified in both implementations: an anonymous request — `401`, an ordinary user on `/admin` — `403`.

### Gotcha 2. "Signed in" ≠ "allowed"

`/me` with an ordinary user's token returned `200`, while `/admin` returned `403`: one authentication, different rights. Checking only `IsAuthenticated` lets any signed-in user through.

### Gotcha 3. A check in the UI

A hidden button does not stop calling the endpoint directly; the right is checked on the server every time.

### Gotcha 4. Two passwords are not MFA

Two factors of the same category ("knowledge") do not make multi-factor; AAL2 requires two **different** factors.

### Gotcha 5. The anonymous principal is not `null`

In .NET an anonymous caller has a `ClaimsPrincipal`, but `IsAuthenticated` is false (verified: `authenticated=False`); code like `if (user != null)` lets anonymous callers in.

## Code review checklist

- [ ] Authentication and authorization are separated; `401` or `403` is chosen deliberately.
- [ ] Rights are checked on the server for every resource, including object ownership.
- [ ] `IsAuthenticated` is checked, not the presence of a user object.
- [ ] MFA is built on different factors.
- [ ] `WWW-Authenticate` is set for `401`.
- [ ] For secret resources the decision "`403` or `404`" has been made.

## Interview questions

**1. How does authentication differ from authorization?**

<details><summary>Answer</summary>

Authentication establishes who the caller is; authorization decides what is allowed. A failure of the first is `401`, of the second `403`.

</details>

**2. (Trick) What does `401 Unauthorized` mean?**

<details><summary>Answer</summary>

Despite the name it is "not authenticated": there are no valid credentials. The server must send `WWW-Authenticate`.

</details>

**3. Which code do you return to an ordinary user on an admin page?**

<details><summary>Answer</summary>

`403`: the identity is known, rights are missing (verified: `/admin` for `ada:user` — `403`). `404` if the existence of the page must be hidden.

</details>

**4. Name three authentication factors.**

<details><summary>Answer</summary>

Knowledge (a password), possession (a key, a phone), inherence (biometrics).

</details>

**5. (Trick) Are a password and a secret question MFA?**

<details><summary>Answer</summary>

No: both are "knowledge", one factor.

</details>

**6. How does a session differ from a token?**

<details><summary>Answer</summary>

A session: state on the server, the client holds an identifier, revocation is immediate. A token: state in the token, the server checks the signature, revocation is limited by lifetime or needs a list.

</details>

**7. What are a principal and claims?**

<details><summary>Answer</summary>

A principal is the application's representation of the caller, claims are its attributes (name, role). In .NET these are `ClaimsPrincipal` and `Claim`.

</details>

**8. (Trick) An anonymous request reached a handler: what is `User`?**

<details><summary>Answer</summary>

In ASP.NET Core an empty principal with `IsAuthenticated == false`, not `null`.

</details>

**9. What does `NoResult` mean in an authentication handler?**

<details><summary>Answer</summary>

There are no credentials of this scheme in the request; it is not an error, and other schemes may try.

</details>

**10. Why does a hidden button not protect?**

<details><summary>Answer</summary>

The client controls requests: the endpoint can be called directly. The check must be on the server.

</details>

**11. What is AAL?**

<details><summary>Answer</summary>

The authenticator assurance level of NIST SP 800-63B-4: AAL1 — basic, AAL2 — two different factors, AAL3 — a phishing-resistant authenticator with a non-exportable key.

</details>

## Cheat sheet

```text
authn: who?   -> 401 (WWW-Authenticate)
authz: may?   -> 403 (or 404 to hide)
factors: knowledge / possession / inherence   MFA = different factors
session: state on the server   token: state in the token
IsAuthenticated, not user != null
```

## Related materials

- [Advanced](advanced.en.md), [Application security · access control](../../../application-security/modules/05-access-control/expert.en.md).

## Sources

- [RFC 9110, section 15.5 (codes 401 and 403)](https://www.rfc-editor.org/rfc/rfc9110#name-client-error-4xx)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
