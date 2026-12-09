---
title: "Quiz: TLS"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: TLS

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does TLS not give?

- A) confidentiality in transit
- B) integrity
- C) protection of data on the server disk
- D) server authentication

<details><summary>Answer</summary>

**C.** TLS ends where the connection ends.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which versions should be allowed?

- A) SSL 3.0 – TLS 1.3
- B) TLS 1.0 – 1.2
- C) TLS 1.2 – 1.3

<details><summary>Answer</summary>

**C.** Everything older is deprecated.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import ssl

context = ssl.create_default_context()
print(context.check_hostname, context.verify_mode == ssl.CERT_REQUIRED)
```

<details><summary>Answer</summary>

```text
True True
```

The client context verifies both the chain and the name.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug: "to make tests pass the client sets `verify_mode = CERT_NONE`"

<details><summary>Answer</summary>

Verification is off, and such code easily ships to production. Use a test CA added to the trusted ones.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the server sign in `CertificateVerify`?

- A) ClientHello only
- B) the handshake transcript
- C) application data

<details><summary>Answer</summary>

**B.** Signing the transcript ties the certificate key to this particular handshake.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select what is true about mTLS

- [ ] A) the client presents a certificate
- [ ] B) it replaces authorization
- [ ] C) the server needs a list of trusted client CAs

<details><summary>Answer</summary>

**A, C.** A certificate answers "who is this", not "what may they do".
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is SNI for?

<details><summary>Answer</summary>

The server picks a certificate by name when several sites share an address.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `selected_alpn_protocol()` return if there is no common protocol and the server did not abort?

<details><summary>Answer</summary>

`None`.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why must 0-RTT not be used for a money transfer?

<details><summary>Answer</summary>

The data can be replayed: the transfer would happen several times.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A service suddenly stopped accepting connections with a certificate verification error. What are your steps?

<details><summary>Key points of a good answer</summary>

- Read the exact error text.
- `openssl s_client`: validity, name, chain, issuer.
- Check the clock and the client's trust store.
- Find what changed: renewal, new CA, library update.
- Do not disable verification; add expiry monitoring.

→ [Expert](expert.en.md)

</details>
