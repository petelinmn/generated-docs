---
title: "act: экспертная теория"
lang: ru
track: cicd
kind: library
doc: expert
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Контекст github локально

`.github/workflows/ctx.yml`:

```yaml
on: push
jobs:
  info:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "actor=${{ github.actor }}"
          echo "repository=${{ github.repository }}"
          echo "ref=${{ github.ref }}"
          echo "token length=${#TOKEN}"
        env:
          TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

```console
$ act push
[ctx.yml/info] ⭐ Run Set up job
[ctx.yml/info]   ✅  Success - Set up job
[ctx.yml/info] ⭐ Run Main echo "actor=nektos/act"
[ctx.yml/info]   | actor=nektos/act
[ctx.yml/info]   | repository=nektos/act
[ctx.yml/info]   | ref=refs/heads/main
[ctx.yml/info]   | token length=0
[ctx.yml/info]   ✅  Success - Main echo "actor=nektos/act"
[ctx.yml/info] ⭐ Run Complete job
[ctx.yml/info]   ✅  Success - Complete job
[ctx.yml/info] 🏁  Job succeeded
```

Значения вычисляются из локального репозитория и значений по умолчанию (`actor` — `nektos/act`), а `GITHUB_TOKEN` пуст, пока вы его не передадите. Шаги, обращающиеся к API GitHub, без токена не заработают.

## Образы и .actrc

`.actrc` содержит по одному флагу на строку:

```text
-P ubuntu-latest=catthehacker/ubuntu:act-latest
--container-architecture linux/amd64
```

| Образ | Характер |
|---|---|
| `node:*-slim` (micro) | маленький, многих инструментов нет |
| `catthehacker/ubuntu:act-*` (medium) | основные инструменты |
| `catthehacker/ubuntu:full-*` | близок к runner GitHub, десятки ГБ |

Файл `.actrc` из самого проекта не получает полного доверия: флаги, дающие доступ к ресурсам хоста, требуют `--trust-project-actrc`. Чужой workflow выполняет произвольный код в Docker — читайте его перед запуском, особенно если монтируется сокет демона.

## Справочник флагов

| Флаг | Назначение |
|---|---|
| `-W путь` | какие workflow читать |
| `-j id` | один job и его зависимости |
| `-P label=image` | образ для `runs-on` |
| `-b` | примонтировать папку вместо копирования |
| `-r` | не удалять контейнеры после успеха |
| `-p=false` | не скачивать образ заново (по умолчанию `--pull` включён) |
| `--artifact-server-path` | включить сервер артефактов |
| `--action-offline-mode` | использовать скачанные действия без обращения к сети |
| `--validate`, `--strict` | проверка workflow по схеме |
| `-w` | перезапускать при изменении файлов |

`-b` даёт шагам право писать в вашу рабочую папку.

## Чего ждать не стоит

- Права `permissions`, правила защиты окружений и подтверждения не применяются.
- OIDC-токен облаку не выдаётся.
- Образ отличается от runner GitHub версиями инструментов.
- Раннеры Windows и macOS в Linux-контейнерах не эмулируются.
- Часть новых возможностей Actions появляется в act с задержкой.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает `act -l`?</summary>

Показывает job без выполнения.

→ [основы](basics.ru.md#посмотреть-что-есть)

</details>

<details><summary>2. Что выполнится при `-j package`?</summary>

Сначала зависимости.

→ [основы](basics.ru.md#пробный-прогон-и-запуск)

</details>

<details><summary>3. Откуда берёт файлы checkout?</summary>

Из локальной папки.

→ [основы](basics.ru.md#один-вариант-матрицы)

</details>

<details><summary>4. Как пропустить шаг локально?</summary>

`if: ${{ !env.ACT }}`.

→ [продвинутая](advanced.ru.md#секреты-переменные-и-act)

</details>

<details><summary>5. Как задать данные pull request?</summary>

JSON и `-e`.

→ [продвинутая](advanced.ru.md#события-и-входы)

</details>

<details><summary>6. Есть ли `GITHUB_TOKEN`?</summary>

Только если передать.

→ [эксперт](expert.ru.md#контекст-github-локально)

</details>

<details><summary>7. Что делает `-b`?</summary>

Монтирует папку, шаги могут в неё писать.

→ [эксперт](expert.ru.md#справочник-флагов)

</details>

<details><summary>8. Проверяются ли `permissions`?</summary>

Нет.

→ [эксперт](expert.ru.md#чего-ждать-не-стоит)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Основы GitHub Actions](../../modules/03-github-actions-basics/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [18 · Метрики и отладка](../../modules/18-metrics-and-troubleshooting/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
