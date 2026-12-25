---
title: "TLS: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: draft
updated: 2026-12-24
---

# TLS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [certificates](../08-pki-and-certificates/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 07](../07-key-exchange/basics.en.md) gave the key exchange, and [module 08](../08-pki-and-certificates/basics.en.md) certificates. TLS joins them into the protocol that protects almost the whole internet. By the end of the module the reader can:

- explain what TLS gives and which steps the handshake has;
- set up a client and a server of the `ssl` module with safe parameters;
- understand the causes of verification errors and not disable verification;
- set up mutual authentication (mTLS) and a lower version bound.

## The model: a protected phone call

**TLS** (transport layer security) protects a connection between two programs. It gives three guarantees: **confidentiality** (the content is encrypted), **integrity** (a change is detected) and **authentication** of the server (and, if wanted, of the client). The analogy is a phone call whose beginning is devoted to checking: first the sides establish who is who, agree on a secret language, and only then discuss business. In TLS this is the **handshake**: the client names the supported versions and ciphers and its ephemeral public key; the server chooses the parameters, sends its key and a **certificate** with a signature; the client verifies the chain and the name ([module 08](../08-pki-and-certificates/basics.en.md)); both sides derive keys from the shared secret; then data goes through a channel encrypted with a symmetric cipher. If the server requires a certificate from the client too, this is **mutual TLS** (mTLS).

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  C->>S: versions, ciphers, ephemeral key
  S->>C: chosen parameters, key, certificate, signature
  C->>C: verify the chain and the name
  C->>S: (mTLS) own certificate and signature
  Note over C,S: keys derived, channel encrypted
  C->>S: application data
```

## Why it matters

Without TLS any party on the path — Wi-Fi, provider, proxy — reads and changes the traffic.

## Safe defaults

`ssl.create_default_context()` turns on certificate and name verification and forbids old versions.

```python
import ssl

context = ssl.create_default_context()
print(context.verify_mode.name, context.check_hostname)
print(context.minimum_version.name)
```

```text
CERT_REQUIRED True
TLSv1_2
```

## A whole connection

The example creates its own CA and performs the handshake in memory (`ssl.MemoryBIO`), without a network. The functions `make_cert`, `load` and `handshake` are repeated in the following examples.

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

client_context = ssl.create_default_context(cadata=ca_pem)
client, server, deliver = handshake(client_context, server_context)
print(client.version(), client.cipher()[0].startswith("TLS_"))

client.write(b"secret order")
deliver()
print(server.read())
```

```text
TLSv1.3 True
b'secret order'
```

## Verification errors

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

def attempt(context, host):
    try:
        handshake(context, server_context, host)
        print("ok")
    except ssl.SSLCertVerificationError as error:
        print(error.verify_message)

attempt(ssl.create_default_context(cadata=ca_pem), "shop.test")
attempt(ssl.create_default_context(), "shop.test")               # unknown CA
attempt(ssl.create_default_context(cadata=ca_pem), "other.test")
```

```text
ok
unable to get local issuer certificate
Hostname mismatch, certificate is not valid for 'other.test'.
```

Each of these errors means the connection cannot be trusted. Fix the cause: add the CA, correct the name or the chain.

## Beginner mistakes

- ❌ `verify=False` or `CERT_NONE` → ✅ `load_verify_locations` with the needed CA.
- ❌ Forgetting `server_hostname` → ✅ pass the name you are addressing.
- ❌ Treating the padlock as a sign of an honest site → ✅ it speaks only of the channel and the name.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. The functions `make_cert`, `load`, `handshake` are shown in full: they create certificates, load them into a context and run the handshake in memory.

## A scenario: mutual authentication of services (mTLS)

The service `shop.test` accepts connections only from services that have a certificate of the internal authority `Mesh Root`. The server shows its own certificate and requires one from the client. The handshake runs in memory without a network (`ssl.MemoryBIO`). A successful connection, a client without a certificate and a client limited to TLS 1.2 are checked against servers with different settings.

`app.py`:

```python
import datetime as dt
import ssl
import tempfile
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
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()),
                              critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(
                   signer.public_key()), critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]),
                                  critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8,
                            serialization.NoEncryption())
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
            return client, server
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Mesh Root")
ca_pem = ca.public_bytes(PEM).decode()

# server: presents its certificate AND demands one from the client
server_ctx = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH, cadata=ca_pem)
server_ctx.verify_mode = ssl.CERT_REQUIRED
load(server_ctx, *make_cert("shop.test", ca, ca_key))

def client_ctx(identity=True, max_version=None):
    ctx = ssl.create_default_context(cadata=ca_pem)
    if identity:
        load(ctx, *make_cert("orders-client", ca, ca_key,
                             ExtendedKeyUsageOID.CLIENT_AUTH))
    if max_version:
        ctx.maximum_version = max_version
    return ctx

client, server = handshake(client_ctx(), server_ctx)
print("version:", client.version())
who = dict(x[0] for x in server.getpeercert()["subject"])
print("server sees client:", who["commonName"])

try:
    handshake(client_ctx(identity=False), server_ctx)
except ssl.SSLError as e:
    print("no client certificate:", type(e).__name__)

# server that refuses anything older than TLS 1.3
strict = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH, cadata=ca_pem)
strict.verify_mode = ssl.CERT_REQUIRED
strict.minimum_version = ssl.TLSVersion.TLSv1_3
load(strict, *make_cert("shop.test", ca, ca_key))
try:
    handshake(client_ctx(max_version=ssl.TLSVersion.TLSv1_2), strict)
except ssl.SSLError as e:
    print("TLS 1.2 client vs strict server:", type(e).__name__)
c12, _ = handshake(client_ctx(max_version=ssl.TLSVersion.TLSv1_2), server_ctx)
print("TLS 1.2 client vs default server:", c12.version())
```

```text
version: TLSv1.3
server sees client: orders-client
no client certificate: SSLError
TLS 1.2 client vs strict server: SSLError
TLS 1.2 client vs default server: TLSv1.2
```

### Walkthrough

- The version `TLSv1.3` is negotiated. The server sees the client's name from its certificate, `orders-client` — this is mutual authentication: both sides proved who they are, and the channel needs no passwords.
- A client without a certificate is rejected (`SSLError`): `CERT_REQUIRED` on the server makes it request a certificate and verify the chain from `Mesh Root`.
- A server with `minimum_version = TLSv1_3` refuses a client capable only of TLS 1.2 (`SSLError`). A server with default settings accepts such a client and works on `TLSv1.2`: the version is set by the weakest of the requirements of both sides, so the lower bound is set explicitly.
- The handshake here has the same steps as on a network: [key exchange](../07-key-exchange/basics.en.md) for a session key, a signature proving possession of the certificate key, and a [certificate chain](../08-pki-and-certificates/basics.en.md). After it the data goes through a channel encrypted by an [AEAD cipher](../03-symmetric-encryption/basics.en.md).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a website, an API for users | TLS with a public certificate | plain HTTP |
| communication between services inside a company | mTLS with an internal CA | a shared password or a “trusted” network |
| connecting to a database, a broker, a cache | TLS with certificate verification | `verify=False` |
| old clients | keep TLS 1.2, disable older ones | SSL 3, TLS 1.0 and 1.1 |
| protecting data “at rest”, not in the channel | [encryption](../03-symmetric-encryption/overview.en.md) | TLS: it protects only transfer |
| keys and certificates on the server | [key management](../10-key-management/overview.en.md) | a private key in a repository |

Comparison with analogues: TLS protects transfer at the transport level and is transparent to the application; the alternative is to encrypt messages at the application level (`end-to-end`) when even an intermediate server does not see them. SSH uses a similar scheme with its own trust model (`known_hosts`). Version 1.3 is faster (fewer round trips) and removes weak ciphers compared with 1.2; TLS over UDP is QUIC. How networks and ports under TLS work is in the [networks](../../../networks/overview.en.md) track.

## Try it yourself

1. Remove `server_ctx.verify_mode = ssl.CERT_REQUIRED`. What happens with a client without a certificate?
2. Pass `host="other.test"` to `handshake` for the ordinary client. Which error appears?
3. Set `minimum_version = ssl.TLSVersion.TLSv1_2` in `strict`. What does a client limited to TLS 1.2 get?

<details>
<summary>Answers</summary>

1. It connects: the server context `Purpose.CLIENT_AUTH` does not require a client certificate by default. Without `CERT_REQUIRED` the server cannot tell an allowed service from any other.
2. `ssl.SSLCertVerificationError` with the message `Hostname mismatch`: the certificate was issued for `shop.test`, and the client expects `other.test`. The name is always checked while `check_hostname` is on.
3. The server accepts it, and the negotiated version is `TLSv1.2`: the lower bound no longer forbids that version, and the client cannot go higher.

</details>

## Summary

- TLS gives confidentiality, integrity and authentication of the server (and of the client in mTLS).
- The handshake combines key exchange, certificates and signatures; then a symmetric cipher works.
- `ssl.create_default_context()` enables chain and name verification and forbids old versions; verification must not be disabled.
- Verification errors (unknown CA, foreign name, expiry) mean the connection cannot be trusted.
- The version and the requirement of a client certificate are set explicitly.

**Next:** how to store the keys and certificates that hold this whole system is in [module 10](../10-key-management/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [RFC 8996: Deprecating TLS 1.0 and TLS 1.1](https://www.rfc-editor.org/rfc/rfc8996)
