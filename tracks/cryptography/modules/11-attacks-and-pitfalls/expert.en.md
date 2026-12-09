---
title: "Attacks and common mistakes: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Attacks and common mistakes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A **side channel** is any observable property of execution: time, cache accesses, power consumption, emissions. Hardened implementations make no secret-dependent branches or memory accesses; pure Python cannot guarantee that.

**k reuse in ECDSA.** Two signatures with the same `k` give two linear equations with two unknowns. This is how the PlayStation 3 signing key was extracted. Below is the algebra of the attack with the real P-256 group order:

```python
import hashlib
import secrets

n = 0xffffffff00000000ffffffffffffffffbce6faada7179e84f3b9cac2fc632551   # P-256 group order
d = secrets.randbelow(n - 1) + 1                                          # private key
k = secrets.randbelow(n - 1) + 1                                          # reused nonce
r = secrets.randbelow(n - 1) + 1                                          # same k gives the same r

h1, h2 = (int.from_bytes(hashlib.sha256(m).digest(), "big") for m in (b"first", b"second"))
s1 = pow(k, -1, n) * (h1 + r * d) % n
s2 = pow(k, -1, n) * (h2 + r * d) % n

found_k = (h1 - h2) * pow(s1 - s2, -1, n) % n
found_d = (s1 * found_k - h1) * pow(r, -1, n) % n
print(found_k == k, found_d == d)
```

```text
True True
```

## Reference

| Attack | Precondition | Defense |
|---|---|---|
| nonce reuse | the same key and nonce twice | a counter or random nonce, rotation, AES-GCM-SIV |
| padding oracle | CBC and distinguishable errors | AEAD |
| Bleichenbacher | RSA PKCS#1 v1.5 and distinguishable errors | OAEP, exchange via ECDH |
| length extension | `H(secret ‖ message)` | HMAC |
| timing | early exit in comparison | constant-time comparison |
| CRIME, BREACH | compressing a secret with foreign data | do not compress together |
| downgrade | weak options supported | switch off, TLS 1.3 |
| replay | no freshness | nonce, number, expiry |
| algorithm substitution | algorithm taken from the message | an allow-list |

## Gotchas

### Error messages reveal users

```python
USERS = {"alice": "correct"}

def leaky_login(user, password):
    if user not in USERS:
        return "no such user"
    return "ok" if USERS[user] == password else "wrong password"

print([u for u in ("alice", "bob", "carol") if leaky_login(u, "x") == "wrong password"])
```

```text
['alice']
```

Answer identically in text and in time.

### A seed makes "random" repeatable

```python
import random

random.seed(2024)
first = [random.randrange(10**6) for _ in range(3)]
random.seed(2024)
print(first == [random.randrange(10**6) for _ in range(3)])
```

```text
True
```

### GCM loses authenticity too on nonce reuse

Nonce reuse in GCM reveals not only the XOR of the plaintexts but also material that allows forging tags. AES-GCM-SIV is designed so that reuse reveals only that messages are equal.

### Right algorithm, wrong mode

"We use AES-256" says nothing about protection: the mode, nonce, authentication and key storage are what matter.

## Trade-offs and alternatives

- **Compatibility or security:** every old option kept is attack surface.
- **Detailed errors or silence:** diagnostics are needed, but in the server log, not in the response.
- **Speed or constant time:** early-exit optimizations are dangerous on secrets.

## Interview questions

**1. What is a padding oracle?**

<details><summary>Answer</summary>

A source of the answer "is the padding valid" that allows decrypting CBC without the key.

</details>

**2. Why is nonce reuse in CTR catastrophic?**

<details><summary>Answer</summary>

The XOR of ciphertexts equals the XOR of plaintexts.

</details>

**3. Does encryption protect against modification?**

<details><summary>Answer</summary>

Only authenticated encryption does.

</details>

**4. What is wrong with `if token == expected`?**

<details><summary>Answer</summary>

The comparison time may depend on the length of the matching prefix.

</details>

**5. What is a side channel?**

<details><summary>Answer</summary>

Leakage through properties of execution rather than the result itself.

</details>

**6. Why is `random` unfit for tokens?**

<details><summary>Answer</summary>

The Mersenne Twister state can be recovered from outputs.

</details>

**7. How does a compression attack work?**

<details><summary>Answer</summary>

By guessing part of the secret the attacker observes the size shrink.

</details>

**8. What is a downgrade?**

<details><summary>Answer</summary>

Forcing the parties into a weak protocol variant.

</details>

**9. MAC before or after encryption?**

<details><summary>Answer</summary>

Over the ciphertext (encrypt-then-MAC), or better a ready AEAD.

</details>

**10. Where do you start a cryptography review?**

<details><summary>Answer</summary>

The threat model, keys and their storage, modes and nonces, authentication, sources of randomness, home-made constructions.

</details>

## Cheat sheet

| Seen in code | Remark |
|---|---|
| `modes.ECB` | replace with AEAD |
| a constant IV | a new nonce |
| `random` next to `token` | `secrets` |
| `==` for a MAC | `compare_digest` |
| CBC without a MAC | AEAD |

## Related materials

- [JavaScript security](../../../javascript/modules/20-security/overview.en.md)
- [Key management](../10-key-management/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 7457: Summarizing Known Attacks on TLS](https://www.rfc-editor.org/rfc/rfc7457)
- [RFC 8452: AES-GCM-SIV](https://www.rfc-editor.org/rfc/rfc8452)
- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [cryptography: AEAD](https://cryptography.io/en/latest/hazmat/primitives/aead/)
