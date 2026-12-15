---
title: "Identity providers: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity providers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Choosing a provider

| Criterion | Notes |
|---|---|
| Operations | you upgrade, scale and back up Keycloak yourself; cloud providers take this on |
| Cost | cloud — by the number of users/features; Keycloak — the cost of infrastructure and people |
| Control and data location | full with Keycloak; with cloud ones — by the provider's terms |
| Integrations | Entra ID is deeply built into Microsoft 365 and Azure; Auth0 has convenient SDKs |
| Lock-in | the more non-standard features, the harder it is to change the provider |

## The tenant model

One organization can use several realms/tenants (for example to separate environments: dev, test, prod). An application accepting users of different organizations (multi-tenant) must verify the issuer: in Entra ID with `common` the `iss` value depends on the user's tenant, and any tenant cannot be accepted without a check.

## Roles, groups and claims

Claims in a token are shaped by the provider's configuration. Good practice: the application reads **standard** claims (`sub`, `email`, `groups`/roles in an agreed format) and maps them to its rights in one place; then the provider can be changed by changing configuration. Do not put extra into a token: the size grows and the data goes stale.

## Mix-up and issuer verification

If an application works with several providers, an attacker may slip a response of one provider as if from another. The defence: each provider has its own entry (issuer, keys, `client_id`), the token's `iss` is compared with the issuer it was requested from, and a discovery document is accepted only when `issuer` == the address requested. Verified: `issuer mismatch` is rejected.

## Keys and rotation

The provider rotates signing keys; the application takes them from `jwks_uri`, caches them and refreshes on an unknown `kid`, but not more often than reasonable (otherwise an attacker makes it request the JWKS on every request).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Tokens and JWT](../04-tokens-and-jwt/advanced.en.md).

## Sources

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
