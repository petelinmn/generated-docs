---
title: "PKI operations: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# PKI operations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Chain verification.** The client builds a path from the leaf to a trusted root, checking signatures, lifetimes, `basicConstraints` (who may be a CA), `keyUsage`/`extendedKeyUsage` (purpose) and the host name by SAN (RFC 6125; CN is not used for names). Each of these checks produced its own refusal in the run: `hostname mismatch`, `unable to get local issuer certificate`, `certificate has expired`.

**Time.** `-attime` sets the verification moment: a 30-day certificate at +31 days had expired (verified). Client and server clocks affect verification; desynchronization is a frequent cause of errors.

**mTLS.** In TLS 1.3 the server requests a client certificate (CertificateRequest); `-Verify 1` on the server makes it mandatory: without a certificate — a `certificate required` alert (alert 116, verified), with it — `Verification: OK` and TLS 1.3.

**Key purpose.** `serverAuth` and `clientAuth` separate roles: a client certificate cannot be presented as a server one and vice versa under strict verification.

**Algorithms.** ECDSA P-256 keys are compact and fast; lifetimes and algorithms are set by the issuance policy.

> ⚠️ Verify: cert-manager, ACME (Let's Encrypt), HSMs and cloud PKI services were not run: there is no cluster or network. Only OpenSSL 3.5.6 commands were verified (CA, issuing, verification, mTLS over loopback). The educational root key sits in an unprotected file: in reality the root CA is kept offline or in an HSM. Check the cert-manager parameters (`Certificate`, `Issuer`, `renewBefore`) against its documentation.

## Reference

| Element | Purpose | Value in the example |
|---|---|---|
| root CA | trust anchor | `CA:TRUE`, `pathlen:1`, 10 years |
| server leaf | server identity | SAN `svc.internal`, 30 days |
| `extendedKeyUsage` | purpose | `serverAuth` / `clientAuth` |
| SAN | allowed names | DNS names |
| `-checkend` | lifetime check | exit code |
| `-Verify 1` | mandatory client certificate | mTLS |
| `-attime` | check at a moment | simulating expiry |
| cert-manager | automation | `Certificate`, `Issuer` |

## Gotchas

### Gotcha 1. The name only in SAN

`other.internal` is rejected: `hostname mismatch` (verified); CN does not help.

### Gotcha 2. An expired certificate

The most frequent outage: verification fails with `certificate has expired` (verified via `-attime`).

### Gotcha 3. A foreign CA

`unable to get local issuer certificate`: the client does not know the issuer (verified).

### Gotcha 4. A root key in a file

In the example the key is unprotected; in reality offline/HSM.

### Gotcha 5. Clock skew

A certificate "not yet valid" or "already expired" because of clocks.

### Gotcha 6. Revocation not applied

Clients check CRL/OCSP inconsistently; short lifetimes are more reliable.

## Code review checklist

- [ ] The root CA is offline/in an HSM; it issues a constrained intermediate.
- [ ] Certificates are short-lived, issuing and renewal automatic.
- [ ] All needed names are in the SAN; the purpose (EKU) is set.
- [ ] mTLS between services; identity comes from the certificate.
- [ ] There is an inventory and expiry monitoring with early alerts.
- [ ] There is a plan for revocation and CA replacement.
- [ ] Private keys are not copied between systems.

## Interview questions

**1. What does `openssl verify` check besides the signature?**

<details><summary>Answer</summary>

Lifetime, the chain to a trusted root and (with `-verify_hostname`) the name.

</details>

**2. (Trick) (Trick) A certificate with CN=svc.internal but no SAN. Will it fit the name?**

<details><summary>Answer</summary>

No: modern clients check the name by SAN, CN is not used.

</details>

**3. What is mTLS?**

<details><summary>Answer</summary>

Both sides present certificates; the server requires a client one.

</details>

**4. What happened without a client certificate?**

<details><summary>Answer</summary>

The `certificate required` alert: the connection was rejected (verified).

</details>

**5. Why short certificate lifetimes?**

<details><summary>Answer</summary>

Key leaks and revocation lose significance; automation is needed.

</details>

**6. (Trick) (Trick) A 30-day certificate is checked after 31 days. Result?**

<details><summary>Answer</summary>

`certificate has expired` (verified via `-attime`).

</details>

**7. What is cert-manager for?**

<details><summary>Answer</summary>

Automatic issuing and renewal of certificates in Kubernetes.

</details>

**8. Where to keep the CA root key?**

<details><summary>Answer</summary>

Offline or in an HSM, with role separation.

</details>

**9. (Trick) (Trick) Why not rely on CRL/OCSP alone?**

<details><summary>Answer</summary>

Clients apply them inconsistently; short lifetimes are more reliable.

</details>

**10. What does `-checkend` do?**

<details><summary>Answer</summary>

Returns an exit code: whether the certificate is valid for the given number of seconds more.

</details>

## Cheat sheet

```text
root offline → intermediate → leaf (SAN, EKU, short lifetime)
verify: signature+chain+lifetime+name
mTLS: -Verify 1   automation: cert-manager/ACME
-checkend in monitoring   revocation: short lifetimes
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [OpenSSL: req, x509, verify, s_server, s_client](https://docs.openssl.org/3.5/man1/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6125: Service Identity in TLS](https://www.rfc-editor.org/rfc/rfc6125)
- [cert-manager documentation](https://cert-manager.io/docs/)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
