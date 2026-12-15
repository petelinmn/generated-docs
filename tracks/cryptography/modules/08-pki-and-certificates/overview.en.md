---
title: "PKI and certificates"
lang: en
track: cryptography
kind: module
doc: overview
slug: 08-pki-and-certificates
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI and certificates

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A certificate binds a public key to a name and is signed by a certificate authority (CA). By trusting a small set of root CAs, a program can verify the key of a server it has never seen. This system is the public key infrastructure (PKI).

## Key ideas

- A certificate is a public key, names, a validity period, constraints and the issuer's signature.
- Trust is built as a chain: leaf → intermediate CA → root.
- The name is checked against the SAN extension.
- Lifetimes of public certificates are shrinking, so issuance is automated (ACME).
- Revocation works worse than issuance.
- The private key never leaves its owner: the CA receives only a request (CSR).
- Whoever controls the list of trusted roots controls trust.

## Minimal example

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

root, root_key = make_cert("Root CA", ca=True, days=3650)
leaf, _ = make_cert("shop.test", root, root_key)

print(leaf.subject.rfc4514_string())
print(leaf.issuer.rfc4514_string())
print(leaf.extensions.get_extension_for_class(x509.SubjectAlternativeName).value.get_values_for_type(x509.DNSName))
print((leaf.not_valid_after_utc - leaf.not_valid_before_utc).days)
leaf.verify_directly_issued_by(root)
print("signature ok")
```

```text
CN=shop.test
CN=Root CA
['shop.test']
30
signature ok
```

## When to use and when not

- ✅ TLS for sites and APIs: a public CA and automated issuance.
- ✅ Mutual authentication of services: a private CA.
- ❌ Turning certificate verification off to "make it work".
- ❌ Your own chain parsing and validation instead of a library.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | certificate, chain of trust, verification |
| [2. Advanced](advanced.en.md) | CSR, ACME, lifetimes, revocation, transparency |
| [3. Expert](expert.en.md) | X.509 extensions, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 08-pki-and-certificates level 5` |
| 6. Tests | not generated yet — `/learn cryptography 08-pki-and-certificates level 6` |

## Related materials

- Prerequisites: [06 · Digital signatures](../06-digital-signatures/overview.en.md)
- Next: [09 · TLS in practice](../09-tls/overview.en.md)
- Certificates in infrastructure: [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md), [Linux security](../../../linux/modules/16-security/overview.en.md)
- [Identity · API and service authentication](../../../identity/modules/10-service-authentication/overview.en.md)
- [Infrastructure security: PKI operations](../../../infrastructure-security/modules/13-pki-operations/overview.en.md)
