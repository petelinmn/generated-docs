---
title: "Identity providers: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity providers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OpenID Connect](../07-openid-connect/basics.en.md) · **Time:** ~1.5 h

## What an identity provider does

- stores accounts and credentials (or federates them from another directory);
- authenticates: password, MFA, passkeys ([module 02](../02-passwords-and-mfa/overview.en.md));
- keeps the sign-in session and SSO;
- issues ID, access and refresh tokens, publishes keys (JWKS);
- provides administration: clients, roles, groups, policies.

## Three popular providers

| | Keycloak | Microsoft Entra ID | Auth0 |
|---|---|---|---|
| Model | open source, self-hosted | the Microsoft cloud | a cloud service |
| Isolation | a realm — "a set of users, credentials, roles, and groups", isolated from others | a tenant | a tenant with the domain `{yourDomain}` |
| Issuer address | `http(s)://<host>/realms/<realm>` | `https://login.microsoftonline.com/{tenant}/v2.0` | `https://{yourDomain}/` |

For Entra ID `{tenant}` is replaced with `common` (personal and work accounts), `organizations` (work or school only), `consumers` (personal only) or the identifier or domain of a specific tenant. For Auth0 the discovery document is at `https://{yourDomain}/.well-known/openid-configuration`.

> ⚠️ Verify: the Keycloak discovery URL (`/realms/<realm>/.well-known/openid-configuration`) could not be checked against the documentation text; running the server was not possible in this environment (no Docker).

## Running Keycloak for learning

```bash
# WARNING: a disposable dev instance with a throwaway admin password; never use start-dev in production
docker run -p 127.0.0.1:8080:8080 -e KC_BOOTSTRAP_ADMIN_USERNAME=admin -e KC_BOOTSTRAP_ADMIN_PASSWORD=admin quay.io/keycloak/keycloak:26.8.2 start-dev
```

The command is taken from the Keycloak guide (the image `quay.io/keycloak/keycloak:26.8.2`); the administration console is at `http://localhost:8080/admin`. `start-dev` is the development mode: only for a disposable environment, the `admin` password is for learning.

## What is configured for an application

1. **A client** (the application): the type — public (SPA, mobile) or confidential (server); exact `redirect_uri`; the flow — the authorization code with PKCE ([OAuth 2.0](../06-oauth2/basics.en.md)).
2. **Scopes and claims**: what goes into tokens. In Keycloak one defines "protocol mappers" and role-to-scope mappings for a client; they determine the claims in the OIDC token or the SAML assertion.
3. **Roles and groups**: arrive in the token as claims; the application maps them to its own rights ([authorization models](../05-authorization-models/basics.en.md)).

## Connecting an application

The application needs only the issuer address. Verified by running (Python 3.14): building the document address and checking the received document.

```python
def discovery_url(issuer: str) -> str:
    return issuer.rstrip("/") + "/.well-known/openid-configuration"

REQUIRED = ["issuer", "authorization_endpoint", "token_endpoint", "jwks_uri", "response_types_supported"]

def check_discovery(requested_issuer: str, doc: dict) -> list[str]:
    problems = [f"missing {k}" for k in REQUIRED if k not in doc]
    if doc.get("issuer") != requested_issuer:                 # the issuer must equal the one we asked for
        problems.append(f"issuer mismatch: {doc.get('issuer')!r}")
    for k in ("authorization_endpoint", "token_endpoint", "jwks_uri"):
        if k in doc and not doc[k].startswith("https://"):
            problems.append(f"{k} is not https")
    if "code" not in doc.get("response_types_supported", []): problems.append("no code flow")
    return problems
```

Run:

```text
Keycloak  http://localhost:8080/realms/learn/.well-known/openid-configuration
Entra ID  https://login.microsoftonline.com/{tenant}/v2.0/.well-known/openid-configuration
Auth0     https://{domain}/.well-known/openid-configuration
good: []
mix-up: ["issuer mismatch: 'https://evil.example'"]
http: ['token_endpoint is not https']
```

The three addresses follow the patterns from the providers' documentation. The document check: missing fields, an `issuer` mismatch (a sign of provider substitution, mix-up) and an insecure endpoint address are rejected.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [OpenID Connect](../07-openid-connect/basics.en.md).

## Sources

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
