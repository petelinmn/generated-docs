---
title: "Упражнения: Секреты и окружения"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Упражнения: Секреты и окружения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Секрет и переменная

**Задача:** workflow для окружения `staging`: печатает переменную `REGION`, использует секрет `API_TOKEN` через `env`, печатает его длину и выполняет шаг «token is configured» только при наличии секрета.

**Ожидаемый результат:** `region=eu-west`, `token: ***`, `length: 12`, `token is configured`.

<details><summary>Подсказка</summary>

`act --secret … --var …`; флаг `HAS_TOKEN` в `env` job.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Замаскировать производное значение

**Задача:** шаг вычисляет base64 от секрета и печатает его так, чтобы в логе оказались звёздочки.

**Ожидаемый результат:** `base64: ***`.

<details><summary>Подсказка</summary>

`::add-mask::` до первого вывода.

</details>

<details><summary>Решение</summary>

```yaml
name: Mask
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - name: Mask a derived value
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          ENCODED=$(printf %s "$API_TOKEN" | base64)
          echo "::add-mask::$ENCODED"
          echo "base64: $ENCODED"
```

</details>

## 3. 🟡 Минимальные права

**Задача:** workflow на теги `v*`: job `test` только читает код, job `release` после него создаёт релиз через `gh` и разворачивается в окружение `production` с URL.

**Ожидаемый результат:** actionlint без замечаний; право `contents: write` есть только у `release`.

<details><summary>Подсказка</summary>

`permissions` на уровне workflow и job, `environment.name` и `environment.url`, `GH_TOKEN: ${{ github.token }}`.

</details>

<details><summary>Решение</summary>

```yaml
name: Release
on:
  push:
    tags: ["v*"]
permissions:
  contents: read
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo "tests"
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
    environment:
      name: production
      url: https://example.com
    steps:
      - uses: actions/checkout@v7
      - env:
          GH_TOKEN: ${{ github.token }}
        run: gh release create "$GITHUB_REF_NAME" --generate-notes
```

</details>

## 4. 🔴 Понятная ошибка вместо пустого секрета

**Задача:** если секрет `API_TOKEN` не задан, job должен сразу упасть с аннотацией-ошибкой, а не развернуть приложение с пустым токеном.

**Ожидаемый результат:** без секрета — `::error::` и красный job; с секретом — сообщение о развёртывании с длиной токена.

<details><summary>Подсказка</summary>

Несуществующий секрет — пустая строка; проверяйте флаг в `env`.

</details>

<details><summary>Решение</summary>

```yaml
name: Check secrets
on: workflow_dispatch
jobs:
  deploy:
    runs-on: ubuntu-latest
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - if: env.HAS_TOKEN != 'true'
        run: |
          echo "::error::API_TOKEN is not configured"
          exit 1
      - env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: echo "deploying with a token of length ${#API_TOKEN}"
```

Без секрета: `::error::API_TOKEN is not configured` и красный job; с `--secret API_TOKEN=s3cr3t-value` — `deploying with a token of length 12`.

</details>
