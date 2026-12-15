---
title: "Passwords and multi-factor authentication"
lang: en
track: identity
kind: module
doc: overview
slug: 02-passwords-and-mfa
part: 1
levels: [1, 2, 3, 4]
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4, RFC 6238, WebAuthn Level 3"
status: draft
updated: 2026-12-15
---

# Passwords and multi-factor authentication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A password is the most common and the weakest factor: people choose it, reuse it and hand it to phishing. Current guidance (NIST SP 800-63B-4) asks for length instead of complexity, a check against a list of known passwords and no periodic rotation. The second factor is a one-time code (TOTP) or a hardware key and passkey (WebAuthn): the latter are bound to the site and resist phishing.

## Key ideas

- Length matters more than complexity: at least 15 characters when the password is the only factor and 8 when it is part of MFA.
- Do not require "a digit and a symbol" and do not force changes on a schedule; compare against a blocklist of known passwords.
- Store passwords only as slow salted hashes ([Cryptography](../../../cryptography/modules/04-password-storage/overview.en.md)).
- TOTP is an HMAC of a time counter: the code changes every 30 seconds, the shared secret is kept both by the server and in the app.
- WebAuthn and passkeys use a key pair and are bound to the domain: a fake site gets no signature.
- Account recovery is the weakest link: recovery codes are single-use and stored as a hash.
- Failed sign-in attempts are limited (rate limiting) — the standard requires it.

## Minimal example

```python
import hashlib, hmac, struct

def hotp(key, counter, digits=6):
    mac = hmac.new(key, struct.pack(">Q", counter), hashlib.sha1).digest()
    o = mac[-1] & 0x0F
    return str((struct.unpack(">I", mac[o:o + 4])[0] & 0x7FFFFFFF) % 10 ** digits).zfill(digits)

print(hotp(b"12345678901234567890", 0), hotp(b"12345678901234567890", 1))
```

```text
755224 287082
```

## When to use and when not to

- ✅ A long phrase and a password manager instead of complexity rules.
- ✅ MFA for everyone, a phishing-resistant factor (passkey, hardware key) for administrators.
- ❌ Periodic password changes and mandatory "special characters".
- ❌ Secret questions and SMS as the only second factor for valuable operations.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | password policy, TOTP, one-time codes in Python |
| [2. Advanced](advanced.en.md) | policy check, recovery codes, WebAuthn and passkeys |
| [3. Expert](expert.en.md) | HOTP internals, RFC vectors, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Authentication and authorization](../01-authn-vs-authz/overview.en.md)
- - Next module: [Sessions and cookies](../03-sessions-and-cookies/overview.en.md)
- - Password storage: [Cryptography · password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
- - HMAC: [Cryptography · hashes and MAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- - [Track glossary](../../glossary.en.md)
