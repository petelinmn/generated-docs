---
title: "OAuth attacks and defences: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth attacks and defences: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The threat model.** An attacker can: slip the victim a link, intercept a redirect (logs, extensions, an application's URL scheme), control part of an address on a trusted domain, run a second (malicious) provider, read leaked tokens. Each defence closes a specific step of the flow.

**The attack–defence mapping (verified on a model):**

- `redirect_uri` substitution → an exact string comparison;
- code interception → PKCE (`S256`): a thief without the verifier gets `PKCE mismatch`;
- PKCE downgrade (the attacker removes `code_challenge`) → the server requires PKCE;
- login CSRF (someone else's code into the victim's browser) → `state` bound to the session;
- mix-up (one provider's response accepted as another's) → separate provider settings and the `iss` parameter in the authorization response (RFC 9207), compared with the issuer;
- token leakage → a short lifetime, limiting the recipient (`aud`), binding to the sender (mTLS, DPoP), refresh-token rotation;
- tokens in URLs and `Referer` → a code instead of a token in the address, `Referrer-Policy`, not using implicit.

**Leakage through an open redirect.** If a trusted domain has an open redirector, the attacker builds a `redirect_uri` that passes by prefix and redirects the code outward; an exact comparison closes this, and the client must have no open redirectors.

> ⚠️ Verify: the list of RFC 9700 measures in "Under the hood" (sender-constrained tokens, the `iss` parameter per RFC 9207) is given by the general content of the recommendations; check the exact wording and section numbers against the RFC text.

## Reference

| Attack | Defence | Where verified |
|---|---|---|
| `redirect_uri` substitution | an exact match | model: `blocked: redirect_uri not allowed` |
| code interception | PKCE `S256` | model: `blocked: PKCE mismatch` |
| PKCE downgrade | mandatory PKCE | model: `blocked: PKCE required` |
| login CSRF | `state` | model: `blocked: state mismatch` |
| mix-up | `iss` + provider settings | module 08 |
| token leakage | lifetime, `aud`, binding | modules 04, 10 |

## Gotchas

### Gotcha 1. A prefix instead of an exact match

`startswith` admits an address with the same beginning (verified: prefix match → `ATTACK SUCCEEDS`).

### Gotcha 2. PKCE "if the client sent it"

A server that accepts a request without `code_challenge` does not protect against a downgrade (verified: `server requires PKCE: False` → success).

### Gotcha 3. `state` exists but is not checked

Creating the value is not enough: it must be compared with the one stored in the session (verified: `state mismatch`).

### Gotcha 4. A token in the address

Tokens in URLs end up in history, logs and `Referer`; use a code and a server-side exchange.

### Gotcha 5. Wildcard `redirect_uri` in the provider console

`*` patterns on the provider side repeat the prefix mistake; register exact addresses.

### Gotcha 6. One refresh token for all devices

Theft gives long access; rotation and reuse detection limit it ([tokens](../04-tokens-and-jwt/advanced.en.md)).

## Code review checklist

- [ ] `redirect_uri` is an exact match, with no patterns and no open redirectors.
- [ ] PKCE is mandatory on the server and always used by the client.
- [ ] `state` (and `nonce` for OIDC) are created, stored in the session and compared.
- [ ] Tokens are not in URLs; `Referrer-Policy`; implicit and ROPC are not used.
- [ ] With several providers — separate settings and an `iss` check.
- [ ] Tokens are short-lived, limited by `aud`; refresh is rotated.
- [ ] An anomaly log: code reuse, `state` mismatch, a PKCE refusal.

## Interview questions

**1. How does an attacker use weak `redirect_uri` checking?**

<details><summary>Answer</summary>

Directs the code/token to an address under their control (by prefix, via an open redirect).

</details>

**2. What does PKCE give against code interception?**

<details><summary>Answer</summary>

The code exchange needs the verifier known only to the initiator (verified: `PKCE mismatch`).

</details>

**3. (Trick) (Trick) Is it enough that the client uses PKCE?**

<details><summary>Answer</summary>

No: the server must require PKCE, otherwise the attacker removes `code_challenge` (a downgrade).

</details>

**4. What is login CSRF and how to close it?**

<details><summary>Answer</summary>

Signing the victim in under someone else's account through a planted code; closed by `state` bound to the session.

</details>

**5. What is mix-up?**

<details><summary>Answer</summary>

The client takes a malicious provider's response for a trusted one's; the defence is the `iss` parameter and separate provider settings.

</details>

**6. (Trick) (Trick) Why are tokens in URLs dangerous?**

<details><summary>Answer</summary>

They are kept in history and logs and leak in `Referer`.

</details>

**7. Why bind a token to the sender?**

<details><summary>Answer</summary>

A stolen token without the sender's key is useless (mTLS, DPoP).

</details>

**8. What is wrong with a `*` pattern in the provider's `redirect_uri`?**

<details><summary>Answer</summary>

Repeats the prefix mistake: admits attacker addresses.

</details>

**9. (Trick) (Trick) What to do with an authorization code after the first exchange attempt?**

<details><summary>Answer</summary>

Delete it, even on failure: otherwise the verifier can be brute-forced.

</details>

**10. Which documents describe current OAuth security recommendations?**

<details><summary>Answer</summary>

RFC 9700 (Best Current Practice), RFC 9207 (issuer identification), RFC 7636 (PKCE).

</details>

## Cheat sheet

```text
redirect_uri: an exact match   PKCE: mandatory on the server
state/nonce: create → store → compare
mix-up: iss + provider settings
tokens: not in URLs, short, aud, binding
```

## Related materials

- [Advanced](advanced.en.md), [OAuth 2.0](../06-oauth2/expert.en.md), [Providers](../08-identity-providers/advanced.en.md)

## Sources

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 9207: OAuth 2.0 Authorization Server Issuer Identification](https://www.rfc-editor.org/rfc/rfc9207)
- [RFC 7636: Proof Key for Code Exchange](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6819: OAuth 2.0 Threat Model and Security Considerations](https://www.rfc-editor.org/rfc/rfc6819)
- [OWASP: OAuth 2.0 Protocol Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OAuth2_Cheat_Sheet.html)
