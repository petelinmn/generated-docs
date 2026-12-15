---
title: "Identity providers: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity providers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**What is common.** Any IdP implements: authentication and a session, issuing tokens (code + PKCE, client credentials, refresh), publishing metadata and keys, revocation and introspection, client administration. The application depends only on standard contracts: the discovery document, JWKS, the token format.

**What differs.** Terminology (realm / tenant), the set and names of claims, ways of mapping roles, limits, supported flows and extensions.

**The discovery document.** The client requests `<issuer>/.well-known/openid-configuration`; the `issuer` value in it must match the one requested. Auth0 additionally serves authorization server metadata at `/.well-known/oauth-authorization-server`.

## Reference

| Parameter | Keycloak | Entra ID | Auth0 |
|---|---|---|---|
| Isolation | realm | tenant | tenant |
| Issuer | `/realms/<realm>` | `login.microsoftonline.com/{tenant}/v2.0` | `https://{yourDomain}/` |
| Administration | the `/admin` console | the Entra portal | the Auth0 dashboard |

## Gotchas

### Gotcha 1. Lock-in to one provider

Non-standard claims and features spread over the code. Isolate them in one mapping layer.

### Gotcha 2. `start-dev` in production

The `start-dev` mode is for development; the `admin` password from the guide is for learning.

### Gotcha 3. `common` without checking the issuer

With `common` a user can come from any tenant; without checking the tenant the application admits outsiders.

### Gotcha 4. Issuer substitution

A document with a different `issuer` is a sign of mix-up; verified: `issuer mismatch` is rejected.

### Gotcha 5. Insecure addresses

Endpoints not over `https` are rejected (verified: `token_endpoint is not https`); local development is the exception.

### Gotcha 6. A stale role in the token

Roles in the token are current at the time of issue; changes take effect after the token is refreshed.

## Code review checklist

- [ ] The application depends only on the `issuer` and standard claims.
- [ ] The document's `issuer` is compared with the requested one; endpoints are `https`.
- [ ] For multi-tenant applications `iss` and the tenant are verified.
- [ ] Keys are cached, refreshing on an unknown `kid` is limited.
- [ ] Role mapping is in one place.
- [ ] `start-dev` and learning passwords are not used in production.
- [ ] Client secrets are not in the repository.

## Interview questions

**1. What is an IdP and why?**

<details><summary>Answer</summary>

A service that authenticates users and issues tokens; the application does not store passwords and uses standard protocols.

</details>

**2. How does a realm differ from a tenant?**

<details><summary>Answer</summary>

These are the isolation units in Keycloak and in Entra ID/Auth0 respectively: users, roles, clients and settings are separate.

</details>

**3. What are the `{tenant}` values in Entra ID?**

<details><summary>Answer</summary>

`common`, `organizations`, `consumers`, a tenant identifier or domain.

</details>

**4. What does an application do knowing only the `issuer`?**

<details><summary>Answer</summary>

It requests the discovery document and takes the endpoints and `jwks_uri` from it.

</details>

**5. (Trick) What is mix-up and how to defend?**

<details><summary>Answer</summary>

Substituting one provider's response for another's; compare the `issuer` and keep separate settings per provider.

</details>

**6. Why `redirect_uri` on the provider side?**

<details><summary>Answer</summary>

The provider redirects only to registered addresses so that codes and tokens do not reach an attacker.

</details>

**7. (Trick) What is dangerous about `start-dev`?**

<details><summary>Answer</summary>

It is a development mode not meant for production.

</details>

**8. How not to get locked in to a provider?**

<details><summary>Answer</summary>

Rely on standard claims and keep role mapping in one layer.

</details>

**9. (Trick) What to check for a multi-tenant application?**

<details><summary>Answer</summary>

The issuer and the tenant from the token; do not accept just anyone.

</details>

**10. How to refresh keys?**

<details><summary>Answer</summary>

Cache the JWKS, refresh on an unknown `kid` with a rate limit.

</details>

## Cheat sheet

```text
a provider = stores users + issues tokens
the application knows: issuer → discovery → jwks
realm (Keycloak) | tenant (Entra, Auth0)
verify issuer, https, tenant; roles in one layer
```

## Related materials

- [Advanced](advanced.en.md), [OpenID Connect](../07-openid-connect/expert.en.md)

## Sources

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
