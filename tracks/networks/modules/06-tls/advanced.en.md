---
title: "TLS: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 06-tls
part: 2
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TLS: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Preparation

All examples in this file use the helper functions from the [basics](basics.en.md): `make_certs` creates a demo CA and server and client certificates (the `openssl` utility is required), `serve_once` accepts one TLS connection on a free loopback port.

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

## What the client checks

During the handshake the client checks several things about the certificate: the chain's signatures up to a trusted root, the validity period and the **match of the name** with the certificate's list of names. Each check can fail independently. Three connections to the same server:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")


def try_connect(client_ctx, server_hostname):
    port, t = serve_once(server_ctx, lambda conn: None)
    try:
        with socket.create_connection(("127.0.0.1", port)) as raw:
            with client_ctx.wrap_socket(raw, server_hostname=server_hostname):
                return "ok"
    except ssl.SSLCertVerificationError as e:
        return e.verify_message
    finally:
        t.join()


trusting = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
print(try_connect(trusting, "localhost"))
print(try_connect(trusting, "bank.example"))                 # the certificate is for another name
print(try_connect(ssl.create_default_context(), "localhost"))  # system roots do not know our CA
```

```text
ok
Hostname mismatch, certificate is not valid for 'bank.example'.
unable to get local issuer certificate
```

The first passed: the client trusts our CA and the name `localhost` is in the certificate. The second failed because of a name mismatch, though the chain is correct. The third failed because of an unknown issuer: the default trust store does not contain the demo CA.

## Versions, SNI and ALPN

In `ClientHello` the client reports not only supported versions and cipher suites but also extensions:

- **SNI** (Server Name Indication) — the host name, so a server at one address picks the right certificate;
- **ALPN** (Application-Layer Protocol Negotiation) — a list of application protocols (`h2`, `http/1.1`) from which the server chooses one;
- versions: the client can cap the maximum, and then the connection goes over an older protocol.

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
sni = []
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.set_alpn_protocols(["http/1.1"])
server_ctx.sni_callback = lambda sock, name, ctx: sni.append(name)


def negotiate(max_version=None):
    client_ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
    client_ctx.set_alpn_protocols(["h2", "http/1.1"])
    if max_version:
        client_ctx.maximum_version = max_version
    port, t = serve_once(server_ctx, lambda conn: None)
    with socket.create_connection(("127.0.0.1", port)) as raw:
        with client_ctx.wrap_socket(raw, server_hostname="localhost") as tls:
            result = tls.version(), tls.selected_alpn_protocol()
    t.join()
    return result


print(negotiate())
print(negotiate(ssl.TLSVersion.TLSv1_2))
print(sni)
```

```text
('TLSv1.3', 'http/1.1')
('TLSv1.2', 'http/1.1')
['localhost', 'localhost']
```

The client offered `h2` and `http/1.1`, the server only speaks `http/1.1` and chose it. Capping the client at TLS 1.2 gave `TLSv1.2`. In both connections the server saw the name `localhost` from the SNI.

## What an observer sees

Encryption starts only after the key exchange, so the client's first message, `ClientHello`, travels in the clear. A server on a raw socket saw the TLS record header:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
seen = []

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()


def snoop():
    conn, _ = listener.accept()
    seen.append(conn.recv(4096))            # raw bytes of the first TLS record, no TLS on this side
    conn.close()


t = threading.Thread(target=snoop)
t.start()
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
try:
    with socket.create_connection(listener.getsockname()) as raw:
        ctx.wrap_socket(raw, server_hostname="localhost")
except (ssl.SSLError, OSError):
    print("handshake did not complete")           # the snooping side never answers
t.join()
record = seen[0]
print("record type", record[0], "version", hex(int.from_bytes(record[1:3], "big")), "handshake type", record[5])
print(b"localhost" in record)             # the server name travels in clear text (SNI)
```

```text
handshake did not complete
record type 22 version 0x301 handshake type 1
True
```

Record type `22` is a handshake, message type `1` is `ClientHello`; the record version `0x0301` remains historically for compatibility (the real version is carried in an extension). The server name from the SNI is readable in the clear — one reason for the ECH extension, which encrypts `ClientHello`. Application data (the HTTP content) is visible on the network only in encrypted form, while addresses, sizes and message timing remain visible.

## Mutual TLS (mTLS)

Usually only the server is authenticated. With mTLS the server also demands a certificate from the client, issued by a trusted CA. This is how services prove their identity to each other without passwords:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
subjects = []
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.verify_mode = ssl.CERT_REQUIRED                  # mutual TLS: the client must present a certificate
server_ctx.load_verify_locations(workdir / "ca.pem")


def who(conn):
    subjects.append(dict(x[0] for x in conn.getpeercert()["subject"])["commonName"])
    conn.sendall(b"welcome")


def connect(with_cert):
    ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
    if with_cert:
        ctx.load_cert_chain(workdir / "client.pem", workdir / "client.key")
    port, t = serve_once(server_ctx, who)
    try:
        with socket.create_connection(("127.0.0.1", port)) as raw:
            with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
                return tls.recv(10)
    except (ssl.SSLError, OSError):
        return "rejected"
    finally:
        t.join()


print(connect(with_cert=True))
print(connect(with_cert=False))
print(subjects)
```

```text
b'welcome'
rejected
['alice']
```

The first connection passed and the server learned from the certificate that the client is `alice`. The client without a certificate was rejected, and the handler on the server was not even called for it.

## Session resumption

A full handshake costs time and computation. A client that has already talked to the server can **resume the session** with a ticket: TLS 1.3 then spends less. In **0-RTT** mode the client sends data together with the first message, but such data can be replayed, so it should be allowed only for idempotent requests (see [HTTP](../05-http/basics.en.md)).

## Forcing HTTPS: HSTS

The `Strict-Transport-Security: max-age=…` header tells the browser to contact the site only over HTTPS, even if the user typed `http://`: this closes the window for tampering with the first unprotected request.

## Certificate lifecycle

Certificates expire: public ones are issued for a limited period, and it keeps shrinking. By decision of the CA/Browser Forum the maximum validity of public certificates is 200 days for those issued from 15 March 2026, then 100 days from 15 March 2027 and 47 days from 15 March 2029. That is why renewal is automated with the **ACME** protocol (this is how Let's Encrypt works): the service itself proves domain ownership, obtains a certificate and replaces it before expiry. Internal services use their own CA.

## Best practices

- Enable only TLS 1.2 and 1.3; disable SSL and TLS 1.0/1.1.
- Do not disable certificate and name verification — configure a trusted CA instead.
- Automate issuing and renewal, monitor the expiry.
- Keep private keys in protected storage, restrict access.
- Consider mTLS for service-to-service links.
- Enable HSTS on public sites after checking that everything works over HTTPS.

## Common mistakes

- ❌ The certificate is issued for `example.test` but clients use `www.example.test` → ✅ the list of names (`subjectAltName`) must cover all names in use.
- ❌ The server does not send the intermediate certificate → ✅ serve the full chain, except the root.
- ❌ Verification passes for the developer but not in a container → ✅ the image lacks the needed root certificates or the company CA.
- ❌ Clock drift: the certificate is "not yet valid" or "already expired" → ✅ synchronize time.

## Comparison with other tracks

- In [Kubernetes](../../../kubernetes/overview.en.md) TLS certificates are kept in secrets and issued automatically, and mTLS between pods is provided by service meshes.
- In [Linux](../../../linux/overview.en.md) root certificates live in the system store, and connections are conveniently checked with `openssl s_client`.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [HTTP](../05-http/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 6066: TLS Extensions (SNI)](https://www.rfc-editor.org/rfc/rfc6066)
- [RFC 7301: ALPN](https://www.rfc-editor.org/rfc/rfc7301)
- [RFC 6797: HTTP Strict Transport Security](https://www.rfc-editor.org/rfc/rfc6797)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
- [CA/Browser Forum: Ballot SC081v3](https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/)
