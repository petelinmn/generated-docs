---
title: "Quiz: oAuth attacks and defences"
lang: en
track: identity
kind: module
doc: quiz
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
status: draft
updated: 2026-12-15
---

# Quiz: oAuth attacks and defences

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why is prefix comparison of `redirect_uri` dangerous?

- A) it is slow
- B) it admits attacker addresses with the same beginning
- C) it encrypts the code
- D) it requires PKCE

<details><summary>Answer</summary>

**B.** Verified: prefix match → `ATTACK SUCCEEDS`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What protects against exchanging an intercepted code?

- A) `state`
- B) `nonce`
- C) CORS
- D) PKCE

<details><summary>Answer</summary>

**D.** A thief without the verifier: `PKCE mismatch`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `state` protect against?

- A) login CSRF
- B) token interception
- C) password guessing
- D) XSS

<details><summary>Answer</summary>

**A.** The check on return: `state mismatch`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the attacker do in a PKCE downgrade?

- A) guesses the verifier
- B) changes `state`
- C) removes `code_challenge` from the request
- D) changes the key

<details><summary>Answer</summary>

**C.** The server must require PKCE.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Which document is the main source of OAuth security recommendations?

- A) RFC 2616
- B) RFC 9700
- C) RFC 1918
- D) RFC 791

<details><summary>Answer</summary>

**B.** Best Current Practice.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Is it enough for the client to use PKCE?

- A) yes
- B) yes, for SPAs
- C) no, the server must require PKCE
- D) no, TLS 1.0 is needed

<details><summary>Answer</summary>

**C.** Otherwise a downgrade is possible.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does an open redirect in the client harm OAuth?

- A) lets a code out from a trusted address
- B) speeds up sign-in
- C) disables `state`
- D) changes `aud`

<details><summary>Answer</summary>

**A.** Redirect only inside the application.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with the code after the first exchange attempt?

- A) keep it
- B) extend it
- C) give it to the client
- D) delete it, even on failure

<details><summary>Answer</summary>

**D.** Otherwise the verifier can be brute-forced.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How to defend against mix-up?

- A) a longer secret
- B) separate provider settings and an `iss` comparison
- C) a shorter token
- D) disable HTTPS

<details><summary>Answer</summary>

**B.** The `iss` parameter per RFC 9207.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Why is a `*` pattern in `redirect_uri` bad?

- A) it is slow
- B) it is unsupported
- C) it repeats the prefix mistake
- D) it needs a secret

<details><summary>Answer</summary>

**C.** Register exact addresses.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What limits the damage from a stolen token?

- A) a long lifetime
- B) no `aud`
- C) a public secret
- D) a short lifetime, `aud`, binding to the sender

<details><summary>Answer</summary>

**D.** Plus refresh rotation.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why are tokens in URLs dangerous?

- A) they end up in history, logs and `Referer`
- B) too long
- C) unsigned
- D) do not work with HTTPS

<details><summary>Answer</summary>

**A.** That is why implicit is not used.
→ [Expert](expert.en.md)

</details>
