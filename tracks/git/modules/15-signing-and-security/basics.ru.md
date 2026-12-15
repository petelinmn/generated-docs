---
title: "Подписи и безопасность: базовая теория"
lang: ru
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

# Подписи и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 (контейнер Ubuntu 26.04) с SSH-подписями; в контейнере есть `ssh-keygen`, а GPG не установлен, поэтому GPG-примеры здесь не запускались.

## Зачем подписи

Кто угодно может сделать коммит от имени `Linus <…>`: Git не проверяет эти поля. Подпись связывает коммит с владельцем ключа. Хостинги показывают значок «Verified», когда подпись проверена по зарегистрированному ключу.

## Настройка SSH-подписи

```console
$ ssh-keygen -q -t ed25519 -N "" -C ann@example.com -f k/id         # a key pair for signing
$ git config gpg.format ssh
$ git config user.signingkey /tmp/k/id.pub
$ echo "ann@example.com $(cut -d' ' -f1,2 /tmp/k/id.pub)" > /tmp/k/allowed   # who is trusted
$ git config gpg.ssh.allowedSignersFile /tmp/k/allowed
```

- `gpg.format ssh` — подписывать SSH-ключом вместо GPG.
- `user.signingkey` — открытый ключ (или путь к нему), по которому Git найдёт закрытый (через `ssh-agent` или рядом лежащий файл).
- `allowed_signers` — файл вида «почта ключ»: кому проверяющий доверяет.

> ⚠️ Проверить: для GPG-подписей (`gpg.format=openpgp`, по умолчанию) нужен установленный `gpg`; команды ниже работают так же, но в этой лаборатории с GPG не запускались.

## Подписать и проверить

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

- `-S` подписывает коммит; без него подписи нет.
- В `git log --format` символ `%G?` показывает состояние: `G` — хорошая подпись, `N` — подписи нет.
- `git verify-commit` возвращает код 0 при верной подписи и 1 при отсутствии.
- `git log --show-signature` печатает проверку рядом с коммитом.

## Где лежит подпись

```console
$ git cat-file -p HEAD~1 | sed -n 1,6p              # the signature is a header of the commit object
tree aaff74984cccd156a469afa7d9ab10e4777beb24
author Ann <ann@example.com> 1796119200 +0000
committer Ann <ann@example.com> 1796119200 +0000
gpgsig -----BEGIN SSH SIGNATURE-----
 U1NIU0lHAAAAAQAAADMAAAALc3NoLWVkMjU1MTkAAAAg9wM5e1SUYVb6nEGCkDkvuyWiRr
 MSx86h9fjetdZ+ESIAAAADZ2l0AAAAAAAAAAZzaGE1MTIAAABTAAAAC3NzaC1lZDI1NTE5
```

Подпись — заголовок `gpgsig` в объекте коммита. Хеш коммита зависит от неё, и любая правка подписанного коммита (даже `amend` или `rebase`) снимает подпись или требует подписать заново.

## Ошибки новичка

- ❌ Думать, что имя автора в `git log` — доказательство → ✅ его подтверждает только подпись.
- ❌ Подписать, но не настроить `allowed_signers` → ✅ подпись будет «непроверенной».
- ❌ Потерять закрытый ключ без отзыва → ✅ храните ключ защищённо и имейте план замены.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Внутреннее устройство](../11-internals/basics.ru.md)

## Источники

- [git-commit: -S](https://git-scm.com/docs/git-commit)
- [git-config: gpg.format, user.signingkey, gpg.ssh.allowedSignersFile](https://git-scm.com/docs/git-config)
- [git-verify-commit](https://git-scm.com/docs/git-verify-commit)
- [Pro Git: Signing Your Work](https://git-scm.com/book/en/v2/Git-Tools-Signing-Your-Work)
