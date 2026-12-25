---
title: "Attacks and common mistakes: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Attacks and common mistakes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

The previous modules showed how to use primitives correctly. Here typical mistakes are studied: code with AES-256 can pass tests and still give away plaintext. By the end of the module the reader can:

- recognise nonce reuse, the ECB mode and encryption without authentication;
- tell a cryptographically strong generator from an ordinary one;
- compare secrets in constant time;
- choose ready high-level solutions instead of home-made ones.

## The model: a chain breaks at the weakest link

Cryptography rarely breaks in the algorithm and often in its use. An attacker does not need to break AES if the key is predictable, the nonce repeats, the mode reveals structure or the comparison of a secret hints at the answer. The analogy is a chain: strength is set by the weakest link. The main classes of mistakes: **nonce reuse** (the key stream is the same, XOR of two ciphertexts equals XOR of the plaintexts); the **ECB mode** (equal blocks give equal ciphertext blocks); **encryption without authentication** (a ciphertext can be changed so that the plaintext changes); **weak randomness** (`random` instead of `secrets`, tokens from the time); **timing leaks** (comparison with early exit); **home-made schemes** (XOR with a password).

```mermaid
flowchart TD
  A["cryptosystem"] --> B["algorithm<br/>(AES, SHA-256 — strong)"]
  A --> C["usage"]
  C --> D["nonce, mode"]
  C --> E["randomness"]
  C --> F["comparison and timing"]
  C --> G["key storage"]
```

## Why it matters

Code using AES-256 can look right, pass tests and still give away the plaintext.

## Nonce reuse

In CTR and GCM the ciphertext is the plaintext XOR a keystream. The same key and nonce give the same stream.

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)

def encrypt(data):
    encryptor = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor()
    return encryptor.update(data)

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

c1 = encrypt(b"attack at dawn!!")
c2 = encrypt(b"retreat at noon!")
# knowing one plaintext reveals the other without the key
print(xor(xor(c1, c2), b"attack at dawn!!"))
```

```text
b'retreat at noon!'
```

## ECB reveals structure

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(bytes(32)), modes.ECB()).encryptor()
data = b"SALARY=100000 $$" * 3 + b"SALARY=999999 $$"
out = encryptor.update(data)
blocks = [out[i:i + 16] for i in range(0, len(out), 16)]
print(len(blocks), len(set(blocks)))
```

```text
4 2
```

Equal plaintext blocks give equal ciphertext blocks.

## Tampering without the key

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)
ct = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor().update(b"pay=0100")
forged = bytearray(ct)
forged[4] ^= ord("0") ^ ord("9")          # no key needed
print(Cipher(algorithms.AES(key), modes.CTR(nonce)).decryptor().update(bytes(forged)))
```

```text
b'pay=9100'
```

[AEAD](../03-symmetric-encryption/overview.en.md) would reject such a ciphertext.

## Weak randomness

The `random` module is predictable from its seed and outputs; for secrets use `secrets` and `os.urandom`.

```python
import random
import secrets

def weak_token(seed):
    return random.Random(seed).randbytes(8).hex()

print(weak_token(1700000000) == weak_token(1700000000))     # the "time of login" is guessable
print(len(secrets.token_hex(16)))
```

```text
True
32
```

## Beginner mistakes

- ❌ A constant IV "for simplicity" → ✅ a new nonce per message.
- ❌ `random` for tokens and keys → ✅ `secrets`.
- ❌ A home-made "cipher" of XOR with a password → ✅ an AEAD from a library.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`hashlib`, `hmac`, `secrets`). Run: `python app.py`. Instead of measuring time the example counts compared characters: so the output is repeatable.

## A scenario: two weak points of a password reset service

A password reset service issues a token and compares it with the stored one when the link is followed. The token of version 1 is computed as SHA-256 of the user name and the time. The attacker knows the name and that the request was sent within an hour. Separately it is shown how a string comparison with early exit allows guessing a secret character by character.

`app.py`:

```python
import hashlib
import hmac
import secrets

# 1. Password-reset token derived from guessable inputs
def weak_token(user, issued_at):
    return hashlib.sha256(f"{user}:{issued_at}".encode()).hexdigest()[:16]

issued_at = 1_700_000_123          # the server's clock, unknown to the attacker
victim_token = weak_token("ann", issued_at)

# attacker knows the user and that the request was sent within one hour
tries = 0
for guess in range(1_700_000_000 - 1800, 1_700_000_000 + 1800 + 1):
    tries += 1
    if weak_token("ann", guess) == victim_token:
        break
print("weak token found after", tries, "tries of", 3601)

# fixed: a random token, only its hash is stored
token = secrets.token_urlsafe(32)
stored = hashlib.sha256(token.encode()).hexdigest()
print("random token length:", len(token), "chars, 256 bits of randomness")
print("verify ok:", hmac.compare_digest(hashlib.sha256(token.encode()).hexdigest(), stored))

# 2. Early-exit comparison leaks how many leading characters are right
SECRET = secrets.token_hex(4)      # 8 hex chars, 16**8 = 4.3 billion values

def naive_equal(a, b):
    """Returns (result, number of characters compared)."""
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

attempts = 0
known = ""
for position in range(8):
    best = None
    for c in "0123456789abcdef":
        attempts += 1
        guess = known + c + "0" * (7 - position)
        ok, steps = naive_equal(SECRET, guess)
        if ok or steps > position + 1:
            best = c
            break
    known += best if best else "f"   # the last candidate needs no check
print("recovered:", known == SECRET, "within 128 attempts:", attempts <= 128)
print("brute force would need up to", 16**8, "attempts")
```

```text
weak token found after 1924 tries of 3601
random token length: 43 chars, 256 bits of randomness
verify ok: True
recovered: True within 128 attempts: True
brute force would need up to 4294967296 attempts
```

### Walkthrough

- The token looks random (16 hexadecimal characters) but depends only on the name and the second of issue. Searching the one-hour window took 1924 tries out of 3601: the “length” of a token does not matter if the inputs can be guessed. The size of the search space is determined by the uncertainty of the inputs, not of the hash output.
- The fixed version is `secrets.token_urlsafe(32)`: 43 characters, 256 bits of randomness from the operating system generator. The database stores a hash of the token, so a database leak gives no ready links; a fast SHA-256 is acceptable here because the token is long and random, unlike a password ([module 04](../04-password-storage/basics.en.md)).
- A comparison with early exit reports how many leading characters are correct: the number of compared characters (`steps`) is larger when the next character is guessed. A secret of 8 hexadecimal characters is recovered in at most 128 attempts instead of 4,294,967,296 for brute force. In real systems the “number of steps” is replaced by the response time, so secrets are compared with `hmac.compare_digest` ([module 02](../02-hashes-and-mac/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| reset tokens, sessions, API keys | `secrets.token_urlsafe`, `os.urandom` | `random`, time, a counter |
| comparing a secret and a token | `hmac.compare_digest` | `==` |
| encrypting data | AEAD ([module 03](../03-symmetric-encryption/basics.en.md)) | ECB, CTR without a MAC |
| repeated messages under one key | a random nonce for each | a constant nonce |
| storing passwords | slow KDFs ([module 04](../04-password-storage/basics.en.md)) | a fast hash |
| checking code for weak points | [application security](../../../application-security/overview.en.md) | manual review without a list |

Comparison with analogues: Mistakes of use fall into three groups: mistakes of choice (outdated primitives, ECB), mistakes of parameters (nonce reuse, low entropy) and mistakes of environment (timing leaks, keys in code, [key management](../10-key-management/basics.en.md)). The universal rule of defence is to take high-level APIs (Fernet, AEAD), ready protocols ([TLS](../09-tls/overview.en.md)) and proven libraries instead of assembling primitives oneself. More on application vulnerabilities is in the [application security](../../../application-security/overview.en.md) track.

## Try it yourself

1. Widen the search window of the weak token to a day (±86,400 s). How many tries in the worst case?
2. Replace `naive_equal` with a function that returns only `hmac.compare_digest(a.encode(), b.encode())` (without the number of steps). How many attempts does the attacker need?
3. Take the `weak_token` of 64 characters (the whole hash). Does it become safer?

<details>
<summary>Answers</summary>

1. 172,801 tries (2 · 86,400 + 1): hash computation is instant, and a day is searched in a fraction of a second. A time window does not protect.
2. Only a “yes/no” answer, that is up to `16**8` = 4,294,967,296 attempts: the information about the prefix disappears, plain brute force remains.
3. No: the search space is set by the inputs (name and time), not by the output length. A full SHA-256 is still computed in one try for each time value.

</details>

## Summary

- Cryptography breaks more often in usage than in the algorithm.
- A nonce is not repeated, ECB is not used, encryption without authentication is not used.
- Secrets and tokens are taken from `secrets` and `os.urandom`, not from `random` and the time.
- Secrets are compared in constant time.
- Ready high-level solutions are preferred to home-made schemes.

**Next:** what happens to these schemes when quantum computers appear is in [module 12](../12-post-quantum/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)

## Sources

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
