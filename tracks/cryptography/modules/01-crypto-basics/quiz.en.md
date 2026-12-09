---
title: "Quiz: cryptography basics"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Quiz: cryptography basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What provides confidentiality?

- A) hashing
- B) encryption
- C) Base64
- D) a checksum

<details><summary>Answer</summary>

**B.** Only it hides content in a way that can be restored with a key. C is reversible by anyone.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
import base64

print(base64.b64decode(b"aGVsbG8="))
```

<details><summary>Answer</summary>

```text
b'hello'
```

No key is needed: this is encoding.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must stay secret according to Kerckhoffs?

- A) the algorithm
- B) the key
- C) the source code
- D) the key length

<details><summary>Answer</summary>

**B.** Everything else is assumed known to the attacker.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug

```python
import random

def reset_code():
    return f"{random.randrange(1_000_000):06}"

print(len(reset_code()))
```

<details><summary>Answer</summary>

`random` is predictable. Use `secrets.randbelow(1_000_000)`, and also limit the number of attempts and the code's lifetime.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happens when a one-time pad key is reused?

- A) nothing
- B) the XOR of the ciphertexts reveals the XOR of the messages
- C) the key becomes visible at once
- D) decryption stops working

<details><summary>Answer</summary>

**B.** The key cancels out. Knowing one message gives the other.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Disk encryption protects against theft of a powered-off disk
- [ ] B) Disk encryption protects against SQL injection in a running application
- [ ] C) TLS protects data in the database on the server
- [ ] D) A ciphertext can be altered unnoticed if there is no integrity check

<details><summary>Answer</summary>

**A, D.** B is wrong: the application receives decrypted data. C is wrong: TLS protects transport.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which questions make up a threat model?

<details><summary>Answer</summary>

What we protect and for how long, who attacks, what they can do, what counts as failure.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the code print?

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

print(xor(xor(b"hi", b"zz"), b"zz"))
```

<details><summary>Answer</summary>

```text
b'hi'
```

A double XOR with the same key returns the original data.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which RSA key size matches 128 bits of security?

- A) 128
- B) 1024
- C) 3072
- D) 15360

<details><summary>Answer</summary>

**C.** From the NIST SP 800-57 table. 2048 gives about 112 bits, 15360 gives 256.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Why must a scheme withstand chosen-ciphertext attacks?

<details><summary>Key points of a good answer</summary>

- Real systems respond to submitted ciphertexts with errors and delays.
- The reaction can be used to recover the plaintext.
- Authenticated encryption rejects a modified ciphertext as a whole.

</details>
