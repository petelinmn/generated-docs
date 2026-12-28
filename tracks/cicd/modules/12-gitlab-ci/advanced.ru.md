---
title: "GitLab CI/CD: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-28
---

# GitLab CI/CD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Все фрагменты проверены JSON-схемой GitLab (`validate.py` из базовой теории; у шаблона компонента проверяется часть после `---`), в GitLab не запускались.

## DAG через needs

По умолчанию стадия ждёт всю предыдущую. `needs` позволяет job стартовать, как только готовы именно его зависимости:

```yaml
stages: [build, test, deploy]

build-api:
  stage: build
  script: [make api]
  artifacts:
    paths: [dist/api]

build-web:
  stage: build
  script: [make web]
  artifacts:
    paths: [dist/web]

test-api:
  stage: test
  needs: [build-api]
  script: [make test-api]

test-web:
  stage: test
  needs: [build-web]
  script: [make test-web]

lint:
  stage: test
  needs: []
  dependencies: []
  script: [make lint]

deploy:
  stage: deploy
  needs:
    - job: test-api
    - job: test-web
    - job: build-api
      artifacts: true
  script: [make deploy]
```

- `test-api` стартует сразу после `build-api`, не дожидаясь `build-web`.
- `needs: []` — `lint` начинается при создании пайплайна; `dependencies: []` — не скачивать артефакты.
- В `needs` — до 50 jobs; можно ссылаться на jobs той же стадии.
- С `needs` job скачивает артефакты только перечисленных jobs (`artifacts: true` по умолчанию), а не всех предыдущих стадий.

## Матрица

```yaml
test:
  image: python:${PYTHON_VERSION}-slim
  parallel:
    matrix:
      - PYTHON_VERSION: ["3.12", "3.13"]
        DB: [postgres, sqlite]
  script:
    - pytest -q
```

`parallel:matrix` создаёт job на каждую комбинацию (здесь 4: `test: [3.12, postgres]` и т. д.), не больше 200 комбинаций. Простое `parallel: N` (1–200) запускает N одинаковых копий с `CI_NODE_INDEX` и `CI_NODE_TOTAL` — для разбиения тестов. Переменные матрицы доступны в `script`, `rules`, `tags` и, как в примере документации, в `image`.

## Review apps

Временное окружение на каждый merge request:

```yaml
deploy-review:
  stage: deploy
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
      changes: [src/**/*, Dockerfile]
  script: [./deploy.sh "review-$CI_COMMIT_REF_SLUG"]
  environment:
    name: review/$CI_COMMIT_REF_SLUG
    url: https://$CI_COMMIT_REF_SLUG.review.example.com
    on_stop: stop-review
    auto_stop_in: 1 week

stop-review:
  stage: deploy
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
      when: manual
  script: [./teardown.sh "review-$CI_COMMIT_REF_SLUG"]
  environment:
    name: review/$CI_COMMIT_REF_SLUG
    action: stop
```

- `environment.name` с `$CI_COMMIT_REF_SLUG` (имя ветки в нижнем регистре, до 63 байт, не буквы и цифры заменены на `-`) — своё окружение на ветку.
- `on_stop` указывает job, который удаляет окружение; у него `environment.action: stop`. GitLab запускает его при удалении ветки или по `auto_stop_in`.
- `rules:changes` — выкладывать review, только если менялся код. Для новой ветки без MR `changes` всегда истинно.

## Parent-child пайплайны

Монорепозиторий: у каждой части свой файл, родитель запускает их по изменениям.

```yaml
api:
  trigger:
    include: api/.gitlab-ci.yml
    strategy: mirror
  rules:
    - changes: [api/**/*]

web:
  trigger:
    include: web/.gitlab-ci.yml
    strategy: mirror
  rules:
    - changes: [web/**/*]
```

- `trigger:include` — дочерний пайплайн из файла этого же проекта; `trigger:project` — пайплайн другого проекта (multi-project).
- `strategy: mirror` — статус триггер-job повторяет статус дочернего пайплайна (иначе он успешен сразу после создания). `strategy: depend` — устаревший вариант.

## CI/CD components

Component — переиспользуемая единица конфигурации с входными параметрами и версией. Шаблон (`templates/pytest.yml` в проекте компонентов):

```yaml
spec:
  inputs:
    stage:
      default: test
    python_version:
      default: "3.13"
---
pytest:
  stage: $[[ inputs.stage ]]
  image: python:$[[ inputs.python_version ]]-slim
  script:
    - pip install -r requirements-dev.txt
    - pytest -q
```

Использование:

```yaml
include:
  - component: $CI_SERVER_FQDN/my-org/ci-components/pytest@1.2.0
    inputs:
      stage: test
      python_version: "3.12"
```

- `spec:inputs` — параметры с `default`; в конфигурации — `$[[ inputs.name ]]`.
- Версия после `@`: SHA коммита, тег (рекомендуется semver), ветка, `~latest` или частичная версия (`1`, `1.2`).
- Компоненты публикуются в CI/CD Catalog — аналог Marketplace actions; до 100 компонентов на проект.
- Проще: `include: local/project/remote/template` + `extends`; `!reference [.setup, script]` вставляет кусок другого job:

```yaml
.setup:
  script:
    - pip install -r requirements-dev.txt
test:
  script:
    - !reference [.setup, script]
    - pytest -q
```

## OIDC

Как `id-token: write` в GitHub (подробно — в [14 · Безопасность конвейера](../14-pipeline-security/advanced.ru.md#oidc-вместо-ключей)), GitLab выдаёт job подписанный JWT:

```yaml
deploy:
  id_tokens:
    CLOUD_ID_TOKEN:
      aud: https://iam.example.com
  script:
    - ./login-with-oidc.sh "$CLOUD_ID_TOKEN"
```

`aud` обязателен — облако проверяет, что токен выписан для него. Долгоживущие ключи облака в переменных больше не нужны.

## Сравнение с GitHub Actions

| GitHub Actions | GitLab CI/CD |
|---|---|
| `.github/workflows/*.yml` (много файлов) | один `.gitlab-ci.yml` (+ `include`) |
| workflow run | pipeline |
| job, `runs-on` | job, `image` + `tags` раннера |
| step `uses:` / `run:` | только `script:` (+ `before_script`, `after_script`); переиспользование — `include`, `extends`, components |
| `needs` | `stages` по умолчанию; `needs` для DAG |
| `on:` | `workflow:rules` и `rules` с `$CI_PIPELINE_SOURCE` |
| `if:` у job | `rules: - if:` |
| `strategy.matrix` | `parallel:matrix` |
| `actions/cache` | `cache:` |
| `upload-artifact` / `download-artifact` | `artifacts:`; следующие стадии скачивают автоматически |
| `services:` | `services:` (+ `alias`) |
| `secrets.*`, `vars.*` | CI/CD variables (masked, protected, hidden) |
| `environment:` | `environment:` (+ `on_stop`, `auto_stop_in`) |
| `concurrency` | `resource_group`, `interruptible` |
| reusable workflow, composite action | `include`, CI/CD components, `trigger` |
| `GITHUB_TOKEN` | `CI_JOB_TOKEN` |
| OIDC `id-token: write` | `id_tokens:` с `aud` |

## Best practices

- `workflow:rules` в каждом проекте — без дублирующихся пайплайнов.
- Общие шаблоны — в components с версиями, а не копированием.
- `needs` для независимых веток пайплайна; `interruptible` для отмены устаревших.
- Секреты — protected и masked; выкладка — `resource_group` и окружения с защитой.
- `rules` вместо устаревших `only`/`except`.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [07 · Переиспользование](../07-reusable-workflows-and-actions/overview.ru.md) — reusable workflows и actions в GitHub
- [11 · Стратегии развёртывания](../11-deployment-strategies/advanced.ru.md) — review apps как временные окружения

## Источники

- [GitLab Docs: needs](https://docs.gitlab.com/ci/yaml/#needs)
- [GitLab Docs: parallel:matrix](https://docs.gitlab.com/ci/yaml/#parallelmatrix)
- [GitLab Docs: environment](https://docs.gitlab.com/ci/yaml/#environment)
- [GitLab Docs: trigger](https://docs.gitlab.com/ci/yaml/#trigger)
- [GitLab Docs: CI/CD components](https://docs.gitlab.com/ci/components/)
- [GitLab Docs: Optimize GitLab CI/CD configuration files (!reference)](https://docs.gitlab.com/ci/yaml/yaml_optimization/)
- [GitLab Docs: id_tokens](https://docs.gitlab.com/ci/yaml/#id_tokens)
