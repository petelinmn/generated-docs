---
title: "Exercises: GitLab CI/CD"
lang: en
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

# Exercises: GitLab CI/CD

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Porting CI from GitHub

**Task:** port the CI of the `shop` project from [module 09](../09-quality-gates/basics.en.md) (ruff and pytest with a 90% threshold) to `.gitlab-ci.yml`: `lint` and `test` stages, a pip cache keyed by `requirements-dev.txt`, a JUnit report, no duplicate pipelines in MRs. Add an image build on the default branch and tags, and a manual deploy on a tag.

**Expected result:** `validate.py` — `OK`; the job scripts pass in `python:3.12-slim`.

<details><summary>Hint</summary>

`workflow:rules` with `$CI_OPEN_MERGE_REQUESTS`; a hidden `.python` job + `extends`; `rules` with `when: manual`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A DAG

**Task:** a monorepo with `api` and `web`: building and testing each part does not wait for the other; the linter starts at once and downloads no artifacts; the deploy waits for both tests and takes artifacts only from `build-api`.

**Expected result:** schema — `OK`; `test-api` depends only on `build-api`.

<details><summary>Hint</summary>

`needs`, `needs: []`, `dependencies: []`, `needs:artifacts`.

</details>

<details><summary>Solution</summary>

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

**Task:** a deploy to the `review/<branch>` environment for every MR if `src/` or `Dockerfile` changed; a manual stop job; auto-removal after a week.

**Expected result:** schema — `OK`; the stop job has `environment.action: stop`.

<details><summary>Hint</summary>

`$CI_COMMIT_REF_SLUG`, `on_stop`, `auto_stop_in`, `rules:changes`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 Your own component

**Task:** a `pytest` component with inputs `stage` (default `test`) and `python_version` (default `3.13`) and including version `1.2.0` with Python 3.12.

**Expected result:** both parts pass the schema (for the template — the part after `---`).

<details><summary>Hint</summary>

`spec:inputs`, `---`, `$[[ inputs.… ]]`, `include: component: …@1.2.0`.

</details>

<details><summary>Solution</summary>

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
