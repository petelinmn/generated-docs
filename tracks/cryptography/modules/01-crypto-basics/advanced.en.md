---
title: "Cryptography basics: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Cryptography basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Threat model

Four questions before choosing tools:

1. What do we protect (passwords, messages, money) and for how many years must it stay secret?
2. Who attacks: a passer-by, an employee, a provider, a state?
3. What can they do: read the network, change messages, obtain a copy of the database, run code on the server?
4. What counts as failure?

| Threat | Protection | What it does not give |
|---|---|---|
| network eavesdropping | TLS | protection on the server itself |
| theft of a disk or backup | storage encryption | protection from a running application that has the key |
| theft of the password database | slow salted hashing | protection of weak passwords from guessing |
| message tampering | MAC or signature | protection from replay |

## XOR and the one-time pad

XOR with a key is reversible: XOR again restores the data.

```python
import secrets

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

message = b"attack at dawn"
key = secrets.token_bytes(len(message))
print(xor(xor(message, key), key))
```

```text
b'attack at dawn'
```

If the key is random, at least as long as the message and used once, the cipher is theoretically unbreakable (the one-time pad). Reuse destroys everything: the XOR of two ciphertexts equals the XOR of the two messages.

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = bytes([7, 91, 200, 13, 44, 129])
c1 = xor(b"attack", key)
c2 = xor(b"defend", key)
print(xor(c1, c2) == xor(b"attack", b"defend"))
print(xor(xor(c1, c2), b"attack"))     # knowing one message reveals the other
```

```text
True
b'defend'
```

## Encryption gives no integrity

An attacker can change bits of the ciphertext without knowing the key:

```python
import secrets

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = secrets.token_bytes(8)
ciphertext = xor(b"pay=0100", key)
change = xor(b"pay=0100", b"pay=9100")      # attacker knows the format
print(xor(xor(ciphertext, change), key))
```

```text
b'pay=9100'
```

That is why authenticated encryption (AEAD) is used — [module 03](../03-symmetric-encryption/overview.en.md).

## Best practices

- Use high-level tools: TLS, AEAD, ready libraries.
- Keep keys apart from data.
- Plan in advance how to replace an algorithm and rotate keys.

## Common mistakes

- ❌ Defending against an undescribed threat → ✅ threat model first.
- ❌ A key in the repository → ✅ environment variables or a secret store.
- ❌ Assuming ciphertext cannot be altered → ✅ check integrity.

## Comparison with other tracks

In .NET the cryptographic generator is the `RandomNumberGenerator` class, in browsers and Node.js it is `crypto.getRandomValues`.

## Related materials

- Next: [expert theory](expert.en.md)
- [Secrets in Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)

## Sources

- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
- [.NET: RandomNumberGenerator](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator)
- [MDN: Crypto.getRandomValues](https://developer.mozilla.org/en-US/docs/Web/API/Crypto/getRandomValues)
