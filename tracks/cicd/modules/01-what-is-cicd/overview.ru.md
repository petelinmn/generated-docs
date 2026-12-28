---
title: "Что такое CI/CD"
lang: ru
track: cicd
kind: module
doc: overview
slug: 01-what-is-cicd
part: 1
levels: [1, 2, 3, 4]
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Что такое CI/CD

🌐 **Русский** · [English](overview.en.md)

> CI/CD — привычка автоматически собирать, проверять и доставлять каждое изменение кода, чтобы ошибки находились за минуты, а выпуск был скучной рутиной.

## Коротко

**Непрерывная интеграция** (continuous integration, CI) — каждый коммит и pull request автоматически собирается и проверяется тестами. **Непрерывная доставка** (continuous delivery) — каждая успешная сборка готова к выпуску, выпуск — одна кнопка. **Непрерывное развёртывание** (continuous deployment) — выпуск без ручного шага. Шаги описывают **конвейером** (pipeline) в файле рядом с кодом.

## Ключевые идеи

- **Конвейер как код:** шаги сборки лежат в репозитории (`.github/workflows/*.yml`) и проходят ревью, как код.
- **Красный — значит стоп:** шаг с ненулевым кодом выхода останавливает конвейер, изменение не попадает дальше.
- **Быстрая обратная связь:** дешёвые проверки — первыми, весь CI — за минуты.
- **Собрать один раз:** один и тот же артефакт проходит staging и production.
- **Маленькие частые изменения** (trunk-based development) проще проверять и откатывать.

## Минимальный пример

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m py_compile calc.py test_calc.py
      - run: python -m unittest -v
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | CI/CD |
|---|---|
| Команда, общий репозиторий | обязательно |
| Библиотека или сервис, который выпускается | обязательно, вместе с delivery |
| Личный скрипт на один раз | можно обойтись `pre-commit` или локальным скриптом |
| Регулируемый выпуск с ручным одобрением | continuous delivery без автоматического deployment |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | CI, delivery и deployment, конвейер локально и в GitHub Actions |
| [2. Продвинутая теория](advanced.ru.md) | принципы конвейера, «собрать один раз», trunk-based development, окружения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 01-what-is-cicd level 5` |
| 6. Тесты | пока не создан — `/learn cicd 01-what-is-cicd level 6` |

## Связанные материалы

- Дальше: [трек CI/CD](../../overview.ru.md) — модули о Git, GitHub Actions и сборке
- Образы в CI: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Доставка в кластер: [Kubernetes: GitOps и Argo CD](../../../kubernetes/modules/20-gitops/overview.ru.md)
- Скрипты шагов: [Linux: Bash-скрипты](../../../linux/modules/09-bash-scripting/overview.ru.md)
- Метрики DORA и диагностика конвейера: [18 · Метрики и диагностика](../18-metrics-and-troubleshooting/overview.ru.md)
