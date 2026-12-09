---
title: "TLS and certificates"
lang: en
track: networks
kind: module
doc: overview
slug: 06-tls
part: 1
levels: [1, 2, 3, 4]
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TLS and certificates

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**TLS** (Transport Layer Security) is a protocol that provides a secure channel over TCP: data cannot be read (**confidentiality**), cannot be altered unnoticed (**integrity**), and the server can be checked (**authentication**) by its **certificate**. HTTP inside TLS is called HTTPS (port 443). The current version is TLS 1.3; its predecessor SSL is obsolete and must not be used.

## Key ideas

- Data is encrypted by a fast **symmetric** algorithm with a shared key; the parties agree on the key through a **key exchange** (ephemeral Diffie–Hellman in TLS 1.3), so past recordings cannot be decrypted even if the server's key is stolen later (**forward secrecy**).
- A **certificate** binds a server name to its public key and is signed by a certificate authority (CA).
- Trust is built along a **chain**: server certificate → intermediate CA → root CA already in the client's trust store.
- The client checks the chain's signatures, the validity period and the **hostname match** — any of the checks can fail.
- **SNI** tells the server the host name before encryption, **ALPN** selects the application protocol (`h2`, `http/1.1`).
- **mTLS** (mutual TLS) requires a certificate from the client too: this is how services authenticate to each other.
- Certificates expire, so issuing and renewing them is automated (ACME).

## Minimal example

```text
ClientHello  (versions, cipher suites, server name, client key)   →
                                  ← ServerHello, Certificate, Finished  (server key, chain)
Finished                                                          →
Application Data (encrypted)                                      ↔
```

This is a complete TLS 1.3 exchange: the client and server reach a shared key in one round trip (1-RTT). A working socket example is in the [basics](basics.en.md).

## When to use and when not

- ✅ Any traffic over untrusted networks: web, APIs, mail, databases, service-to-service links.
- ❌ TLS does not hide the fact of a connection, the address and (without ECH) the host name; it does not protect against a compromised endpoint and does not replace authorization.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why TLS, key exchange, certificates and the chain of trust, a working connection |
| [2. Advanced](advanced.en.md) | certificate verification, versions, SNI and ALPN, what is visible on the wire, mTLS, lifecycle |
| [3. Expert](expert.en.md) | the TLS 1.3 handshake, cipher suites, X.509, revocation, gotchas, interview |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 06-tls level 5` |
| 6. Tests | not generated yet — `/learn networks 06-tls level 6` |

## Related materials

- Prerequisites: [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP](../05-http/overview.en.md)
- Next: [HTTP/2, HTTP/3 and QUIC](../07-http2-http3/overview.en.md); [load balancing, proxies and CDN](../11-load-balancing-and-cdn/overview.en.md)
- TLS and PKI in more depth: [cryptography, module 09 · TLS](../../../cryptography/modules/09-tls/overview.en.md)
- In other tracks: [cryptography](../../../cryptography/overview.en.md) (symmetric and asymmetric encryption, signatures), [Linux](../../../linux/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)
