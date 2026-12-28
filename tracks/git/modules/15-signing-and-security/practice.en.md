---
title: "Practicum: signing and security"
lang: en
track: git
kind: module
doc: practice
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: signing and security

🌐 [Русский](practice.ru.md) · **English**

Signed commits and tags with an SSH key, a list of trusted keys, verification on merge and care with other people's repositories. The keys are created in the temporary folder. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-15 && cd /tmp/git-practice-15   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Part 1. Keys and configuration

```bash
mkdir keys
ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f keys/ann
ssh-keygen -q -t ed25519 -N "" -C mallory@example.com -f keys/mallory
echo "ann@example.com $(cut -d' ' -f1,2 keys/ann.pub)" > keys/allowed     # who is trusted
git init -q shop && cd shop
git config gpg.format ssh
git config gpg.ssh.allowedSignersFile ../keys/allowed
git config user.signingkey ../keys/ann.pub
git config commit.gpgsign true                   # sign every commit, no -S needed
git config tag.gpgsign true
```

A key without a passphrase is fine for an experiment only.

## Part 2. A signed commit and tag

```bash
echo v1 > app.txt && git add . && git commit -qm "Release candidate"
git tag -m "Release 1.0" v1.0
git verify-commit HEAD
git verify-tag v1.0
git log --format='%h %G? %GS %s' -1
git cat-file -p HEAD | sed -n 1,6p               # the signature is a header of the commit object
```

```text
Good "git" signature for ann@example.com with ED25519 key SHA256:SPCFdE3GLDNDhIRhNbl3cmV63n/Q/EJMATuT0Tnj2bg
Good "git" signature for ann@example.com with ED25519 key SHA256:SPCFdE3GLDNDhIRhNbl3cmV63n/Q/EJMATuT0Tnj2bg
39d0ead G ann@example.com Release candidate
tree b69ed90e1d5f2d4a148cb9ba6f4e30b6066da9e6
author Ann Dev <ann@example.com> 1798475970 +0400
committer Ann Dev <ann@example.com> 1798475970 +0400
gpgsig -----BEGIN SSH SIGNATURE-----
 U1NIU0lHAAAAAQAAADMAAAALc3NoLWVkMjU1MTkAAAAgCWTCMXGB5/3jKWrngB2F+z51qY
 +qPywPRNRy7uBQuEsAAAADZ2l0AAAAAAAAAAZzaGE1MTIAAABTAAAAC3NzaC1lZDI1NTE5
```

## Part 3. An untrusted key and no signature

```bash
git config user.signingkey ../keys/mallory.pub
echo v2 >> app.txt && git commit -qam "Looks innocent"
git log --format='%h %G? %an' -1                 # the author name proves nothing
git verify-commit HEAD; echo "exit $?"
git config user.signingkey ../keys/ann.pub
git commit -q --amend --no-edit --no-gpg-sign
git log --format='%h %G?' -1                     # N: rewriting without signing drops the signature
```

```text
5433954 U Ann Dev
Good "git" signature with ED25519 key SHA256:CIrq6qR36dLChr43poTSJBGxjaCzPsZCmnCyPv8iETY
No principal matched.
exit 1
70b715f N
```

## Part 4. Verification on merge

```bash
git commit -q --amend --no-edit                  # sign the tip of main again
git switch -qc incoming && echo v3 >> app.txt && git commit -qam "Unsigned change" --no-gpg-sign
git switch -q main
git merge --verify-signatures incoming; echo "exit $?"
git switch -q incoming && git commit -q --amend --no-edit -S && git switch -q main
git merge --verify-signatures incoming | head -3
```

```text
fatal: Commit da263f5 does not have a GPG signature.
exit 128
Commit 8a75f10 has a good GPG signature by ann@example.com
Updating 081b688..8a75f10
Fast-forward
```

## Part 5. Care with other people's repositories

```bash
cd .. && git init -q --bare untrusted.git
git -c core.hooksPath=/dev/null clone -q untrusted.git copy 2>/dev/null     # hooks off for this command
git -C copy config --list --local | head -5      # hooks and local configuration are not cloned
ls copy/.git/hooks | head -3
git config --global transfer.fsckObjects true    # check objects on every transfer
git config --global --get transfer.fsckObjects
```

```text
core.repositoryformatversion=0
core.filemode=false
core.bare=false
core.logallrefupdates=true
core.symlinks=false
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
true
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-15
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
