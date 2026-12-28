---
title: "Сборка и тесты в CI"
lang: ru
track: cicd
kind: module
doc: overview
slug: 04-build-and-test
part: 1
levels: [1, 2, 3, 4]
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Сборка и тесты в CI

🌐 **Русский** · [English](overview.en.md)

> Как превратить «у меня работает» в проверку на каждый коммит: установка окружения, тесты на нескольких версиях, кэш зависимостей и отчёты, которые остаются после запуска.

## Коротко

Типовой CI-job: получить код, поставить нужную версию языка, установить зависимости, запустить линтеры и тесты, сохранить отчёты. **Матрица** (`strategy.matrix`) запускает тот же job на нескольких версиях или ОС. **Кэш** ускоряет установку зависимостей между запусками, **артефакты** сохраняют результаты запуска: отчёты, сборки, логи.

## Ключевые идеи

- Шаги CI те же, что локально, только на чистой машине: всё, что нужно, ставится явно.
- Матрица — один job на много комбинаций; `include` добавляет значения и комбинации, `exclude` убирает.
- `fail-fast` по умолчанию `true` — отменяет остальные jobs матрицы при первом падении.
- Кэш живёт по ключу; ключ из хеша lock-файла даёт новую запись при смене зависимостей.
- Кэш — ускорение без гарантий, артефакт — результат запуска.
- Отчёты загружают с `if: always()`: они нужнее всего, когда тесты упали.

## Минимальный пример

```yaml
name: Build and test
on:
  push:
    branches: [main]
  pull_request:
defaults:
  run:
    shell: bash
jobs:
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ["3.12", "3.13"]
        include:
          - python: "3.13"
            coverage: true
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: ${{ matrix.python }}
          cache: pip
          cache-dependency-path: requirements-dev.txt
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| Библиотека поддерживает несколько версий языка | матрица версий |
| Приложение работает на одной версии | один job, без матрицы |
| Установка зависимостей занимает минуты | кэш (`setup-*` с `cache:` или `actions/cache`) |
| Результат нужен человеку или следующему job | артефакт |
| Нужно передать короткую строку между jobs | `outputs`, а не артефакт ([03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#граф-jobs-и-outputs)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | типовой CI-job, проект и тесты, матрица версий, кэш pip, артефакты |
| [2. Продвинутая теория](advanced.ru.md) | include/exclude, fail-fast, actions/cache и restore-keys, артефакты между jobs, отчёты тестов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 04-build-and-test level 5` |
| 6. Тесты | пока не создан — `/learn cicd 04-build-and-test level 6` |

## Связанные материалы

- Раньше: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Дальше: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Кэш слоёв образов: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Дальше: [17 · Скорость и монорепозитории](../17-performance-and-monorepos/overview.ru.md) — критический путь, шарды, нестабильные тесты
- [CI для .NET-приложения](../../recipes/ci-for-dotnet-app/overview.ru.md)
- [CI для Python-проекта](../../recipes/ci-for-python-app/overview.ru.md)
