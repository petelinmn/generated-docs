---
title: "Синтаксис workflow"
lang: ru
track: cicd
kind: module
doc: overview
slug: 05-workflow-syntax
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Синтаксис workflow

🌐 **Русский** · [English](overview.en.md)

> Язык выражений GitHub Actions: откуда брать данные о запуске, как писать условия, связывать jobs и не запускать лишнее.

## Коротко

Всё динамическое в workflow — **выражения** `${{ … }}`. Они читают **контексты** (`github`, `env`, `inputs`, `matrix`, `needs`, `steps`, `secrets`, …), используют операторы и функции и вычисляются до запуска шага или job. На них строятся условия `if`, передача данных между jobs, динамические матрицы и группы `concurrency`. Фильтры `branches`, `tags` и `paths` решают, запускать ли workflow вообще.

## Ключевые идеи

- `if` вычисляется как выражение и без `${{ }}`, кроме выражений, начинающихся с `!`.
- `env` уровня шага перекрывает job, job — workflow.
- Сравнение нестрогое: разные типы приводятся к числу, строки — без учёта регистра.
- `&&`/`||` возвращают операнд: `cond && 'a' || 'b'` — тернарный оператор, ломающийся на пустой строке.
- `inputs` хранит типы, `github.event.inputs` — только строки.
- `needs.<id>.result` и статусные функции решают судьбу зависимых jobs.
- `concurrency` ограничивает параллельные запуски, `paths` — запуск по изменённым файлам.

## Минимальный пример

```yaml
name: Triggers
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    tags: ["v*"]
    paths-ignore: ["docs/**", "**.md"]
  pull_request:
    paths: ["src/**", "tests/**", "requirements*.txt"]
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo "ref=$GITHUB_REF"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Средство |
|---|---|
| Шаг только для `main` | `if: github.ref == 'refs/heads/main'` |
| Не гонять CI на правках документации | `paths-ignore` (осторожно с обязательными проверками) |
| Отменять устаревшие запуски PR | `concurrency` + `cancel-in-progress` |
| Развёртывания строго по одному | `concurrency` уровня job, `queue: max` |
| Список шардов вычисляется скриптом | динамическая матрица через `fromJSON` |
| Сложная логика из многих условий | скрипт в шаге, а не выражение в YAML |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | выражения, контексты, переменные окружения, функции, фильтры событий |
| [2. Продвинутая теория](advanced.ru.md) | результаты needs, динамическая матрица, inputs, concurrency, фильтры путей и обязательные проверки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 05-workflow-syntax level 5` |
| 6. Тесты | пока не создан — `/learn cicd 05-workflow-syntax level 6` |

## Связанные материалы

- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md), [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Дальше: [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md)
- Обязательные проверки: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)
- Итоговая проверка для монорепозитория: [17 · Скорость и монорепозитории](../17-performance-and-monorepos/advanced.ru.md#итоговая-проверка)
- [actionlint](../../tools/actionlint/overview.ru.md)
