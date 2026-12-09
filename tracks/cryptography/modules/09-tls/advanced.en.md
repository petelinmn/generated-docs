---
title: "TLS: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# TLS: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The TLS 1.3 handshake

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: ClientHello (versions, suites, key share, SNI, ALPN)
    S->>C: ServerHello (suite, key share)
    Note over C,S: the rest of the handshake is encrypted
    S->>C: EncryptedExtensions, Certificate, CertificateVerify, Finished
    C->>S: Finished
    C->>S: application data
```

One round trip is needed (1-RTT). The signature in `CertificateVerify` covers the whole transcript: it proves possession of the certificate key and protects the parameters against tampering.

## Cipher suites

In TLS 1.3 a suite names only the AEAD and the hash; key exchange and signature are negotiated separately.

| TLS 1.3 suite | Note |
|---|---|
| `TLS_AES_128_GCM_SHA256` | the main one |
| `TLS_AES_256_GCM_SHA384` | a longer key |
| `TLS_CHACHA20_POLY1305_SHA256` | fast without hardware AES |
| `TLS_AES_128_CCM_SHA256`, `TLS_AES_128_CCM_8_SHA256` | for constrained devices |

## Mutual authentication (mTLS)

The server also requires a client certificate. This is how services prove their identity without passwords.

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

anonymous = ssl.create_default_context(cadata=ca_pem)
try:
    handshake(anonymous, server_context)
except ssl.SSLError as error:
    print(error.reason)

billing = ssl.create_default_context(cadata=ca_pem)
load(billing, *make_cert("billing.internal", ca, ca_key, ExtendedKeyUsageOID.CLIENT_AUTH))
_, server, _ = handshake(billing, server_context)
print(server.getpeercert()["subjectAltName"])
```

```text
PEER_DID_NOT_RETURN_A_CERTIFICATE
(('DNS', 'billing.internal'),)
```

## ALPN and SNI

SNI is the server name in `ClientHello`, so that different certificates can live on one address. ALPN selects the application protocol during the handshake.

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

server_context.set_alpn_protocols(["h2", "http/1.1"])
for offered in (["h2", "http/1.1"], ["http/1.1"], ["smtp"]):
    context = ssl.create_default_context(cadata=ca_pem)
    context.set_alpn_protocols(offered)
    client, _, _ = handshake(context, server_context)
    print(client.selected_alpn_protocol())
```

```text
h2
http/1.1
None
```

## Versions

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

old = ssl.create_default_context(cadata=ca_pem)
old.maximum_version = ssl.TLSVersion.TLSv1_2
client, _, _ = handshake(old, server_context)
print(client.version())

server_context.minimum_version = ssl.TLSVersion.TLSv1_3
try:
    handshake(old, server_context)
except ssl.SSLError:
    print("refused")
```

```text
TLSv1.2
refused
```

## Diagnostics

```bash
openssl s_client -connect example.com:443 -servername example.com -verify_return_error </dev/null
openssl s_client -connect example.com:443 -servername example.com -tls1_3 </dev/null
openssl s_client -connect example.com:443 -servername example.com -showcerts </dev/null
curl -v https://example.com/ -o /dev/null
```

## Best practices

- At least TLS 1.2, preferably 1.3.
- For sites enable HSTS so that the browser does not try HTTP.
- Take a recommended configuration (Mozilla Server Side TLS), not a list from an old article.
- Update the TLS library as urgently as vulnerable dependencies.

## Common mistakes

- ❌ Terminating TLS at the load balancer and continuing in clear text over a shared network → ✅ keep encrypting.
- ❌ mTLS without authorization → ✅ a valid certificate does not grant rights yet: check who it is.
- ❌ Not reloading certificates after renewal → ✅ reload the context.

## Comparison with other tracks

In Kubernetes TLS is often terminated by an Ingress or Gateway, and a service mesh provides mTLS between pods.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [RFC 9846: TLS 1.3](https://www.rfc-editor.org/rfc/rfc9846)
- [Python: ssl.SSLContext](https://docs.python.org/3/library/ssl.html#ssl.SSLContext)
- [RFC 6797: HTTP Strict Transport Security](https://www.rfc-editor.org/rfc/rfc6797)
- [Mozilla: Server Side TLS](https://wiki.mozilla.org/Security/Server_Side_TLS)
