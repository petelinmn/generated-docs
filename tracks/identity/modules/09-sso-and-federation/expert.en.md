---
title: "SSO and federation: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO and federation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**SSO.** The user signs in once at the IdP, and applications (SPs, service providers) accept the confirmation of that sign-in. The IdP session records the fact of sign-in; each application creates its own session. Signing out "everywhere" is a separate problem (single logout), unreliable in practice: each application ends its own session separately.

**SAML 2.0.** An XML protocol: the IdP issues an **assertion** with authentication statements, attributes and authorization decisions; the roles are the principal, the IdP and the SP. Bindings: HTTP Redirect (GET), HTTP POST, HTTP Artifact (and others). A normal web sign-in: the SP redirects the browser to the IdP with a request, the IdP returns a response with a signed assertion through the browser by a POST form.

**What the SP checks.** The IdP's signature on the response or assertion (verified before parsing the content), the issuer, the recipient (`Audience`), the validity window (`NotBefore`/`NotOnOrAfter`), no replay (`ID`), correspondence to the request and the receiving address. The model checks the issuer, the window, the recipient and replay.

**Federation.** A trust relationship between organizations: an SP accepts assertions of someone else's IdP. Metadata is exchanged in advance (keys, addresses). OIDC federation works the same way, but the tokens are JWTs.

**SCIM 2.0.** A protocol for the **lifecycle** of accounts: the IdP (the SCIM client) creates, updates and disables users in the application (the SCIM server). The `User` and `Group` resources are at `/Users` and `/Groups`, the media type is `application/scim+json`; PATCH with the operations `add`, `remove`, `replace` (optional for a server).

> ⚠️ Verify: the set of mandatory SAML checks in "Under the hood" (the signature, binding to the request `InResponseTo`, `Recipient`) follows general practice and OWASP, not the text of the specification.

## Reference

| Element | SAML | OIDC |
|---|---|---|
| Format | an XML assertion | a JWT (the ID token) |
| Signature | an XML signature | JWS |
| Use | corporate, older applications | modern web, mobile, APIs |
| Discovery | XML metadata | `/.well-known/openid-configuration` |

| SCIM | Value |
|---|---|
| resources | `User`, `Group` |
| paths | `/Users`, `/Groups` |
| media type | `application/scim+json` |
| PATCH | `add`, `remove`, `replace` |

## Gotchas

### Gotcha 1. Parsing XML before verifying the signature

The model parses XML without verifying the signature; in real code the signature is verified before the content is used, and only the signed fragment is trusted.

### Gotcha 2. Wrapping a signed element

The XML signature wrapping attack: the signature is valid but the application reads another, unsigned element. Use a proven library and read only what the signature covers.

### Gotcha 3. Assertion replay

An assertion is valid within a window; without storing the `ID` it can be presented again (verified: `replayed assertion`).

### Gotcha 4. The wrong recipient

An assertion for another SP must be rejected (verified: `wrong audience`).

### Gotcha 5. Clocks and the window

The window is minutes; clock drift rejects valid responses. The tolerance is small and explicit (verified: `outside validity window`).

### Gotcha 6. Disabling in the IdP does not disable in the application

Without SCIM (or an equivalent) the account stays in the application; a deprovisioning channel is needed (verified: `deprovision -> False`).

## Code review checklist

- [ ] The signature is verified by a trusted library before the data is used.
- [ ] The issuer, recipient, window, replay and receiving address are verified.
- [ ] The user is matched by a stable identifier, not by email.
- [ ] Disabling a user in the IdP reaches the application (SCIM).
- [ ] IdP keys come from metadata, rotation is provided for.
- [ ] Sign-out ends the local session too.
- [ ] Sign-in errors do not reveal the reason to the user.

## Interview questions

**1. What is SSO and what is it not?**

<details><summary>Answer</summary>

One sign-in for many applications; not a shared password but a confirmation of sign-in from the IdP.

</details>

**2. The roles in SAML?**

<details><summary>Answer</summary>

The principal (the user), the IdP and the SP.

</details>

**3. What is inside a SAML assertion?**

<details><summary>Answer</summary>

Authentication statements, attributes and authorization decisions.

</details>

**4. What bindings does SAML have?**

<details><summary>Answer</summary>

HTTP Redirect, HTTP POST, HTTP Artifact (and SOAP and others).

</details>

**5. What does the SP check?**

<details><summary>Answer</summary>

The signature, issuer, recipient, window, replay, correspondence to the request.

</details>

**6. (Trick) What is XML signature wrapping?**

<details><summary>Answer</summary>

An attack where the signature stays valid and the application reads an unsigned element.

</details>

**7. How does SCIM differ from SAML/OIDC?**

<details><summary>Answer</summary>

SAML/OIDC is sign-in; SCIM is the account lifecycle (create, update, disable).

</details>

**8. What are SCIM's paths and media type?**

<details><summary>Answer</summary>

`/Users`, `/Groups`; `application/scim+json`.

</details>

**9. (Trick) Why is disabling in the IdP not enough?**

<details><summary>Answer</summary>

The account and active sessions in the application remain; SCIM and ending sessions are needed.

</details>

**10. What is federation?**

<details><summary>Answer</summary>

Trust between organizations: an SP accepts assertions of someone else's IdP via metadata exchange.

</details>

## Cheat sheet

```text
SSO: sign-in at the IdP → an assertion → the SP creates a session
SAML: signature, issuer, audience, window, replay
SCIM: /Users /Groups, PATCH add|remove|replace
disabling: IdP → SCIM → the application
```

## Related materials

- [Advanced](advanced.en.md), [OpenID Connect](../07-openid-connect/expert.en.md)

## Sources

- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [RFC 7643: SCIM Core Schema](https://www.rfc-editor.org/rfc/rfc7643)
- [SAML 2.0 (OASIS specifications)](https://docs.oasis-open.org/security/saml/v2.0/)
- [OWASP: SAML Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SAML_Security_Cheat_Sheet.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
