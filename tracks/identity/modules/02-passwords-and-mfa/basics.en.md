---
title: "Passwords and multi-factor authentication: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4, RFC 6238, WebAuthn Level 3"
status: draft
updated: 2026-12-15
---

# Passwords and multi-factor authentication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [authentication and authorization](../01-authn-vs-authz/basics.en.md), HMAC · **Time:** ~1.5 h

## Password policy

NIST SP 800-63B-4 (section 3.1.1.2) requires from a verifier:

| Rule | What it says |
|---|---|
| minimum length | 15 characters when the password is the only factor; 8 when it is only part of a multi-factor scheme |
| maximum length | allow at least 64 characters (a recommendation) |
| composition | impose no other composition rules (mandatory digits and symbols) |
| rotation | do not require periodic changes; force a change only on evidence of compromise |
| blocklist | compare the whole password against a list of known, expected and compromised passwords |
| characters | accept printing ASCII, the space and Unicode (a recommendation) |
| attempts | limit the number of failed sign-in attempts |

Password storage (a slow salted hash) is covered in [Cryptography](../../../cryptography/modules/04-password-storage/basics.en.md): here the subject is the rules for accepting a password.

## Checking a password against the policy

Verified by running (Python 3.14):

```python
def check(password: str, mfa: bool) -> list[str]:
    problems = []
    minimum = 8 if mfa else 15
    if len(password) < minimum:
        problems.append(f"shorter than {minimum}")
    if password.lower() in BLOCKLIST:
        problems.append("on the blocklist")
    return problems
```

```text
'Tr0ub4dor&3'                  mfa=False -> ['shorter than 15']
'correct horse battery staple' mfa=False -> ok
'password'                     mfa=True  -> ['on the blocklist']
'sunny-day-72'                 mfa=True  -> ok
```

A "complex" short password fails, a long phrase without special characters passes.

## The TOTP one-time code

TOTP (time-based one-time password, RFC 6238) is a code from a shared secret and the current time. The server and the app independently compute an HMAC of the number of the 30-second step and take 6 digits from it:

```python
def hotp(key: bytes, counter: int, digits: int = 6, algo=hashlib.sha1) -> str:
    mac = hmac.new(key, struct.pack(">Q", counter), algo).digest()
    offset = mac[-1] & 0x0F                                  # dynamic truncation: low 4 bits of the last byte
    code = (struct.unpack(">I", mac[offset:offset + 4])[0] & 0x7FFFFFFF) % 10 ** digits
    return str(code).zfill(digits)


def totp(key: bytes, at: float, step: int = 30, digits: int = 6, algo=hashlib.sha1) -> str:
    return hotp(key, int(at // step), digits, algo)
```

Checked against the RFC test vectors: secret `12345678901234567890`, time 59 seconds, 8 digits — `94287082` (matches); HOTP counters 0 and 1 — `755224` and `287082` (match RFC 4226).

The secret is shown to the user as base32 and as a QR code with an `otpauth://` link:

```text
otpauth://totp/Example:ada?secret=GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ&issuer=Example&algorithm=SHA1&digits=6&period=30
```

## Verifying the code on the server

Because clocks drift, neighbouring steps are accepted, and the comparison is constant-time:

```python
def verify(key, code, now, window=1, step=30):
    return any(hmac.compare_digest(totp(key, now + d * step), code) for d in range(-window, window + 1))
```

Verified: a code issued at moment `1000000` is accepted at `1000000` and `1000030` (the neighbouring step) and rejected at `1000090`.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Cryptography · HMAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md).

## Sources

- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [RFC 6238: TOTP](https://datatracker.ietf.org/doc/html/rfc6238)
- [RFC 4226: HOTP](https://datatracker.ietf.org/doc/html/rfc4226)
