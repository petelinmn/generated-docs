---
title: "Безопасность конвейера: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Безопасность конвейера: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow этого уровня проверены actionlint 1.7.12; OIDC и `pull_request_target` в act не воспроизводятся (нет настоящего GitHub и облака) — поведение по документации GitHub. Сопоставление `sub` с доверительной политикой проверено скриптом.

## OIDC вместо ключей

Вместо `AWS_ACCESS_KEY_ID` в секретах job запрашивает у GitHub подписанный JWT и обменивает его на временные учётные данные облака:

```yaml
name: Deploy
on:
  push:
    branches: [main]
permissions: {}
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: production
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: aws-actions/configure-aws-credentials@v6
        with:
          role-to-assume: arn:aws:iam::123456789012:role/shop-deploy
          aws-region: eu-central-1
      - run: aws sts get-caller-identity
```

1. `id-token: write` разрешает job получить JWT; издатель — `https://token.actions.githubusercontent.com`.
2. `configure-aws-credentials` отправляет токен в AWS STS вместе с ARN роли.
3. AWS проверяет подпись и условия доверительной политики роли и выдаёт временные ключи, действующие в пределах job.

Основные claims токена:

| Claim | Пример |
|---|---|
| `sub` | `repo:acme/shop:environment:production` |
| `aud` | по умолчанию — URL владельца репозитория; action AWS запрашивает `sts.amazonaws.com` |
| `repository`, `repository_owner`, `repository_id` | `acme/shop`, `acme`, числовой id |
| `ref`, `environment`, `event_name` | `refs/heads/main`, `production`, `push` |
| `job_workflow_ref` | какой reusable workflow выполняется |

Формат `sub` зависит от события: при `environment` — `repo:ORG/REPO:environment:NAME`; для PR без окружения — `repo:ORG/REPO:pull_request`; иначе — `repo:ORG/REPO:ref:refs/heads/BRANCH` или `…:ref:refs/tags/TAG`.

## Доверительная политика

```json
{
  "Effect": "Allow",
  "Principal": {"Federated": "arn:aws:iam::123456789012:oidc-provider/token.actions.githubusercontent.com"},
  "Action": "sts:AssumeRoleWithWebIdentity",
  "Condition": {
    "StringEquals": {
      "token.actions.githubusercontent.com:aud": "sts.amazonaws.com",
      "token.actions.githubusercontent.com:sub": "repo:acme/shop:environment:production"
    }
  }
}
```

Главная ошибка — слишком широкий `sub`. Проверка шаблонов на наборе claims:

```python
# oidc_trust.py
"""How a cloud trust policy matches GitHub OIDC `sub` claims (StringLike-style wildcards)."""
from fnmatch import fnmatchcase

CLAIMS = {
    "deploy job, environment production": "repo:acme/shop:environment:production",
    "push to main, no environment": "repo:acme/shop:ref:refs/heads/main",
    "pull request": "repo:acme/shop:pull_request",
    "feature branch": "repo:acme/shop:ref:refs/heads/feature/x",
    "another repo in the org": "repo:acme/scratch:ref:refs/heads/main",
    "attacker's repo": "repo:acme-evil/shop:environment:production",
}
POLICIES = {
    "repo:acme/shop:environment:production": "strict",
    "repo:acme/shop:*": "any ref of the repo",
    "repo:acme/*": "whole org",
    "repo:acme*": "typo: missing slash",
}

for pattern, label in POLICIES.items():
    allowed = [who for who, sub in CLAIMS.items() if fnmatchcase(sub, pattern)]
    print(f"{pattern:42} ({label}): {len(allowed)} allowed")
    for who in allowed:
        print(f"    - {who}")
```

```console
$ python oidc_trust.py
repo:acme/shop:environment:production      (strict): 1 allowed
    - deploy job, environment production
repo:acme/shop:*                           (any ref of the repo): 4 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
repo:acme/*                                (whole org): 5 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
    - another repo in the org
repo:acme*                                 (typo: missing slash): 6 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
    - another repo in the org
    - attacker's repo
```

- Точный `sub` с окружением пускает только job выкладки — а на окружение уже повешены обязательные проверяющие.
- `repo:acme/shop:*` пускает и PR, и любую ветку: любой, кто может открыть PR в репозиторий, получает роль.
- `repo:acme*` без косой черты совпадает с чужой организацией `acme-evil`.

## pull_request_target

Событие для PR, которое выполняется **в контексте базового репозитория**: workflow берётся из основной ветки, job получает секреты и `GITHUB_TOKEN` базового репозитория. Задумано для действий над метаданными PR — меток, комментариев:

```yaml
name: Label PR
on: pull_request_target
permissions:
  pull-requests: write
jobs:
  label:
    runs-on: ubuntu-latest
    steps:
      # No checkout of the PR code: only metadata is used, so secrets stay safe
      - run: gh pr edit "$PR" --repo "$GITHUB_REPOSITORY" --add-label needs-review
        env:
          GH_TOKEN: ${{ github.token }}
          PR: ${{ github.event.pull_request.number }}
```

Опасный вариант — «pwn request»: checkout и запуск кода PR с секретами:

```yaml
name: Test PR (dangerous)
on: pull_request_target
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
        with:
          ref: ${{ github.event.pull_request.head.sha }}
          allow-unsafe-pr-checkout: true
      - run: npm ci && npm test
        env:
          NPM_TOKEN: ${{ secrets.NPM_TOKEN }}
```

`npm ci` выполнит `postinstall` из `package.json` автора PR — с `NPM_TOKEN` и токеном на запись. `actions/checkout` v7 по умолчанию отказывается выгружать код PR из форка при `pull_request_target` и `workflow_run`; `allow-unsafe-pr-checkout: true` в примере отключает эту защиту.

Безопасная схема для «собрать PR и прокомментировать результат»:

1. `pull_request` (без секретов) собирает и тестирует, кладёт результат в артефакт.
2. `workflow_run` (с правами) скачивает артефакт и пишет комментарий, обращаясь с содержимым артефакта **как с данными**: не выполняет его и не подставляет в `run`.

## persist-credentials

`actions/checkout` по умолчанию (`persist-credentials: true`) сохраняет токен, чтобы последующие `git push` работали. С v6 он хранится в отдельном файле в `$RUNNER_TEMP`, а не в `.git/config`. Если job не пушит — `persist-credentials: false`: меньше шансов, что токен попадёт в артефакт или достанется следующему шагу.

## Политики организации

| Настройка | Что даёт |
|---|---|
| Разрешённые actions | только свои, от GitHub, проверенных авторов или по списку; `!` в шаблоне блокирует |
| Require actions to be pinned to a full-length commit SHA | workflow с тегами не запускаются |
| Права `GITHUB_TOKEN` по умолчанию | restricted (чтение) вместо permissive |
| Одобрение запусков из форков | для новых участников, первых участников или всех внешних |
| Allow GitHub Actions to create and approve pull requests | выключено — workflow не одобряет PR сам себе |

## Best practices

- Недоверенные значения — только через `env`; лучше — через action с входами вместо inline-скрипта.
- `permissions: {}` на workflow, права на job.
- Actions по SHA + Dependabot; свои reusable workflows — тоже по SHA или тегу своего репозитория.
- OIDC с `sub`, привязанным к окружению; окружение защищено проверяющими.
- `pull_request` для проверок; `pull_request_target` — только для метаданных.
- Статический анализ workflow в CI: actionlint, zizmor.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [07 · Переиспользование](../07-reusable-workflows-and-actions/advanced.ru.md) — права и секреты reusable workflows
- [10 · Релизы и версии](../10-releases-and-versioning/advanced.ru.md#публикация-в-pypi-без-токена) — trusted publishing тоже на OIDC
- [12 · GitLab CI/CD](../12-gitlab-ci/advanced.ru.md#oidc) — `id_tokens` в GitLab

## Источники

- [GitHub Docs: OpenID Connect](https://docs.github.com/en/actions/concepts/security/openid-connect)
- [GitHub Docs: OIDC reference](https://docs.github.com/en/actions/reference/security/oidc)
- [GitHub Docs: Securely using pull_request_target](https://docs.github.com/en/actions/reference/security/securely-using-pull_request_target)
- [GitHub Security Lab: Preventing pwn requests](https://securitylab.github.com/resources/github-actions-preventing-pwn-requests/)
- [aws-actions/configure-aws-credentials](https://github.com/aws-actions/configure-aws-credentials)
- [actions/checkout](https://github.com/actions/checkout)
