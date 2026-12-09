---
title: "PKI and certificates: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI and certificates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Certificate signing request

The owner creates the key locally and sends the CA a request (CSR): the public key and the desired names, signed with the private key as proof of possession. The CA verifies control over the name and decides itself what goes into the certificate.

```python
from cryptography import x509
from cryptography.x509.oid import NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

key = ec.generate_private_key(ec.SECP256R1())      # never leaves the server
csr = (x509.CertificateSigningRequestBuilder()
       .subject_name(x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, "shop.test")]))
       .add_extension(x509.SubjectAlternativeName([x509.DNSName("shop.test")]), critical=False)
       .sign(key, hashes.SHA256()))

print(csr.is_signature_valid)
print(csr.public_bytes(serialization.Encoding.PEM).decode().splitlines()[0])
```

```text
True
-----BEGIN CERTIFICATE REQUEST-----
```

## ACME

ACME (RFC 8555) automates issuance: the client proves control over the domain, receives a certificate and renews it without a human.

| Challenge | How control is proven | Wildcard |
|---|---|---|
| HTTP-01 | a file over HTTP on port 80 | no |
| DNS-01 | a TXT record in DNS | yes |
| TLS-ALPN-01 | a special TLS response on port 443 | no |

The ARI extension (RFC 9773) lets the CA tell the client when to renew.

## Validity periods

The maximum lifetime of a public TLS certificate under the CA/Browser Forum requirements:

| Issued from | Maximum |
|---|---|
| 2026-03-15 | 200 days |
| 2027-03-15 | 100 days |
| 2029-03-15 | 47 days |

Let's Encrypt moves from 90 days to 64 on 10 February 2027 and to 45 on 16 February 2028 (the default profile). Renewing on a hard-coded 60-day schedule will no longer be enough.

## Revocation

If a key is stolen, the certificate is revoked before it expires. The CA publishes a certificate revocation list (CRL) or answers OCSP requests. Let's Encrypt turned OCSP off in 2025 and publishes CRLs only.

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

revoked = (x509.RevokedCertificateBuilder()
           .serial_number(leaf.serial_number).revocation_date(NOW).build())
crl = (x509.CertificateRevocationListBuilder()
       .issuer_name(inter.subject)
       .last_update(NOW).next_update(NOW + dt.timedelta(days=1))
       .add_revoked_certificate(revoked)
       .sign(inter_key, hashes.SHA256()))

print(crl.is_signature_valid(inter.public_key()))
print(crl.get_revoked_certificate_by_serial_number(leaf.serial_number) is not None)
print(check(leaf, [inter], [root], "shop.test"))          # the verifier does not consult the CRL
```

```text
True
True
3
```

The last line matters: chain verification in `cryptography` does not look at the CRL. Revocation has to be checked separately, and many clients do not, which is why short lifetimes are the main way to limit damage.

## Certificate Transparency

Public CAs record issued certificates in open logs built on a [Merkle tree](../02-hashes-and-mac/overview.en.md). A domain owner can monitor the logs and notice a certificate they did not request.

## Best practices

- A new key at every issuance.
- A separate private CA for internal services; its root offline.
- Monitor expiry on the certificate actually served, not on the file on disk.

## Common mistakes

- ❌ A service does not reload the certificate after renewal → ✅ reload on the event.
- ❌ One wildcard key on all servers → ✅ separate certificates.
- ❌ Pinning the leaf certificate → ✅ it changes often; if you pin, pin a key and have a backup.

## Comparison with other tracks

SSH usually manages without a CA: the key is remembered at first connection. Kubernetes runs its own CA for cluster components.

## Related materials

- Next: [expert theory](expert.en.md)
- [Cloud security](../../../cloud/modules/14-security/overview.en.md)

## Sources

- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
- [RFC 9773: ACME Renewal Information](https://www.rfc-editor.org/rfc/rfc9773)
- [CA/Browser Forum: Ballot SC-081](https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/)
- [Let's Encrypt: 90 to 45 days](https://letsencrypt.org/2025/12/02/from-90-to-45.html)
- [Let's Encrypt: OCSP end of life](https://letsencrypt.org/2025/08/06/ocsp-service-has-reached-end-of-life)
- [Let's Encrypt: Challenge types](https://letsencrypt.org/docs/challenge-types/)
- [RFC 9162: Certificate Transparency 2.0](https://www.rfc-editor.org/rfc/rfc9162)
