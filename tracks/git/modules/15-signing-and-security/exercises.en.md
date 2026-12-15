---
title: "Exercises: Signing and security"
lang: en
track: git
kind: module
doc: exercises
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Signing and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Set up signing

**Task:** create an SSH key and configure Git to sign with it.

**Expected result:** `git config gpg.format` prints `ssh`; `user.signingkey` is set.

<details><summary>Hint</summary>

`ssh-keygen -t ed25519`, then `git config`.

</details>

<details><summary>Solution</summary>

```console
$ ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f k/id         # a key pair for signing
$ git config gpg.format ssh
$ git config user.signingkey /tmp/k/id.pub
$ echo "ann@example.com $(cut -d' ' -f1,2 /tmp/k/id.pub)" > /tmp/k/allowed   # who is trusted
$ git config gpg.ssh.allowedSignersFile /tmp/k/allowed
```

</details>

## 2. 🟡 Sign and verify

**Task:** create a signed and an unsigned commit and show their states.

**Expected result:** `G` and `N`; `verify-commit` returns 0 and 1.

<details><summary>Hint</summary>

`git commit -S` and `git log --format='%h %G?'`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 A signed tag

**Task:** create a signed tag and verify it.

**Expected result:** `Good "git" signature …` and the object the tag points at.

<details><summary>Hint</summary>

`git tag -s`, `git tag -v`.

</details>

<details><summary>Solution</summary>

```console
$ git tag -s -m "rel" v1 HEAD~1                      # a signed annotated tag
$ git tag -v v1 | head -3
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
object 4d33df98f60fdf17af6a7bf8c596aa695b77fd27
type commit
```

</details>

## 4. 🔴 Require signatures on merge

**Task:** make a merge of a branch with an unsigned commit fail, then enable auto-signing.

**Expected result:** `fatal: … does not have a GPG signature`, then `%G?` is `G`.

<details><summary>Hint</summary>

`merge --verify-signatures`, `commit.gpgsign`.

</details>

<details><summary>Solution</summary>

```console
$ git merge --no-ff --verify-signatures f -m m       # the branch f has an unsigned commit
fatal: Commit 8cb1257 does not have a GPG signature.
$ git config commit.gpgsign true                     # sign every commit automatically
$ git config tag.gpgsign true
$ git commit -q --allow-empty -m "auto signed"
$ git log -1 --format='%G?'
G
```

</details>

## 5. 🔴 A foreign key and a forged author

**Task:** sign a commit with a key that is not in `allowed_signers` and make a commit under someone else's author name. Compare the states.

**Expected result:** `U` and `N`.

<details><summary>Hint</summary>

Change `user.signingkey` and set `GIT_AUTHOR_NAME`.

</details>

<details><summary>Solution</summary>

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

</details>
