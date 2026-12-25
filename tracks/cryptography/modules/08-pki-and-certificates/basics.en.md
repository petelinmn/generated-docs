---
title: "PKI and certificates: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# PKI and certificates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [digital signatures](../06-digital-signatures/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 06](../06-digital-signatures/basics.en.md) showed that a signature is verified by a trusted public key, and [module 07](../07-key-exchange/basics.en.md) that an exchange without checking the peer is vulnerable. Certificates answer the question “whose key is this”. By the end of the module the reader can:

- read a certificate: subject, issuer, names, period;
- explain the chain of trust from the root to the server;
- verify a chain in code and understand why verification rejects a certificate;
- understand why the trust store and the validity period matter.

## The model: a passport

A **certificate** (X.509) is a signed statement “this public key belongs to this name”. The analogy is a passport: the holder's data is certified by an authority that is trusted. A **certificate authority** (CA) signs certificates with its private key. The client need not know every server: it trusts a few **root** authorities, which sign **intermediate** ones, which issue server certificates. This gives a **chain of trust**: server → intermediate → root. The set of roots installed at the client is the **trust store**. Verification includes the signature of each link, the validity period, the key usage and the match of the host name with the **SAN** (subject alternative name) field. The whole infrastructure — issuing, storing, revoking — is called **PKI** (public key infrastructure).

```mermaid
flowchart LR
  T["trust store<br/>(roots)"] --> R["Corp Root CA"]
  R -->|signed| I["Corp Issuing CA"]
  I -->|signed| L["api.corp.test"]
  L --> C["client checks<br/>signatures, period, name"]
```

## Why it matters

[Key exchange](../07-key-exchange/overview.en.md) protects against eavesdropping but not against substitution. The client must make sure that the public key belongs to the very server it is addressing.

## What is inside a certificate

All examples below use one helper, `make_cert`: it creates a key and a certificate.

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

## Chain of trust

The root CA is kept offline and signs a few intermediates. Intermediates issue server certificates. The client knows only the roots in advance.

```mermaid
flowchart LR
    R["Root CA"] --> I["Intermediate CA"] --> L["shop.test"]
```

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
from cryptography.x509.verification import PolicyBuilder, Store, VerificationError

def check(leaf, intermediates, roots, host, when=None):
    builder = PolicyBuilder().store(Store(roots))
    if when:
        builder = builder.time(when)
    try:
        chain = builder.build_server_verifier(x509.DNSName(host)).verify(leaf, intermediates)
        return len(chain)
    except VerificationError:
        return "rejected"

root, root_key = make_cert("Root CA", ca=True, days=3650)
inter, inter_key = make_cert("Intermediate CA", root, root_key, ca=True, days=365)
leaf, leaf_key = make_cert("shop.test", inter, inter_key)

print(check(leaf, [inter], [root], "shop.test"))
print(check(leaf, [], [root], "shop.test"))
print(check(leaf, [inter], [root], "evil.test"))
print(check(leaf, [inter], [root], "shop.test", when=NOW + dt.timedelta(days=60)))
```

```text
3
rejected
rejected
rejected
```

Verification passed only in the first case. Then in order: the intermediate was not supplied, a wrong name, an expired period.

## Beginner mistakes

- ❌ The server sends only its own certificate → ✅ the whole chain without the root.
- ❌ `verify=False` in a client → ✅ add the needed CA to the trusted ones.
- ❌ Learning about expiry from users → ✅ automatic renewal and monitoring.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`, chain verification needs version 42 or newer) are needed. Run: `python app.py`. The helper `make_cert` is shown in full; it creates a key and a certificate, the rest is verification.

## A scenario: a company's internal certificate authority

A company issues a certificate for `api.corp.test` through a two-level certificate authority: the root `Corp Root CA` and the issuing `Corp Issuing CA`. Clients trust only the root. A genuine certificate, a foreign host name, a self-appointed authority with the same name and the validity period are checked.

`app.py`:

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec
from cryptography.x509.verification import PolicyBuilder, Store, VerificationError

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject)
               .issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key())
               .serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()),
                              critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(
                   signer.public_key()), critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]),
                                  critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]),
                                  critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def check(leaf, intermediates, roots, host, when=None):
    builder = PolicyBuilder().store(Store(roots))
    if when:
        builder = builder.time(when)
    try:
        chain = builder.build_server_verifier(x509.DNSName(host)).verify(leaf, intermediates)
        return f"trusted, chain of {len(chain)}"
    except VerificationError:
        return "rejected"

def days_left(cert, today):
    return (cert.not_valid_after_utc - today).days

# the company's own CA, installed as the only root in the client
root, root_key = make_cert("Corp Root CA", ca=True, days=3650)
inter, inter_key = make_cert("Corp Issuing CA", root, root_key, ca=True, days=365)
leaf, _ = make_cert("api.corp.test", inter, inter_key, days=30)

print("genuine:", check(leaf, [inter], [root], "api.corp.test"))
print("other host name:", check(leaf, [inter], [root], "api2.corp.test"))

# an attacker builds a CA with the very same name
fake_root, fake_key = make_cert("Corp Root CA", ca=True, days=3650)
fake_leaf, _ = make_cert("api.corp.test", fake_root, fake_key)
print("same CA name, other key:", check(fake_leaf, [], [root], "api.corp.test"))
print("trusting the fake root:", check(fake_leaf, [], [fake_root], "api.corp.test"))

# time
print("days left today:", days_left(leaf, NOW))
for d in (29, 31):
    when = NOW + dt.timedelta(days=d)
    print(f"day {d}:", check(leaf, [inter], [root], "api.corp.test", when))
```

```text
genuine: trusted, chain of 3
other host name: rejected
same CA name, other key: rejected
trusting the fake root: trusted, chain of 2
days left today: 29
day 29: trusted, chain of 3
day 31: rejected
```

### Walkthrough

- A chain of three certificates (server → issuing → root) is accepted: `trusted, chain of 3`. The client gets the leaf and the intermediate from the server, and the root already lies in its trust store.
- For another name (`api2.corp.test`) the certificate is rejected: the host name is compared with the `SubjectAlternativeName` field, not with arbitrary text.
- An attacker created an authority with the same title `Corp Root CA` but another key. Their certificate is rejected: trust is decided not by the name but by a signature checked with the root key from the store. If the client added the fake root to its trusted ones, the certificate is accepted (`chain of 2`): the store is the only anchor, so its content is protected.
- `29` days of 30 remain (rounding down). On day 29 the check passes, on day 31 — `rejected`: an expired certificate is invalid, so the period is tracked and renewed in advance.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a public site | a certificate of a public authority (for example ACME) | self-signed: browsers do not trust it |
| internal company services | an own CA, the root in the trust store | disabling verification |
| mutual authentication of services (mTLS) | client and server certificates | shared passwords |
| frequent change and short period | automatic issuing and renewal | manual renewal once a year |
| a single service in development | a local CA or a self-signed certificate | `verify=False` in production |
| signing data, not a host | a [digital signature](../06-digital-signatures/overview.en.md) | a certificate without need |

Comparison with analogues: X.509 certificates are a hierarchical trust model: a handful of roots trust thousands of issuers. Alternatives: the PGP “web of trust” (keys sign each other) and key pinning, when the client knows the expected key in advance (like `known_hosts` in SSH, [Linux](../../../linux/modules/16-security/overview.en.md)). Certificates of cluster components, their issuing and rotation are the topic of [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md). How a certificate is used in the handshake is in [TLS](../09-tls/overview.en.md); storing private keys is in [key management](../10-key-management/overview.en.md).

## Try it yourself

1. Call `check(leaf, [], [root], "api.corp.test")` without passing the intermediate certificate. What is the result?
2. Issue a leaf with `days=90`. What do `days left today` and the check on day 31 show?
3. Pass both roots in the trust store: `[root, fake_root]`. What happens with `fake_leaf`?

<details>
<summary>Answers</summary>

1. `rejected`: the client cannot build a chain from the leaf to the root without the intermediate link. So a server sends the leaf together with the intermediate certificates (but without the root).
2. `89` days remain, and on day 31 the check passes: `trusted, chain of 3`. The period of a leaf matters, and short periods with automatic renewal reduce the damage of a leak.
3. `fake_leaf` is accepted: the trust store defines whom to believe, and an added root becomes trusted. So the content of the store must not be changed without control.

</details>

## Summary

- A certificate is a signed link “name ↔ public key”.
- Trust is built by a chain from the root in the client's store through intermediate authorities to the server.
- Verification includes signatures, the validity period, the usage and the host name from SAN.
- The name of an authority means nothing: the signature checked with the key of a trusted root decides.
- The trust store and the validity period are where mistakes happen most often; verification must not be disabled.

**Next:** how a certificate and a key exchange fit into a handshake — [TLS in module 09](../09-tls/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [cryptography: X.509 reference](https://cryptography.io/en/latest/x509/reference/)
- [cryptography: X.509 verification](https://cryptography.io/en/latest/x509/verification/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
