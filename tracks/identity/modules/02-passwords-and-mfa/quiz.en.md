---
title: "Quiz: passwords and multi-factor authentication"
lang: en
track: identity
kind: module
doc: quiz
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
status: draft
updated: 2026-12-15
---

# Quiz: passwords and multi-factor authentication

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the minimum password length per NIST SP 800-63B-4 when the password is the only factor?

- A) 8
- B) 15
- C) 12
- D) 64

<details><summary>Answer</summary>

**B.** 15 characters; with MFA — 8.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the standard forbid imposing on the user?

- A) long passwords
- B) spaces
- C) Unicode
- D) periodic changes and composition rules

<details><summary>Answer</summary>

**D.** A change is only for evidence of compromise.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a TOTP code computed from?

- A) a shared secret and the current time
- B) the user's password
- C) the IP address
- D) a random number of the server

<details><summary>Answer</summary>

**A.** An HMAC of the shared secret over the number of the 30-second step.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is TOTP for the secret `12345678901234567890` at 59 s (8 digits, SHA-1)?

- A) `755224`
- B) `07081804`
- C) `94287082`
- D) `46119246`

<details><summary>Answer</summary>

**C.** The RFC 6238 vector; `46119246` is SHA-256.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Why does code verification accept neighbouring steps?

- A) to speed up sign-in
- B) client and server clocks drift
- C) so the code lives forever
- D) base32 requires it

<details><summary>Answer</summary>

**B.** A ±1 step window; a wider one makes brute force easier.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How should recovery codes be stored?

- A) as a hash, each code single-use
- B) as plain text in the profile
- C) encrypted and reusable
- D) in a cookie

<details><summary>Answer</summary>

**A.** A repeat presentation is rejected.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is WebAuthn phishing-resistant?

- A) the signature is encrypted with a password
- B) it uses SMS
- C) it requires a VPN
- D) credentials are bound to the RP ID, a fake domain gets no signature

<details><summary>Answer</summary>

**D.** Origin binding.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the server store for passkey sign-in?

- A) the private key
- B) the password
- C) the public key
- D) the biometric template

<details><summary>Answer</summary>

**C.** The secret stays on the device.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Is email allowed as an out-of-band channel per NIST SP 800-63B-4?

- A) yes, always
- B) no, it must not be used
- C) only for AAL1
- D) only with SMS

<details><summary>Answer</summary>

**B.** Using the telephone network is restricted too.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How does user presence differ from user verification?

- A) presence is a gesture like a touch, verification is a local PIN or biometric check
- B) no difference
- C) presence is a password, verification is SMS
- D) verification is simpler than presence

<details><summary>Answer</summary>

**A.** Verification distinguishes users.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Can a TOTP secret be stored as a hash?

- A) yes, like a password
- B) only SHA-1
- C) no: the server needs the secret itself, it is stored encrypted
- D) only in a cookie

<details><summary>Answer</summary>

**C.** A hash does not allow computing the code.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How do you guard against replaying an accepted TOTP code?

- A) shorten the step to 1 second
- B) widen the window
- C) add spaces
- D) remember the last accepted step and reject a replay

<details><summary>Answer</summary>

**D.** Otherwise the code stays valid to the end of the step and the neighbouring window.
→ [Expert](expert.en.md)

</details>
