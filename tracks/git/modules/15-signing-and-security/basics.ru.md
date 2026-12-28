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
updated: 2026-12-28
---

# Подписи и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Имя и почта автора в коммите — просто текст: любой может написать `git config user.name "Linus"`. Из [модуля 11](../11-internals/basics.ru.md) известно, что объекты неизменны и адресуются хешем, но хеш не говорит, **кто** создал коммит. К концу модуля читатель умеет:

- настроить подпись коммитов и тегов SSH-ключом;
- проверять подписи (`verify-commit`, `%G?`) и понимать статусы;
- объяснять роль файла `allowed_signers` и разницу между «подписано» и «подписано доверенным»;
- знать, где хранится подпись и почему `rebase` её теряет.

## Модель: печать на документе

**Подпись коммита** — цифровая печать автора. Закрытый ключ (секрет автора) ставит подпись над содержимым коммита; открытый ключ (его публикуют) позволяет любому проверить, что содержимое не менялось и подписано владельцем ключа. Подпись хранится в самом коммите — в заголовке `gpgsig`. Но проверить подпись недостаточно: нужно ещё знать, **кому принадлежит ключ**. Поэтому проверяющий держит список доверенных (`allowed_signers`: «почта — ключ»; на хостингах — ключи, зарегистрированные в профиле). Три результата: подписи нет (`N`), подпись хорошая и ключ доверенный (`G`), подпись хорошая, но ключа в списке нет (`U`).

```mermaid
flowchart LR
  A["author: private key"] -->|"git commit -S"| C["commit with gpgsig header"]
  C --> V["verifier: public key + allowed_signers"]
  V -->|"key in list"| G["G: trusted"]
  V -->|"key not in list"| U["U: signed, not trusted"]
  C -.->|"no signature"| N["N"]
```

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

## Сценарий: доверенная и недоверенная подпись

Подпись сама по себе доказывает только одно: коммит подписан **каким-то** ключом. Доверять ли этому ключу, решает файл `allowed_signers`. В примере есть два ключа: Ани (в списке доверенных) и «Mallory» (нет). Подпись включена для всех коммитов и тегов одной настройкой.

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

### Разбор

- `commit.gpgsign true` и `tag.gpgsign true` подписывают всё автоматически, поэтому `-S` не нужен. Коммит и аннотированный тег `v1.0` проверяются командами `git verify-commit` и `git verify-tag`; статус `G` в `%G?` означает хорошую подпись доверенного ключа.
- Коммит с ключом Mallory криптографически корректен, но статус `U` (подпись хороша, доверия нет): `verify-commit` пишет `No principal matched` и возвращает код 1. Хостинг в такой ситуации не покажет значок «Verified».
- Любое изменение подписанного коммита (в примере `--amend --no-gpg-sign`) создаёт новый коммит без подписи (`N`): подпись защищает содержимое и родителей, поэтому `rebase` и `amend` требуют повторной подписи ([модуль 12](../12-rewriting-history/basics.ru.md)).
- Ключи в примере созданы только для опыта; настоящие закрытые ключи не публикуют и защищают парольной фразой или `ssh-agent`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| подтвердить авторство коммитов в команде и на хостинге | подпись коммитов (`commit.gpgsign`) | доверие к имени в `git log` |
| подтвердить релиз | подписанный тег (`git tag -s`) | обычный лёгкий тег |
| подпись без установки GPG | SSH-подпись (`gpg.format ssh`) | GPG, если уже есть инфраструктура |
| проверка в CI | `git verify-commit` + `allowed_signers` | значок «Verified» на глаз |
| защита секретов | менеджер секретов, `.gitignore`, сканеры | подпись (она не скрывает данные) |

Сравнение с аналогами: Два способа подписи: **GPG** (давний стандарт, цепочки доверия, срок действия и отзыв ключей, требует установки `gpg`) и **SSH** (проще: используется тот же ключ, что и для доступа к серверу; доверие задаётся списком). Для командной работы хватает SSH; GPG выбирают, когда нужны сертификаты и отзыв. Хостинги (GitHub, GitLab) проверяют подпись по ключам профиля и показывают значок. Подробнее — в [продвинутой теории](advanced.ru.md); защита процессов — в [треке о безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Чем статус `U` отличается от `N` в `git log --format=%G?`?
2. Почему `git commit --amend` на подписанном коммите даёт неподписанный (или переподписанный) коммит?
3. Достаточно ли подписи, чтобы считать коммит безопасным?

<details>
<summary>Ответы</summary>

1. `N` — подписи нет вовсе; `U` — подпись есть и математически верна, но ключа нет в списке доверенных (или его срок неизвестен).
2. Подпись покрывает содержимое коммита и хеш родителя; после `amend` коммит новый, и старая подпись к нему не относится. Подписать заново можно `-S` или настройкой `commit.gpgsign`.
3. Нет: подпись подтверждает, кто автор, а не что код безопасен. Нужны ревью, тесты и защита веток.

</details>

## Ошибки новичка

- ❌ Думать, что имя автора в `git log` — доказательство → ✅ его подтверждает только подпись.
- ❌ Подписать, но не настроить `allowed_signers` → ✅ подпись будет «непроверенной».
- ❌ Потерять закрытый ключ без отзыва → ✅ храните ключ защищённо и имейте план замены.

## Итоги

- Имя автора в коммите не доказательство; подпись привязывает коммит к ключу.
- SSH-подпись настраивается: `gpg.format ssh`, `user.signingkey`, `gpg.ssh.allowedSignersFile`; `commit.gpgsign true` подписывает всё.
- `%G?`: `G` — хорошая и доверенная, `U` — хорошая, но не доверенная, `N` — подписи нет; `verify-commit` возвращает 0 только для доверенной.
- Подпись хранится в заголовке `gpgsig` коммита; `amend` и `rebase` создают новые коммиты без подписи.
- Подпись подтверждает автора, но не безопасность кода и не скрывает секреты.

**Дальше:** это был последний модуль основ: дальше — продвинутая теория [Git](advanced.ru.md) и [разбор рабочих процессов](../08-workflows/basics.ru.md) на практике.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Внутреннее устройство](../11-internals/basics.ru.md)

## Источники

- [git-commit: -S](https://git-scm.com/docs/git-commit)
- [git-config: gpg.format, user.signingkey, gpg.ssh.allowedSignersFile](https://git-scm.com/docs/git-config)
- [git-verify-commit](https://git-scm.com/docs/git-verify-commit)
- [Pro Git: Signing Your Work](https://git-scm.com/book/en/v2/Git-Tools-Signing-Your-Work)
