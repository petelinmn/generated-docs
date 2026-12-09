---
title: "Hash functions and MAC: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Hash functions and MAC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**SHA-2** uses the Merkle-Damgård construction: the message is padded, cut into blocks, and each block is mixed into the internal state. The SHA-256 output is the whole state after the last block.

Hence the **length extension attack**: knowing `SHA256(secret + message)` and the length of the secret, you can compute the hash for `message + padding + extra` without knowing the secret. HMAC is protected from it by double hashing with different values derived from the key: `H((K ⊕ opad) ‖ H((K ⊕ ipad) ‖ m))`.

**SHA-3** uses a sponge (Keccak): part of the state is never output, so extension is impossible.

HMAC can be assembled by hand with the same result:

```python
import hashlib
import hmac

key, message = b"key", b"message"
block = key.ljust(64, b"\x00")
inner = hashlib.sha256(bytes(b ^ 0x36 for b in block) + message).digest()
outer = hashlib.sha256(bytes(b ^ 0x5C for b in block) + inner).digest()
print(outer == hmac.digest(key, message, "sha256"))
```

```text
True
```

## Reference

| Algorithm | Output, bits | Status |
|---|---|---|
| MD5 | 128 | collisions are instant, not for protection |
| SHA-1 | 160 | practical collisions since 2017, do not use |
| SHA-256, SHA-512 | 256, 512 | standard; extension is possible |
| SHA-384, SHA-512/256 | 384, 256 | truncated state protects from extension |
| SHA3-256, SHA3-512 | 256, 512 | a different construction, no extension |
| SHAKE128, SHAKE256 | any | extendable-output functions |
| BLAKE2b, BLAKE2s | up to 512, up to 256 | fast, have a keyed mode |

```python
import hashlib

print(sorted(a for a in hashlib.algorithms_guaranteed if a.startswith(("blake", "shake"))))
print(len(hashlib.shake_256(b"x").digest(10)))
print(len(hashlib.blake2b(b"x", key=b"secret", digest_size=16).digest()))
```

```text
['blake2b', 'blake2s', 'shake_128', 'shake_256']
10
16
```

| `hmac` tool | Purpose |
|---|---|
| `hmac.new(key, msg, digestmod)` | an object with `update`; `digestmod` is required |
| `hmac.digest(key, msg, digest)` | a fast one-shot call |
| `hmac.compare_digest(a, b)` | comparison whose time does not depend on where the difference is |

## Gotchas

### `update` concatenates the parts

```python
import hashlib

a = hashlib.sha256()
a.update(b"ab")
a.update(b"c")
b = hashlib.sha256()
b.update(b"a")
b.update(b"bc")
print(a.digest() == b.digest())
```

```text
True
```

Call boundaries are not part of the hash.

### Strings must be encoded, and the encoding matters

```python
import hashlib

try:
    hashlib.sha256("text")
except TypeError:
    print("TypeError")
print(hashlib.sha256("é".encode("utf-8")).digest() == hashlib.sha256("é".encode("latin-1")).digest())
```

```text
TypeError
False
```

### Strings that look the same

```python
import hashlib
import unicodedata

a, b = "é", "é"
print(hashlib.sha256(a.encode()).digest() == hashlib.sha256(b.encode()).digest())
print(unicodedata.normalize("NFC", a) == unicodedata.normalize("NFC", b))
```

```text
False
True
```

### `compare_digest` and non-ASCII strings

```python
import hmac

try:
    hmac.compare_digest("é", "é")
except TypeError:
    print("TypeError")
```

```text
TypeError
```

Only ASCII strings are allowed; compare bytes.

## Trade-offs and alternatives

- **HMAC or signature:** HMAC is faster, but the verifier can also forge; a signature separates these rights.
- **HMAC or AEAD:** if the message must also be hidden, use AEAD rather than assembling "cipher + MAC".
- **SHA-256 or BLAKE2:** the first is more standard, the second faster on devices without hardware SHA support.

## Interview questions

**1. How does a collision differ from a second preimage?**

<details><summary>Answer</summary>

In a collision the attacker chooses both strings, in a second preimage one is given.

</details>

**2. How many bits of collision resistance does SHA-256 have?**

<details><summary>Answer</summary>

About 128.

</details>

**3. Why is `SHA256(key + message)` a bad MAC?**

<details><summary>Answer</summary>

It is subject to length extension.

</details>

**4. Why compare in constant time?**

<details><summary>Answer</summary>

An ordinary comparison stops at the first difference, and the tag can be guessed byte by byte from the timing.

</details>

**5. Does HMAC hide the content?**

<details><summary>Answer</summary>

No.

</details>

**6. Can SHA-256 be decrypted?**

<details><summary>Answer</summary>

No, it is not encryption. But values from a small set are found by brute force.

</details>

**7. Why is SHA-256 unfit for passwords?**

<details><summary>Answer</summary>

Too fast: billions of guesses per second.

</details>

**8. Why does a webhook need an event identifier?**

<details><summary>Answer</summary>

To discard a replay inside the allowed time window.

</details>

**9. What does a Merkle tree give?**

<details><summary>Answer</summary>

Checking one block with a logarithmic number of fingerprints.

</details>

**10. Why does a MAC give no non-repudiation?**

<details><summary>Answer</summary>

Both sides have the key, and either could have created the message.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| a fingerprint | `hashlib.sha256` |
| a file | `hashlib.file_digest` |
| a shared-key signature | `hmac.digest` |
| verification | `hmac.compare_digest` |

## Related materials

- [Hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)
- [Pipeline security: artifact signing](../../../cicd/modules/14-pipeline-security/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [NIST: Hash Functions](https://csrc.nist.gov/projects/hash-functions)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104)
