---
title: "Signing and security: basics"
lang: en
track: git
kind: module
doc: basics
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Signing and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 (an Ubuntu 26.04 container) with SSH signatures; the container has `ssh-keygen` but no GPG, so GPG examples were not run here.

## Why signatures

Anyone can make a commit as `Linus <…>`: Git does not check those fields. A signature ties a commit to the key's owner. Hosting services show a "Verified" badge when the signature is verified against a registered key.

## Setting up SSH signing

```console
$ ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f k/id         # a key pair for signing
$ git config gpg.format ssh
$ git config user.signingkey /tmp/k/id.pub
$ echo "ann@example.com $(cut -d' ' -f1,2 /tmp/k/id.pub)" > /tmp/k/allowed   # who is trusted
$ git config gpg.ssh.allowedSignersFile /tmp/k/allowed
```

- `gpg.format ssh` means signing with an SSH key instead of GPG.
- `user.signingkey` is the public key (or a path to it), by which Git finds the private one (through `ssh-agent` or an adjacent file).
- `allowed_signers` is a file of the form "email key": whom the verifier trusts.

> ⚠️ Verify: GPG signatures (`gpg.format=openpgp`, the default) need an installed `gpg`; the commands below work the same way, but were not run with GPG in this lab.

## Sign and verify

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

- `-S` signs a commit; without it there is no signature.
- In `git log --format` the `%G?` placeholder shows the state: `G` a good signature, `N` no signature.
- `git verify-commit` returns code 0 for a valid signature and 1 for none.
- `git log --show-signature` prints the check next to the commit.

## Where the signature lives

```console
$ git cat-file -p HEAD~1 | sed -n 1,6p              # the signature is a header of the commit object
tree aaff74984cccd156a469afa7d9ab10e4777beb24
author Ann <ann@example.com> 1796119200 +0000
committer Ann <ann@example.com> 1796119200 +0000
gpgsig -----BEGIN SSH SIGNATURE-----
 U1NIU0lHAAAAAQAAADMAAAALc3NoLWVkMjU1MTkAAAAg9wM5e1SUYVb6nEGCkDkvuyWiRr
 MSx86h9fjetdZ+ESIAAAADZ2l0AAAAAAAAAAZzaGE1MTIAAABTAAAAC3NzaC1lZDI1NTE5
```

The signature is a `gpgsig` header in the commit object. The commit's hash depends on it, and any change to a signed commit (even `amend` or `rebase`) drops the signature or requires signing again.

## Beginner mistakes

- ❌ Thinking the author's name in `git log` is proof → ✅ only a signature confirms it.
- ❌ Signing but not configuring `allowed_signers` → ✅ the signature will be "unverified".
- ❌ Losing the private key without revoking → ✅ keep the key protected and have a replacement plan.

## Related materials

- [Advanced](advanced.en.md)
- [11 · Internals](../11-internals/basics.en.md)

## Sources

- [git-commit: -S](https://git-scm.com/docs/git-commit)
- [git-config: gpg.format, user.signingkey, gpg.ssh.allowedSignersFile](https://git-scm.com/docs/git-config)
- [git-verify-commit](https://git-scm.com/docs/git-verify-commit)
- [Pro Git: Signing Your Work](https://git-scm.com/book/en/v2/Git-Tools-Signing-Your-Work)
