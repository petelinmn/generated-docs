---
title: "Key management: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key management: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A cloud KMS usually does not hand out the KEK: the application sends a wrapped DEK and receives the plain one after an access check. DEKs are cached briefly to avoid latency and quotas.

AES Key Wrap (RFC 3394) is a deterministic algorithm for wrapping keys with a built-in integrity check: the result is 8 bytes longer than the key.

## Reference

Key states per NIST SP 800-57:

| State | Encrypt, sign | Decrypt, verify |
|---|---|---|
| pre-activation | no | no |
| active | yes | yes |
| suspended | no | depends on the reason for suspension |
| deactivated | no | yes, for old data |
| compromised | no | only under controlled conditions |
| destroyed | no | no |

| What limits a key's lifetime | Example |
|---|---|
| amount encrypted | for GCM with random nonces no more than 2³² messages per key |
| time in use | the longer, the higher the chance of leaking |
| number of people with access | someone leaving is a reason to rotate |
| standards | audits, industry rules |

FIPS 140-3 sets the requirements for cryptographic modules.

## Gotchas

### Key order in `MultiFernet`

```python
from cryptography.fernet import Fernet, InvalidToken, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
wrong = MultiFernet([old, new])            # new key added at the end
token = wrong.encrypt(b"x")
try:
    new.decrypt(token)
except InvalidToken:
    print("still encrypting with the old key")
```

```text
still encrypting with the old key
```

The first key in the list always encrypts.

### Fernet rotation keeps the timestamp

```python
from cryptography.fernet import Fernet, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt_at_time(b"x", current_time=1000)
rotated = MultiFernet([new, old]).rotate(token)
print(new.extract_timestamp(rotated))
```

```text
1000
```

Re-encryption does not extend the life of a token with a `ttl`.

### A wrong KEK is detected

```python
import os
from cryptography.hazmat.primitives.keywrap import InvalidUnwrap, aes_key_unwrap, aes_key_wrap

wrapped = aes_key_wrap(os.urandom(32), os.urandom(32))
try:
    aes_key_unwrap(os.urandom(32), wrapped)
except InvalidUnwrap:
    print("InvalidUnwrap")
```

```text
InvalidUnwrap
```

### Wiping a secret in Python is hard

```python
secret = bytearray(b"hunter2-key")
copy = bytes(secret)                       # an immutable copy appears easily
for i in range(len(secret)):
    secret[i] = 0
print(secret == bytearray(11), copy)
```

```text
True b'hunter2-key'
```

Copies in immutable objects, swap and dumps remain. It is more reliable not to let the key into the process — use a KMS.

## Trade-offs and alternatives

- **KMS or local keys:** a KMS gives control and logging at the price of latency, cost and a dependency.
- **A key per object or per table:** finer means less damage and possible shredding, but harder bookkeeping.
- **Provider keys or your own (BYOK):** your own give control and the responsibility for keeping them.

## Interview questions

**1. What is envelope encryption?**

<details><summary>Answer</summary>

Data is encrypted with a DEK, and the DEK with a KEK from the KMS.

</details>

**2. Must all data be re-encrypted when the KEK rotates?**

<details><summary>Answer</summary>

No, rewrapping the DEKs is enough.

</details>

**3. A key got into git and was removed by the next commit. Enough?**

<details><summary>Answer</summary>

No: it is in history and clones. The key must be replaced.

</details>

**4. How does an HSM differ from a secret store?**

<details><summary>Answer</summary>

A store hands the secret to the application, an HSM performs operations without handing out the key.

</details>

**5. How does an application access a KMS without a secret?**

<details><summary>Answer</summary>

With a platform identity: managed identity, IAM role, workload identity.

</details>

**6. What is crypto-shredding?**

<details><summary>Answer</summary>

Deleting the key instead of every copy of the data.

</details>

**7. Why a key identifier in the ciphertext?**

<details><summary>Answer</summary>

To decrypt after rotation without trying all keys.

</details>

**8. How often should keys be rotated?**

<details><summary>Answer</summary>

By volume, time and events; policy and standards set the period, and the procedure must be automated.

</details>

**9. Why are encryption and signing keys different?**

<details><summary>Answer</summary>

Different lifetimes, permissions and consequences of compromise.

</details>

**10. What happens if the KEK is lost?**

<details><summary>Answer</summary>

All DEKs wrapped by it and the data become inaccessible.

</details>

## Cheat sheet

| You need | Do |
|---|---|
| encrypt many objects | a DEK per object, the KEK in a KMS |
| rotation | a key identifier and a list of versions |
| remove a user from backups | a key per user |
| a leak | a new key, re-encryption, log review |

## Related materials

- [Cloud security](../../../cloud/modules/14-security/overview.en.md)
- [Secret sharing](../13-protocols/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [NIST SP 800-57 Part 1 Rev. 5](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [RFC 3394: AES Key Wrap](https://www.rfc-editor.org/rfc/rfc3394)
- [FIPS 140-3](https://csrc.nist.gov/pubs/fips/140-3/final)
