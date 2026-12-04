---
title: "GitLab CI/CD: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# GitLab CI/CD: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Справочник сверен с документацией GitLab 19.x.

## Справочник

### Ключевые слова

| Ключ | Значения и умолчания |
|---|---|
| `stages` | по умолчанию `.pre`, `build`, `test`, `deploy`, `.post`; job без `stage` — в `test` |
| `when` | `on_success` (по умолчанию), `on_failure`, `always`, `manual`, `delayed` (+ `start_in`), `never` (только в `rules`) |
| `allow_failure` | `true` для `when: manual` на уровне job; `false` для `manual` внутри `rules` и во всех остальных случаях |
| `needs` | до 50 jobs; `[]` — старт при создании пайплайна; `artifacts`, `optional` |
| `dependencies` | без ключа — артефакты всех предыдущих стадий; `[]` — никаких |
| `artifacts.when` | `on_success` (по умолчанию), `on_failure`, `always` |
| `artifacts.expire_in` | по умолчанию — настройка экземпляра; `never` |
| `cache.key` | по умолчанию `default`; `files` — до 10 файлов; `fallback_keys` |
| `cache.policy` | `pull-push` (по умолчанию), `pull`, `push`; до 4 кэшей на job |
| `extends` | до 11 уровней (рекомендуется не больше 3); обратное глубокое слияние по ключам |
| `!reference` | до 10 уровней вложенности в `script`, `before_script`, `after_script` |
| `parallel` | 1–200; `matrix` — не больше 200 комбинаций |
| `retry` | 0 (по умолчанию), 1, 2; `when` (по умолчанию `always`), `exit_codes` |
| `interruptible` | `false` по умолчанию |
| `resource_group` | jobs группы выполняются по одному во всех пайплайнах проекта |
| `environment.action` | `start` (по умолчанию), `prepare`, `stop`, `verify`, `access` |
| `environment.deployment_tier` | `production`, `staging`, `testing`, `development`, `other` |
| `trigger.strategy` | `mirror` (рекомендуется), `depend` (устарел) |
| `workflow:auto_cancel:on_new_commit` | `conservative` (по умолчанию), `interruptible`, `none` |
| `include` | `local`, `project`, `remote`, `template`, `component`; до 150 включений, 30 секунд на разрешение |
| `rules:changes` | до 50 шаблонов; `compare_to` для тегов, расписаний, ручных пайплайнов |
| `only` / `except` | устарели, заменены `rules` |
| `timeout` | проект: по умолчанию 60 минут; job-level `timeout` важнее проектного; при таймауте раннера — меньшее значение |

### Переменные: приоритет и ограничения

- Приоритет (от высшего): переменные запуска пайплайна → проекта → группы → экземпляра → `variables` в `.gitlab-ci.yml` → предопределённые.
- Имя — буквы, цифры, `_`; значение — до 10 000 символов в интерфейсе.
- До 8000 переменных на проект и 30 000 на группу.
- Masked — одна строка, без пробелов, не короче 8 символов; по умолчанию новые переменные создаются masked.
- Предопределённые переменные доступны в разные фазы: pre-pipeline (`CI_COMMIT_BRANCH`, `CI_COMMIT_TAG`, `CI_DEFAULT_BRANCH`) — можно в `rules` и `workflow`; job-only (`CI_JOB_TOKEN`, `CI_REGISTRY_PASSWORD`, `CI_PROJECT_DIR`) — нельзя.
- `CI_COMMIT_BRANCH` нет в MR-пайплайнах и пайплайнах тегов; `CI_COMMIT_TAG` есть только в пайплайнах тегов.

### Исполнители раннера

| Executor | Статус |
|---|---|
| `docker`, `kubernetes`, `docker-autoscaler`, `instance` | основные |
| `shell`, `ssh`, `parallels`, `virtualbox`, `custom` | режим поддержки |
| `docker+machine` | устарел |

## Внутреннее устройство

1. Push или событие MR → GitLab читает `.gitlab-ci.yml` выбранной ревизии, разрешает `include` (до 150, за 30 секунд), применяет `extends` и `!reference`.
2. `workflow:rules`: создавать ли пайплайн. Затем `rules` каждого job — какие jobs попадут в пайплайн и с каким `when`.
3. Строится граф: стадии и рёбра `needs`. Jobs без незавершённых зависимостей становятся `pending`.
4. Раннер с подходящими `tags` опрашивает GitLab, забирает job, получает `CI_JOB_TOKEN`, клонирует репозиторий в `CI_PROJECT_DIR` (например, `/builds/<группа>/<проект>`), восстанавливает кэш, скачивает артефакты зависимостей.
5. `before_script` + `script` в одном shell, затем `after_script` отдельно; загрузка кэша и артефактов; статус — обратно в GitLab.

Job в статусе pending сбрасывается через 24 часа без раннера; job без вывода час — тоже.

## Подвохи

### Каждый job — чистый контейнер

Первая версия пайплайна для `shop` унаследовала в `lint` шаблон `.python`, который ставит только `requirements-dev.txt`, а ruff там нет:

```console
$ docker run … python:3.12-slim sh -c 'pip install -r requirements-dev.txt && ruff check .; echo "lint exit=$?"'
sh: 1: ruff: not found
lint exit=127
```

Установленное в одном job не переходит в другой: каждый job — новый контейнер из `image`. Исправление в примере — `pip install ruff==0.17.6` в самом `lint`; для частых инструментов — свой образ.

### Схема ловит не всё

```yaml
# bad/workflow-manual.yml
workflow:
  rules:
    - if: $CI_COMMIT_TAG
      when: manual

# bad/typo.yml
test:
  script: [pytest]
  artifact:
    paths: [report.xml]

# bad/retry.yml
test:
  script: [pytest]
  retry: 3
```

```console
$ python validate.py bad/*.yml
bad/only-rules.yml: OK
bad/reference.yml: OK
bad/retry.yml: 1 error(s)
  test/retry: 3 is not valid under any of the given schemas
bad/typo.yml: 1 error(s)
  test: Additional properties are not allowed ('artifact' was unexpected)
bad/workflow-manual.yml: 1 error(s)
  workflow/rules/0/when: 'manual' is not one of ['always', 'never']
```

Схема нашла опечатку, недопустимый `when` в `workflow:rules` и `retry` больше 2. Но `only` вместе с `rules` она пропустила:

```yaml
# bad/only-rules.yml
test:
  script: [pytest]
  only: [main]
  rules:
    - if: $CI_COMMIT_BRANCH == "main"
```

> ⚠️ Проверить: отклоняет ли GitLab сочетание `only` и `rules` в одном job и с какой ошибкой — документация 19.x этого не формулирует, а локально GitLab не запускался. В любом случае `only`/`except` устарели: используйте только `rules`.

Окончательная проверка — CI Lint в GitLab или `glab ci lint` (с `--dry-run` — симуляция создания пайплайна).

### `rules:changes` без MR всегда истинно

Для новой ветки или пайплайна без push-события (расписание, кнопка, тег) `changes` всегда истинно — job запускается. Для таких пайплайнов задают `changes:compare_to`.

### Protected-переменная не видна в MR

Переменная с флагом protected доступна только пайплайнам защищённых веток и тегов. MR-пайплайн из feature-ветки её не получит, а MR из форка не получит защищённые ресурсы вообще. Это защита: код из форка может пытаться украсть секреты.

### Правило с `when` последним создаёт два пайплайна

Если последнее правило в `rules` — с `when` (кроме `never`) и без условия, push в ветку с MR запустит job и в branch-, и в MR-пайплайне. Решение — `workflow:rules` из базовой теории.

### Переменные из скрипта в `rules`

Переменные, созданные в скрипте job (dotenv-артефакт), нельзя использовать в `rules`: правила вычисляются при создании пайплайна, до выполнения jobs.

## Компромиссы и альтернативы

- **GitLab CI/CD** — всё в одном продукте (репозиторий, CI, реестр, окружения, security-сканеры), сильные стадии и DAG; меньше готовых шагов, чем actions в GitHub.
- **GitHub Actions** — огромный маркетплейс и экосистема; конфигурация разбита на множество workflow.
- **Jenkins** — максимальная гибкость и плагины; цена — свой сервер и поддержка.
- **Tekton, Argo Workflows** — конвейеры как ресурсы Kubernetes; для платформенных команд.

## Вопросы с собеседований

<details><summary>1. Чем stage отличается от job в GitLab?</summary>

Job — единица работы со своим `script`. Stage — группа jobs: jobs одной стадии идут параллельно, следующая стадия начинается, когда предыдущая успешно завершилась.

→ [basics](basics.ru.md#stages-и-jobs)

</details>

<details><summary>2. Какие стадии есть по умолчанию и куда попадает job без `stage`?</summary>

`.pre`, `build`, `test`, `deploy`, `.post`; job без `stage` попадает в `test`.

→ [expert](expert.ru.md#ключевые-слова)

</details>

<details><summary>3. Как работают `rules`?</summary>

Правила проверяются по порядку до первого совпадения; совпавшее решает, добавить job (и с каким `when`) или нет. Если ни одно не совпало — job не добавляется.

→ [basics](basics.ru.md#rules)

</details>

<details><summary>4. Почему на push в ветку с открытым MR запускаются два пайплайна и как это исправить?</summary>

Один branch pipeline, другой merge request pipeline. В `workflow:rules` не создавать branch pipeline, если для ветки есть открытый MR (`$CI_COMMIT_BRANCH && $CI_OPEN_MERGE_REQUESTS` → `when: never`).

→ [basics](basics.ru.md#workflowrules-и-дублирующиеся-пайплайны)

</details>

<details><summary>5. Чем кэш отличается от артефактов?</summary>

Кэш — ускорение (зависимости), не гарантирован, общий между пайплайнами. Артефакты — результаты job, гарантированно передаются в следующие стадии и доступны для скачивания.

→ [basics](basics.ru.md#кэш-и-артефакты)

</details>

<details><summary>6. Что делает `needs`?</summary>

Строит DAG: job стартует, как только готовы перечисленные jobs, не дожидаясь всей предыдущей стадии. `needs: []` — старт сразу при создании пайплайна.

→ [advanced](advanced.ru.md#dag-через-needs)

</details>

<details><summary>7. Что такое protected и masked переменные?</summary>

Protected доступны только в пайплайнах защищённых веток и тегов. Masked скрываются в логе; требования — одна строка без пробелов, не короче 8 символов. Маскирование — не гарантия защиты.

→ [basics](basics.ru.md#переменные)

</details>

<details><summary>8. Как переиспользовать конфигурацию в GitLab?</summary>

`extends` и скрытые jobs (`.name`), `!reference`, `include` (local, project, remote, template), CI/CD components с `spec:inputs` и версиями, `trigger` для дочерних пайплайнов.

→ [advanced](advanced.ru.md#cicd-components)

</details>

<details><summary>9. Что такое review app?</summary>

Временное окружение на каждый MR: `environment.name: review/$CI_COMMIT_REF_SLUG`, `on_stop` с job остановки и `auto_stop_in`.

→ [advanced](advanced.ru.md#review-apps)

</details>

<details><summary>10. Как запретить параллельные выкладки в одно окружение?</summary>

`resource_group: production` — jobs группы выполняются по одному во всех пайплайнах проекта.

→ [expert](expert.ru.md#ключевые-слова)

</details>

<details><summary>11. Чем `strategy: mirror` отличается от обычного `trigger`?</summary>

Без него триггер-job успешен, как только дочерний пайплайн создан. С `mirror` статус триггер-job повторяет статус дочернего пайплайна; `depend` — устаревший вариант.

→ [advanced](advanced.ru.md#parent-child-пайплайны)

</details>

<details><summary>12. Почему job падает с `ruff: not found`, хотя в другом job ruff был?</summary>

Каждый job — свежий контейнер из `image`; установленное в одном job не переносится в другой. Устанавливать в каждом job (или в `before_script`/`.шаблон`) или собрать свой образ.

→ [expert](expert.ru.md#каждый-job--чистый-контейнер)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Синтаксис workflow](../05-workflow-syntax/expert.ru.md) — выражения и условия в GitHub Actions
- [06 · Секреты и окружения](../06-secrets-and-environments/expert.ru.md)

## Источники

- [GitLab Docs: CI/CD YAML syntax reference](https://docs.gitlab.com/ci/yaml/)
- [GitLab Docs: Deprecated keywords](https://docs.gitlab.com/ci/yaml/deprecated_keywords/)
- [GitLab Docs: CI/CD variables](https://docs.gitlab.com/ci/variables/)
- [GitLab Docs: Predefined CI/CD variables](https://docs.gitlab.com/ci/variables/predefined_variables/)
- [GitLab Docs: Merge request pipelines](https://docs.gitlab.com/ci/pipelines/merge_request_pipelines/)
- [GitLab Docs: Pipeline settings (timeout)](https://docs.gitlab.com/ci/pipelines/settings/)
- [GitLab CLI: glab ci lint](https://docs.gitlab.com/cli/ci/lint/)
- [gitlab-org/gitlab: CI JSON schema](https://gitlab.com/gitlab-org/gitlab/-/blob/master/app/assets/javascripts/editor/schema/ci.json)
