---
title: "Digital signatures: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Digital signatures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## RSA-PSS and ECDSA

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, ed25519, padding, rsa

message = b"payload"
pss = padding.PSS(mgf=padding.MGF1(hashes.SHA256()), salt_length=padding.PSS.DIGEST_LENGTH)

rsa_key = rsa.generate_private_key(public_exponent=65537, key_size=3072)
rsa_sig = rsa_key.sign(message, pss, hashes.SHA256())
rsa_key.public_key().verify(rsa_sig, message, pss, hashes.SHA256())

ec_key = ec.generate_private_key(ec.SECP256R1())
ec_sig = ec_key.sign(message, ec.ECDSA(hashes.SHA256()))
ec_key.public_key().verify(ec_sig, message, ec.ECDSA(hashes.SHA256()))

ed_sig = ed25519.Ed25519PrivateKey.generate().sign(message)
print(len(rsa_sig), 68 <= len(ec_sig) <= 72, len(ed_sig))
```

```text
384 True 64
```

The ECDSA signature here is DER-encoded, so its length varies slightly.

## Large files

A file can be hashed in chunks and the ready digest signed:

```python
import io
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, utils

def digest(stream):
    h = hashes.Hash(hashes.SHA256())
    while chunk := stream.read(65536):
        h.update(chunk)
    return h.finalize()

key = ec.generate_private_key(ec.SECP256R1())
algorithm = ec.ECDSA(utils.Prehashed(hashes.SHA256()))
signature = key.sign(digest(io.BytesIO(b"x" * 1_000_000)), algorithm)
key.public_key().verify(signature, b"x" * 1_000_000, ec.ECDSA(hashes.SHA256()))
print("verified")
```

```text
verified
```

## Signing a release

Instead of signing every file, a manifest with their hashes is signed:

```python
import hashlib
from cryptography.hazmat.primitives.asymmetric import ed25519

files = {"app.bin": b"binary", "readme.txt": b"docs"}
manifest = "".join(f"{hashlib.sha256(files[n]).hexdigest()}  {n}\n" for n in sorted(files)).encode()
key = ed25519.Ed25519PrivateKey.generate()
signature = key.sign(manifest)

key.public_key().verify(signature, manifest)
for line in manifest.decode().splitlines():
    expected, name = line.split("  ")
    print(name, hashlib.sha256(files[name]).hexdigest() == expected)
```

```text
app.bin True
readme.txt True
```

For CI/CD there is Sigstore (`cosign`): it signs images and artifacts, including without long-lived keys.

## Signed tokens

A signed JWT consists of three base64url parts: header, payload, signature.

```python
import base64
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

def b64(data):
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()

def unb64(text):
    return base64.urlsafe_b64decode(text + "=" * (-len(text) % 4))

def issue(key, claims):
    head = b64(json.dumps({"alg": "Ed25519"}).encode())
    body = b64(json.dumps(claims).encode())
    return f"{head}.{body}.{b64(key.sign(f'{head}.{body}'.encode()))}"

def verify(public_key, token, audience, now):
    head, body, signature = token.split(".")
    if json.loads(unb64(head))["alg"] != "Ed25519":
        raise ValueError("unexpected algorithm")
    public_key.verify(unb64(signature), f"{head}.{body}".encode())
    claims = json.loads(unb64(body))
    if claims["aud"] != audience or now >= claims["exp"]:
        raise ValueError("wrong audience or expired")
    return claims["sub"]

key = ed25519.Ed25519PrivateKey.generate()
token = issue(key, {"sub": "alice", "aud": "billing", "exp": 1000})
for audience, now in (("billing", 999), ("billing", 1000), ("admin", 999)):
    try:
        print(verify(key.public_key(), token, audience, now))
    except (ValueError, InvalidSignature) as error:
        print(error)
```

```text
alice
wrong audience or expired
wrong audience or expired
```

This is teaching code: in an application use a proven library. The checks are the same, though: expected algorithm, signature, audience, expiry.

## Best practices

- Keep the signing key in an HSM or KMS: then it never leaves the store.
- Add a key identifier and plan replacement in advance.
- Include the purpose in what is signed: document type, recipient, version.

## Common mistakes

- ❌ Trusting `alg` from the token → ✅ an allow-list of algorithms at the verifier.
- ❌ Reading claims before verifying the signature → ✅ signature first.
- ❌ One key for test and production → ✅ different ones.

## Comparison with other tracks

In [Git and CI/CD](../../../cicd/modules/14-pipeline-security/overview.en.md) commits and artifacts are signed; in [Kubernetes](../../../kubernetes/modules/17-security/overview.en.md) ServiceAccount tokens are signed JWTs.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [cryptography: RSA signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/#signing)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [Sigstore: Cosign signing](https://docs.sigstore.dev/cosign/signing/overview/)
