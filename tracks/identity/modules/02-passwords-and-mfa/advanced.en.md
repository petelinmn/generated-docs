---
title: "Passwords and multi-factor authentication: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4, RFC 6238, WebAuthn Level 3"
status: draft
updated: 2026-12-15
---

# Passwords and multi-factor authentication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Recovery codes

If a user loses the second factor, they need a way back. A common way is a set of one-time codes issued in advance. They are stored like passwords: only as a hash, and each code works once. Verified by running:

```python
ALPHABET = "ABCDEFGHJKMNPQRSTUVWXYZ23456789"            # no 0/O/1/I/L to avoid misreading
codes = ["".join(secrets.choice(ALPHABET) for _ in range(13)) for _ in range(8)]
stored = [hashlib.sha256(c.encode()).hexdigest() for c in codes]       # store only hashes
```

`8` codes of `13` characters were issued, all different; the first presentation of a code is accepted (`True`), the repeat is rejected (`False`), `7` remain in storage. An alphabet of 31 characters gives `64.4` bits per code (13 · log2 31): enough to make brute force impractical when attempts are limited. For high-entropy random codes an ordinary fast hash is acceptable (there is nothing to guess), unlike passwords chosen by a human.

## Limiting attempts

Every sign-in method is limited by the number of failures — per account and per source. The standard requires a rate-limiting mechanism that effectively reduces the number of failed attempts; the specific numbers and lockouts are chosen by risk, remembering that locking an account is a way for an attacker to deny the user access, so increasing delays and bot checks are used more often.

## WebAuthn and passkeys

WebAuthn is a W3C standard: a site (the relying party) asks the device to create a key pair and, at sign-in, to sign a random challenge.

- **Origin binding.** The credential can be accessed only by origins belonging to that relying party; the scope is determined by the RP ID. A fake site with another domain gets no signature — so WebAuthn resists phishing, unlike a TOTP code that can be typed on a foreign page.
- **User presence and user verification.** Presence is a simple gesture such as a touch; verification is a local check (PIN, biometrics) that distinguishes users.
- **A discoverable credential.** The authenticator can produce a signature knowing only the RP ID: the user name need not be typed.
- **A passkey**, by the FIDO Alliance definition, is a credential based on FIDO standards, tied to the user's account on a site or in an application; they are built on FIDO2 specifications.

The secret stays on the device, the server keeps only the public key — a leak of the site's database reveals nothing usable for sign-in.

## What NIST says about the methods

- Authenticators synced through the cloud (syncable) are not allowed at AAL3.
- Using the telephone network (SMS, voice) for out-of-band verification is restricted, and email must not be used for out-of-band authentication.
- AAL2 requires the service to offer at least one phishing-resistant option ([assurance levels](../01-authn-vs-authz/advanced.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Sessions and cookies](../03-sessions-and-cookies/overview.en.md): what happens after a successful sign-in.

## Sources

- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [W3C: Web Authentication Level 3](https://www.w3.org/TR/webauthn-3/)
- [FIDO Alliance: Passkeys](https://fidoalliance.org/passkeys/)
