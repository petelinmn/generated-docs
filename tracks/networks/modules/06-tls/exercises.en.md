---
title: "Exercises: TLS and certificates"
lang: en
track: networks
kind: module
doc: exercises
slug: 06-tls
part: 4
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: TLS and certificates

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 A Diffie–Hellman exchange

**Task:** write `dh_shared(p, g, a, b)` that returns both sides' public values and the secret computed by each side. Check it with `p=467`, `g=2`, `a=127`, `b=213`, then derive a key from the secret through SHA-256 and verify an HMAC: a forged message must be detected.

**Expected result:**

```text
132 29 True
True False
```

<details><summary>Hint</summary>

A public value is `pow(g, secret, p)`. A side's secret is `pow(other_public, own_secret, p)`. Use `hmac.compare_digest` to compare MACs.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import hmac


def dh_shared(p, g, a, b):
    """Return (A, B, secret_from_a_side, secret_from_b_side) for a toy Diffie-Hellman exchange."""
    A, B = pow(g, a, p), pow(g, b, p)
    return A, B, pow(B, a, p), pow(A, b, p)


A, B, s1, s2 = dh_shared(467, 2, 127, 213)
print(A, B, s1 == s2)

key = hashlib.sha256(str(s1).encode()).digest()
tag = hmac.new(key, b"pay 10", "sha256").digest()
print(hmac.compare_digest(tag, hmac.new(key, b"pay 10", "sha256").digest()),
      hmac.compare_digest(tag, hmac.new(key, b"pay 99", "sha256").digest()))
```

```text
132 29 True
True False
```

The signature of `pay 10` verifies, while the altered message `pay 99` does not.

</details>

## 2. 🟡 Matching a name against a certificate

**Task:** write `host_matches(names, host)`: a name matches if it is exactly equal (case-insensitive) or falls under the pattern `*.example.test`. The pattern replaces exactly one leftmost label: `www.example.test` matches, `a.b.example.test` and `example.test` itself do not (the latter must be listed separately).

**Expected result:**

```text
example.test True
www.example.test True
a.b.example.test False
EXAMPLE.test True
example.test.evil False
```

<details><summary>Hint</summary>

For the pattern, split off the host's first label (`partition(".")`) and compare the remainder with the part of the pattern after `*.`.

</details>

<details><summary>Solution</summary>

```python
def host_matches(names, host):
    """Certificate name matching: exact names or a wildcard that replaces exactly one leftmost label."""
    host = host.lower()
    for name in (n.lower() for n in names):
        if name == host:
            return True
        if name.startswith("*."):
            head, _, tail = host.partition(".")
            if head and tail == name[2:]:
                return True
    return False


names = ["example.test", "*.example.test"]
for host in ("example.test", "www.example.test", "a.b.example.test", "EXAMPLE.test", "example.test.evil"):
    print(host, host_matches(names, host))
```

```text
example.test True
www.example.test True
a.b.example.test False
EXAMPLE.test True
example.test.evil False
```

The strict "one label" rule prevents a certificate for `*.example.test` from matching any nested subdomain.

</details>

## 3. 🔴 Verifying a chain of trust

**Task:** implement `verify_chain(chain, roots, now)`. The chain goes from the leaf to the issuer; each certificate must be valid at the moment `now`, signed by the next one (the issuer's name matches and it is a CA), and the last one must be issued by a root from the trusted set. Return `"ok"` or the reason for rejection.

**Expected result:**

```text
ok
expired or not yet valid: example.test
untrusted root: Inter CA
untrusted root: Evil CA
```

<details><summary>Hint</summary>

Walk the chain in a loop: check the validity, then that `cert.issuer` equals the next one's `subject` and that one is marked as a CA. After the loop check the last certificate's issuer against the dictionary of roots.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass


@dataclass
class Cert:
    subject: str
    issuer: str
    not_before: int
    not_after: int
    is_ca: bool = False


def verify_chain(chain, roots, now):
    """chain[0] is the leaf; every certificate must be valid at `now` and issued by the next one."""
    for i, cert in enumerate(chain):
        if not cert.not_before <= now <= cert.not_after:
            return f"expired or not yet valid: {cert.subject}"
        if i + 1 < len(chain):
            issuer = chain[i + 1]
            if cert.issuer != issuer.subject or not issuer.is_ca:
                return f"bad issuer for {cert.subject}"
    top = chain[-1]
    if top.issuer in roots and roots[top.issuer].is_ca:
        return "ok"
    return f"untrusted root: {top.issuer}"


roots = {"Root CA": Cert("Root CA", "Root CA", 0, 1000, is_ca=True)}
inter = Cert("Inter CA", "Root CA", 0, 500, is_ca=True)
leaf = Cert("example.test", "Inter CA", 100, 200)
print(verify_chain([leaf, inter], roots, 150))
print(verify_chain([leaf, inter], roots, 300))
print(verify_chain([leaf], roots, 150))
print(verify_chain([Cert("x", "Evil CA", 0, 10)], roots, 5))
```

```text
ok
expired or not yet valid: example.test
untrusted root: Inter CA
untrusted root: Evil CA
```

In the second case the time is outside the leaf's validity; in the third the intermediate certificate was not sent, and the leaf's issuer (`Inter CA`) is not among the trusted roots, so the chain cannot be built.

</details>
