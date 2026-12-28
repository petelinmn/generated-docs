---
title: "Переиспользование: reusable workflows и свои actions"
lang: ru
track: cicd
kind: module
doc: overview
slug: 07-reusable-workflows-and-actions
part: 2
levels: [1, 2, 3, 4]
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Переиспользование: reusable workflows и свои actions

🌐 **Русский** · [English](overview.en.md)

> Как перестать копировать одни и те же шаги по десяткам workflow: вынести их в reusable workflow или в свой action.

## Коротко

**Reusable workflow** — workflow с триггером `workflow_call`; его вызывают целым job (`jobs.<id>.uses`), передают `inputs` и секреты и получают `outputs`. **Action** — переиспользуемый шаг (`steps[*].uses`) с файлом `action.yml`: **composite** (набор шагов YAML), **JavaScript** (код на Node.js) или **Docker** (контейнер).

## Ключевые идеи

- Reusable workflow заменяет jobs, action — шаги.
- Вызывающий job с `uses:` не имеет `runs-on` и `steps`.
- `env` вызывающего workflow в вызываемый не передаётся — только `inputs`, секреты, `vars`.
- Секреты передают явно или `secrets: inherit`; права токена можно только понизить.
- В composite action у каждого `run` обязателен `shell`.
- JavaScript action читает `INPUT_*` и пишет в `$GITHUB_OUTPUT`; Docker action работает только на Linux-раннерах.
- Версии закрепляют тегом или SHA: это чужой код в вашем конвейере.

## Минимальный пример

```yaml
# .github/workflows/ci.yml — the caller
name: CI
on: workflow_dispatch
env:
  APP: shop
jobs:
  test:
    strategy:
      matrix:
        python: ["3.12", "3.13"]
    uses: ./.github/workflows/test-python.yml
    with:
      python: ${{ matrix.python }}
    secrets:
      api-token: ${{ secrets.API_TOKEN }}
  report:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "summary=${{ needs.test.outputs.summary }}"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Инструмент |
|---|---|
| Одинаковый конвейер (тесты, сборка, деплой) во многих репозиториях | reusable workflow |
| Повторяющаяся пара шагов внутри job | composite action |
| Логика сложнее пары команд, нужны API GitHub, тесты | JavaScript action |
| Нужен свой набор инструментов или язык | Docker action |
| Шаг используется один раз | обычный `run` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | reusable workflow, composite action, как вызывать и передавать данные |
| [2. Продвинутая теория](advanced.ru.md) | outputs и матрица, секреты, права, JavaScript и Docker actions, версии |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 07-reusable-workflows-and-actions level 5` |
| 6. Тесты | пока не создан — `/learn cicd 07-reusable-workflows-and-actions level 6` |

## Связанные материалы

- Раньше: [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md), [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Docker-образы для Docker actions: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md)
- Переиспользование в GitLab: [12 · GitLab CI/CD](../12-gitlab-ci/overview.ru.md)
- [CI для .NET-приложения](../../recipes/ci-for-dotnet-app/overview.ru.md)
- [Автоматические релизы](../../recipes/automated-releases/overview.ru.md)
