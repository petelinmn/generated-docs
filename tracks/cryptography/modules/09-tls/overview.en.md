---
title: "TLS in practice"
lang: en
track: cryptography
kind: module
doc: overview
slug: 09-tls
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# TLS in practice

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

TLS is the protocol that protects a connection: it checks that the server is genuine (by its [certificate](../08-pki-and-certificates/overview.en.md)), agrees on keys (an [ephemeral exchange](../07-key-exchange/overview.en.md)) and encrypts the data ([AEAD](../03-symmetric-encryption/overview.en.md)). HTTPS and most protected connections between services run on it.

## Key ideas

- TLS gives server authenticity, confidentiality and integrity.
- Use TLS 1.3 and 1.2; 1.0 and 1.1 are deprecated (RFC 8996).
- Library defaults are usually better than hand-made settings.
- Verifying the certificate and the name is not optional.
- mTLS authenticates the client too.
- TLS protects the channel, not the data after its end.

## Minimal example

```python
import ssl

context = ssl.create_default_context()
print(context.verify_mode.name, context.check_hostname)
print(context.minimum_version.name)
```

```text
CERT_REQUIRED True
TLSv1_2
```

## When to use and when not

- ✅ Any network connection, internal ones included.
- ✅ mTLS between services.
- ❌ As protection of data at rest or in a queue: those need their own encryption.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what TLS gives, a client in Python, verification errors |
| [2. Advanced](advanced.en.md) | the 1.3 handshake, mTLS, ALPN, configuration and diagnostics |
| [3. Expert](expert.en.md) | 0-RTT, downgrade, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 09-tls level 5` |
| 6. Tests | not generated yet — `/learn cryptography 09-tls level 6` |

## Related materials

- Prerequisites: [08 · PKI and certificates](../08-pki-and-certificates/overview.en.md)
- Next: [10 · Key management](../10-key-management/overview.en.md)
- Networks and services: [computer networks](../../../networks/overview.en.md), [TLS in the networks track](../../../networks/modules/06-tls/overview.en.md), [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [Infrastructure security: PKI operations (mTLS)](../../../infrastructure-security/modules/13-pki-operations/overview.en.md)
