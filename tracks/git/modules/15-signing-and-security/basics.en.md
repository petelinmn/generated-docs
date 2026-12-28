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
updated: 2026-12-28
---

# Signing and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

The author's name and email in a commit are plain text: anyone can write `git config user.name "Linus"`. From [module 11](../11-internals/basics.en.md) it is known that objects are immutable and addressed by hash but a hash does not say **who** created the commit. By the end of the module the reader can:

- configure signing of commits and tags with an SSH key;
- verify signatures (`verify-commit`, `%G?`) and understand the statuses;
- explain the role of the `allowed_signers` file and the difference between "signed" and "signed by a trusted key";
- know where the signature is stored and why `rebase` loses it.

## The model: a seal on a document

A **commit signature** is the author's digital seal. A private key (the author's secret) puts a signature over the content of the commit; a public key (published) lets anyone check that the content was not changed and is signed by the key's owner. The signature is stored in the commit itself in the `gpgsig` header. But verifying a signature is not enough: one must also know **whom the key belongs to**. So the verifier keeps a list of trusted keys (`allowed_signers`: "email — key"; on hosts the keys registered in a profile). Three results: no signature (`N`), a good signature and a trusted key (`G`), a good signature but the key is not in the list (`U`).

```mermaid
flowchart LR
  A["author: private key"] -->|"git commit -S"| C["commit with gpgsig header"]
  C --> V["verifier: public key + allowed_signers"]
  V -->|"key in list"| G["G: trusted"]
  V -->|"key not in list"| U["U: signed, not trusted"]
  C -.->|"no signature"| N["N"]
```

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

## A scenario: a trusted and an untrusted signature

A signature by itself proves only one thing: the commit is signed by **some** key. Whether to trust that key is decided by the `allowed_signers` file. The example has two keys: Ann's (in the trusted list) and "Mallory's" (not). Signing is turned on for all commits and tags by one setting.

```bash
mkdir keys && ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f keys/ann
ssh-keygen -q -t ed25519 -N "" -C mallory@example.com -f keys/mallory
echo "ann@example.com $(cut -d' ' -f1,2 keys/ann.pub)" > keys/allowed
git init -q shop && cd shop
git config gpg.format ssh
git config gpg.ssh.allowedSignersFile ../keys/allowed
git config user.signingkey ../keys/ann.pub
git config commit.gpgsign true       # sign every commit, no -S needed
git config tag.gpgsign true
echo v1 > app.txt && git add . && git commit -qm "Release candidate"
git tag -m "Release 1.0" v1.0
echo "--- a trusted signature"
git verify-commit HEAD 2>&1 | sed 's/ with ED25519 key.*//'
git verify-tag v1.0 2>&1 | sed 's/ with ED25519 key.*//'
git log --format='%h %G? %GS' -1
echo "--- the same commit signed by a key nobody trusts"
git config user.signingkey ../keys/mallory.pub
echo v2 >> app.txt && git commit -qam "Looks innocent"
git log --format='%h %G?' -1
git verify-commit HEAD 2>&1 | sed 's/ key SHA256:.*/ key .../'
git verify-commit HEAD >/dev/null 2>&1; echo "exit $?"
echo "--- editing a signed commit removes the signature"
git config user.signingkey ../keys/ann.pub
git commit -q --amend --no-edit --no-gpg-sign
git log --format='%h %G?' -1
```

```text
--- a trusted signature
Good "git" signature for ann@example.com
Good "git" signature for ann@example.com
af861b2 G ann@example.com
--- the same commit signed by a key nobody trusts
c839abf U
Good "git" signature with ED25519 key ...
No principal matched.
exit 1
--- editing a signed commit removes the signature
fe072de N
```

### Walkthrough

- `commit.gpgsign true` and `tag.gpgsign true` sign everything automatically so `-S` is not needed. The commit and the annotated tag `v1.0` are checked with `git verify-commit` and `git verify-tag`; the status `G` in `%G?` means a good signature of a trusted key.
- The commit with Mallory's key is cryptographically correct but has the status `U` (the signature is good, no trust): `verify-commit` prints `No principal matched` and returns code 1. A host will not show the "Verified" badge in such a situation.
- Any change to a signed commit (here `--amend --no-gpg-sign`) creates a new commit without a signature (`N`): the signature protects the content and the parents so `rebase` and `amend` require signing again ([module 12](../12-rewriting-history/basics.en.md)).
- The keys in the example were made only for the experiment; real private keys are not published and are protected with a passphrase or `ssh-agent`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| confirm commit authorship in a team and on a host | commit signing (`commit.gpgsign`) | trusting the name in `git log` |
| confirm a release | a signed tag (`git tag -s`) | an ordinary lightweight tag |
| signing without installing GPG | an SSH signature (`gpg.format ssh`) | GPG if the infrastructure already exists |
| a check in CI | `git verify-commit` + `allowed_signers` | the "Verified" badge by eye |
| protecting secrets | a secret manager, `.gitignore`, scanners | a signature (it does not hide data) |

Comparison with analogues: Two ways to sign: **GPG** (an old standard, trust chains, key expiry and revocation, needs `gpg` installed) and **SSH** (simpler: the same key as for server access is used; trust is set by a list). For teamwork SSH is enough; GPG is chosen when certificates and revocation are needed. Hosts (GitHub, GitLab) verify signatures against the profile keys and show a badge. More in the [advanced theory](advanced.en.md); protecting processes is in the [application security track](../../../application-security/overview.en.md).

## Try it yourself

1. How does the status `U` differ from `N` in `git log --format=%G?`?
2. Why does `git commit --amend` on a signed commit give an unsigned (or re-signed) commit?
3. Is a signature enough to consider a commit safe?

<details>
<summary>Answers</summary>

1. `N` means no signature at all; `U` means a signature exists and is mathematically correct but the key is not in the trusted list (or its validity is unknown).
2. The signature covers the commit's content and the parent hash; after `amend` the commit is new and the old signature does not apply to it. It can be signed again with `-S` or the `commit.gpgsign` setting.
3. No: a signature confirms who the author is and not that the code is safe. Review, tests and branch protection are needed.

</details>

## Beginner mistakes

- ❌ Thinking the author's name in `git log` is proof → ✅ only a signature confirms it.
- ❌ Signing but not configuring `allowed_signers` → ✅ the signature will be "unverified".
- ❌ Losing the private key without revoking → ✅ keep the key protected and have a replacement plan.

## Summary

- The author's name in a commit is not proof; a signature ties a commit to a key.
- SSH signing is configured with `gpg.format ssh`, `user.signingkey`, `gpg.ssh.allowedSignersFile`; `commit.gpgsign true` signs everything.
- `%G?`: `G` good and trusted, `U` good but not trusted, `N` no signature; `verify-commit` returns 0 only for a trusted one.
- The signature is stored in the commit's `gpgsig` header; `amend` and `rebase` create new commits without a signature.
- A signature confirms the author but neither the safety of code nor hides secrets.

**Next:** this was the last basics module: next come the [advanced theory of Git](advanced.en.md) and the [workflows](../08-workflows/basics.en.md) in practice.

## Related materials

- [Advanced](advanced.en.md)
- [11 · Internals](../11-internals/basics.en.md)

## Sources

- [git-commit: -S](https://git-scm.com/docs/git-commit)
- [git-config: gpg.format, user.signingkey, gpg.ssh.allowedSignersFile](https://git-scm.com/docs/git-config)
- [git-verify-commit](https://git-scm.com/docs/git-verify-commit)
- [Pro Git: Signing Your Work](https://git-scm.com/book/en/v2/Git-Tools-Signing-Your-Work)
