---
title: "Applied protocols: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Applied protocols: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A **zero-knowledge proof** has three properties: completeness (an honest prover convinces), soundness (one who does not know the secret cannot, except with small probability) and zero knowledge (the verifier learns nothing beyond the truth of the statement).

The **Schnorr protocol** proves knowledge of `x` for `y = g^x`. The Fiat-Shamir transform replaces the verifier's random challenge with a hash, making the proof non-interactive. The group below is tiny: forging by guessing is quite possible here.

```python
import hashlib
import secrets

p, q, g = 2039, 1019, 4                    # toy group: g has prime order q

def challenge(*values):
    data = ",".join(map(str, values)).encode()
    return int.from_bytes(hashlib.sha256(data).digest(), "big") % q

x = secrets.randbelow(q - 1) + 1           # secret
y = pow(g, x, p)                           # public

def prove():
    k = secrets.randbelow(q - 1) + 1
    t = pow(g, k, p)
    return t, (k + challenge(g, y, t) * x) % q

def verify(t, s):
    return pow(g, s, p) == t * pow(y, challenge(g, y, t), p) % p

t, s = prove()
print(verify(t, s), verify(t, (s + 1) % q))
```

```text
True False
```

## Reference

| Construction | What it gives | Where it appears |
|---|---|---|
| X3DH, PQXDH | an initial secret with an offline recipient | messengers |
| Double Ratchet | new keys for every message | Signal and derivatives |
| MLS | group keys | group chats (RFC 9420) |
| Shamir | a k-of-n threshold | vault unsealing, recovery keys |
| threshold signature | signing without assembling the key | wallets, certificate authorities |
| commitment | fixing without revealing | auctions, coin tossing |
| ZK proofs | verification without disclosure | Schnorr signatures, anonymous credentials |
| PAKE (OPAQUE) | password sign-in without sending the password | authentication |
| homomorphic encryption | computing on ciphertext | analytics on third-party servers |
| multi-party computation | a joint result without revealing inputs | joint analytics |

## Gotchas

### A single share says nothing

```python
P = 2087                                   # tiny field to enumerate everything
x1, y1 = 1, 1234                           # a single share of a 2-of-n scheme

consistent = {secret for secret in range(P)
              for slope in [(y1 - secret) * pow(x1, -1, P) % P]}
print(len(consistent))
```

```text
2087
```

Every possible secret has a polynomial through that point. This is security without computational assumptions.

### A wrong share goes undetected

```python
P = 2**127 - 1

def join2(a, b):
    (x1, y1), (x2, y2) = a, b
    return (y1 * x2 - y2 * x1) * pow(x2 - x1, -1, P) % P

good = [(1, 105), (2, 110)]                # f(x) = 100 + 5x
print(join2(*good))
print(join2(good[0], (2, 111)))            # a wrong share is accepted silently
```

```text
100
99
```

Shamir's scheme does not check integrity. MACs, signatures or verifiable secret sharing are needed.

### Reusing the one-time value reveals the secret

```python
q = 1019
x, k = 777, 321                            # secret and a reused one-time value
c1, c2 = 100, 555                          # two different challenges
s1, s2 = (k + c1 * x) % q, (k + c2 * x) % q

recovered = (s1 - s2) * pow(c1 - c2, -1, q) % q
print(recovered)
```

```text
777
```

The same trouble as with [`k` in ECDSA](../11-attacks-and-pitfalls/expert.en.md).

### A commitment without randomness

```python
import hashlib

published = hashlib.sha256(b"yes").hexdigest()      # commitment without randomness
print([v for v in ("yes", "no") if hashlib.sha256(v.encode()).hexdigest() == published])
```

```text
['yes']
```

## Trade-offs and alternatives

- **End-to-end encryption and server features:** search, moderation and account recovery become harder.
- **The threshold:** a high one is safer against collusion but worse when shares are lost.
- **Secret sharing or a threshold signature:** with sharing the key is assembled whole when used, with a threshold signature it is not.
- **Advanced schemes:** homomorphic encryption and multi-party computation are powerful but far more expensive than ordinary ones.

## Interview questions

**1. How does end-to-end encryption differ from TLS?**

<details><summary>Answer</summary>

TLS protects the leg to the server, end-to-end from sender to recipient.

</details>

**2. What does a ratchet give?**

<details><summary>Answer</summary>

Per-message forward secrecy; the DH part gives recovery after compromise.

</details>

**3. How do you trust a peer key received from the server?**

<details><summary>Answer</summary>

Compare the fingerprint over another channel; key transparency logs.

</details>

**4. What is Shamir's scheme?**

<details><summary>Answer</summary>

A k-of-n threshold based on polynomial interpolation.

</details>

**5. What are the properties of a ZK proof?**

<details><summary>Answer</summary>

Completeness, soundness, zero knowledge.

</details>

**6. Why the Fiat-Shamir transform?**

<details><summary>Answer</summary>

To remove interaction by deriving the challenge from a hash.

</details>

**7. What are the properties of a commitment?**

<details><summary>Answer</summary>

Hiding the value and not being able to change it.

</details>

**8. Why need a password not be sent to the server?**

<details><summary>Answer</summary>

PAKE protocols confirm knowledge of the password without sending it.

</details>

**9. What does the server see with end-to-end encryption?**

<details><summary>Answer</summary>

Metadata: who, to whom, when, how much.

</details>

**10. What is homomorphic encryption?**

<details><summary>Answer</summary>

Computation on ciphertext whose decrypted result equals computing on the plaintext.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| protected messaging | Signal Protocol, MLS |
| a key among custodians | Shamir with share verification |
| fix a choice | a commitment with randomness |
| sign-in without sending the password | OPAQUE |

## Related materials

- [Key exchange](../07-key-exchange/overview.en.md)
- [Theory of computation](../../../theory-of-computation/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 8235: Schnorr Non-interactive Zero-Knowledge Proof](https://www.rfc-editor.org/rfc/rfc8235)
- [RFC 9420: Messaging Layer Security](https://www.rfc-editor.org/rfc/rfc9420)
- [RFC 9807: OPAQUE](https://www.rfc-editor.org/rfc/rfc9807)
- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
