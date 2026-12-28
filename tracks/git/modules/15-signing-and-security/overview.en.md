---
title: "Signing and security"
lang: en
track: git
kind: module
doc: overview
slug: 15-signing-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Signing and security

🌐 [Русский](overview.ru.md) · **English**

> Module: how to prove who authored a commit or tag, how to verify signatures, and the basics of safe work with Git.

## In a nutshell

The author and committer fields in Git are just text: anyone can write someone else's name (see [11 · Internals](../11-internals/overview.en.md)). A hash guarantees integrity, not authenticity. A **signature** adds authenticity: a commit or tag is signed with a private key, and the verifier checks the signature against a public key from a list of trusted ones. Git supports GPG, SSH and X.509 signatures; SSH keys, which a developer already has, are usually more convenient.

## Key ideas

- The signature is stored in the commit object itself (a `gpgsig` header), so a signed commit cannot be changed unnoticed.
- For SSH signatures: `gpg.format=ssh`, `user.signingkey` and an `allowed_signers` file listing trusted keys.
- The signature state is visible in a code: `G` (good), `N` (no signature), `U` (good signature, but the key is untrusted), `B` (bad).
- `commit.gpgsign` and `tag.gpgsign` sign everything automatically; `merge --verify-signatures` refuses unsigned commits.
- A signature confirms the key's owner, not the code's safety nor the authenticity of other fields.
- A key must be protected and revocable; a hosting service shows "Verified" only for keys it knows.

## Minimal example

```console
$ git commit -q -S -m "signed"                       # -S signs this commit
$ git commit -q -m "unsigned"
$ git log --format='%h %G? %GS %s'
a8eeb3c N  unsigned
4d33df9 G ann@example.com signed
$ git verify-commit HEAD~1
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
$ echo $?
0
$ git verify-commit HEAD; echo $?                    # the unsigned commit
1
$ git log --show-signature -1 HEAD~1 | head -2
commit 4d33df98f60fdf17af6a7bf8c596aa695b77fd27
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
```

## When to use it and when not

| Situation | What to do |
|---|---|
| Release tags | always sign |
| A repository with a provenance requirement (supply chain) | sign commits and verify in CI |
| A personal repository | optional |
| Proving a secret did not leak | signatures do not help: clean the history |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | why signatures, SSH signing setup, verification |
| [2. Advanced](advanced.en.md) | signed tags, `--verify-signatures`, auto-signing, trust, safe work |
| [3. Expert](expert.en.md) | reference, signature format, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 15-signing-and-security level 5` |
| 6. Tests | not generated yet — `/learn git 15-signing-and-security level 6` |

## Related materials

- Earlier: [10 · Hooks and attributes](../10-hooks-and-attributes/overview.en.md), [11 · Internals](../11-internals/overview.en.md), [12 · Rewriting history](../12-rewriting-history/overview.en.md)
- Security: [Application security: secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
