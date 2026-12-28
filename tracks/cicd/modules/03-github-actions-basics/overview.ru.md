---
title: "Основы GitHub Actions"
lang: ru
track: cicd
kind: module
doc: overview
slug: 03-github-actions-basics
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Основы GitHub Actions

🌐 **Русский** · [English](overview.en.md)

> GitHub Actions — встроенная в GitHub система CI/CD: workflow в YAML запускаются по событиям репозитория на раннерах GitHub или ваших машинах.

## Коротко

**Workflow** — YAML-файл в `.github/workflows/`. Ключ `on` задаёт **события** (push, pull request, расписание, ручной запуск), `jobs` — **задачи**, которые по умолчанию выполняются параллельно на отдельных **раннерах**. Задача состоит из **шагов**: готовых **actions** (`uses:`) и команд оболочки (`run:`).

## Ключевые идеи

- Workflow берётся из коммита, на котором произошло событие: изменили YAML — изменился конвейер.
- Jobs параллельны; порядок задаёт `needs`, данные между jobs — `outputs` и артефакты.
- Каждый job — чистая машина: файлы между jobs сами не переходят.
- Шаг падает по ненулевому коду выхода; дальше выполняются только шаги с `if: failure()` или `always()`.
- Данные между шагами — через файлы `GITHUB_OUTPUT`, `GITHUB_ENV`, `GITHUB_PATH`.
- Оболочка по умолчанию на Linux — `bash -e` **без** `pipefail`.

## Минимальный пример

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m unittest -v
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | GitHub Actions |
|---|---|
| Код на GitHub, нужен CI/CD | естественный выбор |
| Автоматизация репозитория: метки, релизы, уведомления | да, события GitHub доступны напрямую |
| Код на GitLab или Bitbucket | лучше встроенный CI этих платформ |
| Долгие тяжёлые задачи (часы) | свои раннеры или другая система: job ограничен 6 часами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | workflow, события, jobs и steps, раннеры, actions, логи |
| [2. Продвинутая теория](advanced.ru.md) | граф jobs, outputs, файлы окружения, команды workflow, условия, оболочка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 03-github-actions-basics level 5` |
| 6. Тесты | пока не создан — `/learn cicd 03-github-actions-basics level 6` |

## Связанные материалы

- Раньше: [01 · Что такое CI/CD](../01-what-is-cicd/overview.ru.md), [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)
- Публикация образов: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Оболочка шагов: [Linux: Bash-скрипты](../../../linux/modules/09-bash-scripting/overview.ru.md)
- Дальше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md), [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md), [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md)
- Аналог в GitLab: [12 · GitLab CI/CD](../12-gitlab-ci/overview.ru.md)
- Свои машины для заданий: [16 · Self-hosted раннеры](../16-self-hosted-runners/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
