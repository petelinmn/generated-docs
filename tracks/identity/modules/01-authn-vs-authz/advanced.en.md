---
title: "Authentication and authorization: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4"
status: draft
updated: 2026-12-15
---

# Authentication and authorization: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The principal and claims

After authentication the application works not with a password but with a principal: a set of claims about the subject — a name, a role, an identifier. In .NET this is `ClaimsPrincipal`. An anonymous caller has a principal too, but `Identity.IsAuthenticated` is false. Verified by running (ASP.NET Core 11, `TestServer`, a demo scheme with the `X-User` header):

```csharp
app.MapGet("/public", (ClaimsPrincipal u) => $"authenticated={u.Identity?.IsAuthenticated}");
app.MapGet("/me", (ClaimsPrincipal u) => $"hello {u.Identity?.Name}").RequireAuthorization();
app.MapGet("/admin", () => "secret").RequireAuthorization(p => p.RequireRole("admin"));
```

```text
/public  no header   -> 200 authenticated=False
/public  ada:user    -> 200 authenticated=True
/me      no header   -> 401
/me      ada:user    -> 200 hello ada
/admin   no header   -> 401
/admin   ada:user    -> 403
/admin   root:admin  -> 200 secret
```

The split of duties is visible: the authentication handler either established an identity or did not (then `401`); the authorization policy checked the role (then `403`). The whole example is one program with an `AuthenticationHandler` that reads the header and creates a `ClaimsIdentity`.

## Authentication assurance levels

NIST SP 800-63B-4 defines three levels of confidence (authenticator assurance level, AAL):

| Level | Meaning (per the document) | Re-authentication |
|---|---|---|
| AAL1 | basic confidence that the caller controls an authenticator; one factor is allowed | 30 days overall |
| AAL2 | high confidence, two different factors; the service must offer at least one phishing-resistant option | 24 hours overall, 1 hour of inactivity |
| AAL3 | very high confidence, a phishing-resistant authenticator with a non-exportable key, two factors | 12 hours overall, 15 minutes of inactivity |

The more valuable the resource (a payment, administrative access), the higher the level needed — and the more often confirmation is asked again.

## Where to check rights

Rights are checked on the server, at the resource, on every access: a hidden button does not protect an endpoint. Check not only "the role is sufficient" but also "this object belongs to this subject" — otherwise you get a vulnerability of accessing other people's objects by identifier ([access control](../../../application-security/modules/05-access-control/basics.en.md)). Permission models (roles, attributes, relationships) are in [module 05](../05-authorization-models/overview.en.md).

## 404 instead of 403

If the very existence of a resource is secret (someone's profile, a private repository), answer `404` instead of `403`: this does not reveal that the object exists. It is a policy decision, not a protocol rule.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [ASP.NET Core · authentication](../../../aspnet-core/modules/09-authentication/overview.en.md).

## Sources

- [NIST SP 800-63B-4, sections 2–3](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [ASP.NET Core: Overview of authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
