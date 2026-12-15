---
title: "Signing and security: expert"
lang: en
track: git
kind: module
doc: expert
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Signing and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A signature is made over the commit's content **without** the `gpgsig` header: Git builds the object's text, hands it to `ssh-keygen -Y sign` (for SSH) or `gpg` (for OpenPGP), and inserts the resulting block into the `gpgsig` header (multi-line, continuation lines start with a space). That is why a signature cannot be "moved" onto another commit. For tags the signature is appended to the end of the tag message.

SSH verification goes through `ssh-keygen -Y find-principals` and `-Y verify` against the `allowed_signers` file. The `%G?` state letter is computed from the result: `G` a good signature from a trusted key, `U` a good signature with no trust (the key is not in the list), `N` no signature, `B` a bad signature, `X`/`Y`/`R` an expired signature, an expired key, a revoked key, `E` it could not be checked.

## Reference

### Signature formats

| `gpg.format` | Tool | Trust |
|---|---|---|
| `openpgp` (default) | `gpg` | keyring and web of trust |
| `ssh` | `ssh-keygen -Y` | the `allowed_signers` file |
| `x509` | `gpgsm` | certificates |

### Commands and settings

| What | Effect |
|---|---|
| `commit -S`, `tag -s` | sign |
| `commit.gpgsign`, `tag.gpgsign` | sign automatically |
| `verify-commit`, `verify-tag`, `tag -v` | verify |
| `merge --verify-signatures` | verify on merge |
| `log --show-signature` | show the check |
| `log --format=%G?` | signature state (`G`, `N`, `U`, `B`, `X`, `Y`, `R`, `E`) |
| `%GS`, `%GK` | signer, key id |
| `gpg.ssh.allowedSignersFile` | the list of trusted SSH keys |
| `transfer.fsckObjects` | check objects during transfer |

## Gotchas

### A signature without trust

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

State `U` is easy to mistake for success: the signature is mathematically valid, but the key is foreign. Check for `G` specifically.

### No signature, no error in an ordinary check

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

`git log` without `--show-signature` or `%G?` says nothing about signatures. `verify-commit` on an unsigned commit returns a non-zero code, and CI must check it.

### `amend` and `rebase` drop the signature

A signed commit after `rebase` is a new commit with a new hash and must be signed again (`rebase --exec 'git commit --amend --no-edit -S'` or `commit.gpgsign=true`).

### A signature does not protect what surrounds it

A signature covers the given commit and, through parents, the history before it, but not what comes after. A signed tag points at a specific commit.

### Author and signature are different things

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

The "forged" commit with author Linus and no signature gives `N`. A signed commit can carry any author name: the signature confirms the key, not the name in the `author` field.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| GPG | mature, web of trust | complex setup |
| SSH signature | keys already exist, simple | you maintain the trusted list by hand |
| X.509 | corporate certificates | infrastructure |
| Sigstore (keyless) | no key to store | depends on an external service |
| Branch protection without signatures | simpler | does not prove the author |

> ⚠️ Verify: Sigstore/gitsign was not run in this lab; check the project's documentation.

## Interview questions

**1. Why can't the author's name in a commit be trusted?**

<details><summary>Answer</summary>

`author` and `committer` are arbitrary text; the hash protects only integrity.

</details>

**2. Where is a commit's signature stored?**

<details><summary>Answer</summary>

In the `gpgsig` header of the commit object.

</details>

**3. What does `%G?` equal to `U` mean?**

<details><summary>Answer</summary>

The signature is cryptographically valid, but the key is not in the trusted list.

</details>

**4. How do you enable signing with an SSH key?**

<details><summary>Answer</summary>

`gpg.format=ssh`, `user.signingkey=path.pub`, and `gpg.ssh.allowedSignersFile` for verification.

</details>

**5. What does `merge --verify-signatures` do?**

<details><summary>Answer</summary>

It refuses the merge if any merged commit is unsigned or has a bad signature.

</details>

**6. Why does `rebase` drop the signature?**

<details><summary>Answer</summary>

New commits with new hashes are created, while the signature belongs to the old content.

</details>

**7. How is a signed tag better than a lightweight one?**

<details><summary>Answer</summary>

It certifies a release: the signature ties the tag name and the commit to a key.

</details>

**8. Does a signature guarantee code safety?**

<details><summary>Answer</summary>

No, only that the commit was made by the key's owner.

</details>

**9. Gotcha: `verify-commit` returned 0. Is that enough?**

<details><summary>Answer</summary>

You must make sure the key is trusted (`G`, not `U`) and that verification uses your list.

</details>

**10. How do you make object transfer safer?**

<details><summary>Answer</summary>

`transfer.fsckObjects=true`, plus branch protection and required signatures on the server.

</details>

**11. What is `allowed_signers`?**

<details><summary>Answer</summary>

A file of "principal key" lines: whom the verifier of SSH signatures trusts.

</details>

**12. Can a commit be signed under someone else's name?**

<details><summary>Answer</summary>

Any name can be put in `author`, but the signature will show the real key.

</details>

## Cheat sheet

```bash
git config gpg.format ssh
git config user.signingkey ~/.ssh/id_ed25519.pub
git config gpg.ssh.allowedSignersFile ~/.config/git/allowed_signers
git config commit.gpgsign true
git commit -S -m "msg"
git tag -s -m "rel" v1
git verify-commit HEAD
git tag -v v1
git log --format='%h %G? %GS %s'
git merge --verify-signatures branch
```

## Related materials

- [Quiz](quiz.en.md)
- [11 · Internals](../11-internals/expert.en.md)

## Sources

- [git-log: the %G format](https://git-scm.com/docs/git-log)
- [gitformat-signature](https://git-scm.com/docs/gitformat-signature)
- [ssh-keygen: signatures](https://man.openbsd.org/ssh-keygen)
- [git-config: gpg.*](https://git-scm.com/docs/git-config)
