---
title: "Quiz: hash functions and MAC"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Quiz: hash functions and MAC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the length of SHA-256 output in bytes?

- A) 16
- B) 20
- C) 32
- D) 256

<details><summary>Answer</summary>

**C.** 256 bits are 32 bytes. SHA-1 has 20 bytes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
import hashlib

h = hashlib.sha256()
h.update(b"a")
h.update(b"b")
print(h.digest() == hashlib.sha256(b"ab").digest())
```

<details><summary>Answer</summary>

```text
True
```

`update` is equivalent to concatenation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does HMAC give compared with a plain hash?

- A) hides the message
- B) lets you check that the author knows the secret key
- C) makes the hash shorter
- D) lets you recover the data

<details><summary>Answer</summary>

**B.** Without the key the correct tag cannot be computed.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug

```python
import hashlib

def verify(data, expected_hex):
    return hashlib.md5(data).hexdigest() == expected_hex

print(verify(b"x", ""))
```

<details><summary>Answer</summary>

MD5 is broken for collisions. Use `hashlib.sha256`; and if authenticity is checked, HMAC and `compare_digest`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 About how many attempts are needed for a collision of a 64-bit hash?

- A) `2⁶⁴`
- B) `2³²`
- C) `64`
- D) `2⁶³`

<details><summary>Answer</summary>

**B.** The birthday paradox: `2^(n/2)`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all measures against replaying a signed request

- [ ] A) a timestamp inside the signature
- [ ] B) storing processed identifiers
- [ ] C) a longer key
- [ ] D) switching to SHA-512

<details><summary>Answer</summary>

**A, B.** A replay uses a genuine signature, so the strength of the algorithm does not help.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why must you not sign simply concatenated fields?

<details><summary>Answer</summary>

Different sets of fields give one byte string, and the signature fits both. Use an unambiguous encoding with separators or lengths.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does a Merkle tree use different prefixes for leaves and nodes?

<details><summary>Answer</summary>

So that an internal node cannot be passed off as a data block with the same root.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which functions are vulnerable to length extension?

- [ ] A) SHA-256
- [ ] B) SHA3-256
- [ ] C) SHA-512
- [ ] D) SHA-512/256

<details><summary>Answer</summary>

**A, C.** Their output reveals the whole internal state. SHA-3 is built differently, SHA-512/256 outputs only part of the state.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

When do you choose HMAC and when a digital signature?

<details><summary>Key points of a good answer</summary>

- HMAC — both sides trust each other and share a secret.
- Signature — many verifiers, or they must not be able to forge.
- A signature gives non-repudiation, HMAC is faster and shorter.

</details>
