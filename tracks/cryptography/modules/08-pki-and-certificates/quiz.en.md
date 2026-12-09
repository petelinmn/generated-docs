---
title: "Quiz: PKI and certificates"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: PKI and certificates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a certificate bind?

- A) a password and a user
- B) a public key and a name
- C) a private key and a domain
- D) IP and MAC

<details><summary>Answer</summary>

**B.** There is no private key in a certificate.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What must the client have in advance?

- A) certificates of all servers
- B) trusted root certificates
- C) the CA private key

<details><summary>Answer</summary>

**B.** The rest is verified through the chain.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 A browser opens the site, but a script on another machine gets "unable to get local issuer certificate". Likely cause?

<details><summary>Answer</summary>

The server does not send the intermediate: the browser had it cached or downloaded it, and the library does not.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is the domain name checked?

- A) Common Name
- B) Subject Alternative Name
- C) Issuer

<details><summary>Answer</summary>

**B.** The name is matched against SAN. Modern verifiers ignore CN, and Issuer names whoever issued the certificate.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select what is true about a CSR

- [ ] A) it contains the private key
- [ ] B) it is signed with the applicant's private key
- [ ] C) the CA must include everything requested

<details><summary>Answer</summary>

**B.** The key is not sent, and the CA decides the certificate contents.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which ACME challenge is needed for `*.shop.test`?

- A) HTTP-01
- B) DNS-01
- C) TLS-ALPN-01

<details><summary>Answer</summary>

**B.** The others do not work for wildcards.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why are certificate lifetimes being shortened?

<details><summary>Answer</summary>

Revocation is unreliable, a short lifetime limits how long a stolen key is usable and forces automated issuance.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 A certificate is revoked, yet chain validation passes. Why?

<details><summary>Answer</summary>

Path validation by itself does not consult a CRL or OCSP; that is a separate step the library or application must perform.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What stops the owner of an ordinary server certificate from issuing one for somebody else's domain?

<details><summary>Answer</summary>

`BasicConstraints: CA=false` and `KeyUsage` without `keyCertSign`: a correct verifier rejects such a chain although the signature is mathematically valid.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Design certificate issuance for internal services.

<details><summary>Key points of a good answer</summary>

- An offline root and an intermediate CA in a KMS or HSM.
- Automated issuance by service identity, lifetimes of hours or days.
- Name constraints.
- Root distribution and a plan to replace it.
- Expiry monitoring and an issuance log.

→ [Expert](expert.en.md)

</details>
