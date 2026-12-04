---
title: "Упражнения: GitLab CI/CD"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# Упражнения: GitLab CI/CD

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Перенос CI с GitHub

**Задача:** перепишите CI проекта `shop` из [модуля 09](../09-quality-gates/basics.ru.md) (ruff и pytest с порогом 90%) в `.gitlab-ci.yml`: стадии `lint` и `test`, кэш pip по `requirements-dev.txt`, JUnit-отчёт, без дублирующихся пайплайнов в MR. Добавьте сборку образа на основной ветке и тегах и ручную выкладку на тег.

**Ожидаемый результат:** `validate.py` — `OK`; скрипты jobs в `python:3.12-slim` проходят.

<details><summary>Подсказка</summary>

`workflow:rules` с `$CI_OPEN_MERGE_REQUESTS`; скрытый job `.python` + `extends`; `rules` с `when: manual`.

</details>

<details><summary>Решение</summary>

```yaml
workflow:
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
    - if: $CI_COMMIT_BRANCH && $CI_OPEN_MERGE_REQUESTS
      when: never
    - if: $CI_COMMIT_BRANCH
    - if: $CI_COMMIT_TAG

stages: [lint, test, build, deploy]

default:
  image: python:3.12-slim
  interruptible: true

variables:
  PIP_CACHE_DIR: "$CI_PROJECT_DIR/.cache/pip"

.python:
  cache:
    key:
      files: [requirements-dev.txt]
    paths: [.cache/pip]
  before_script:
    - pip install -r requirements-dev.txt

lint:
  stage: lint
  script:
    - pip install ruff==0.17.6
    - ruff check .
    - ruff format --check .

test:
  stage: test
  extends: .python
  script:
    - pytest -q --junitxml=report.xml --cov=price --cov-fail-under=90
  artifacts:
    when: always
    reports:
      junit: report.xml
    expire_in: 1 week

build-image:
  stage: build
  image: docker:29-cli
  services: [docker:29-dind]
  variables:
    DOCKER_TLS_CERTDIR: "/certs"
  rules:
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
    - if: $CI_COMMIT_TAG
  script:
    - echo "$CI_REGISTRY_PASSWORD" | docker login -u "$CI_REGISTRY_USER" --password-stdin "$CI_REGISTRY"
    - docker build -t "$CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA" .
    - docker push "$CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA"

deploy-production:
  stage: deploy
  rules:
    - if: $CI_COMMIT_TAG
      when: manual
  environment:
    name: production
    url: https://example.com
  resource_group: production
  script:
    - echo "deploy $CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA"
```

</details>

## 2. 🟡 DAG

**Задача:** монорепозиторий с `api` и `web`: сборка и тест каждой части не ждут другую; линтер стартует сразу и не качает артефакты; выкладка ждёт оба теста и берёт артефакты только `build-api`.

**Ожидаемый результат:** схема — `OK`; `test-api` зависит только от `build-api`.

<details><summary>Подсказка</summary>

`needs`, `needs: []`, `dependencies: []`, `needs:artifacts`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Review apps

**Задача:** выкладка в окружение `review/<ветка>` на каждый MR, если менялись `src/` или `Dockerfile`; ручной job остановки; автоудаление через неделю.

**Ожидаемый результат:** схема — `OK`; у stop-job `environment.action: stop`.

<details><summary>Подсказка</summary>

`$CI_COMMIT_REF_SLUG`, `on_stop`, `auto_stop_in`, `rules:changes`.

</details>

<details><summary>Решение</summary>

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

</details>

## 4. 🔴 Свой компонент

**Задача:** компонент `pytest` со входами `stage` (по умолчанию `test`) и `python_version` (по умолчанию `3.13`) и его подключение версии `1.2.0` с Python 3.12.

**Ожидаемый результат:** обе части проходят схему (у шаблона — часть после `---`).

<details><summary>Подсказка</summary>

`spec:inputs`, `---`, `$[[ inputs.… ]]`, `include: component: …@1.2.0`.

</details>

<details><summary>Решение</summary>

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

```yaml
include:
  - component: $CI_SERVER_FQDN/my-org/ci-components/pytest@1.2.0
    inputs:
      stage: test
      python_version: "3.12"
```

</details>
