---
title: "Секреты и окружения: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Секреты и окружения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. В act секреты и переменные передаются флагами `--secret` и `--var`, окружения и их защита не эмулируются.

## Секреты и переменные

| | Секрет (`secrets`) | Переменная (`vars`) |
|---|---|---|
| Хранение | зашифрован, значение после сохранения не показывается | открытым текстом |
| В логах | маскируется `***` | печатается как есть |
| В `if` | недоступен | доступна |
| Уровни | организация, репозиторий, окружение | организация, репозиторий, окружение |
| Где задать | Settings → Secrets and variables → Actions или `gh secret set` | там же или `gh variable set` |

```yaml
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
```

```console
$ act workflow_dispatch -W .github/workflows/secrets.yml --secret API_TOKEN=s3cr3t-value --var REGION=eu-west
[Secrets/deploy]   | region=eu-west
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 12
[Secrets/deploy]   | base64: czNjcjN0LXZhbHVl
[Secrets/deploy]   | token is configured
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

- `token: ***` — точное значение секрета замаскировано.
- `length: 12` — длина и прочие свойства не секретны.
- `base64: czNjcjN0LXZhbHVl` — **утечка**: преобразованный секрет не маскируется, его легко декодировать. Как защищаться — в [продвинутой теории](advanced.ru.md#пределы-маскирования).
- `missing secret is ''` — несуществующий секрет даёт пустую строку без ошибки.
- `HAS_TOKEN` — флаг наличия секрета для условий (секрет в `if` использовать нельзя).

Правило передачи: секрет — в `env` шага, в скрипте — переменная оболочки (`"$API_TOKEN"` в кавычках). Подстановка `${{ secrets.X }}` прямо в `run` вставляет значение в текст скрипта.

## Имена секретов и переменных

- Только латинские буквы, цифры и `_`, без пробелов.
- Не начинаются с `GITHUB_` и с цифры.
- Регистр не важен: GitHub хранит имена секретов в верхнем регистре.

## Окружения

```yaml
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment:
      name: production
      url: https://example.com
```

Окружение задаётся в Settings → Environments. У него есть:

| Что | Зачем |
|---|---|
| Секреты и переменные окружения | разные значения для `staging` и `production` под одним именем |
| Required reviewers | job ждёт одобрения человека |
| Wait timer | задержка перед запуском job |
| Deployment branches and tags | из каких веток и тегов можно разворачивать |
| `url` | ссылка на развёрнутое приложение в интерфейсе запуска |

Для приватных репозиториев на плане GitHub Free окружения недоступны (на Pro и Team — доступны, но required reviewers и wait timer — только в публичных репозиториях).

## Права GITHUB_TOKEN

Для каждого job GitHub создаёт `GITHUB_TOKEN` (`${{ secrets.GITHUB_TOKEN }}` или `${{ github.token }}`). Его права задают явно, по принципу минимальных привилегий:

```yaml
permissions:
  contents: read
```

Подробно — в [продвинутой теории](advanced.ru.md#права-github_token).

## Типичные ошибки новичков

- ❌ Секрет в YAML или в коде → ✅ только в Secrets.
- ❌ `run: deploy --token ${{ secrets.TOKEN }}` → ✅ `env: TOKEN: …` и `"$TOKEN"`.
- ❌ Печатать секрет «для отладки» в изменённом виде → ✅ печатать только факт наличия или длину.
- ❌ Не задавать `permissions` → ✅ права токена зависят от настроек репозитория и могут быть шире нужного.
- ❌ Ждать секреты в PR из форка → ✅ их там нет by design.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Секреты в Kubernetes: [ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)

## Источники

- [GitHub Docs: Using secrets in GitHub Actions](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
- [GitHub Docs: Secrets reference](https://docs.github.com/en/actions/reference/security/secrets)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [GitHub Docs: Managing environments for deployment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
