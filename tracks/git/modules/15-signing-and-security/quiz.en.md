---
title: "Quiz: Signing and security"
lang: en
track: git
kind: module
doc: quiz
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Signing and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why can't the author's name in a commit be trusted?

- A) The hash hides it
- B) It is arbitrary text and anyone can put in someone else's
- C) Git encrypts the author
- D) It is stored only on the server

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you sign a commit?

<details><summary>Answer</summary>

`git commit -S` (or enable `commit.gpgsign`).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `%G?` equal to `N` mean?

- A) A good signature
- B) There is no signature
- C) A bad signature
- D) The key is revoked

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is the signature stored?

<details><summary>Answer</summary>

In the `gpgsig` header of the commit object.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which settings are needed for SSH signing?

- A) `gpg.format=ssh` and `user.signingkey`
- B) Only `user.name`
- C) `core.sshCommand`
- D) `push.default`

<details><summary>Answer</summary>

**A.** Verification also needs `gpg.ssh.allowedSignersFile`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does `merge --verify-signatures` do?

<details><summary>Answer</summary>

It refuses the merge when there are unsigned commits.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does state `U` mean?

- A) The signature is bad
- B) The signature is valid but the key is not in the trusted list
- C) There is no signature
- D) The signature is expired

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you verify a signed tag?

<details><summary>Answer</summary>

`git tag -v name` (or `git verify-tag`).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `transfer.fsckObjects` give?

<details><summary>Answer</summary>

An object integrity check on `fetch` and `push`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What code does `verify-commit` return on an unsigned commit?

<details><summary>Answer</summary>

Non-zero (1 in the lab).
→ [Basics](basics.en.md)

</details>

## 11. 🔴 Why does `rebase` break signatures?

<details><summary>Answer</summary>

New commits with new hashes are created; the signature belongs to the old content.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 A signed commit with author Linus: what does that prove?

- A) That the author is Linus
- B) That the commit is signed by a key, while the name in `author` can be anything
- C) That the code is safe
- D) Nothing

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What does `ssh-keygen -Y verify` check in Git's scheme?

<details><summary>Answer</summary>

The signature against the public keys from `allowed_signers`.
→ [Expert](expert.en.md)

</details>
