---
title: "Quality gates: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Quality gates: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow ниже проверены actionlint 1.7.12; CodeQL, dependency review и Dependabot работают только на GitHub и в act не запускались — их проверяют в своём тестовом репозитории.

## SAST с CodeQL

```yaml
name: CodeQL
on:
  push:
    branches: [main]
  pull_request:
  schedule:
    - cron: "0 4 * * 1"
jobs:
  analyze:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      security-events: write
    steps:
      - uses: actions/checkout@v7
      - uses: github/codeql-action/init@v4
        with:
          languages: python
      - uses: github/codeql-action/analyze@v4
```

- `init` создаёт базу данных CodeQL для языка, `analyze` выполняет запросы и загружает результаты (SARIF) во вкладку Security → Code scanning.
- `security-events: write` нужно для загрузки результатов.
- Для компилируемых языков между `init` и `analyze` идёт сборка (`autobuild` или свои команды); для Python, JavaScript/TypeScript и Ruby сборка не нужна.
- Поддерживаемые языки: C/C++, C#, Go, Java/Kotlin, JavaScript/TypeScript, Python, Ruby, Rust, Swift и сами workflow GitHub Actions (`actions`). Идентификаторы — `java-kotlin`, `javascript-typescript`.
- **Default setup** включается в настройках репозитория без YAML; **advanced setup** — свой workflow, как выше, с выбором языков, запросов и расписания.

## Проверка зависимостей в PR

```yaml
name: Dependency review
on: pull_request
permissions:
  contents: read
  pull-requests: write
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/dependency-review-action@v5
        with:
          fail-on-severity: high
          allow-licenses: MIT, Apache-2.0, BSD-3-Clause
          comment-summary-in-pr: on-failure
```

| Вход | Смысл |
|---|---|
| `fail-on-severity` | `low` (по умолчанию), `moderate`, `high`, `critical` — минимальная серьёзность уязвимости для падения |
| `allow-licenses` | разрешённые SPDX-лицензии; несовместим с `deny-licenses` (тот помечен устаревшим) |
| `comment-summary-in-pr` | `always`, `on-failure`, `never` (по умолчанию); нужен `pull-requests: write` |
| `warn-only`, `deny-packages`, `show-openssf-scorecard` | только предупреждать, запретить пакеты, показать OpenSSF Scorecard |

Action сравнивает граф зависимостей базы и головы PR и падает, если PR **добавляет** уязвимую версию или запрещённую лицензию. Доступен для публичных репозиториев и для приватных с лицензией GitHub Advanced Security.

Без Advanced Security аудит делают инструментом экосистемы — например, для Python:

```yaml
- run: pip install pip-audit==2.10.1
- run: pip-audit -r requirements.txt
```

`pip-audit` проверяет зависимости по базе уязвимостей и завершается с ненулевым кодом при находках.

## Dependabot и Renovate

`.github/dependabot.yml`:

```yaml
version: 2
updates:
  - package-ecosystem: pip
    directory: "/"
    schedule:
      interval: weekly
    groups:
      dev-tools:
        patterns: ["pytest*", "ruff"]
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
    cooldown:
      default-days: 7
```

| Ключ | Смысл |
|---|---|
| `version: 2` | обязателен |
| `package-ecosystem` | `pip`, `npm`, `nuget`, `docker`, `github-actions`, … |
| `directory` / `directories` | где искать манифесты |
| `schedule.interval` | `daily`, `weekly`, `monthly`, `cron`, … |
| `groups` | объединить обновления в один PR |
| `cooldown` | не предлагать версии моложе N дней |
| `open-pull-requests-limit` | максимум открытых PR с обновлениями |

- Обновления `github-actions` держат свежими версии actions — в том числе закреплённые по SHA.
- PR от Dependabot запускает CI как обычный PR, но без доступа к обычным секретам (у Dependabot свои).
- **Renovate** — отдельный инструмент (приложение GitHub или self-hosted) с конфигурацией `renovate.json`: много платформ (GitLab, Bitbucket), гибкая группировка и автослияние по правилам.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Права `security-events`, `pull-requests`: [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md#права-github_token)
- Сканирование образов: [Docker: оптимизация и безопасность образа](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)

## Источники

- [GitHub Docs: About code scanning with CodeQL](https://docs.github.com/en/code-security/code-scanning/introduction-to-code-scanning/about-code-scanning-with-codeql)
- [github/codeql-action](https://github.com/github/codeql-action)
- [actions/dependency-review-action](https://github.com/actions/dependency-review-action)
- [GitHub Docs: Dependabot options reference](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)
- [pip-audit](https://pypi.org/project/pip-audit/), [Renovate docs](https://docs.renovatebot.com/)
