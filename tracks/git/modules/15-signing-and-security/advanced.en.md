---
title: "Signing and security: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Signing and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Signed tags

```console
$ git tag -s -m "rel" v1 HEAD~1                      # a signed annotated tag
$ git tag -v v1 | head -3
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
object 4d33df98f60fdf17af6a7bf8c596aa695b77fd27
type commit
```

A signed annotated tag certifies a release: `git tag -v` checks the signature and shows the object the tag points at. This is the standard way to vouch for versions.

## Auto-signing and verification on merge

```console
$ git merge --no-ff --verify-signatures f -m m       # the branch f has an unsigned commit
fatal: Commit 8cb1257 does not have a GPG signature.
$ git config commit.gpgsign true                     # sign every commit automatically
$ git config tag.gpgsign true
$ git commit -q --allow-empty -m "auto signed"
$ git log -1 --format='%G?'
G
```

- `commit.gpgsign` and `tag.gpgsign` sign everything without `-S`.
- `merge --verify-signatures` refuses to merge a branch with unsigned commits (and verifies signatures).
- In CI you can check signatures with `git log --format='%H %G?'` or `git verify-commit` over a range.

## Trusting keys

```console
$ ssh-keygen -q -t ed25519 -N "" -f /tmp/k/evil
$ git config user.signingkey /tmp/k/evil.pub         # a key that is not in allowed_signers
$ git commit -q --allow-empty -m "evil"
$ git log -1 --format='%h %G? %s'
676236f U evil
$ git config user.signingkey /tmp/k/id.pub
$ GIT_AUTHOR_NAME=Linus GIT_COMMITTER_NAME=Linus git commit -q --allow-empty -m "forged"
$ git log -1 --format='%an %G?'                      # a forged author without a signature
Linus N
```

- A signature by an "alien" key gives the state `U`: cryptographically valid, but the key's owner is not in `allowed_signers`. The verifier must treat such a commit as untrusted.
- A forged author with no signature gives `N`.

## Safe work with Git

```console
$ git config transfer.fsckObjects true               # check objects on fetch and push
$ git config transfer.fsckObjects
true
```

- `transfer.fsckObjects=true` checks object integrity on `fetch` and `push`.
- Do not run unfamiliar hooks and configuration: cloning a repository does not execute hooks, but running a build or scripts from it does (see [10 · Hooks](../10-hooks-and-attributes/advanced.en.md)).
- Secrets in history: revoke and clean ([12 · Rewriting history](../12-rewriting-history/advanced.en.md)).
- Protect branches on the server: required checks, no force push, required signatures.

> ⚠️ Verify: the `safe.directory` and `credential.helper` settings and branch protection on a hosting service were not checked in this lab; consult the documentation of Git and of your hosting.

## Best practices

- Sign release tags and (where possible) all commits on protected branches.
- Keep the private key in an agent or on a hardware token.
- Maintain an `allowed_signers` file in the repository (or at the verifier) and review it when the team changes.
- Do not rely on a signature as a code check: it answers "who", not "is it safe".

## Related materials

- [Expert](expert.en.md)
- [12 · Rewriting history](../12-rewriting-history/basics.en.md)

## Sources

- [git-tag: -s, -v](https://git-scm.com/docs/git-tag)
- [git-merge: --verify-signatures](https://git-scm.com/docs/git-merge)
- [git-config: transfer.fsckObjects](https://git-scm.com/docs/git-config)
- [ssh-keygen: ALLOWED SIGNERS](https://man.openbsd.org/ssh-keygen#ALLOWED_SIGNERS)
