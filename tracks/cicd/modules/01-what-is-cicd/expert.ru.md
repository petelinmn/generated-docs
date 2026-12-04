---
title: "Что такое CI/CD: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Что такое CI/CD: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### Системы CI/CD

| Система | Где описан конвейер | Особенности |
|---|---|---|
| GitHub Actions | `.github/workflows/*.yml` | встроена в GitHub, маркетплейс actions, бесплатна для публичных репозиториев на стандартных раннерах |
| GitLab CI/CD | `.gitlab-ci.yml` | встроена в GitLab, stages, свои раннеры (модуль [12](../../overview.ru.md)) |
| Jenkins | `Jenkinsfile` (Groovy) | самостоятельный сервер, плагины |
| Azure Pipelines | `azure-pipelines.yml` | Azure DevOps |
| CircleCI | `.circleci/config.yml` | облачный сервис |
| Tekton, Argo Workflows | ресурсы Kubernetes | конвейеры внутри кластера |

### Стадии типичного конвейера

| Стадия | Примеры проверок | Падает на |
|---|---|---|
| Статика | форматирование, линтер, проверка workflow (actionlint) | стиль, синтаксис |
| Тесты | юнит, интеграционные | регрессии |
| Безопасность | сканирование зависимостей и образов, секреты в коде | уязвимости |
| Сборка | пакет, образ контейнера | ошибки сборки |
| Развёртывание | staging → production | неудачная выкатка, проверки здоровья |

### Метрики DORA

| Метрика | Что измеряет |
|---|---|
| Deployment frequency | как часто выпускаете |
| Lead time for changes | время от коммита до production |
| Change failure rate | доля выпусков, вызвавших сбой |
| Time to restore | время восстановления после сбоя |

Это классические «четыре ключа»; с 2024 года DORA использует пять метрик — добавлена доля внеплановых развёртываний (deployment rework rate). Подробно — в [18 · Метрики и диагностика](../18-metrics-and-troubleshooting/basics.ru.md#метрики-dora).

## Внутреннее устройство

1. Push или PR порождает **событие** в системе контроля версий.
2. CI находит конвейеры, подписанные на это событие, в версии файлов **того самого коммита**.
3. Планировщик ставит jobs в очередь; свободный **раннер** забирает job.
4. Раннер готовит чистое рабочее окружение (VM или контейнер), получает код, выполняет шаги по очереди.
5. Логи и артефакты отправляются обратно; итоговый статус публикуется как **проверка** (check) коммита — её видят PR и правила защиты веток.

## Подвохи

### `|| true` прячет упавшие тесты

```yaml
      - run: python -m unittest -v || true
```

```console
[CI/test]   | FAILED (failures=1)
[CI/test]   ✅  Success - Main python -m unittest -v || true
[CI/test] 🏁  Job succeeded
```

Тест упал, а job зелёный: код выхода подавлен. То же делает `continue-on-error: true`, а пайп без `pipefail` — см. [03 · Основы GitHub Actions](../03-github-actions-basics/expert.ru.md#подвохи).

### Регистр имён файлов

Файл называется `data.txt`, а тест открывает `Data.txt`:

```python
import unittest


class DataTest(unittest.TestCase):
    def test_answer(self):
        with open("Data.txt") as f:
            self.assertEqual(f.read().strip(), "42")
```

```console
$ python -m unittest -q test_data      # Windows
OK
$ act push                              # Linux runner
[CI/test]   | FileNotFoundError: [Errno 2] No such file or directory: 'Data.txt'
[CI/test]   | FAILED (errors=1)
[CI/test] 🏁  Job failed
```

Файловая система Windows (и по умолчанию macOS) не различает регистр, Linux различает. CI на Linux ловит то, что локально проходит.

### act видит незакоммиченные файлы

```console
$ git status --short
?? untracked.txt
$ act workflow_dispatch -W .github/workflows/ls.yml    # steps: checkout, ls untracked.txt
[Ls/ls]   | untracked.txt
[Ls/ls] 🏁  Job succeeded
```

`actions/checkout` в act копирует рабочую папку целиком, включая неотслеживаемые файлы. На GitHub checkout получает только закоммиченное, и тот же шаг упадёт. Перед выводом «в CI работает» проверяйте `git status`.

### Пересборка вместо продвижения

Если staging и production собираются разными запусками, между ними могут поменяться зависимости, базовый образ или флаги компиляции. Признак проблемы — разные контрольные суммы или дайджесты у «одной и той же версии».

## Компромиссы и альтернативы

- **Delivery или deployment:** автоматический выпуск быстрее, ручное подтверждение даёт контроль и аудит.
- **Монолитный конвейер или много маленьких:** один файл проще читать, несколько — быстрее за счёт фильтров путей.
- **Облачные или свои раннеры:** облачные без обслуживания, свои — доступ к внутренней сети и дешевле на больших объёмах.
- **Локальная проверка (act, pre-commit) или только CI:** локально быстрее цикл, но среда отличается от настоящей.

## Вопросы с собеседований

<details><summary>1. Чем continuous delivery отличается от continuous deployment?</summary>

Delivery — каждая зелёная сборка готова к выпуску, выпуск — ручное решение; deployment — выпуск автоматический.

→ [Основы](basics.ru.md#delivery-и-deployment)

</details>

<details><summary>2. Что такое CI на практике, кроме «сервера сборки»?</summary>

Частое слияние маленьких изменений в основную ветку и автоматическая проверка каждого изменения; сервер — лишь инструмент.

→ [Основы](basics.ru.md#зачем-нужен-cicd)

</details>

<details><summary>3. Почему важно «собрать один раз»?</summary>

Пересборка для каждого окружения может дать другой артефакт (другие зависимости, флаги); в production должно уйти ровно то, что проверено.

→ [Продвинутый](advanced.ru.md#собрать-один-раз)

</details>

<details><summary>4. Как убедиться, что в production ушёл тот же артефакт?</summary>

Передавать его как артефакт и проверять контрольную сумму или дайджест образа.

→ [Продвинутый](advanced.ru.md#собрать-один-раз)

</details>

<details><summary>5. Что такое trunk-based development?</summary>

Короткоживущие ветки (часы, день), частое слияние в основную ветку, незаконченное — за флагами.

→ [Продвинутый](advanced.ru.md#trunk-based-development-и-feature-flags)

</details>

<details><summary>6. Зачем feature flags, если есть ветки?</summary>

Разделяют выпуск кода и включение функции: код сливается и проверяется сразу, а включается по готовности и выключается без отката.

→ [Продвинутый](advanced.ru.md#trunk-based-development-и-feature-flags)

</details>

<details><summary>7. Тесты в PR упали, но статус зелёный. Возможные причины?</summary>

Код выхода подавлен (`|| true`, `continue-on-error`), конвейер с пайпом без `pipefail`, тесты не запускались.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>8. Локально тест проходит, в CI падает. Что проверить первым?</summary>

Различия среды: регистр имён файлов, неотслеживаемые файлы, версии инструментов, переменные окружения, часовой пояс.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>9. Какие метрики DORA вы знаете?</summary>

Частота развёртываний, время от коммита до продакшена, доля неудачных изменений, время восстановления после сбоя.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>10. Что делать, если основная ветка красная?</summary>

Остановить слияния, починить или откатить последнее изменение — это приоритет команды.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>11. Чем act отличается от запуска на GitHub?</summary>

act выполняет шаги в Docker локально; checkout копирует рабочую папку с незакоммиченными файлами, часть функций (артефакты новых версий, контексты) поддержана неполно.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>12. Где должен храниться конвейер?</summary>

В том же репозитории, что и код: версионируется, проходит ревью, меняется вместе с кодом.

→ [Продвинутый](advanced.ru.md#принципы-хорошего-конвейера)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Дальше: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md), [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)

## Источники

- [GitHub Docs: About continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [DORA: Four keys metrics](https://dora.dev/guides/dora-metrics-four-keys/)
- [act: usage guide](https://nektosact.com/usage/index.html)
- [Martin Fowler: Continuous Delivery](https://martinfowler.com/bliki/ContinuousDelivery.html)
