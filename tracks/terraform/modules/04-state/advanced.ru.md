---
title: "State: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Операции

| Команда | Действие |
|---|---|
| `state list`, `state show` | посмотреть |
| `state mv` | переименовать адрес |
| `state rm` | забыть объект, не удаляя |
| `force-unlock ID` | снять зависшую блокировку |

Вместо `mv` и `rm` предпочтительны блоки [`moved` и `removed`](../07-refactoring-and-import/overview.ru.md): они проходят ревью.

## Перенос backend

`terraform init -migrate-state`.

## Защита

Шифрование хранилища, узкий доступ, версионирование для восстановления.

## Частые ошибки

- ❌ `force-unlock`, пока другой запуск ещё идёт.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [State commands](https://developer.hashicorp.com/terraform/cli/state)
- [State locking](https://developer.hashicorp.com/terraform/language/state/locking)
