---
title: "Exercises: PKI and certificates"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: PKI and certificates

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Expiry monitor

**Task:** return `ok`, `renew` (at most 10 days left) or `expired`.

**Expected result:**

```text
['ok', 'renew', 'expired']
```

<details><summary>Hint</summary>

The `not_valid_after_utc` property.

</details>

<details><summary>Solution</summary>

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

def days_left(cert, now):
    return (cert.not_valid_after_utc - now).days

def status(cert, now, warn=10):
    left = days_left(cert, now)
    return "expired" if left < 0 else "renew" if left <= warn else "ok"

cert, _ = make_cert("shop.test", days=30)
print([status(cert, NOW + dt.timedelta(days=d)) for d in (0, 25, 31)])
```

```text
['ok', 'renew', 'expired']
```

Choose the threshold as a fraction of the lifetime, not a constant: with 45 days, "a month before" means almost at once.

</details>

## 2. 🟡 Validation with revocation

**Task:** combine chain validation with a set of revoked serial numbers.

**Expected result:**

```text
ok
revoked
invalid
```

<details><summary>Hint</summary>

A serial number is unique per issuer.

</details>

<details><summary>Solution</summary>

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

other_root, _ = make_cert("Other Root", ca=True)

def accept(cert, intermediates, host, crl_serials=()):
    if cert.serial_number in crl_serials:
        return "revoked"
    return "ok" if check(cert, intermediates, [root], host) != "rejected" else "invalid"

print(accept(leaf, [inter], "shop.test"))
print(accept(leaf, [inter], "shop.test", {leaf.serial_number}))
print(accept(leaf, [], "shop.test"))
```

```text
ok
revoked
invalid
```

In real code the set comes from a CRL after checking the issuer's signature and the freshness of the list.

</details>

## 3. 🔴 Key pinning

**Task:** show that a public key fingerprint survives renewal with the same key and changes with a new one.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Hash `SubjectPublicKeyInfo`, not the whole certificate.

</details>

<details><summary>Solution</summary>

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

from cryptography.hazmat.primitives import serialization

def spki_pin(cert):
    der = cert.public_key().public_bytes(serialization.Encoding.DER,
                                         serialization.PublicFormat.SubjectPublicKeyInfo)
    digest = hashes.Hash(hashes.SHA256())
    digest.update(der)
    return digest.finalize()

def renew(cert, key, issuer_key):
    return (x509.CertificateBuilder()
            .subject_name(cert.subject).issuer_name(cert.issuer).public_key(key.public_key())
            .serial_number(x509.random_serial_number())
            .not_valid_before(NOW).not_valid_after(NOW + dt.timedelta(days=60))
            .sign(issuer_key, hashes.SHA256()))

root, root_key = make_cert("Root CA", ca=True)
leaf, leaf_key = make_cert("shop.test", root, root_key)
renewed = renew(leaf, leaf_key, root_key)
rekeyed, _ = make_cert("shop.test", root, root_key)
print(spki_pin(leaf) == spki_pin(renewed), spki_pin(leaf) == spki_pin(rekeyed))
```

```text
True False
```

Pinning is dangerous: losing the key without a pre-pinned backup cuts clients off.

</details>
