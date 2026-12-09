---
title: "Symmetric encryption: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Symmetric encryption: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**AES** is a substitution-permutation network: 10, 12 or 14 rounds for a 128, 192 or 256-bit key. Modern processors execute the rounds with hardware instructions.

**GCM** encrypts in counter mode (`block i = AES(key, nonce ‖ i)` XOR plaintext) and computes the tag with multiplications in the field `GF(2¹²⁸)` (GHASH). So the ciphertext length equals the message length, and nonce reuse reveals both the keystream and material for forging a tag.

### Limits (NIST SP 800-38D)

| Limit | Value |
|---|---|
| recommended nonce length | 96 bits |
| size of one message | at most `2³⁹ − 256` bits (about 64 GiB) |
| messages per key with random nonces | at most `2³²` |

## Reference

| Class | Key, bytes | Nonce, bytes | Feature |
|---|---|---|---|
| `AESGCM` | 16, 24, 32 | 12 recommended | the standard choice |
| `ChaCha20Poly1305` | 32 | 12 | fast without AES instructions |
| `AESGCMSIV` | 16, 24, 32 | 12 | nonce reuse reveals only equality of messages |
| `AESSIV` | 32, 48, 64 | none required | deterministic mode |
| `AESCCM` | 16, 24, 32 | 7–13 | embedded protocols |
| `Fernet` | 32 (base64) | inside the token | AES-128-CBC + HMAC-SHA256, timestamp |

| `Fernet` method | Purpose |
|---|---|
| `encrypt`, `decrypt(token, ttl=None)` | `ttl` rejects old tokens |
| `extract_timestamp(token)` | creation time |
| `MultiFernet([new, old])` | encrypts with the first key, decrypts with any |
| `MultiFernet.rotate(token)` | re-encrypt with the first key |

```python
from cryptography.fernet import Fernet, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt(b"data")
ring = MultiFernet([new, old])
rotated = ring.rotate(token)
print(ring.decrypt(token), new.decrypt(rotated))
```

```text
b'data' b'data'
```

## Gotchas

### Length is not hidden

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(128))
for answer in (b"yes", b"no"):
    print(len(box.encrypt(os.urandom(12), answer, None)))
```

```text
19
18
```

The length shows the answer; if needed, pad messages to a fixed size.

### A deterministic token reveals repeats, a random nonce does not

```python
from cryptography.fernet import Fernet
from cryptography.hazmat.primitives.ciphers.aead import AESSIV

f = Fernet(Fernet.generate_key())
print(f.encrypt(b"x") == f.encrypt(b"x"))
siv = AESSIV(AESSIV.generate_key(256))
print(siv.encrypt(b"x", None) == siv.encrypt(b"x", None))
```

```text
False
True
```

### A Fernet token does not hide its creation time

```python
from cryptography.fernet import Fernet

f = Fernet(Fernet.generate_key())
token = f.encrypt_at_time(b"x", current_time=1_700_000_000)
print(f.extract_timestamp(token))
```

```text
1700000000
```

The timestamp is written in the token in the clear; `extract_timestamp` also verifies the signature with the same key.

### Wrong key size

```python
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

try:
    AESGCM(b"my password")
except ValueError:
    print("ValueError")
```

```text
ValueError
```

A password of a suitable length would pass without an error while remaining a weak key.

## Trade-offs and alternatives

- **AES-GCM or ChaCha20-Poly1305:** the first is faster with hardware support, the second without it and is easier to implement without timing leaks.
- **GCM-SIV:** more tolerant of nonce reuse at the price of two passes over the data.
- **Envelope encryption:** data is encrypted with a random data key, and that key with a key from a KMS.
- **Streaming data:** large files are split into chunks with their own nonces and numbers so that parts cannot be reordered or cut off.

## Interview questions

**1. Must a nonce be secret?**

<details><summary>Answer</summary>

No, but it must not repeat with the same key.

</details>

**2. What happens when a nonce is reused in GCM?**

<details><summary>Answer</summary>

The XOR of the messages is revealed and tag forgery becomes possible.

</details>

**3. What is wrong with ECB?**

<details><summary>Answer</summary>

Equal blocks give equal ciphertext.

</details>

**4. What is AEAD?**

<details><summary>Answer</summary>

Encryption with authentication and associated data.

</details>

**5. What is AAD for?**

<details><summary>Answer</summary>

To bind a ciphertext to its context without encrypting that context.

</details>

**6. How many random nonces are safe to use with one GCM key?**

<details><summary>Answer</summary>

At most `2³²` messages.

</details>

**7. Does encryption hide the message length?**

<details><summary>Answer</summary>

No.

</details>

**8. What is `Fernet` made of?**

<details><summary>Answer</summary>

AES-128 in CBC mode and HMAC-SHA256, with a timestamp in the token.

</details>

**9. How do you change a key without re-encrypting everything at once?**

<details><summary>Answer</summary>

Store the key identifier in the record: encrypt new records with the new key, read old ones with the old key and re-encrypt gradually.

</details>

**10. Can you search an encrypted field?**

<details><summary>Answer</summary>

Not with randomized encryption. Deterministic encryption allows equality search but reveals repeats; another option is a separate HMAC index.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| the default | `AESGCM`, 256 bits, `os.urandom(12)` |
| the fewest decisions | `Fernet` |
| risk of nonce reuse | `AESGCMSIV` |
| key changes | a key identifier or `MultiFernet` |

## Related materials

- [SQL Server security](../../../mssql/modules/13-security/overview.en.md)
- [Kafka security](../../../kafka/modules/11-security/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
- [RFC 8439: ChaCha20 and Poly1305](https://www.rfc-editor.org/rfc/rfc8439)
- [RFC 8452: AES-GCM-SIV](https://www.rfc-editor.org/rfc/rfc8452)
