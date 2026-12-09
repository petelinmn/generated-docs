---
title: "Quiz: TLS and certificates"
lang: en
track: networks
kind: module
doc: quiz
slug: 06-tls
part: 4
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: TLS and certificates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which three properties does TLS provide?

- A) speed, compression, caching
- B) confidentiality, integrity, authentication
- C) routing, addressing, fragmentation
- D) authorization, accounting, auditing

<details><summary>Answer</summary>

**B.** Data cannot be read, cannot be altered unnoticed, and the server is verified by its certificate. Authorization (who may do what) is a separate concern of the application.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why is data encrypted with a symmetric algorithm rather than only an asymmetric one?

- A) symmetric is more reliable
- B) symmetric is much faster; asymmetric is needed to agree on a key and for signatures
- C) asymmetric cannot encrypt
- D) browsers require it

<details><summary>Answer</summary>

**B.** Asymmetric operations are expensive, so TLS uses them for the key exchange and verifying the server, and encrypts traffic with a fast symmetric cipher.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
p, g = 23, 5
a, b = 6, 15
A, B = pow(g, a, p), pow(g, b, p)
print(A, B, pow(B, a, p) == pow(A, b, p))
```

<details><summary>Answer</summary>

```text
8 19 True
```

Only `8` and `19` travel over the network, yet both sides get the same secret: `19^6 mod 23` equals `8^15 mod 23`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Who issues and signs a server certificate?

- A) the server itself, always
- B) a certificate authority (CA)
- C) the browser
- D) the DNS server

<details><summary>Answer</summary>

**B.** A CA signs the certificate; the client trusts the chain leading to a root in its store. A self-signed certificate is signed by its owner, and nobody trusts it without explicit configuration.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a client check about a certificate during the handshake?

- [ ] A) the chain's signatures up to a trusted root
- [ ] B) the validity period
- [ ] C) that the requested name matches the certificate's list of names
- [ ] D) the size of the certificate file

<details><summary>Answer</summary>

**A, B, C.** Size is not checked. Each of the three checks can fail independently, and then the client drops the connection.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What are SNI and ALPN for?

- A) SNI — the host name for choosing a certificate, ALPN — choosing the application protocol
- B) SNI — encryption, ALPN — compression
- C) SNI — choosing the TLS version, ALPN — chain verification
- D) both — for session resumption

<details><summary>Answer</summary>

**A.** SNI lets a server at one address present the right certificate; ALPN picks `h2` or `http/1.1` during the handshake.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the code print?

```python
header = bytes.fromhex("1603010200")      # first 5 bytes of a TLS record
content_type, version, length = header[0], int.from_bytes(header[1:3], "big"), int.from_bytes(header[3:5], "big")
print(content_type, hex(version), length)
```

<details><summary>Answer</summary>

```text
22 0x301 512
```

Record type `22` is a handshake, the version `0x0301` is a historical value kept for compatibility, `512` is the length of the record data.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does mTLS differ from ordinary TLS?

- A) it encrypts more strongly
- B) the server demands a certificate from the client too
- C) it works only over UDP
- D) it does not use certificates

<details><summary>Answer</summary>

**B.** With mTLS both sides are authenticated: the client presents a certificate issued by a trusted CA.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How many round trips does a TLS 1.3 handshake take (without a retry)?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Answer</summary>

**B.** The client sends its key exchange share right in `ClientHello`, so one round trip yields a shared key. TLS 1.2 needs two; 0-RTT is possible only on session resumption.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"Certificate verification fails with an error, so I turned it off: the data is still encrypted, so everything is safe."

<details><summary>Answer</summary>

Encryption without authentication does not protect against a man-in-the-middle attack: the attacker presents their own certificate, the client accepts it and encrypts data for the attacker. Fix the cause of the error (name, CA, validity) instead of removing the check.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does forward secrecy give?

<details><summary>Answer</summary>

Stealing the server's long-term private key does not allow decrypting previously recorded traffic: session keys come from an ephemeral (EC)DHE exchange and are stored nowhere. In TLS 1.3 it is mandatory.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

A service suddenly stopped accepting connections from clients with a certificate verification error. What will you check?

<details><summary>Key points of the answer</summary>

- The validity period of the server certificate (and the intermediates) and the clock on the client.
- Whether the server sends the full chain, including the intermediate certificate.
- Whether the name used matches `subjectAltName`.
- Whether the CA changed and whether the root is in the client's trust store (including inside the container).
- For mTLS — the validity and issuer of the client certificate.
- A command to check: `openssl s_client -connect host:443 -servername host`.

</details>
