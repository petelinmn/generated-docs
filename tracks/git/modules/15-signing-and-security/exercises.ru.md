---
title: "Упражнения: Подписи и безопасность"
lang: ru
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

# Упражнения: Подписи и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Настроить подпись

**Задача:** создайте SSH-ключ и настройте Git на подпись им.

**Ожидаемый результат:** `git config gpg.format` выдаёт `ssh`; задан `user.signingkey`.

<details><summary>Подсказка</summary>

`ssh-keygen -t ed25519`, затем `git config`.

</details>

<details><summary>Решение</summary>

```console
$ ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f k/id         # a key pair for signing
$ git config gpg.format ssh
$ git config user.signingkey /tmp/k/id.pub
$ echo "ann@example.com $(cut -d' ' -f1,2 /tmp/k/id.pub)" > /tmp/k/allowed   # who is trusted
$ git config gpg.ssh.allowedSignersFile /tmp/k/allowed
```

</details>

## 2. 🟡 Подписать и проверить

**Задача:** создайте подписанный и неподписанный коммиты и покажите их состояния.

**Ожидаемый результат:** `G` и `N`; `verify-commit` возвращает 0 и 1.

<details><summary>Подсказка</summary>

`git commit -S` и `git log --format='%h %G?'`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Подписанный тег

**Задача:** создайте подписанный тег и проверьте его.

**Ожидаемый результат:** `Good "git" signature …` и объект, на который указывает тег.

<details><summary>Подсказка</summary>

`git tag -s`, `git tag -v`.

</details>

<details><summary>Решение</summary>

```console
$ git tag -s -m "rel" v1 HEAD~1                      # a signed annotated tag
$ git tag -v v1 | head -3
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
object 4d33df98f60fdf17af6a7bf8c596aa695b77fd27
type commit
```

</details>

## 4. 🔴 Требовать подписи при слиянии

**Задача:** добейтесь отказа слияния ветки с неподписанным коммитом, затем включите автоподпись.

**Ожидаемый результат:** `fatal: … does not have a GPG signature`, затем `%G?` равен `G`.

<details><summary>Подсказка</summary>

`merge --verify-signatures`, `commit.gpgsign`.

</details>

<details><summary>Решение</summary>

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

## 5. 🔴 Чужой ключ и подделанный автор

**Задача:** подпишите коммит ключом, которого нет в `allowed_signers`, и сделайте коммит с чужим именем автора. Сравните состояния.

**Ожидаемый результат:** `U` и `N`.

<details><summary>Подсказка</summary>

Смените `user.signingkey` и задайте `GIT_AUTHOR_NAME`.

</details>

<details><summary>Решение</summary>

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
