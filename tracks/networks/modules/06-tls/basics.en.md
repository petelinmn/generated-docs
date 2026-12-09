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
updated: 2026-12-09
---

# TLS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP](../05-http/overview.en.md) · **Time:** ~2 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [OpenSSL: req](https://docs.openssl.org/3.0/man1/openssl-req/)
