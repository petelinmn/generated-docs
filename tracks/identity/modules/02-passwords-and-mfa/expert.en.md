---
title: "Passwords and multi-factor authentication: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4, RFC 6238, WebAuthn Level 3"
status: draft
updated: 2026-12-15
---

# Passwords and multi-factor authentication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**HOTP.** The code is an HMAC-SHA-1 of an 8-byte counter (big-endian). Dynamic truncation (RFC 4226, section 5.3): the offset is the low 4 bits of the last byte, 4 bytes are taken from the HMAC at that offset, the top bit is cleared (31 bits), and the result is taken modulo `10^digits`. TOTP (RFC 6238) is the same HOTP where the counter is `floor(time / step)`; the default step is 30 seconds and the start of counting is the Unix epoch.

An implementation in C# (verified: the same vectors):

```csharp
static string Hotp(byte[] key, long counter, int digits = 6)
{
    Span<byte> msg = stackalloc byte[8];
    BinaryPrimitives.WriteInt64BigEndian(msg, counter);
    byte[] mac = HMACSHA1.HashData(key, msg);
    int offset = mac[^1] & 0x0F;                                       // dynamic truncation
    int bin = BinaryPrimitives.ReadInt32BigEndian(mac.AsSpan(offset, 4)) & 0x7FFFFFFF;
    return (bin % (int)Math.Pow(10, digits)).ToString().PadLeft(digits, '0');
}
```

```text
TOTP(59 s, 8 digits, SHA-1)          = 94287082
TOTP(1111111109 s, 8 digits, SHA-1)  = 07081804
HOTP(0), HOTP(1)                     = 755224, 287082
```

**Other hashes.** RFC 6238 allows HMAC-SHA-256 and HMAC-SHA-512. By the test vectors at 59 seconds with 8 digits, verified: SHA-1 — `94287082`, SHA-256 — `46119246`, SHA-512 — `90693936`. The keys in RFC appendix A differ in length: 20 bytes for SHA-1, 32 for SHA-256 and 64 for SHA-512 (a repetition of the same ASCII value), because the key is recommended to be as long as the HMAC output.

**The secret length.** RFC 4226 requires at least 128 bits and recommends 160 bits: a secret of random bytes, not of words.

**A TOTP secret cannot be hashed.** The server needs the value to compute codes, so the secret is stored encrypted (the key outside the database), unlike a password, which is stored as a hash.

## Reference

| What | Value |
|---|---|
| TOTP step | 30 s (default) |
| start of counting | the Unix epoch |
| digits | 6 (most often), 8 in the RFC vectors |
| hash | SHA-1 by default; SHA-256, SHA-512 allowed |
| `otpauth://` link | `otpauth://totp/Label?secret=BASE32&issuer=…&algorithm=SHA1&digits=6&period=30` |
| verification window | ±1 step (verified: a neighbouring step accepted, a step 90 s away not) |

## Gotchas

### Gotcha 1. TOTP can be phished

The code can be typed on a fake page, and the attacker immediately relays it to the real site. WebAuthn lacks this: the signature is bound to the domain.

### Gotcha 2. Replaying a code within the window

An accepted code stays valid until the end of the step (and the neighbouring window): the server must remember the last accepted step and reject a replay.

### Gotcha 3. Comparing with `==`

The code must be compared in constant time (`hmac.compare_digest`, `CryptographicOperations.FixedTimeEquals`), otherwise there is a timing leak.

### Gotcha 4. Case and base32 padding

The secret in apps is base32 without case distinction; libraries treat the `=` padding differently. For output use the same alphabet as apps (`A–Z`, `2–7`).

### Gotcha 5. Recovery bypasses MFA

If recovery is easier than sign-in (an email reply, a call to support), the attacker will choose it. The level of protection is the level of the weakest path.

### Gotcha 6. The "complex" password

The requirement "a digit, a symbol, a capital" gives `Tr0ub4dor&3` (rejected: shorter than 15) and does not stop `Password1!`; the standard forbids imposing such rules but requires a blocklist and length.

## Code review checklist

- [ ] The minimum length is 15 (8 with MFA), with no composition rules and no periodic change.
- [ ] A new password is checked against a blocklist; spaces and Unicode are accepted.
- [ ] Passwords are stored as slow salted hashes; TOTP secrets are stored encrypted.
- [ ] The TOTP code is compared in constant time, and a replay of an accepted code is rejected.
- [ ] The number of failed attempts is limited.
- [ ] Recovery codes are random (≥ 64 bits), single-use, stored as a hash.
- [ ] WebAuthn/passkey is offered for privileged roles.

## Interview questions

**1. Which password policy does NIST recommend?**

<details><summary>Answer</summary>

Length (15 characters as the only factor, 8 with MFA), a blocklist, no composition rules or periodic changes, allow long passwords and Unicode.

</details>

**2. (Trick) Why are "digit and symbol" rules harmful?**

<details><summary>Answer</summary>

People pick predictable substitutions (`Password1!`), while a long phrase without special characters is stronger; the standard forbids imposing such rules.

</details>

**3. How does TOTP work?**

<details><summary>Answer</summary>

HOTP with the counter `floor(time/30)`: an HMAC of the shared secret over the counter, dynamic truncation to 31 bits, modulo `10^6`.

</details>

**4. What is TOTP for the secret `12345678901234567890` at 59 s (8 digits, SHA-1)?**

<details><summary>Answer</summary>

`94287082` (the RFC 6238 vector; verified in Python and C#).

</details>

**5. (Trick) Can a TOTP secret be stored as a hash?**

<details><summary>Answer</summary>

No: the server needs the secret itself to compute codes. It is stored encrypted.

</details>

**6. Why a verification window of ±1 step?**

<details><summary>Answer</summary>

The client and server clocks drift; neighbouring steps are accepted (verified: `1000030` accepted, `1000090` not). The wider the window, the easier the brute force.

</details>

**7. Why is WebAuthn phishing-resistant?**

<details><summary>Answer</summary>

Credentials are bound to the RP ID: the authenticator signs a challenge only for the domain it created the key for.

</details>

**8. How does user presence differ from user verification?**

<details><summary>Answer</summary>

Presence is a simple gesture (a touch); verification is a local check of a PIN or biometrics.

</details>

**9. What is a passkey?**

<details><summary>Answer</summary>

A credential based on FIDO standards, tied to the account on a site or in an application; the server stores the public key.

</details>

**10. (Trick) Is MFA enough if recovery is an email message?**

<details><summary>Answer</summary>

No: protection equals the weakest path, the attacker will use recovery.

</details>

**11. How do you store recovery codes?**

<details><summary>Answer</summary>

Random (about 64 bits or more), single-use, as a hash; deleted when redeemed (verified: a repeat presentation gives `False`).

</details>

## Cheat sheet

```text
password: ≥15 (8 with MFA), blocklist, no composition or rotation, Unicode
TOTP = HOTP(secret, floor(t/30)), window ±1, compare_digest
TOTP secret — encrypted; password — slow hash
WebAuthn: key on the device, bound to the RP ID, phishing-resistant
recovery: single-use codes ≥64 bits, hash
```

## Related materials

- [Advanced](advanced.en.md), [Cryptography · password storage](../../../cryptography/modules/04-password-storage/expert.en.md).

## Sources

- [RFC 4226, sections 4 and 5.3](https://datatracker.ietf.org/doc/html/rfc4226)
- [RFC 6238, appendices A and B](https://datatracker.ietf.org/doc/html/rfc6238)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
