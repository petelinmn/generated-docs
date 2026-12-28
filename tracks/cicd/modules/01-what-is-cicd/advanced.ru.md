---
title: "Что такое CI/CD: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Что такое CI/CD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Принципы хорошего конвейера

| Принцип | Что это значит на практике |
|---|---|
| Воспроизводимость | закреплённые версии инструментов и зависимостей, чистый раннер |
| Быстрая обратная связь | дешёвые проверки первыми, параллельные jobs, кэш |
| Собрать один раз | один артефакт для всех окружений |
| Неизменяемые артефакты | версия или SHA в имени, артефакт не пересобирается и не правится |
| Всё в коде | конвейер, инфраструктура, конфигурация окружений — в репозитории |
| Красная ветка — стоп | основная ветка всегда зелёная, сломанное чинится первым |

## Собрать один раз

Частая ошибка — собирать заново для каждого окружения: тогда в production уходит не то, что проверили на staging. Правильно — собрать артефакт один раз, передать его дальше и проверить, что он не изменился:

```yaml
name: Release
on:
  push:
    branches: [main]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: python3 -m unittest -q
      - run: |
          mkdir -p dist
          tar -czf "dist/calc-${GITHUB_SHA::7}.tar.gz" calc.py
          cd dist && sha256sum *.tar.gz | tee SHA256SUMS
      - uses: actions/upload-artifact@v7
        with:
          name: calc
          path: dist/
  deploy-staging:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to staging"
  deploy-production:
    needs: deploy-staging
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to production"
```

```console
$ act push -W .github/workflows/release.yml --artifact-server-path /tmp/artifacts
[Release/build]   | OK
[Release/build]   | 7cecc1cd…5909e8  calc-a8ffce7.tar.gz
[Release/build] 🏁  Job succeeded
[Release/deploy-staging]   | calc-a8ffce7.tar.gz: OK
[Release/deploy-staging]   | deploying calc-a8ffce7.tar.gz to staging
[Release/deploy-staging] 🏁  Job succeeded
[Release/deploy-production]   | calc-a8ffce7.tar.gz: OK
[Release/deploy-production]   | deploying calc-a8ffce7.tar.gz to production
[Release/deploy-production] 🏁  Job succeeded
```

- `needs` выстраивает jobs в цепочку: каждый ждёт успеха предыдущего.
- Jobs выполняются на разных машинах, поэтому файл передаётся через **артефакт** (`upload-artifact` → `download-artifact`).
- Контрольная сумма доказывает, что production получил тот же байт-в-байт архив.

> ⚠️ act 0.2.99 не поддерживает протокол `upload-artifact@v7`/`download-artifact@v8` (шаг падает с `Unexpected end of JSON input`). Локальный прогон выше выполнен с `@v4` этих actions; на GitHub используйте актуальные версии из листинга.

При первой попытке этот workflow упал: `sha256sum dist/*.tar.gz` записал путь `dist/…`, а в job развёртывания файл лежит в корне. Исправление — считать сумму внутри `dist` (`cd dist && sha256sum *.tar.gz`). Ошибки такого рода и ловит конвейер, прогнанный хотя бы раз до продакшена.

## Быстрая обратная связь

- Порядок: синтаксис и линтер → юнит-тесты → интеграционные тесты → сборка образа → развёртывание.
- Независимые проверки — параллельными jobs (см. [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#граф-jobs-и-outputs)).
- Цель — результат PR за ~10 минут; медленные наборы — ночью или по расписанию.

## Trunk-based development и feature flags

**Trunk-based development** — все сливают маленькие изменения в основную ветку минимум раз в день; долгоживущих веток нет. Незаконченная функция прячется за **флагом** (feature flag):

```python
import os


def greeting() -> str:
    if os.getenv("FEATURE_NEW_GREETING") == "1":
        return "Hi there!"
    return "Hello"


print(greeting())
```

```console
$ python flags.py
Hello
$ FEATURE_NEW_GREETING=1 python flags.py
Hi there!
```

Код уже в основной ветке и проходит CI, а включается отдельно от выпуска. Ветвление подробно — в [02 · Git для CI/CD](../02-git-workflows/overview.ru.md).

## Окружения

| Окружение | Назначение | Как попадает код |
|---|---|---|
| CI (раннер) | сборка и тесты | каждый коммит и PR |
| preview | проверка конкретного PR | автоматически на PR |
| staging | копия production | автоматически после слияния |
| production | пользователи | автоматически (deployment) или по подтверждению (delivery) |

## Лучшие практики

- Workflow проверяется линтером (actionlint) так же, как код.
- Каждая сборка помечается SHA коммита; версия выпуска — тегом.
- Секреты — только в хранилище секретов CI, не в YAML.
- Каждый шаг падает с ненулевым кодом; никаких `|| true` для «временно».
- Время конвейера измеряется и не растёт незаметно.

## Частые ошибки

- ❌ Пересборка для каждого окружения → ✅ продвигать один артефакт.
- ❌ «Временно» отключённые тесты → ✅ чинить или помечать с задачей и сроком.
- ❌ Долгоживущие ветки по месяцу → ✅ маленькие PR и флаги.
- ❌ Развёртывание руками с ноутбука → ✅ только через конвейер.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Образы как артефакты: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)

## Источники

- [GitHub Docs: Store and share data with workflow artifacts](https://docs.github.com/en/actions/tutorials/store-and-share-data)
- [actions/upload-artifact](https://github.com/actions/upload-artifact)
- [trunkbaseddevelopment.com](https://trunkbaseddevelopment.com/)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
