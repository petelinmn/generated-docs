---
title: "Attacks and common mistakes: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Attacks and common mistakes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Padding oracle

A server decrypts CBC and answers differently to bad padding and to everything else. That is enough to recover the plaintext without the key: the attacker tries "previous blocks" until the padding becomes valid.

```python
import os
from cryptography.hazmat.primitives import padding
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

KEY = os.urandom(32)

def encrypt(data):
    iv, padder = os.urandom(16), padding.PKCS7(128).padder()
    encryptor = Cipher(algorithms.AES(KEY), modes.CBC(iv)).encryptor()
    return iv, encryptor.update(padder.update(data) + padder.finalize()) + encryptor.finalize()

def padding_is_valid(iv, block):              # all the attacker can ask the "server"
    decryptor = Cipher(algorithms.AES(KEY), modes.CBC(iv)).decryptor()
    plain = decryptor.update(block) + decryptor.finalize()
    unpadder = padding.PKCS7(128).unpadder()
    try:
        unpadder.update(plain) + unpadder.finalize()
        return True
    except ValueError:
        return False

def recover(previous, block):
    middle = bytearray(16)
    for position in range(15, -1, -1):
        pad = 16 - position
        for guess in range(256):
            fake = bytearray(16)
            fake[position] = guess
            for i in range(position + 1, 16):
                fake[i] = middle[i] ^ pad
            if not padding_is_valid(bytes(fake), block):
                continue
            if position == 15:                # rule out an accidental longer padding
                fake[14] ^= 1
                if not padding_is_valid(bytes(fake), block):
                    continue
            middle[position] = guess ^ pad
            break
    return bytes(m ^ p for m, p in zip(middle, previous))

iv, body = encrypt(b"PIN=4821")
print(recover(iv, body[:16]))
```

```text
b'PIN=4821\x08\x08\x08\x08\x08\x08\x08\x08'
```

The cure is AEAD. If CBC is unavoidable, verify a MAC over the ciphertext first and answer every error identically.

## Timing leaks

A comparison that stops at the first mismatch does more steps the longer the correct prefix is.

```python
def naive_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

secret = b"4f9a1c"
for guess in (b"000000", b"4f0000", b"4f9a10"):
    print(guess, naive_equal(secret, guess)[1])
```

```text
b'000000' 1
b'4f0000' 3
b'4f9a10' 6
```

Use [`hmac.compare_digest`](../02-hashes-and-mac/overview.en.md).

## Leaks through compression

If a secret and attacker data are compressed together, a match makes the output smaller. This is how CRIME and BREACH worked.

```python
import zlib

SECRET = b"Cookie: session=7Hq2xLp9Vn4T"

def observed_length(reflected):
    return len(zlib.compress(SECRET + b" | query=" + reflected))

right = observed_length(b"session=7Hq2xLp9Vn4T")
wrong = observed_length(b"session=aaaaaaaaaaaa")
print(right < wrong)
```

```text
True
```

## Downgrade

A middleman interferes with negotiation so that the parties pick a weak option. The defense is to sign the whole negotiation and switch old options off; [TLS](../09-tls/overview.en.md) 1.3 has this built in.

## Length extension and replay

`SHA256(secret + message)` lets data be appended without knowing the secret — [HMAC](../02-hashes-and-mac/overview.en.md) is needed. And a genuine message can be sent again if there is no number or expiry.

## Best practices

- High-level constructions instead of assembling primitives.
- One and the same error for any decryption failure.
- Do not compress secrets together with other people's data.
- Test with known vectors and negative cases: tampering must be rejected.

## Common mistakes

- ❌ A detailed "invalid padding" in an API response → ✅ a generic refusal, details in a log without secrets.
- ❌ "The attack needs thousands of requests, it does not matter" → ✅ automation does it in seconds.
- ❌ Keeping an old protocol for everyone because of one client → ✅ isolate the exception.

## Comparison with other tracks

The same principles apply on the web: distinguishable responses reveal which users exist.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [OWASP WSTG: Testing for Padding Oracle](https://owasp.org/www-project-web-security-testing-guide/stable/4-Web_Application_Security_Testing/09-Testing_for_Weak_Cryptography/02-Testing_for_Padding_Oracle)
- [Python: hmac.compare_digest](https://docs.python.org/3/library/hmac.html#hmac.compare_digest)
- [RFC 7457: Summarizing Known Attacks on TLS](https://www.rfc-editor.org/rfc/rfc7457)
- [RFC 7507: TLS Fallback SCSV](https://www.rfc-editor.org/rfc/rfc7507)
