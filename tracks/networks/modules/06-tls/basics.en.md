---
title: "TLS: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 06-tls
part: 1
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# TLS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP](../05-http/overview.en.md) · **Time:** ~2 h

## What this module is about

[Module 05](../05-http/basics.en.md) showed that HTTP sends everything in clear text. TLS adds encryption and server verification over TCP. The cryptographic foundations (key exchange, certificates) are covered in the [cryptography track](../../../cryptography/modules/09-tls/overview.en.md); here TLS is viewed as a part of the network stack. By the end of the module the reader can:

- describe what TLS gives and where it sits in the stack;
- explain the role of SNI and ALPN in the handshake;
- understand session resumption and its price;
- tell HTTPS from “HTTP + TLS”.

## The model: an envelope between a phone call and a letter

**TLS** sits between TCP and the application protocol: the application writes into a protected channel like into an ordinary socket, and TLS encrypts, checks integrity and authenticates the server. **HTTPS** is HTTP over TLS. The handshake takes one exchange in version 1.3: the client sends versions and ciphers, a key share, **SNI** (the server name so that the server picks the right certificate) and **ALPN** (the list of application protocols: `h2`, `http/1.1`); the server answers with a choice and a certificate; then an encrypted exchange of data follows. The analogy is a conversation over a protected line: first they say with whom to connect, then they authenticate and agree on a language. Reconnecting is possible with a **session ticket**: the sides use a saved secret instead of full verification.

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  C->>S: ClientHello (versions, ciphers, SNI, ALPN, key share)
  S->>C: ServerHello, certificate, signature, Finished (encrypted)
  C->>S: Finished
  Note over C,S: encrypted HTTP data
```

## Why it matters

Without TLS any node on the path (Wi-Fi, the provider, a proxy) reads and alters data, including passwords in the [`Authorization` header](../05-http/basics.en.md). TLS solves three problems: **confidentiality** (nobody can read), **integrity** (nobody can change unnoticed) and **authentication** (you are talking to exactly that server).

## Symmetric and asymmetric encryption

- **Symmetric** (AES, ChaCha20): one shared key encrypts and decrypts. Very fast, but the key has to be agreed somehow.
- **Asymmetric** (RSA, ECDSA, elliptic curves): a pair of keys, public and private. Slow, but allows signing and agreeing on a key over an open channel.

TLS uses both: the asymmetric part agrees on a shared secret and verifies the server, and all further data is encrypted by a fast symmetric algorithm. A toy Diffie–Hellman exchange with tiny numbers shows the idea: only `A` and `B` travel over the network, yet both sides end up with the same secret. The shared secret then becomes the key for a message authentication code (HMAC), which exposes any tampering:

```python
import hashlib
import hmac

# Toy Diffie-Hellman with tiny numbers: both sides get the same secret, the wire only shows A and B.
p, g = 23, 5
a, b = 6, 15                      # private values, never sent
A, B = pow(g, a, p), pow(g, b, p)  # public values, sent in the clear
print(A, B, pow(B, a, p), pow(A, b, p))

# The shared secret then keys a MAC: any change of the message is detected.
key = hashlib.sha256(str(pow(B, a, p)).encode()).digest()
tag = hmac.new(key, b"amount=10", "sha256").hexdigest()
print(hmac.compare_digest(tag, hmac.new(key, b"amount=10", "sha256").hexdigest()))
print(hmac.compare_digest(tag, hmac.new(key, b"amount=99", "sha256").hexdigest()))
```

```text
8 19 2 2
True
False
```

In real TLS the numbers are huge (or elliptic curves are used), and the keys are **ephemeral**: new ones are created for every connection, so a leak of the server's long-term key does not reveal past sessions.

## A certificate and the chain of trust

A certificate (the X.509 standard) contains the owner's name (in modern certificates, a list of names in the `subjectAltName` field), a public key, a validity period and the issuer's signature. The issuer is a **certificate authority** (CA). Trust is built along a chain:

```mermaid
flowchart LR
    R["Root CA<br/>(in the client's store)"] -->|signs| I["Intermediate CA"]
    I -->|signs| L["Server certificate<br/>example.test"]
```

The client walks up the chain to a root it trusts in advance: the list of roots lives in the operating system or the browser. The root is kept by the client, while the server sends its own certificate and the intermediates.

## A working TLS connection

Below is a complete example with the standard `ssl` module. The helper creates a demo CA and a server certificate for `localhost` with the `openssl` command (the `openssl` utility is required; certificates live in a temporary folder), and `serve_once` accepts one TLS connection on a free loopback port:

```python
import socket
import ssl
import subprocess
import tempfile
import threading
from pathlib import Path

def make_certs(workdir: Path):
    """Create a demo CA and a server certificate for localhost signed by it (needs the openssl CLI)."""
    def openssl(*args):
        subprocess.run(["openssl", *args], cwd=workdir, check=True, capture_output=True)

    ec = ["-newkey", "ec", "-pkeyopt", "ec_paramgen_curve:prime256v1", "-nodes"]
    openssl("req", "-x509", *ec, "-keyout", "ca.key", "-out", "ca.pem", "-subj", "/CN=Demo CA", "-days", "2",
            "-addext", "basicConstraints=critical,CA:TRUE", "-addext", "keyUsage=critical,keyCertSign")
    for name, subject, san in (("server", "localhost", "DNS:localhost,IP:127.0.0.1"), ("client", "alice", "DNS:alice")):
        openssl("req", *ec, "-keyout", f"{name}.key", "-out", f"{name}.csr", "-subj", f"/CN={subject}")
        (workdir / f"{name}.ext").write_text(f"subjectAltName={san}\n")
        openssl("x509", "-req", "-in", f"{name}.csr", "-CA", "ca.pem", "-CAkey", "ca.key", "-CAcreateserial",
                "-out", f"{name}.pem", "-days", "2", "-extfile", f"{name}.ext")

def serve_once(context, handler):
    """Accept one TLS connection on a free loopback port; returns (port, thread)."""
    listener = socket.socket()
    listener.bind(("127.0.0.1", 0))
    listener.listen()

    def run():
        raw, _ = listener.accept()
        try:
            with context.wrap_socket(raw, server_side=True) as conn:
                handler(conn)
        except (ssl.SSLError, OSError) as e:
            handler.error = type(e).__name__
        finally:
            listener.close()

    t = threading.Thread(target=run)
    t.start()
    return listener.getsockname()[1], t
```

An echo server and a client that trusts only our CA:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)

server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

def echo(conn):
    conn.sendall(conn.recv(100).upper())

port, t = serve_once(server_ctx, echo)
client_ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))   # trust only our demo CA
with socket.create_connection(("127.0.0.1", port)) as raw:
    with client_ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        tls.sendall(b"hello tls")
        print(tls.recv(100))
        print(tls.version(), tls.cipher()[0].startswith("TLS_"))
        print(tls.getpeercert()["subject"])
t.join()
```

```text
b'HELLO TLS'
TLSv1.3 True
((('commonName', 'localhost'),),)
```

`create_default_context` enables chain and name verification by default. The client passes `server_hostname="localhost"`: it is both the name for certificate verification and the [SNI](advanced.en.md). The version `TLSv1.3` was negotiated automatically.

## What HTTPS is

HTTPS is [HTTP](../05-http/overview.en.md) inside TLS: first a TCP connection (port 443), then the TLS handshake, then ordinary requests and responses, but now encrypted. For an application almost nothing changes: the address starts with `https://`, and the library verifies the certificate itself.

## Beginner mistakes

- ❌ Turning off certificate verification to "get rid of the error" → ✅ find the cause: wrong name, unknown CA, expired validity.
- ❌ Assuming "HTTPS means a safe site" → ✅ TLS protects the channel, not the honesty of the site's owner.
- ❌ Keeping the private key with the code in a repository → ✅ keep keys in secrets, with restricted access.
- ❌ Forgetting the validity period → ✅ set up automatic renewal and monitoring.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. The functions creating certificates and the in-memory handshake are shown in full; they are also described in the [TLS module of the cryptography track](../../../cryptography/modules/09-tls/basics.en.md).

## A scenario: one address — two sites, protocol choice and session resumption

A server with one address serves two sites, `shop.test` and `blog.test`, each with its own certificate. In its first message the client states the name (SNI) by which the server chooses the certificate, and a list of application protocols (ALPN: `h2`, `http/1.1`). Then it is checked what happens when the server does not know `h2` and how much cheaper a resumed connection is. The handshake runs in memory without a network.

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

def make_cert(name, issuer=None, issuer_key=None):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    b = (x509.CertificateBuilder()
         .subject_name(subject).issuer_name(subject if ca else issuer.subject)
         .public_key(key.public_key()).serial_number(x509.random_serial_number())
         .not_valid_before(NOW - dt.timedelta(minutes=5))
         .not_valid_after(NOW + dt.timedelta(days=30))
         .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
         .add_extension(flags, critical=True)
         .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
         .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                        critical=False))
    if not ca:
        b = (b.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
             .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return b.sign(signer, hashes.SHA256()), key

def server_context(cert, key, alpn=("h2", "http/1.1")):
    ctx = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "id.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        ctx.load_cert_chain(path)
    ctx.set_alpn_protocols(list(alpn))
    return ctx

def handshake(client_ctx, server_ctx, host, session=None):
    """In-memory handshake; returns the connections and the bytes each side sent."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_ctx.wrap_bio(c_in, c_out, server_hostname=host, session=session)
    server = server_ctx.wrap_bio(s_in, s_out, server_side=True)
    sent = {"client": 0, "server": 0}
    done = set()
    for _ in range(10):
        for name, side, out, peer in (("client", client, c_out, s_in), ("server", server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(name)
            except ssl.SSLWantReadError:
                pass
            data = out.read()
            sent[name] += len(data)
            peer.write(data)
        if len(done) == 2:
            break
    try:                                   # let the client receive TLS 1.3 session tickets
        client.read(1)
    except ssl.SSLWantReadError:
        pass
    return client, server, sent

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
shop_cert, shop_key = make_cert("shop.test", ca, ca_key)
blog_cert, blog_key = make_cert("blog.test", ca, ca_key)

# one server address, two sites: the certificate is chosen by the name (SNI)
shop_ctx = server_context(shop_cert, shop_key)
blog_ctx = server_context(blog_cert, blog_key)
contexts = {"shop.test": shop_ctx, "blog.test": blog_ctx}

def pick(sslobj, name, _ctx):
    sslobj.context = contexts[name]

front = server_context(shop_cert, shop_key)
front.sni_callback = pick

client_ctx = ssl.create_default_context(cadata=ca_pem)
client_ctx.set_alpn_protocols(["h2", "http/1.1"])
for host in ("shop.test", "blog.test"):
    client, server, sent = handshake(client_ctx, front, host)
    cn = dict(x[0] for x in client.getpeercert()["subject"])["commonName"]
    print(f"{host}: certificate for {cn}, {client.version()}, protocol {client.selected_alpn_protocol()}")

# the server speaks only HTTP/1.1
old = server_context(shop_cert, shop_key, alpn=("http/1.1",))
client, _, _ = handshake(client_ctx, old, "shop.test")
print("server without h2 ->", client.selected_alpn_protocol())

# the first connection and a resumed one
client, server, full = handshake(client_ctx, shop_ctx, "shop.test")
session = client.session
client2, server2, resumed = handshake(client_ctx, shop_ctx, "shop.test", session=session)
print("first connection reused a session:", client.session_reused)
print("second connection reused it:", client2.session_reused)
print("handshake bytes, full vs resumed:",
      sum(full.values()) > sum(resumed.values()))
```

```text
shop.test: certificate for shop.test, TLSv1.3, protocol h2
blog.test: certificate for blog.test, TLSv1.3, protocol h2
server without h2 -> http/1.1
first connection reused a session: False
second connection reused it: True
handshake bytes, full vs resumed: True
```

### Walkthrough

- For each name the server presented its own certificate (`certificate for shop.test`, `certificate for blog.test`): SNI is sent in the open before the certificate is chosen, and by it the server decides whose certificate to show. Without SNI one address could not serve several sites with different certificates.
- Both sides agreed on `TLSv1.3` and the protocol `h2`: ALPN is the choice of the application protocol within the same handshake, without an extra exchange. A server that knows only `http/1.1` got that protocol (`server without h2 -> http/1.1`).
- The first connection is full (`reused a session: False`). The client saved a session ticket, and the second connection resumed it (`True`): the certificate is not verified and not sent again, keys are derived from the saved secret, and the handshake has fewer bytes (`True`). Resumption speeds up repeated connections; meanwhile data sent in the first packet (0-RTT) is vulnerable to replay, so only safe requests are allowed in it.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| any public HTTP service | HTTPS (TLS 1.3, at least 1.2) | plain HTTP |
| many sites on one address | SNI and a certificate for each site | one address — one site |
| choosing HTTP/2 without extra exchanges | ALPN | a separate request “do you support h2?” |
| frequent short connections | session resumption, keep-alive | a full handshake every time |
| mutual verification of services | mTLS ([cryptography track](../../../cryptography/modules/09-tls/overview.en.md)) | passwords in headers |
| verifying the chain and the period | [PKI](../../../cryptography/modules/08-pki-and-certificates/overview.en.md), monitoring of the expiry | `verify=False` |

Comparison with analogues: TLS 1.3 reduced the handshake to one exchange and removed weak ciphers compared with 1.2; QUIC ([module 07](../07-http2-http3/overview.en.md)) builds TLS 1.3 into the transport itself. SNI is sent in the open, so an observer sees the site name but not the path and body (the ECH extension encrypts it too). Resumption speeds up, but 0-RTT is vulnerable to replay. The cryptographic side (ciphers, key exchange, certificates) is covered in the [cryptography module](../../../cryptography/modules/09-tls/overview.en.md).

## Try it yourself

1. Ask `shop_ctx` (without SNI selection) for the certificate for `blog.test`. What happens?
2. Limit the client with `maximum_version = TLSv1_2`. Which version and which ALPN are negotiated?
3. Why does the server need to know the name before choosing a certificate and why is it not encrypted?

<details>
<summary>Answers</summary>

1. The client checks the name and rejects the `shop.test` certificate: `Hostname mismatch, certificate is not valid for 'blog.test'`. Without SNI selection one address does not serve several names.
2. `TLSv1.2` and `h2`: ALPN works in 1.2 as well.
3. The server needs the name already to answer the first message (choosing a certificate and parameters), and there is no shared key yet: there is nothing to encrypt the name with. The ECH extension encrypts SNI with a key published in advance but is not supported everywhere.

</details>

## Summary

- TLS encrypts and authenticates a stream over TCP; HTTPS is HTTP over TLS.
- SNI gives the site name for choosing a certificate; ALPN agrees on the application protocol.
- Version 1.3 reduces the handshake to one exchange.
- Session resumption saves verification and bytes, but 0-RTT is vulnerable to replay.
- Certificate and name verification is not disabled: an error means the connection cannot be trusted.

**Next:** how HTTP/2 and HTTP/3 speed up the exchange on this protected basis is in [module 07](../07-http2-http3/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [OpenSSL: req](https://docs.openssl.org/3.0/man1/openssl-req/)
