---
title: "TLS: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 06-tls
part: 3
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TLS: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Preparation

The gotcha examples use the helper functions from the [basics](basics.en.md) (the `openssl` utility is required):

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

## Under the hood: the TLS 1.3 handshake

The TLS 1.3 handshake (RFC 8446) fits into one round trip. The client immediately sends its share of the key exchange (`key_share`) in `ClientHello`: it guesses the group the server will support (most often x25519). The server answers with its share in `ServerHello`; from that moment both sides can compute a shared secret, and **the rest of the handshake is already encrypted**, including the server certificate.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: ClientHello (key_share, supported_versions, SNI, ALPN)
    S-->>C: ServerHello (key_share)
    Note over C,S: from here everything is encrypted with handshake keys
    S-->>C: EncryptedExtensions
    S-->>C: Certificate
    S-->>C: CertificateVerify (signature)
    S-->>C: Finished
    C->>S: Finished
    Note over C,S: traffic keys, application data
```

- `CertificateVerify` is a signature over the whole transcript made with the certificate's private key: this is how the server proves it owns the key rather than merely forwarding someone else's certificate.
- `Finished` is a message authentication code (MAC) over the whole handshake: it guarantees nobody tampered with the messages.
- Keys are derived from the shared secret by the **HKDF** function: separate keys for the handshake and for each traffic direction.
- Data is protected by **AEAD** ciphers (encryption together with integrity checking).

If the client guessed the group wrong, the server asks for a retry (`HelloRetryRequest`) and the handshake takes 2-RTT.

## Reference

### TLS 1.2 vs TLS 1.3

| Property | TLS 1.2 | TLS 1.3 |
|---|---|---|
| Handshake | 2-RTT | 1-RTT (0-RTT on resumption) |
| Server certificate | sent in the clear | encrypted |
| Key exchange | RSA transport or (EC)DHE | (EC)DHE only: forward secrecy is mandatory |
| Ciphers | AEAD and legacy (CBC, RC4) | AEAD only |
| Compression, renegotiation | present | removed |
| Cipher suite | a combination of exchange, signature, cipher and hash | only an "AEAD + hash" pair |

### TLS 1.3 cipher suites

| Name | Cipher | Hash |
|---|---|---|
| `TLS_AES_128_GCM_SHA256` | AES-128-GCM | SHA-256 |
| `TLS_AES_256_GCM_SHA384` | AES-256-GCM | SHA-384 |
| `TLS_CHACHA20_POLY1305_SHA256` | ChaCha20-Poly1305 | SHA-256 |
| `TLS_AES_128_CCM_SHA256` | AES-128-CCM | SHA-256 |
| `TLS_AES_128_CCM_8_SHA256` | AES-128-CCM with a short tag | SHA-256 |

A TLS 1.3 suite includes neither key exchange nor signature: they are chosen separately through extensions (`supported_groups`, `signature_algorithms`).

### X.509 certificate fields

| Field | Purpose |
|---|---|
| `subject` | the owner (in modern certificates the name is checked against `subjectAltName`, not `commonName`) |
| `issuer` | who signed the certificate |
| `notBefore`, `notAfter` | validity period |
| public key | the owner's key and algorithm |
| `subjectAltName` | a list of DNS names and IP addresses |
| `basicConstraints` | whether the certificate is a CA |
| `keyUsage`, `extendedKeyUsage` | permitted purpose (signing, server or client authentication) |
| `authorityInfoAccess` | where to get the issuer's certificate and the OCSP response |
| SCT | Certificate Transparency log receipts |

### `ClientHello` extensions

| Extension | Purpose |
|---|---|
| `server_name` (SNI) | the name of the requested host |
| `supported_versions` | the TLS versions the client supports |
| `supported_groups`, `key_share` | key exchange groups and the client's share |
| `signature_algorithms` | acceptable signature algorithms |
| `application_layer_protocol_negotiation` | application protocols (ALPN) |
| `pre_shared_key`, `early_data` | session resumption and 0-RTT |

### Certificate revocation

If a private key is stolen the certificate must be revoked before it expires. The means: **CRL** (a list of revoked certificates downloaded whole), **OCSP** (a status query for one certificate) and **OCSP stapling** (the server itself attaches a fresh signed response, and the client does not contact the CA). Short validity periods reduce the damage of an unrevoked key, which is why the industry is moving toward them.

## Gotchas

### Verification turned off: encryption without knowing the peer

A common "quick fix" for a certificate error is to turn verification off. The connection stays encrypted, but nobody checked with whom, and an active attacker can substitute their own certificate:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

port, t = serve_once(server_ctx, lambda conn: None)
bad = ssl.SSLContext(ssl.PROTOCOL_TLS_CLIENT)
bad.check_hostname = False
bad.verify_mode = ssl.CERT_NONE                 # "make the error go away": no verification at all
with socket.create_connection(("127.0.0.1", port)) as raw:
    with bad.wrap_socket(raw, server_hostname="anything.example") as tls:
        print("connected with encryption, but to whom?", tls.version())
t.join()
```

```text
connected with encryption, but to whom? TLSv1.3
```

Encryption without authentication is useless against a man-in-the-middle attack. Instead of disabling, add the needed CA to the client's trust store.

### In TLS 1.3 the rejection reaches the client later

In TLS 1.3 the client finishes its part of the handshake before the server does. If the server demands a client certificate and did not get one, `wrap_socket` on the client returns successfully, and the error is visible only on the first read:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.verify_mode = ssl.CERT_REQUIRED
server_ctx.load_verify_locations(workdir / "ca.pem")

port, t = serve_once(server_ctx, lambda conn: conn.sendall(b"welcome"))
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))      # note: no client certificate
with socket.create_connection(("127.0.0.1", port)) as raw:
    with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        print("client handshake finished:", tls.version())            # TLS 1.3: the client is done first...
        try:
            tls.recv(10)
        except ssl.SSLError:
            print("...but the server's rejection arrives on the first read")
t.join()
```

```text
client handshake finished: TLSv1.3
...but the server's rejection arrives on the first read
```

So "connected successfully" does not mean "accepted": check the result of the first read or write.

### Validity and names

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

port, t = serve_once(server_ctx, lambda conn: None)
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
with socket.create_connection(("127.0.0.1", port)) as raw:
    with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        cert = tls.getpeercert()
t.join()
lifetime_days = (ssl.cert_time_to_seconds(cert["notAfter"]) - ssl.cert_time_to_seconds(cert["notBefore"])) / 86400
print(round(lifetime_days), cert["subjectAltName"])
print(cert["issuer"])
```

```text
2 (('DNS', 'localhost'), ('IP Address', '127.0.0.1'))
((('commonName', 'Demo CA'),),)
```

The demo certificate's validity is two days. Names come from `subjectAltName`; this is what `server_hostname` is compared with. The verification time comes from the client's clock, so a large clock shift makes a valid certificate "not yet valid" or "expired".

### Other

- The version in the `ClientHello` record (`0x0301`) is a compatibility legacy; the real version is carried by the `supported_versions` extension.
- A TLS 1.3 server that agreed to an older version because of the client puts a special marker in `ServerHello.random`; a TLS 1.3 client uses it to detect a forced downgrade (downgrade protection).
- 0-RTT data can be replayed: allow it only for safe idempotent requests.
- A proxy that "decrypts TLS" terminates the connection and opens a new one with its own certificate: the client must trust that proxy's root.

## Trade-offs and alternatives

- **TLS at the load balancer vs end-to-end TLS**: termination is simpler and allows inspecting traffic, but the internal segment stays open; end-to-end encryption or mTLS inside the network closes it.
- **A public CA vs your own**: a public CA is trusted everywhere, your own is handier for internal services but the root must be distributed to clients.
- **Long-lived certificates vs short ones with automation**: short ones reduce risk but require reliable automation.
- **mTLS vs tokens in a header**: mTLS ties identity to the connection, tokens (JWT and the like) are easier to route and pass through proxies.
- **WireGuard and IPsec**: encrypt at the network level; TLS encrypts a specific application's connection.

## Interview questions

**1. What does TLS provide?**

<details><summary>Answer</summary>

Confidentiality (encryption), integrity (a message authentication code) and authentication of the server (and, with mTLS, of the client too) by certificate.

</details>

**2. Why combine symmetric and asymmetric encryption?**

<details><summary>Answer</summary>

Asymmetric is slow, but allows agreeing on a key over an open channel and signing. Symmetric is fast, so it encrypts the data itself using the agreed shared key.

</details>

**3. How does a client verify a server certificate?**

<details><summary>Answer</summary>

It builds a chain to a trusted root and checks the signatures, the validity period, the key's purpose and that the requested name matches `subjectAltName`; optionally it checks revocation.

</details>

**4. What is forward secrecy and how does TLS 1.3 provide it?**

<details><summary>Answer</summary>

The property that compromising the server's long-term key does not reveal previously recorded sessions. It is provided by ephemeral (EC)DHE key exchange: session keys are created anew and are not stored.

</details>

**5. How many RTTs does a TLS 1.3 and a TLS 1.2 handshake take?**

<details><summary>Answer</summary>

1-RTT for TLS 1.3 (if the group was guessed right), 2-RTT for TLS 1.2. On resumption TLS 1.3 allows 0-RTT.

</details>

**6. What is SNI for and what does it reveal?**

<details><summary>Answer</summary>

It lets a server at one address pick the right certificate. The name is sent in the clear, so an observer sees which host the connection goes to; ECH encrypts it.

</details>

**7. What is ALPN?**

<details><summary>Answer</summary>

An extension in which the client lists application protocols (`h2`, `http/1.1`) and the server picks one; this is how HTTP/2 is negotiated without extra round trips.

</details>

**8. (Tricky) The client turned off certificate verification. The data is still encrypted — what is the problem?**

<details><summary>Answer</summary>

Encryption without authentication does not protect against a man-in-the-middle attack: the attacker presents their own certificate, the client accepts it and encrypts data for the attacker.

</details>

**9. (Tricky) The server requires a client certificate and the client did not send one. Why does TLS 1.3 say "connected" and show the error only later?**

<details><summary>Answer</summary>

In TLS 1.3 the client finishes its part of the handshake without waiting for the server's check. The server's rejection (an alert) arrives afterwards, and the client sees it on the first read.

</details>

**10. What is mTLS and where is it used?**

<details><summary>Answer</summary>

Mutual authentication: certificates are verified for both the server and the client. It is used between services (service meshes, internal APIs), for devices and admin interfaces.

</details>

**11. How is a certificate revoked and what is the problem with revocation?**

<details><summary>Answer</summary>

CRL, OCSP, OCSP stapling. Checking revocation adds latency and a dependency on the CA, so clients apply it differently; short validity periods protect against the risk.

</details>

**12. What is Certificate Transparency?**

<details><summary>Answer</summary>

Public logs of all issued certificates: a domain owner can discover a certificate issued without their knowledge. Proof of inclusion in a log (an SCT) is embedded in the certificate.

</details>

**13. Why is 0-RTT dangerous?**

<details><summary>Answer</summary>

Early data can be recorded and replayed: the server cannot tell a replay from the original. So 0-RTT is acceptable only for idempotent requests or with replay protection on the server.

</details>

## Cheat sheet

- TLS = encryption + integrity + authentication; HTTPS = HTTP over TLS.
- TLS 1.3 handshake: ClientHello + key_share → ServerHello → everything else encrypted → Finished.
- Certificate: name (SAN), public key, validity, CA signature; trust along a chain to the client's root.
- Verification: chain, validity, name. It must not be turned off.
- SNI is open; ALPN picks `h2` or `http/1.1`; mTLS demands a certificate from the client too.
- The maximum validity of public certificates is shrinking (200 days since March 2026): automation is needed.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [HTTP](../05-http/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md): the primitives TLS is built on

## Sources

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6960: OCSP](https://www.rfc-editor.org/rfc/rfc6960)
- [RFC 9162: Certificate Transparency Version 2.0](https://www.rfc-editor.org/rfc/rfc9162)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
