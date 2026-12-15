---
title: "SSO and federation"
lang: en
track: identity
kind: module
doc: overview
slug: 09-sso-and-federation
part: 2
levels: [1, 2, 3, 4]
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO and federation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Single sign-on (SSO) lets you sign in once and use many applications: an application (a service provider, SP) trusts the confirmation of sign-in from the identity provider. The confirmation is carried either by a SAML assertion (XML, corporate systems) or by an OpenID Connect ID token. Federation extends the trust to other organizations. SCIM solves a neighbouring task — automatic creation, updating and disabling of accounts in applications.

## Key ideas

- SSO = one confirmation of sign-in, many applications; each application has its own session.
- SAML 2.0: the IdP issues a signed assertion; bindings HTTP Redirect, POST, Artifact.
- The SP must verify the signature, issuer, recipient, validity window and replay.
- OIDC gives the same with JWTs; SAML is found in corporate and older systems.
- Federation is trust between organizations through metadata exchange.
- SCIM 2.0 manages the lifecycle: `/Users`, `/Groups`, `application/scim+json`.
- A user must be disabled everywhere: SCIM and ending sessions.

## Minimal example

```python
op = {"op": "replace", "path": "active", "value": False}
user = {"userName": "ada", "active": True}
user[op["path"]] = op["value"]
print(user["active"])
```

```text
False
```

## When to use and when not to

- ✅ Many applications and one employee directory: SSO.
- ✅ Partners and customers with their own IdPs: federation.
- ✅ Accounts must be created and disabled automatically: SCIM.
- ❌ Accepting an assertion without verifying the signature and the recipient.
- ❌ Treating disabling in the IdP as disabling in all applications.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | SSO, SAML, bindings, SCIM |
| [2. Advanced](advanced.en.md) | verifying an assertion, federation, provisioning |
| [3. Expert](expert.en.md) | attacks (replay, signature wrapping), interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Identity providers](../08-identity-providers/overview.en.md)
- - Protocol: [OpenID Connect](../07-openid-connect/overview.en.md)
- - Sessions: [Sessions and cookies](../03-sessions-and-cookies/overview.en.md)
- - XML security: [Application security · XML](../../../application-security/modules/08-deserialization-and-xml/overview.en.md)
- - [Track glossary](../../glossary.en.md)
