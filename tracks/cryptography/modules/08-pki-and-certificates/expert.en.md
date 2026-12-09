---
title: "PKI and certificates: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI and certificates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An X.509 certificate is encoded in DER; PEM is the same DER in Base64 with headers. It consists of the signed part (`tbsCertificate`), the signature algorithm and the signature itself. Path building goes from the leaf to a trusted root; at every step the signature, issuer name, validity, `BasicConstraints`, `KeyUsage` and name constraints are checked.

## Reference

| Extension | Purpose |
|---|---|
| Subject Alternative Name | names: DNS, IP, URI, email |
| Basic Constraints | whether it is a CA and the allowed path length |
| Key Usage | which operations the key is for |
| Extended Key Usage | `serverAuth`, `clientAuth`, `codeSigning` and others |
| Subject / Authority Key Identifier | help build the path |
| Name Constraints | which names a CA may issue |
| CRL Distribution Points | where to get the revocation list |

| File | Contents |
|---|---|
| `.pem`, `.crt` | a certificate or chain in PEM |
| `.der`, `.cer` | usually binary DER |
| `.key` | private key |
| `.csr` | signing request |
| `.pfx`, `.p12` | PKCS#12: key and certificates under a password |

```bash
openssl x509 -in cert.pem -noout -subject -issuer -dates -ext subjectAltName
openssl verify -CAfile root.pem -untrusted intermediate.pem leaf.pem
```

## Gotchas

### `verify_directly_issued_by` is not chain validation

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

fake, _ = make_cert("bank.test", leaf, leaf_key)         # signed by an ordinary server certificate
fake.verify_directly_issued_by(leaf)
print("signature and names match")
print(check(fake, [leaf, inter], [root], "bank.test"))
```

```text
signature and names match
rejected
```

The method checks only the signature and name matching. That the issuer is not a CA is detected by a full verifier.

### A name only in CN does not count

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

root, root_key = make_cert("Root CA", ca=True)
key = ec.generate_private_key(ec.SECP256R1())
no_san = (x509.CertificateBuilder()
          .subject_name(x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, "shop.test")]))
          .issuer_name(root.subject).public_key(key.public_key())
          .serial_number(x509.random_serial_number())
          .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
          .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(root_key.public_key()),
                         critical=False)
          .sign(root_key, hashes.SHA256()))
print(check(no_san, [], [root], "shop.test"))
```

```text
rejected
```

A certificate without SAN is rejected even though CN matches.

### The root's name means nothing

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

good_root, _ = make_cert("Real Root", ca=True)
evil_root, evil_key = make_cert("Real Root", ca=True)    # same name, different key
leaf, _ = make_cert("shop.test", evil_root, evil_key)
print(check(leaf, [], [good_root], "shop.test"))
print(check(leaf, [], [good_root, evil_root], "shop.test"))
```

```text
rejected
2
```

Trust is determined by the key in the store. One added foreign root makes all its certificates valid.

## Trade-offs and alternatives

- **Short or long lifetimes:** short ones limit the damage of theft but need reliable automation.
- **Public or private CA:** a public one is trusted by all clients; a private one gives your own rules, but the root has to be distributed.
- **Without a CA:** pinning a key on first use (SSH) is simpler but vulnerable at the first connection.

## Interview questions

**1. What exactly does the CA sign?**

<details><summary>Answer</summary>

The certificate contents: public key, names, validity, extensions.

</details>

**2. Is a certificate secret?**

<details><summary>Answer</summary>

No, only the private key is secret.

</details>

**3. Why intermediate CAs?**

<details><summary>Answer</summary>

The root key stays offline, and an intermediate can be revoked and replaced.

</details>

**4. What does a client check?**

<details><summary>Answer</summary>

Signatures up the chain to a trusted root, validity periods, the name in SAN, CA constraints and key usage.

</details>

**5. Does a certificate protect against phishing?**

<details><summary>Answer</summary>

No: it confirms control over a name, not the owner's honesty.

</details>

**6. How does a self-signed one differ from a CA-issued one?**

<details><summary>Answer</summary>

The issuer equals the subject; it can be trusted only by adding it explicitly.

</details>

**7. Why is revocation unreliable?**

<details><summary>Answer</summary>

Not all clients check the status, and unavailability of the service is often ignored.

</details>

**8. What is a CSR?**

<details><summary>Answer</summary>

A signed request with a public key and names.

</details>

**9. How do you notice a fraudulently issued certificate?**

<details><summary>Answer</summary>

Monitor Certificate Transparency logs; restrict allowed CAs with a CAA DNS record.

</details>

**10. What happens if a foreign root is added to a machine?**

<details><summary>Answer</summary>

Its owner can issue "genuine" certificates for any site and read traffic as a middleman.

</details>

## Cheat sheet

| You need | Do |
|---|---|
| a certificate for a site | an ACME client with auto-renewal |
| wildcard | DNS-01 |
| inspect a certificate | `openssl x509 -noout -text` |
| internal services | a private CA with short lifetimes |

## Related materials

- [Linux security](../../../linux/modules/16-security/overview.en.md)
- [TLS in practice](../09-tls/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [cryptography: X.509 verification](https://cryptography.io/en/latest/x509/verification/)
- [CA/Browser Forum: Baseline Requirements](https://github.com/cabforum/servercert/blob/main/docs/BR.md)
