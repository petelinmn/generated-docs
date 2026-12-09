---
title: "Quiz: password storage"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: password storage

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How should passwords be stored?

- A) encrypted with AES
- B) SHA-256 with a salt
- C) with a slow function and a unique salt
- D) in Base64

<details><summary>Answer</summary>

**C.** A allows decrypting everything if the key is stolen, B is too fast, D is no protection.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a salt do?

- A) slows the computation down
- B) makes hashes of equal passwords different
- C) encrypts the hash
- D) must be secret

<details><summary>Answer</summary>

**B.** The slowdown comes from the function itself, the salt is stored openly.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug

```python
import hashlib

SALT = b"app-salt"

def store(password):
    return hashlib.pbkdf2_hmac("sha256", password.encode(), SALT, 1000).hex()

print(len(store("x")))
```

<details><summary>Answer</summary>

The salt is shared by everyone and there are far too few iterations. Use `os.urandom(16)` for every password (and store it) and at least 600,000 iterations.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
import hashlib

a = hashlib.pbkdf2_hmac("sha256", b"pw", b"s1", 1000)
b = hashlib.pbkdf2_hmac("sha256", b"pw", b"s2", 1000)
print(a == b, len(a))
```

<details><summary>Answer</summary>

```text
False 32
```

A different salt gives a different result; by default the length equals the SHA-256 output.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select everything NIST SP 800-63B-4 recommends

- [ ] A) check passwords against a breached list
- [ ] B) require special characters
- [ ] C) change the password every 90 days
- [ ] D) allow long passwords with spaces

<details><summary>Answer</summary>

**A, D.** The standard forbids composition rules and scheduled changes.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is a hash recomputed with new parameters?

- A) by a nightly job from the hashes
- B) on a successful sign-in, when the password is known
- C) never
- D) when changing the salt without the password

<details><summary>Answer</summary>

**B.** The password cannot be obtained from a hash.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is the `info` parameter of HKDF for?

<details><summary>Answer</summary>

It separates purposes: one secret yields independent keys for encryption, MAC and so on.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What kind of theft does a pepper protect against?

<details><summary>Answer</summary>

Theft of the database only. If the attacker also obtained the application with the secret, the pepper does not help.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are memory-hard functions better than PBKDF2 against GPUs?

<details><summary>Answer</summary>

Every guess needs its own large memory, so thousands of computations cannot run in parallel on one accelerator.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How do you move a database from `SHA256(salt + password)` to Argon2id without waiting for all users to sign in?

<details><summary>Key points of a good answer</summary>

- Compute Argon2id over the old hash for all records and mark the scheme.
- On sign-in repeat both operations.
- After a successful sign-in store a direct Argon2id of the password.
- Delete the old hashes from all copies.

</details>
