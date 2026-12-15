---
title: "Secrets management: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Secrets management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [infrastructure security fundamentals](../01-fundamentals/basics.en.md), [cryptography: key management](../../../cryptography/modules/10-key-management/overview.en.md) · **Time:** ~2 h

The code was verified by running (Python 3.14, `cryptography` 51); the output was copied from the run.

## Where secrets live

Bad: in code, in Git (even in history), in an image, in environment variables without control, in shared documents. Good: in a dedicated store from which the application gets the secret at start or on demand, presenting its identity ([service authentication](../../../identity/modules/10-service-authentication/overview.en.md)).

## Envelope encryption

Each record gets its own data key (DEK); the data is encrypted with it, and the DEK itself is encrypted with the master key. Changing the master key requires re-encrypting only the short DEKs, not all data.

```python
master = AESGCM.generate_key(128)

def seal(plain, ctx):
    dek = AESGCM.generate_key(128)
    n1, n2 = os.urandom(12), os.urandom(12)
    return dict(wrapped=n1 + AESGCM(master).encrypt(n1, dek, ctx),
                body=n2 + AESGCM(dek).encrypt(n2, plain, ctx))

def open_(env, ctx):
    w = env["wrapped"]
    dek = AESGCM(master).decrypt(w[:12], w[12:], ctx)
    b = env["body"]
    return AESGCM(dek).decrypt(b[:12], b[12:], ctx)

env = seal(b"db-password=s3cret", b"record:42")
print("opened:", open_(env, b"record:42"))
try:
    open_(env, b"record:43")
except InvalidTag:
    print("wrong context: InvalidTag")
env2 = seal(b"db-password=s3cret", b"record:42")
print("same plaintext, different ciphertext:", env["body"] != env2["body"])
```

```text
opened: b'db-password=s3cret'
wrong context: InvalidTag
same plaintext, different ciphertext: True
```

The context (`record:42`) is part of the authenticated data: with a different context decryption fails with `InvalidTag`. The same text encrypts to a different ciphertext each time (a random nonce).

## Protecting the master key: splitting into shares

The master key must not be kept in one place. Shamir's scheme splits a secret into n shares; any k are needed to recover it, and fewer than k give nothing.

```python
P = 2**127 - 1  # Mersenne prime

def split(secret, k, n):
    coef = [secret] + [secrets.randbelow(P) for _ in range(k - 1)]
    return [(x, sum(c * pow(x, i, P) for i, c in enumerate(coef)) % P) for x in range(1, n + 1)]

def combine(shares):
    total = 0
    for j, (xj, yj) in enumerate(shares):
        num = den = 1
        for m, (xm, _) in enumerate(shares):
            if m != j:
                num = num * -xm % P
                den = den * (xj - xm) % P
        total = (total + yj * num * pow(den, -1, P)) % P
    return total

key = secrets.randbelow(P)
sh = split(key, 3, 5)
print("3 shares recover:", combine(sh[:3]) == key, "| other 3:", combine([sh[0], sh[2], sh[4]]) == key)
print("2 shares recover:", combine(sh[:2]) == key)
```

```text
3 shares recover: True | other 3: True
2 shares recover: False
```

Any 3 of 5 shares recover the key, 2 do not. This is how a Vault store is unsealed: the shares are held by different people.

## Dynamic secrets and lifetime

The store creates credentials on request (for example a database user) with a limited lifetime. A model with a "clock" without real time:

```python
class Lease:
    def __init__(self, now, ttl): self.exp = now + ttl
    def valid(self, now): return now < self.exp

def issue(now, ttl=300):
    return {"user": "app-" + secrets.token_hex(3), "lease": Lease(now, ttl)}

c = issue(0)
print("t=299 valid:", c["lease"].valid(299), "| t=300 valid:", c["lease"].valid(300))
print("two credentials differ:", issue(0)["user"] != issue(0)["user"])
```

```text
t=299 valid: True | t=300 valid: False
two credentials differ: True
```

The lifetime expired at mark 300; each request gets its own user, so a leak is visible by name in the database log.

## Secret scanning

Scanners look for secret patterns in code and history. A model of a simple scanner:

```python
PATTERNS = {"aws-key-id": r"AKIA[0-9A-Z]{16}", "private-key": r"-----BEGIN [A-Z ]*PRIVATE KEY-----", "generic-password": r"(?i)password\s*=\s*\S+"}
sample = "aws = AKIAIOSFODNN7EXAMPLE\npassword = hunter2\n-----BEGIN PRIVATE KEY-----\nnothing here\n"
for name, rx in PATTERNS.items():
    print(name, len(re.findall(rx, sample)))
```

```text
aws-key-id 1
private-key 1
generic-password 1
```

Real scanners use hundreds of patterns and entropy checks, but the principle is the same. Scan before merging (pre-commit, CI) and the whole history.

> ⚠️ Verify: HashiCorp Vault commands and configuration (`vault operator init`, `vault kv`, secrets engines, policies) and cloud secret stores were not run: the test environment has no Vault or cloud. Vault is described by concepts; check exact commands and parameters against the Vault documentation.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Vault: Seal/Unseal concepts](https://developer.hashicorp.com/vault/docs/concepts/seal)
- [Vault: Secrets engines](https://developer.hashicorp.com/vault/docs/secrets)
- [Shamir's secret sharing (Shamir, 1979)](https://dl.acm.org/doi/10.1145/359168.359176)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [cryptography: AESGCM](https://cryptography.io/en/latest/hazmat/primitives/aead/)
