---
title: "Подписи и безопасность"
lang: ru
track: git
kind: module
doc: overview
slug: 15-signing-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Подписи и безопасность

🌐 **Русский** · [English](overview.en.md)

> Модуль: как доказать, кто автор коммита или тега, и как проверять подписи; основы безопасной работы с Git.

## Коротко

Поля автора и коммиттера в Git — просто текст: любой может написать чужое имя (см. [11 · Внутреннее устройство](../11-internals/overview.ru.md)). Хеш гарантирует целостность, но не подлинность. **Подпись** добавляет подлинность: коммит или тег подписывается закрытым ключом, а проверяющий сверяет подпись с открытым ключом из списка доверенных. Git поддерживает подписи GPG, SSH и X.509; чаще всего удобнее SSH-ключи, которые у разработчика уже есть.

## Ключевые идеи

- Подпись хранится в самом объекте коммита (заголовок `gpgsig`), поэтому изменить подписанный коммит нельзя незаметно.
- Для SSH-подписей: `gpg.format=ssh`, `user.signingkey` и файл `allowed_signers` со списком доверенных ключей.
- Состояние подписи видно по коду: `G` (верна), `N` (нет подписи), `U` (подпись верна, но ключ не доверенный), `B` (плохая).
- `commit.gpgsign` и `tag.gpgsign` подписывают всё автоматически; `merge --verify-signatures` отказывает при неподписанных коммитах.
- Подпись подтверждает владельца ключа, а не безопасность кода и не поддельность автора в других полях.
- Ключ нужно защищать и уметь отзывать; сервер (хостинг) показывает «Verified» только для известных ему ключей.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| Релизные теги | подписывать всегда |
| Репозиторий с требованием происхождения (supply chain) | подписывать коммиты и проверять в CI |
| Личный репозиторий | по желанию |
| Нужно доказать, что секрет не утёк | подписи не помогают: чистят историю |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | зачем подписи, настройка SSH-подписи, проверка |
| [2. Продвинутая теория](advanced.ru.md) | подписанные теги, `--verify-signatures`, автоподпись, доверие, безопасная работа |
| [3. Экспертная теория](expert.ru.md) | справочник, формат подписи, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 15-signing-and-security level 5` |
| 6. Тесты | пока не созданы — `/learn git 15-signing-and-security level 6` |

## Связанные материалы

- Раньше: [10 · Хуки и атрибуты](../10-hooks-and-attributes/overview.ru.md), [11 · Внутреннее устройство](../11-internals/overview.ru.md), [12 · Переписывание истории](../12-rewriting-history/overview.ru.md)
- Безопасность: [Безопасность приложений: секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
