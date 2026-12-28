---
title: "Переиспользование: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Переиспользование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Границы reusable workflow

В примере из [основ](basics.ru.md#reusable-workflow) вызывающий workflow задаёт `env: APP: shop`, а вызываемый печатает `APP=''`:

| Что | Передаётся в вызываемый workflow? |
|---|---|
| `env` уровня workflow | нет |
| `inputs` (`with:`) | да, с проверкой типов |
| Секреты | только явно или `secrets: inherit` |
| `vars` | да — переменные репозитория вызывающего |
| `github` | контекст вызывающего запуска |
| `GITHUB_TOKEN` | да, с правами вызывающего job |
| Файлы рабочей папки | нет: jobs вызываемого workflow стартуют на чистых раннерах |

Обратно данные идут только через `outputs`: `env` и `GITHUB_ENV` вызываемого workflow вызывающему не видны.

## Outputs и матрица

Цепочка: шаг → `jobs.test.outputs.summary` → `on.workflow_call.outputs.summary` → `needs.test.outputs.summary` у вызывающего.

При вызове матрицей output один на все вызовы: побеждает **последний успешно завершившийся** вызов, который задал значение (пустая строка не перетирает предыдущее). В примере это `python 3.13 ok`, но порядок завершения не гарантирован. Если нужны результаты каждой комбинации — артефакты с именем по значению матрицы ([04 · Сборка и тесты в CI](../04-build-and-test/expert.ru.md#одно-имя-артефакта-в-матрице)).

## Секреты и права

```yaml
jobs:
  deploy:
    uses: org/ci-templates/.github/workflows/deploy.yml@v1
    permissions:
      contents: read
      id-token: write
    secrets: inherit
```

- `secrets: inherit` передаёт все секреты, доступные вызывающему (организации, репозитория, окружения), — только в пределах одной организации или enterprise.
- Секрет, существующий только в окружении, можно передать по имени.
- Секреты передаются только непосредственно вызванному workflow; вложенному их передают снова.
- `required: true` у секрета проверяет, что его передали, но не что он непустой.
- Права `GITHUB_TOKEN` вызываемый workflow может только понизить. Если у вызывающего job нет `permissions`, действуют права по умолчанию.

## Ошибки вызова находит actionlint

actionlint читает локальные reusable workflows и проверяет вызов:

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:7:7: input "pyton" is not defined in "./.github/workflows/test-python.yml" reusable workflow. defined input is "python" [workflow-call]
  |
7 |       pyton: "3.13"
  |       ^~~~~~
```

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:5:5: when a reusable workflow is called with "uses", "runs-on" is not available. only following keys are allowed: "name", "uses", "with", "secrets", "needs", "if", and "permissions" in job "test" [syntax-check]
  |
5 |     runs-on: ubuntu-latest
  |     ^~~~~~~~
```

actionlint 1.7.12 перечисляет не все допустимые ключи: по документации у вызывающего job ещё есть `strategy`, `concurrency` и `cache-mode`.

## JavaScript и Docker actions

**JavaScript action** — `action.yml` с `runs.using: node24` (или `node20`) и файлом кода:

```yaml
name: Hello JS
description: Greet from a JavaScript action
inputs:
  who:
    description: Who to greet
    default: world
outputs:
  length:
    description: Length of the greeting
runs:
  using: node24
  main: index.js
```

```javascript
// No dependencies: inputs come from INPUT_* variables, outputs go to the GITHUB_OUTPUT file.
const fs = require("node:fs");

const who = process.env["INPUT_WHO"] || "world";
const greeting = `Hello, ${who}! (node ${process.version})`;
console.log(greeting);
fs.appendFileSync(process.env.GITHUB_OUTPUT, `length=${greeting.length}\n`);
```

Вывод — в примере из [основ](basics.ru.md#composite-action): `Hello, Bob! (node v24.23.0)` и `js output length=27`.

- Inputs приходят в переменных `INPUT_<ИМЯ>` (верхний регистр, пробелы заменены на `_`).
- В реальных actions используют `@actions/core` (`getInput`, `setOutput`, `setFailed`) и собирают код с зависимостями в один файл (`@vercel/ncc`, `esbuild`): раннер не выполняет `npm install`.
- Поддерживаются `pre` и `post` — код до и после job (так `actions/cache` сохраняет кэш).

**Docker action** — `action.yml` с `runs.using: docker`:

```yaml
name: Hello Docker
description: Greet from a Docker container action
inputs:
  who:
    description: Who to greet
    default: world
runs:
  using: docker
  image: Dockerfile
  args:
    - ${{ inputs.who }}
```

```dockerfile
FROM alpine:3.22
COPY entrypoint.sh /entrypoint.sh
ENTRYPOINT ["/entrypoint.sh"]
```

```sh
#!/bin/sh
echo "Hello, $1! (from $(cat /etc/alpine-release))"
```

```console
$ docker build -q -t learn/hello-docker:test .github/actions/hello-docker
$ docker run --rm learn/hello-docker:test Ann
Hello, Ann! (from 3.22.8)
```

Образ собран и запущен вручную тем же способом, что и раннером: `args` из `action.yml` передаются аргументами `ENTRYPOINT`.

| | JavaScript | Docker | Composite |
|---|---|---|---|
| ОС раннера | Linux, Windows, macOS | только Linux | любая (зависит от шагов) |
| Скорость старта | быстро | сборка или скачивание образа | быстро |
| Окружение | Node.js раннера | любое в образе | инструменты раннера |
| Подходит для | логики, API GitHub | своих инструментов и языков | склейки шагов |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Права токена: [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md#права-github_token)
- Dockerfile и ENTRYPOINT: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md)

## Источники

- [GitHub Docs: Reuse workflows — outputs and secrets](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Metadata syntax — runs for JavaScript and Docker actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
- [actions/toolkit — @actions/core](https://github.com/actions/toolkit/tree/main/packages/core)
