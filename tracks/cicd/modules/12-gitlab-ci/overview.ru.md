---
title: "GitLab CI/CD"
lang: ru
track: cicd
kind: module
doc: overview
slug: 12-gitlab-ci
part: 2
levels: [1, 2, 3, 4]
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-28
---

# GitLab CI/CD

🌐 **Русский** · [English](overview.en.md)

> Конвейер в GitLab: один файл `.gitlab-ci.yml`, стадии и jobs, правила `rules`, переменные, кэш и артефакты — и чем всё это отличается от GitHub Actions.

## Коротко

GitLab CI/CD встроен в GitLab: пайплайн описывается в `.gitlab-ci.yml` в корне репозитория, jobs выполняет GitLab Runner (на GitLab.com — общие раннеры, можно свои). Jobs группируются в **стадии** (stages): стадии идут по очереди, jobs внутри стадии — параллельно. Когда job попадает в пайплайн, решают **rules**; переиспользование — `extends`, `include` и CI/CD components.

## Ключевые идеи

- Один файл `.gitlab-ci.yml`; разбиение на части — через `include`.
- Порядок по умолчанию задают стадии; `needs` строит граф зависимостей (DAG).
- У job нет steps и actions: только shell-скрипт в контейнере `image`.
- `rules` проверяются по порядку до первого совпадения; `workflow:rules` решают, создавать ли пайплайн вообще.
- Артефакты передаются в следующие стадии автоматически; кэш — только ускорение.
- Секреты — CI/CD variables с флагами masked, protected, hidden.

## Минимальный пример

```yaml
stages: [test]

test:
  image: python:3.12-slim
  script:
    - pip install -r requirements-dev.txt
    - pytest -q
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Выбор |
|---|---|
| Код в GitLab (gitlab.com или свой экземпляр) | GitLab CI/CD |
| Код на GitHub | GitHub Actions ([03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)) |
| Свой сервер, закрытый контур, всё в одном продукте (репозитории, CI, реестр) | self-managed GitLab |
| Нужен маркетплейс готовых шагов | у GitHub больше готовых actions; в GitLab — CI/CD Catalog |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | `.gitlab-ci.yml`, stages, jobs, rules, переменные, кэш и артефакты, сравнение с GitHub Actions |
| [2. Продвинутая теория](advanced.ru.md) | DAG через `needs`, `parallel:matrix`, review apps и окружения, parent-child пайплайны, CI/CD components, OIDC |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 12-gitlab-ci level 5` |
| 6. Тесты | пока не создан — `/learn cicd 12-gitlab-ci level 6` |

## Связанные материалы

- Аналог: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md), [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md), [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md)
- Образы в CI: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
