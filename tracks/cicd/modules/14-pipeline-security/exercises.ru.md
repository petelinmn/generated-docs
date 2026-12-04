---
title: "Упражнения: Безопасность конвейера"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Упражнения: Безопасность конвейера

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Найти и закрыть инъекцию

**Задача:** напишите workflow на `pull_request`, который благодарит за PR по заголовку, в двух вариантах: уязвимом и безопасном. Подайте в act событие с заголовком, содержащим кавычку и команду.

**Ожидаемый результат:** уязвимый job печатает `INJECTED: running as root…`, безопасный — заголовок целиком; actionlint ругается только на уязвимый.

<details><summary>Подсказка</summary>

`act pull_request -e evil.json`; `env:` в безопасном варианте.

</details>

<details><summary>Решение</summary>

```yaml
name: Greet PR
on: pull_request
permissions:
  contents: read
jobs:
  vulnerable:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: ${{ github.event.pull_request.title }}"
  safe:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: $TITLE"
        env:
          TITLE: ${{ github.event.pull_request.title }}
```

```console
$ act pull_request -e evil.json
[Greet PR/safe      ]   | Thanks for the PR: fix typo"; echo "INJECTED: running as $(id -un) in $PWD"; echo "
[Greet PR/vulnerable]   | Thanks for the PR: fix typo
[Greet PR/vulnerable]   | INJECTED: running as root in /mnt/…/sec
[Greet PR/vulnerable]   |
[Greet PR/vulnerable] 🏁  Job succeeded
[Greet PR/safe      ] 🏁  Job succeeded
```

</details>

## 2. 🟢 Пины и обновления

**Задача:** закрепите `actions/checkout` и `actions/setup-python` по полному SHA с комментарием версии, уберите права по умолчанию и не сохраняйте токен. Настройте Dependabot для actions.

**Ожидаемый результат:** workflow проходит в act, actionlint без замечаний.

<details><summary>Подсказка</summary>

`git ls-remote https://github.com/<action> refs/tags/<версия>`.

</details>

<details><summary>Решение</summary>

```console
$ git ls-remote https://github.com/actions/checkout refs/tags/v7.0.1
3d3c42e5aac5ba805825da76410c181273ba90b1	refs/tags/v7.0.1
$ git ls-remote https://github.com/actions/setup-python refs/tags/v7.1.0
6d4fd22b20465ccc0f7354476588e8df7c9ca0e0	refs/tags/v7.1.0
```

```yaml
name: Pinned
on: push
permissions: {}
jobs:
  test:
    runs-on: ubuntu-latest
    permissions:
      contents: read
    steps:
      - uses: actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1
        with:
          persist-credentials: false
      - uses: actions/setup-python@6d4fd22b20465ccc0f7354476588e8df7c9ca0e0 # v7.1.0
        with:
          python-version: "3.13"
      - run: python --version
```

```yaml
version: 2
updates:
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
```

</details>

## 3. 🟡 Проверка доверительной политики

**Задача:** скрипт, который для набора шаблонов `sub` показывает, какие из claims (выкладка с окружением, push в main, PR, feature-ветка, другой репозиторий организации, чужая организация) они пропускают.

**Ожидаемый результат:** строгий шаблон пропускает 1, `repo:acme*` — все 6.

<details><summary>Подсказка</summary>

`fnmatch.fnmatchcase` ведёт себя как `StringLike` с `*`.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 4. 🔴 Выкладка в AWS без ключей

**Задача:** workflow выкладки на push в `main` с OIDC: права только `id-token: write` и `contents: read`, окружение `production`, роль доверяет только этому окружению этого репозитория.

**Ожидаемый результат:** actionlint без замечаний; `sub` в политике — `repo:acme/shop:environment:production`, `aud` — `sts.amazonaws.com`.

<details><summary>Подсказка</summary>

`aws-actions/configure-aws-credentials@v6` с `role-to-assume` и `aws-region`.

</details>

<details><summary>Решение</summary>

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

Доверительная политика роли:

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

</details>
