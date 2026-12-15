---
title: "SSO and federation: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO and federation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## SAML or OIDC

| Criterion | SAML | OIDC |
|---|---|---|
| A new application, an SPA, mobile | rarely | preferred |
| A corporate system that requires SAML | yes | no |
| Size and simplicity | heavy XML | a compact JWT |

The choice is often dictated by the consuming application: many corporate products only speak SAML. An IdP usually supports both.

## Flows: SP-initiated and IdP-initiated

- **SP-initiated**: the user opens the application, it sends a request to the IdP and then compares the response with the request (`InResponseTo`).
- **IdP-initiated**: the user starts from the IdP portal, the response arrives without a request. There is no binding to a request, so the risk of a substituted response is higher; many recommendations advise preferring SP-initiated where possible.

## Attacks

- **Replay**: store the assertion `ID` until the end of the window (verified: `replayed assertion`).
- **Recipient substitution**: verify `Audience` and the receiving address (verified: `wrong audience`).
- **Signature wrapping**: the signature is valid but another element is read; use a mature library and take data only from the signed fragment.
- **Unsafe XML parsing**: external entities (XXE); disable them in the parser ([XML security](../../../application-security/modules/08-deserialization-and-xml/advanced.en.md)).

## Sign-out

Single logout requires the IdP to notify all applications; in practice it is unreliable. The minimum: the application ends its own session and redirects to the IdP's sign-out; for critical applications — short sessions and re-authentication.

## Provisioning and deprovisioning

SCIM automates: creation on hiring, updating attributes and groups, disabling on termination. The principle "disabled in the directory → disabled everywhere"; also end active sessions and revoke tokens ([tokens](../04-tokens-and-jwt/advanced.en.md)). More in the identity lifecycle module.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · XML](../../../application-security/modules/08-deserialization-and-xml/basics.en.md).

## Sources

- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [RFC 7643: SCIM Core Schema](https://www.rfc-editor.org/rfc/rfc7643)
- [SAML 2.0 (OASIS specifications)](https://docs.oasis-open.org/security/saml/v2.0/)
- [OWASP: SAML Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SAML_Security_Cheat_Sheet.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
