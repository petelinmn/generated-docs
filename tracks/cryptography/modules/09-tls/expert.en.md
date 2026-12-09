---
title: "TLS: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# TLS: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The TLS 1.3 specification is RFC 9846 (July 2026), which replaced RFC 8446. From the exchange secret a chain of HKDF calls derives separate handshake and application keys for each direction. Records are encrypted with an AEAD whose nonce comes from the sequence number.

**Session resumption** uses a key (PSK) from an earlier connection. **0-RTT** allows data in the very first message, but it has no forward secrecy and can be replayed by an attacker — it is acceptable only for idempotent requests.

**Downgrade protection:** a 1.3-capable server that negotiates an old version puts the `DOWNGRD` marker at the end of its random value, and a 1.3 client aborts.

## Reference

| Removed in TLS 1.3 | Why |
|---|---|
| RSA key transport | no forward secrecy |
| non-AEAD modes (CBC) | padding and MAC attacks |
| compression | leaks through size |
| renegotiation | complexity and attacks |

| `SSLContext` | Purpose |
|---|---|
| `load_cert_chain` | your certificate and key |
| `load_verify_locations` | trusted CAs |
| `verify_mode`, `check_hostname` | what to verify |
| `minimum_version`, `maximum_version` | version range |
| `set_ciphers` | suites for TLS 1.2 and below only |
| `set_alpn_protocols` | application protocols |
| `set_groups` (Python 3.15) | key exchange groups |

Since Python 3.13 the default context enables the strict verification flags `VERIFY_X509_STRICT` and `VERIFY_X509_PARTIAL_CHAIN`: home-made certificates without the required extensions are no longer accepted.

## Gotchas

### Post-quantum exchange is already on

With OpenSSL 3.5 or newer two modern peers pick the hybrid by default (`SSLSocket.group` appeared in Python 3.15):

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

client, _, _ = handshake(ssl.create_default_context(cadata=ca_pem), server_context)
print(client.group())
```

```text
X25519MLKEM768
```

Handshake messages became larger, and some old middleboxes break on that.

### The order of disabling verification

```python
import ssl

context = ssl.create_default_context()
try:
    context.verify_mode = ssl.CERT_NONE
except ValueError as error:
    print(error)
```

```text
Cannot set verify_mode to CERT_NONE when check_hostname is enabled.
```

The error protects against disabling by accident: you would first have to switch off the name check explicitly.

### A server context does not verify the client

```python
import ssl

server = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
print(server.verify_mode.name, server.check_hostname)
```

```text
CERT_NONE False
```

That is normal for an ordinary server, but mTLS requires switching on `CERT_REQUIRED` explicitly.

### `set_ciphers` does not control TLS 1.3

```python
import ssl

context = ssl.create_default_context()
context.set_ciphers("ECDHE+AESGCM")
names = [c["name"] for c in context.get_ciphers()]
print([n for n in names if n.startswith("TLS_")] != [])
```

```text
True
```

TLS 1.3 suites stay enabled.

## Trade-offs and alternatives

- **mTLS or tokens:** mTLS is bound to the connection and needs certificate issuance; a token is easier to pass through intermediaries.
- **0-RTT:** lower latency at the price of replay protection.
- **Traffic inspection:** a corporate proxy with its own root breaks end-to-end protection for the sake of control.
- **Alternatives:** QUIC uses the TLS 1.3 handshake inside itself; SSH and WireGuard are other protocols for other jobs.

## Interview questions

**1. What properties does TLS give?**

<details><summary>Answer</summary>

Authentication of the server (and optionally the client), confidentiality, integrity.

</details>

**2. How is the 1.3 handshake better than 1.2?**

<details><summary>Answer</summary>

One round trip instead of two, mandatory forward secrecy in the ordinary handshake, more is encrypted, weak options are removed.

</details>

**3. Can the provider see the site name with HTTPS?**

<details><summary>Answer</summary>

Yes: the IP address and usually the SNI and the DNS query. The path and content are not visible.

</details>

**4. What is dangerous about 0-RTT?**

<details><summary>Answer</summary>

Replay: an attacker can send the request again.

</details>

**5. Why must verification not be disabled "inside the network"?**

<details><summary>Answer</summary>

Then anyone who gets into the network can pose as the server.

</details>

**6. What is mTLS?**

<details><summary>Answer</summary>

Both sides present certificates.

</details>

**7. Does TLS protect data in the database?**

<details><summary>Answer</summary>

No, only in transit.

</details>

**8. What happens if the server key is stolen?**

<details><summary>Answer</summary>

The attacker can impersonate the server while the certificate is accepted; previously recorded sessions with ephemeral exchange stay unreadable.

</details>

**9. Why ALPN?**

<details><summary>Answer</summary>

To choose a protocol such as HTTP/2 without an extra round trip.

</details>

**10. Only some users see a browser error. Where do you start?**

<details><summary>Answer</summary>

Check that intermediates are served, that all servers behind the balancer are updated and that client clocks are right.

</details>

## Cheat sheet

| You need | Do |
|---|---|
| a client | `ssl.create_default_context()` |
| your own CA | `load_verify_locations` |
| mTLS | `CERT_REQUIRED` + `load_cert_chain` on the client |
| diagnostics | `openssl s_client -connect host:443 -servername host` |

## Related materials

- [Linux security](../../../linux/modules/16-security/overview.en.md)
- [Post-quantum cryptography](../12-post-quantum/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 9846: TLS 1.3](https://www.rfc-editor.org/rfc/rfc9846)
- [RFC 10024: Hybrid Key Agreement for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [OpenSSL 3.5: SSL_CTX_set1_groups](https://docs.openssl.org/3.5/man3/SSL_CTX_set1_curves/)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
