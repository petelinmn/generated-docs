---
title: "Applied protocols: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Applied protocols: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [key exchange](../07-key-exchange/basics.en.md) · **Time:** ~1 h

## What this module is about

The previous modules gave primitives: [encryption](../03-symmetric-encryption/basics.en.md), [signatures](../06-digital-signatures/basics.en.md), [key exchange](../07-key-exchange/basics.en.md), [TLS](../09-tls/basics.en.md). A protocol is a way to assemble them so that a specific goal is met. By the end of the module the reader can:

- explain what end-to-end encryption is and how it differs from TLS;
- describe a symmetric ratchet and forward secrecy for messages;
- explain the role of public key verification (safety numbers);
- split a secret into shares.

## The model: a letter in a sealed envelope

[TLS](../09-tls/basics.en.md) protects the path to the server, but the server reads everything it receives. When the server cannot be trusted, **end-to-end encryption** (E2EE) is used: keys are created on the devices of the interlocutors, and the server relays ciphertext like a postman sealed envelopes. The weak point is the authenticity of public keys: they are handed out by the same server, so a check of fingerprints (a **safety number**) is needed. A **symmetric ratchet** is a chain where the message key and the key of the next step are derived from the current one by a one-way function, and the old state is erased: the past cannot be computed from the present. **Secret sharing** splits a secret into shares so that only all (or a given number of) participants can restore it.

```mermaid
flowchart LR
  A["Alice: encrypts"] --> S["Server: relays ciphertext"] --> B["Bob: decrypts"]
  A -. "fingerprint check<br/>outside the server" .- B
```

## Why it matters

[TLS](../09-tls/overview.en.md) protects the way to the server, but the server sees everything. Sometimes neither the server nor a single person can be trusted.

## End-to-end encryption

```mermaid
flowchart LR
    A["Alice: encrypts"] --> S["Server: forwards ciphertext"] --> B["Bob: decrypts"]
```

Keys are created on the devices. The weak spot is the authenticity of public keys: the same server hands them out, so participants need a way to compare fingerprints.

## The symmetric ratchet

From a chain key you get a message key and the next chain key. It cannot be computed backwards, so stealing the current state does not reveal past messages.

```python
import hmac

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

alice = bob = bytes(32)                    # agreed during the key exchange
for number in range(3):
    alice, key_a = step(alice)             # the old chain key is overwritten
    bob, key_b = step(bob)
    print(number, key_a == key_b, key_a.hex()[:8])
```

```text
0 True 3d7afb66
1 True e43cd1fa
2 True 7718295d
```

## Secret sharing: all of all

The simplest variant: random shares and their XOR. All shares are needed; with fewer nothing is known.

```python
import os

def split(secret, parts):
    shares = [os.urandom(len(secret)) for _ in range(parts - 1)]
    last = secret
    for share in shares:
        last = bytes(a ^ b for a, b in zip(last, share))
    return shares + [last]

def join(shares):
    result = bytes(len(shares[0]))
    for share in shares:
        result = bytes(a ^ b for a, b in zip(result, share))
    return result

shares = split(b"launch-code", 3)
print(join(shares), join(shares[:2]) == b"launch-code")
```

```text
b'launch-code' False
```

## Beginner mistakes

- ❌ Calling it end-to-end when the server holds the keys → ✅ that is encryption in transit and at rest.
- ❌ Cutting a key into pieces and handing them out → ✅ a piece reveals part of the secret; real shares are needed.
- ❌ Keeping all shares in one place → ✅ the point is lost.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. Both sides and the server are modelled in one process; the class `Side` is a toy model that does not handle lost and reordered messages.

## A scenario: end-to-end encrypted messaging with a ratchet

Alice and Bob create keys on their devices and agree on a shared secret with an X25519 exchange. A chain of keys is derived from the secret: each message gets a new key, and the previous state of the chain is erased (a symmetric ratchet). The server only relays ciphertext. It is checked what theft of Bob's device state gives, and how a “safety number” reveals a public key substituted by the server.

`app.py`:

```python
import hashlib
import hmac
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def raw(pub):
    return pub.public_bytes_raw()

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

def safety_number(pub_a, pub_b):
    """Both people compute it and compare it out of band."""
    digest = hashlib.sha256(b"".join(sorted([raw(pub_a), raw(pub_b)]))).hexdigest()
    return " ".join(digest[i:i + 5] for i in range(0, 20, 5))

class Side:
    def __init__(self, chain):
        self.chain = chain
        self.n = 0

    def send(self, text):
        self.chain, key = step(self.chain)      # old chain key is gone
        self.n += 1
        nonce = self.n.to_bytes(12, "big")      # unique per key, key used once
        return self.n, AESGCM(key).encrypt(nonce, text.encode(), None)

    def receive(self, n, blob):
        assert n == self.n + 1, "this toy does not handle reordering"
        self.chain, key = step(self.chain)
        self.n = n
        return AESGCM(key).decrypt(n.to_bytes(12, "big"), blob, None).decode()

# keys are created on the devices; the server only relays public keys
alice_id = x25519.X25519PrivateKey.generate()
bob_id = x25519.X25519PrivateKey.generate()
shared = alice_id.exchange(bob_id.public_key())
assert shared == bob_id.exchange(alice_id.public_key())
chain0 = hmac.digest(shared, b"chain", "sha256")

alice, bob = Side(chain0), Side(chain0)
wire = [alice.send(t) for t in ("hi bob", "meet at 6", "bring the key")]
print("server sees only:", [len(b) for _, b in wire], "ciphertext bytes")
print("bob reads:", [bob.receive(n, b) for n, b in wire])

# attacker steals Bob's device state after message 3; chain keys only go forward
stolen = Side(bob.chain)
stolen.n = bob.n
n4, blob4 = alice.send("password is 1234")
print("future message with stolen state:", stolen.receive(n4, blob4))
try:
    AESGCM(step(stolen.chain)[1]).decrypt((1).to_bytes(12, "big"), wire[0][1], None)
except InvalidTag:
    print("past message with stolen state: InvalidTag")

# safety numbers expose a key substituted by the server
mallory = x25519.X25519PrivateKey.generate()
number = safety_number(alice_id.public_key(), bob_id.public_key())
print("safety number:", len(number.split()), "groups of 5 hex characters")
print("views match:", safety_number(alice_id.public_key(), bob_id.public_key())
      == safety_number(bob_id.public_key(), alice_id.public_key()))
print("alice with mallory's key instead of bob's:",
      safety_number(alice_id.public_key(), mallory.public_key())
      == safety_number(bob_id.public_key(), alice_id.public_key()))
```

```text
server sees only: [22, 25, 29] ciphertext bytes
bob reads: ['hi bob', 'meet at 6', 'bring the key']
future message with stolen state: password is 1234
past message with stolen state: InvalidTag
safety number: 4 groups of 5 hex characters
views match: True
alice with mallory's key instead of bob's: False
```

### Walkthrough

- The server sees three ciphertexts of 22, 25 and 29 bytes: the content is inaccessible to it, only the size remains. Bob decrypts all three in the order of sending.
- The key of each message is derived from the chain key by a one-way function (HMAC), after which the chain key is replaced by the next one. If the device state is stolen after the third message, past messages cannot be decrypted (`InvalidTag`): the previous key cannot be computed from the current one. This is **forward secrecy** for messages.
- A future message with the stolen state is readable (`password is 1234`): one symmetric chain is not enough to “heal” a compromise. Full messengers add a second ratchet — a periodic new Diffie–Hellman exchange (the double ratchet), and protection is restored after the nearest exchange.
- The safety numbers computed at Alice's and Bob's match (`True`); if the server replaced Bob's key with its own, Alice gets another number (`False`). People compare it outside the server — in person or over another channel: this is how the authenticity of public keys is checked, which the exchange itself does not guarantee ([module 07](../07-key-exchange/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| messaging where the server must not read messages | end-to-end encryption with a ratchet | TLS to the server only |
| protecting the channel between a client and your server | [TLS](../09-tls/overview.en.md) | a home-made protocol |
| a secret that no one should hold alone | secret sharing (shares with different people) | a key with a single administrator |
| proving a key belongs to a person | comparing safety numbers, [certificates](../08-pki-and-certificates/overview.en.md) | trusting the server |
| past messages must stay secret after a leak | a ratchet, ephemeral keys | one key for the whole conversation |
| recovery after a leak | a double ratchet with new exchanges | one symmetric ratchet |

Comparison with analogues: TLS protects transfer and authenticates the server, E2EE protects from the server itself; they complement each other. A ratchet gives forward secrecy for messages, and a double ratchet adds recovery after compromise. XOR secret sharing needs all shares; Shamir's scheme allows a “k of n” threshold, but only the simplest variant is covered here. Managing long-term keys is in [key management](../10-key-management/overview.en.md), and mistakes of use are in [module 11](../11-attacks-and-pitfalls/overview.en.md).

## Try it yourself

1. Send Bob message 2 before message 1. What happens?
2. Replace both labels in `step` with `b"\x01"`. Why is this dangerous?
3. Split a secret into 3 shares and join any two. What do you get?

<details>
<summary>Answers</summary>

1. An `AssertionError` fires: the toy model expects a strict order. Real protocols store skipped keys to read messages that arrive out of order.
2. The message key equals the next chain key, and whoever learns the key of one message can compute all the following ones. Different labels separate the “key for encryption” from the “key for continuing”.
3. A random set of bytes: the XOR of two of three shares does not equal the secret (see the section on secret sharing). Shares alone carry no information about the secret.

</details>

## Summary

- End-to-end encryption protects not only the channel but also from the server.
- The authenticity of public keys is checked outside the server: a safety number or a certificate.
- A symmetric ratchet gives forward secrecy for messages; recovery after a leak needs a new key exchange.
- Secret sharing allows not entrusting a key to one person.
- Ready, proven protocols are preferable to home-made ones.

**Next:** this is the last module of the track; one can continue with [mistakes of use](../11-attacks-and-pitfalls/basics.en.md) and [application security](../../../application-security/overview.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)

## Sources

- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
