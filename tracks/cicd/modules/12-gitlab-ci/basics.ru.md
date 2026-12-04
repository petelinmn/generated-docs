---
title: "GitLab CI/CD: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# GitLab CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md) и [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md). GitLab в этом модуле не запускался: локальный раннер gitlab-ci-local недоступен в среде генерации. Поэтому каждый `.gitlab-ci.yml` проверен по официальной JSON-схеме GitLab (`ci.json` из репозитория gitlab-org/gitlab, тот же файл использует редактор GitLab), а скрипты jobs запущены в тех же образах через `docker run`. Семантика (какие jobs попадут в пайплайн по `rules`) описана по документации GitLab 19.x. Пример — проект `shop` из модуля 04.

## Где живёт пайплайн

- Файл `.gitlab-ci.yml` в корне репозитория (путь меняется в настройках проекта).
- Пайплайн создаётся на событие: push, merge request, тег, расписание, кнопка, API, триггер; источник — в переменной `$CI_PIPELINE_SOURCE` (`push`, `merge_request_event`, `schedule`, `web`, `api`, `trigger`, …).
- Jobs выполняет **GitLab Runner** — агент на машине или в Kubernetes. Исполнитель (executor) определяет, где идёт job: `docker`, `kubernetes`, `docker-autoscaler`, `instance`; `shell`, `ssh` и другие — в режиме поддержки.
- Редактор пайплайна (Build → Pipeline editor) и CI Lint проверяют синтаксис до коммита; из терминала — `glab ci lint`.

## Stages и jobs

Полный пайплайн для `shop`:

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

- `stages` задаёт порядок: `lint` → `test` → `build` → `deploy`. Jobs одной стадии идут параллельно; следующая стадия начинается, когда все jobs предыдущей успешны.
- Job — любой ключ верхнего уровня, кроме зарезервированных (`stages`, `workflow`, `default`, `variables`, `include`, …). Ключ с точкой (`.python`) — скрытый job: не запускается, используется как шаблон через `extends`.
- `default` копирует `image` и `interruptible` во все jobs, где они не заданы.
- `script` — команды shell; job падает на первой команде с ненулевым кодом.
- `interruptible: true` разрешает GitLab отменить устаревший пайплайн, когда в ту же ветку пришёл новый коммит.

## Rules

`rules` — список условий; проверяются **по порядку до первого совпадения**:

- совпало правило без `when` — job добавляется с `when: on_success`;
- совпало правило с `when: never` — job не добавляется;
- `when: manual` — job ждёт кнопки (`allow_failure: false`, если `manual` задан внутри `rules`);
- ни одно не совпало — job не добавляется.

В примере `build-image` идёт только в основной ветке и на тегах, `deploy-production` — только на теги и вручную. Условия пишутся на переменных: `$CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH`, `$CI_COMMIT_TAG`, `$CI_PIPELINE_SOURCE == "merge_request_event"`. Кроме `if` есть `changes` (изменились файлы) и `exists` (файл есть в репозитории).

## workflow:rules и дублирующиеся пайплайны

`workflow:rules` решают, создавать ли пайплайн вообще; в них `when` бывает только `always` или `never`. Без них push в ветку с открытым merge request создаёт **два** пайплайна: branch pipeline и merge request pipeline. Первые три правила примера — шаблон из документации GitLab:

1. событие MR — пайплайн нужен;
2. push в ветку, для которой открыт MR (`$CI_OPEN_MERGE_REQUESTS`), — не нужен, его заменит MR-пайплайн;
3. прочие push в ветки — нужен.

Четвёртое правило добавляет пайплайны для тегов.

## Переменные

| Вид | Где задаются | Примеры |
|---|---|---|
| Предопределённые | GitLab | `CI_COMMIT_BRANCH`, `CI_COMMIT_TAG`, `CI_COMMIT_SHORT_SHA`, `CI_DEFAULT_BRANCH`, `CI_REGISTRY_IMAGE`, `CI_PROJECT_DIR` |
| В `.gitlab-ci.yml` | `variables:` глобально или в job | `PIP_CACHE_DIR` |
| CI/CD variables проекта, группы, экземпляра | Settings → CI/CD → Variables | секреты, адреса |

Флаги CI/CD variables:

- **Masked** — значение скрывается в логе; требования: одна строка без пробелов, не короче 8 символов. Маскирование не гарантирует, что значение нельзя вытащить.
- **Protected** — переменная доступна только пайплайнам защищённых веток и тегов: MR из feature-ветки её не получит.
- **Hidden** — значение не показывается и в настройках; выбирается только при создании.

`CI_REGISTRY_USER` и `CI_REGISTRY_PASSWORD` дают доступ к реестру проекта на время job (пароль равен `CI_JOB_TOKEN`).

## Кэш и артефакты

| | `cache` | `artifacts` |
|---|---|---|
| Зачем | ускорить (зависимости, `.cache/pip`) | передать результат дальше и сохранить |
| Гарантия | нет: может не найтись | да |
| Между пайплайнами | да, по ключу | нет (только скачать) |
| В следующие стадии | — | скачиваются автоматически |
| Срок | политика раннера | `expire_in` (по умолчанию — настройка экземпляра) |

`cache.key.files` строит ключ из содержимого файлов (до 10): изменился `requirements-dev.txt` — новый кэш. `artifacts:reports:junit` загружается всегда, независимо от результата job, и GitLab показывает упавшие тесты прямо в merge request.

## Проверка

Конфигурация по JSON-схеме GitLab:

```python
# validate.py
"""Validate .gitlab-ci.yml files against GitLab's published JSON schema."""
import json
import sys

import jsonschema
import yaml


class Loader(yaml.SafeLoader):
    pass


# GitLab's custom tag; keep it as a list so the schema sees a plain value
Loader.add_constructor("!reference", lambda loader, node: loader.construct_sequence(node))

schema = json.load(open("schema/ci.json", encoding="utf-8"))
validator = jsonschema.Draft7Validator(schema)
for path in sys.argv[1:]:
    doc = yaml.load(open(path, encoding="utf-8"), Loader=Loader)
    errors = sorted(validator.iter_errors(doc), key=lambda e: list(e.absolute_path))
    print(f"{path}: {'OK' if not errors else f'{len(errors)} error(s)'}")
    for e in errors[:3]:
        where = "/".join(map(str, e.absolute_path)) or "<root>"
        print(f"  {where}: {e.message[:110]}")
```

```console
$ python validate.py .gitlab-ci.yml
.gitlab-ci.yml: OK
```

Скрипты `lint` и `test` в том же образе `python:3.12-slim` (файлы копируются в контейнер, как раннер клонирует репозиторий в `/builds/…`):

```console
$ tar -cf - . | docker run -i --rm python:3.12-slim sh -c 'mkdir -p /builds/shop && cd /builds/shop && tar xf - && …'
== lint
All checks passed!
2 files already formatted
exit=0
== test
....                                                                     [100%]
Name       Stmts   Miss  Cover
------------------------------
price.py       5      0   100%
------------------------------
TOTAL          5      0   100%
Required test coverage of 90% reached. Total coverage: 100.00%
4 passed in 0.04s
report.xml
exit=0
```

## Частые ошибки

- Два пайплайна на каждый push в ветку с MR — нет `workflow:rules`.
- Секрет помечен protected, а job в MR-пайплайне его не видит.
- Ключ с опечаткой (`artifact:`) — схема и CI Lint ловят, YAML-парсер нет.
- Инструмент установлен в одном job и ожидается в другом.
- `when: manual` в `workflow:rules` — там допустимы только `always` и `never`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): DAG, матрица, review apps, components
- Аналог в GitHub Actions: [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md)
- [06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md) — те же идеи в GitHub

## Источники

- [GitLab Docs: CI/CD YAML syntax reference](https://docs.gitlab.com/ci/yaml/)
- [GitLab Docs: Specify when jobs run with rules](https://docs.gitlab.com/ci/jobs/job_rules/)
- [GitLab Docs: workflow — switch between branch and MR pipelines](https://docs.gitlab.com/ci/yaml/workflow/)
- [GitLab Docs: CI/CD variables](https://docs.gitlab.com/ci/variables/)
- [GitLab Docs: Predefined CI/CD variables](https://docs.gitlab.com/ci/variables/predefined_variables/)
- [GitLab Docs: Validate GitLab CI/CD configuration](https://docs.gitlab.com/ci/yaml/lint/)
- [GitLab Runner: Executors](https://docs.gitlab.com/runner/executors/)
