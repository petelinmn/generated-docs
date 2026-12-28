---
title: "Подписи и безопасность: продвинутая теория"
lang: ru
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

# Подписи и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Подписанные теги

```console
$ git tag -s -m "rel" v1 HEAD~1                      # a signed annotated tag
$ git tag -v v1 | head -3
Good "git" signature for ann@example.com with ED25519 key SHA256:Ktut/ulAsgKG3um915YtC7B4CvAFYAe8qITW5Eal9j0
object 4d33df98f60fdf17af6a7bf8c596aa695b77fd27
type commit
```

Подписанный аннотированный тег удостоверяет релиз: `git tag -v` проверяет подпись и показывает объект, на который указывает тег. Это стандартный способ подтверждать версии.

## Автоподпись и проверка при слиянии

```console
$ git merge --no-ff --verify-signatures f -m m       # the branch f has an unsigned commit
fatal: Commit 8cb1257 does not have a GPG signature.
$ git config commit.gpgsign true                     # sign every commit automatically
$ git config tag.gpgsign true
$ git commit -q --allow-empty -m "auto signed"
$ git log -1 --format='%G?'
G
```

- `commit.gpgsign` и `tag.gpgsign` подписывают всё без `-S`.
- `merge --verify-signatures` отказывается сливать ветку с неподписанными коммитами (и проверяет подписи).
- В CI можно проверять подписи командой `git log --format='%H %G?'` или `git verify-commit` для диапазона.

## Доверие к ключам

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

- Подпись «чужим» ключом даёт состояние `U`: криптографически верна, но владелец ключа не в `allowed_signers`. Проверяющий должен считать такой коммит недоверенным.
- Поддельный автор без подписи даёт `N`.

## Безопасная работа с Git

```console
$ git config transfer.fsckObjects true               # check objects on fetch and push
$ git config transfer.fsckObjects
true
```

- `transfer.fsckObjects=true` проверяет целостность объектов при `fetch` и `push`.
- Не запускайте незнакомые хуки и конфигурацию: клонирование репозитория не выполняет хуки, но запуск сборки или скриптов из него — выполняет (см. [10 · Хуки](../10-hooks-and-attributes/advanced.ru.md)).
- Секреты в истории: отзывать и чистить ([12 · Переписывание истории](../12-rewriting-history/advanced.ru.md)).
- Защищайте ветки на сервере: обязательные проверки, запрет принудительной отправки, обязательные подписи.

> ⚠️ Проверить: настройки `safe.directory`, `credential.helper` и защита веток на хостинге в этой лаборатории не проверялись; сверьтесь с документацией Git и вашего хостинга.

## Лучшие практики

- Подписывайте релизные теги и (по возможности) все коммиты в защищённых ветках.
- Храните закрытый ключ в агенте или на аппаратном токене.
- Ведите файл `allowed_signers` в репозитории (или у проверяющего) и пересматривайте его при смене состава.
- Не полагайтесь на подпись как на проверку кода: она отвечает на вопрос «кто», а не «безопасно ли».

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [12 · Переписывание истории](../12-rewriting-history/basics.ru.md)

## Источники

- [git-tag: -s, -v](https://git-scm.com/docs/git-tag)
- [git-merge: --verify-signatures](https://git-scm.com/docs/git-merge)
- [git-config: transfer.fsckObjects](https://git-scm.com/docs/git-config)
- [ssh-keygen: ALLOWED SIGNERS](https://man.openbsd.org/ssh-keygen#ALLOWED_SIGNERS)
