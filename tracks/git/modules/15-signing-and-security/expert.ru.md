---
title: "Подписи и безопасность: экспертная теория"
lang: ru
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

# Подписи и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Подпись создаётся над содержимым коммита **без** заголовка `gpgsig`: Git формирует текст объекта, отдаёт его `ssh-keygen -Y sign` (для SSH) или `gpg` (для OpenPGP), а полученный блок вставляет в заголовок `gpgsig` (многострочный, с пробелом в начале продолжения). Поэтому подпись нельзя «перенести» на другой коммит. Для тегов подпись добавляется в конец сообщения тега.

Проверка для SSH выполняется через `ssh-keygen -Y find-principals` и `-Y verify` по файлу `allowed_signers`. Символ состояния `%G?` вычисляется по результату: `G` — подпись верна и ключ доверенный, `U` — подпись верна, но доверия нет (ключ не в списке), `N` — подписи нет, `B` — плохая подпись, `X`/`Y`/`R` — просроченная подпись, просроченный ключ, отозванный ключ, `E` — не удалось проверить.

## Справочник

### Форматы подписи

| `gpg.format` | Инструмент | Доверие |
|---|---|---|
| `openpgp` (по умолчанию) | `gpg` | связка ключей и web of trust |
| `ssh` | `ssh-keygen -Y` | файл `allowed_signers` |
| `x509` | `gpgsm` | сертификаты |

### Команды и параметры

| Что | Действие |
|---|---|
| `commit -S`, `tag -s` | подписать |
| `commit.gpgsign`, `tag.gpgsign` | подписывать автоматически |
| `verify-commit`, `verify-tag`, `tag -v` | проверить |
| `merge --verify-signatures` | проверять при слиянии |
| `log --show-signature` | показать проверку |
| `log --format=%G?` | состояние подписи (`G`, `N`, `U`, `B`, `X`, `Y`, `R`, `E`) |
| `%GS`, `%GK` | подписавший, идентификатор ключа |
| `gpg.ssh.allowedSignersFile` | список доверенных SSH-ключей |
| `transfer.fsckObjects` | проверять объекты при передаче |

## Подвохи

### Подпись есть, доверия нет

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

Состояние `U` легко принять за успех: подпись валидна математически, но ключ посторонний. Проверяйте именно `G`.

### Нет подписи — нет ошибки при обычной проверке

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

`git log` без `--show-signature` и `%G?` ничего не сообщает о подписях. `verify-commit` на неподписанном коммите возвращает ненулевой код, а в CI нужно проверять его.

### `amend` и `rebase` снимают подпись

Подписанный коммит после `rebase` — это новый коммит с новым хешем, и его нужно подписывать снова (`rebase --exec 'git commit --amend --no-edit -S'` или `commit.gpgsign=true`).

### Подпись не защищает от изменения вокруг

Подпись покрывает данный коммит и через родителей — историю до него, но не последующие. Подписанный тег указывает на конкретный коммит.

### Автор и подпись — разные вещи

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

Коммит «forged» с автором Linus и без подписи даёт `N`. Подписанный коммит может иметь любое имя автора: подпись подтверждает ключ, а не имя в поле `author`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| GPG | зрелый, web of trust | сложная настройка |
| SSH-подпись | ключи уже есть, просто | список доверенных ведёте вручную |
| X.509 | корпоративные сертификаты | инфраструктура |
| Sigstore (keyless) | не нужно хранить ключ | зависит от внешней службы |
| Защита веток без подписей | проще | не доказывает автора |

> ⚠️ Проверить: Sigstore/gitsign в этой лаборатории не запускался; сверьтесь с документацией проекта.

## Вопросы с собеседований

**1. Почему имени автора в коммите нельзя доверять?**

<details><summary>Ответ</summary>

`author` и `committer` — произвольный текст, хеш защищает только целостность.

</details>

**2. Где хранится подпись коммита?**

<details><summary>Ответ</summary>

В заголовке `gpgsig` объекта коммита.

</details>

**3. Что означает `%G?` равный `U`?**

<details><summary>Ответ</summary>

Подпись криптографически верна, но ключ не входит в список доверенных.

</details>

**4. Как включить подпись SSH-ключом?**

<details><summary>Ответ</summary>

`gpg.format=ssh`, `user.signingkey=путь.pub`, `gpg.ssh.allowedSignersFile` — для проверки.

</details>

**5. Что делает `merge --verify-signatures`?**

<details><summary>Ответ</summary>

Отказывает в слиянии, если среди сливаемых коммитов есть неподписанные или с плохой подписью.

</details>

**6. Почему `rebase` снимает подпись?**

<details><summary>Ответ</summary>

Создаются новые коммиты с новыми хешами, а подпись относится к содержимому старых.

</details>

**7. Чем подписанный тег лучше лёгкого?**

<details><summary>Ответ</summary>

Он удостоверяет релиз: подпись связывает имя тега и коммит с ключом.

</details>

**8. Гарантирует ли подпись безопасность кода?**

<details><summary>Ответ</summary>

Нет, только то, что коммит создал владелец ключа.

</details>

**9. Подвох: `verify-commit` вернул 0. Достаточно ли это?**

<details><summary>Ответ</summary>

Нужно убедиться, что ключ доверенный (`G`, а не `U`) и что проверка настроена на ваш список.

</details>

**10. Как обезопасить передачу объектов?**

<details><summary>Ответ</summary>

`transfer.fsckObjects=true`, плюс защита веток и обязательные подписи на сервере.

</details>

**11. Что такое `allowed_signers`?**

<details><summary>Ответ</summary>

Файл со строками «принципал ключ» — кому доверяет проверяющий SSH-подписи.

</details>

**12. Можно ли подписать коммит чужим именем?**

<details><summary>Ответ</summary>

Имя в `author` можно указать любое, но подпись покажет настоящий ключ.

</details>

## Шпаргалка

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
git merge --verify-signatures ветка
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · Внутреннее устройство](../11-internals/expert.ru.md)

## Источники

- [git-log: формат %G](https://git-scm.com/docs/git-log)
- [gitformat-signature](https://git-scm.com/docs/gitformat-signature)
- [ssh-keygen: сигнатуры](https://man.openbsd.org/ssh-keygen)
- [git-config: gpg.*](https://git-scm.com/docs/git-config)
