---
title: "Exercises: TLS"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: TLS

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Settings audit

**Task:** write a function listing the dangerous settings of a context.

**Expected result:**

```text
[]
['no certificate verification', 'no hostname check']
```

<details><summary>Hint</summary>

`verify_mode`, `check_hostname`, `minimum_version`.

</details>

<details><summary>Solution</summary>

```python
import ssl

def audit(context):
    problems = []
    if context.verify_mode != ssl.CERT_REQUIRED:
        problems.append("no certificate verification")
    if not context.check_hostname:
        problems.append("no hostname check")
    if context.minimum_version < ssl.TLSVersion.TLSv1_2:
        problems.append("old protocol allowed")
    return problems

bad = ssl.create_default_context()
bad.check_hostname = False
bad.verify_mode = ssl.CERT_NONE
print(audit(ssl.create_default_context()))
print(audit(bad))
```

```text
[]
['no certificate verification', 'no hostname check']
```

Keep such a check as a test: it catches "temporarily" disabled verification.

</details>

## 2. 🟡 Diagnosing a failure

**Task:** tell a trust problem from a name problem.

**Expected result:**

```text
ok name trust
```

<details><summary>Hint</summary>

The `verify_message` field.

</details>

<details><summary>Solution</summary>

```python
import datetime as dt, ssl, tempfile
from pathlib import Path
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

PEM = serialization.Encoding.PEM
NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, usage=ExtendedKeyUsageOID.SERVER_AUTH):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "identity.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        context.load_cert_chain(path)

def handshake(client_context, server_context, host="shop.test"):
    """TLS handshake in memory: no sockets, no network."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_context.wrap_bio(c_in, c_out, server_hostname=host)
    server = server_context.wrap_bio(s_in, s_out, server_side=True)
    done = set()
    for _ in range(10):
        for side, out, peer_in in ((client, c_out, s_in), (server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(side)
            except ssl.SSLWantReadError:
                pass
            peer_in.write(out.read())
        if len(done) == 2:
            return client, server, lambda: s_in.write(c_out.read())
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
server_context = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
load(server_context, *make_cert("shop.test", ca, ca_key))

def diagnose(context, host):
    try:
        handshake(context, server_context, host)
        return "ok"
    except ssl.SSLCertVerificationError as error:
        return "name" if "Hostname" in error.verify_message else "trust"

trusting = ssl.create_default_context(cadata=ca_pem)
print(diagnose(trusting, "shop.test"), diagnose(trusting, "api.test"),
      diagnose(ssl.create_default_context(), "shop.test"))
```

```text
ok name trust
```

Parsing the text is fine for a message to a person; for logic the numeric `verify_code` is more reliable.

</details>

## 3. 🔴 Authorization by certificate

**Task:** admit only `billing.internal`, return 403 to others.

**Expected result:**

```text
200 403
```

<details><summary>Hint</summary>

`getpeercert()["subjectAltName"]`.

</details>

<details><summary>Solution</summary>

```python
import datetime as dt, ssl, tempfile
from pathlib import Path
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

PEM = serialization.Encoding.PEM
NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, usage=ExtendedKeyUsageOID.SERVER_AUTH):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "identity.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        context.load_cert_chain(path)

def handshake(client_context, server_context, host="shop.test"):
    """TLS handshake in memory: no sockets, no network."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_context.wrap_bio(c_in, c_out, server_hostname=host)
    server = server_context.wrap_bio(s_in, s_out, server_side=True)
    done = set()
    for _ in range(10):
        for side, out, peer_in in ((client, c_out, s_in), (server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(side)
            except ssl.SSLWantReadError:
                pass
            peer_in.write(out.read())
        if len(done) == 2:
            return client, server, lambda: s_in.write(c_out.read())
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
server_context = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
load(server_context, *make_cert("shop.test", ca, ca_key))

server_context.verify_mode = ssl.CERT_REQUIRED
server_context.load_verify_locations(cadata=ca_pem)
ALLOWED = {"billing.internal"}

def call(name):
    context = ssl.create_default_context(cadata=ca_pem)
    load(context, *make_cert(name, ca, ca_key, ExtendedKeyUsageOID.CLIENT_AUTH))
    _, server, _ = handshake(context, server_context)
    names = {value for kind, value in server.getpeercert()["subjectAltName"] if kind == "DNS"}
    return 200 if names & ALLOWED else 403

print(call("billing.internal"), call("reports.internal"))
```

```text
200 403
```

Both certificates are valid — only authorization tells them apart.

</details>
