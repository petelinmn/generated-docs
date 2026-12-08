---
title: "actionlint: экспертная теория"
lang: ru
track: cicd
kind: library
doc: expert
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# actionlint: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Свои runner и конфигурация

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  gpu:
    runs-on: [self-hosted, gpu-large]
    steps:
      - run: echo
```

```console
$ actionlint
.github/workflows/ci.yml:4:28: label "gpu-large" is unknown. available labels are "windows-latest", "windows-latest-8-cores", "windows-2025", "windows-2025-vs2026", "windows-2022", "windows-11-arm", "ubuntu-slim", "ubuntu-latest", "ubuntu-latest-4-cores", "ubuntu-latest-8-cores", "ubuntu-latest-16-cores", "ubuntu-24.04", "ubuntu-24.04-arm", "ubuntu-22.04", "ubuntu-22.04-arm", "macos-latest", "macos-latest-xlarge", "macos-latest-large", "macos-26-intel", "macos-26-xlarge", "macos-26-large", "macos-26", "macos-15-intel", "macos-15-xlarge", "macos-15-large", "macos-15", "macos-14-xlarge", "macos-14-large", "macos-14", "self-hosted", "x64", "arm", "arm64", "linux", "macos", "windows". if it is a custom label for self-hosted runner, set list of labels in actionlint.yaml config file [runner-label]
  |
4 |     runs-on: [self-hosted, gpu-large]
  |                            ^~~~~~~~~~
```

`.github/actionlint.yaml`:

```yaml
self-hosted-runner:
  labels:
    - gpu-large
```

```console
$ actionlint
```

`actionlint -init-config` создаёт файл-заготовку. Там же объявляют переменные `config-variables` и правила игнорирования по путям.

## Переиспользуемые workflow

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  call:
    uses: ./.github/workflows/build.yml
    with:
      versin: "10"
```

```console
$ actionlint .github/workflows/ci.yml
.github/workflows/ci.yml:4:11: input "version" is required by "./.github/workflows/build.yml" reusable workflow [workflow-call]
  |
4 |     uses: ./.github/workflows/build.yml
  |           ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.github/workflows/ci.yml:6:7: input "versin" is not defined in "./.github/workflows/build.yml" reusable workflow. defined input is "version" [workflow-call]
  |
6 |       versin: "10"
  |       ^~~~~~~
```

Для локальных вызовов `uses: ./…` проверяются имена и обязательность входов. Для чужих репозиториев actionlint файлы не скачивает; входы популярных действий он знает из встроенных метаданных.

## Ловушка в if

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: echo release
        if: ${{ github.ref == 'refs/heads/main' }} && success()
```

```console
$ actionlint
.github/workflows/ci.yml:7:13: if: condition "${{ github.ref == 'refs/heads/main' }} && success()" is always evaluated to true because extra characters are around ${{ }} [if-cond]
  |
7 |         if: ${{ github.ref == 'refs/heads/main' }} && success()
  |             ^~~
```

Текст вне `${{ }}` превращает всё условие в непустую строку, а она всегда истинна: шаг выполнялся бы на любой ветке. Пишите `if: github.ref == 'refs/heads/main' && success()` целиком без скобок или целиком внутри них.

## Подключение к проекту

```yaml
- name: Lint workflows
  run: |
    go install github.com/rhysd/actionlint/cmd/actionlint@v1.7.12
    "$(go env GOPATH)/bin/actionlint" -color
```

- Закрепляйте версию: новые версии добавляют проверки.
- Локально подключите через [pre-commit](../pre-commit/overview.ru.md) (репозиторий предоставляет hook).
- Если в системе есть `shellcheck` и `pyflakes`, проверяются и скрипты в `run`; отключить можно `-shellcheck=` и `-pyflakes=`.
- Расширения редакторов показывают те же сообщения при наборе.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что значит пустой вывод?</summary>

Замечаний нет, код 0.

→ [основы](basics.ru.md#чистый-запуск)

</details>

<details><summary>2. Что подставит GitHub вместо несуществующего свойства?</summary>

Пустую строку.

→ [основы](basics.ru.md#ошибки-в-выражениях)

</details>

<details><summary>3. Что нужно, чтобы видеть outputs другого job?</summary>

`needs`.

→ [продвинутая](advanced.ru.md#needs-и-outputs)

</details>

<details><summary>4. Как безопасно использовать заголовок issue в скрипте?</summary>

Через `env`.

→ [продвинутая](advanced.ru.md#инъекция-в-скрипт)

</details>

<details><summary>5. Как подавить одно сообщение?</summary>

`-ignore` с регулярным выражением.

→ [продвинутая](advanced.ru.md#формат-вывода-и-подавление)

</details>

<details><summary>6. Где объявить метку своего runner?</summary>

В `.github/actionlint.yaml`.

→ [эксперт](expert.ru.md#свои-runner-и-конфигурация)

</details>

<details><summary>7. Проверяются ли чужие reusable workflow?</summary>

Их файлы не скачиваются.

→ [эксперт](expert.ru.md#переиспользуемые-workflow)

</details>

<details><summary>8. Почему `${{ a }} && b` в `if` всегда истинно?</summary>

Получается непустая строка.

→ [эксперт](expert.ru.md#ловушка-в-if)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Синтаксис workflow](../../modules/05-workflow-syntax/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)

## Источники

- [actionlint checks](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/checks.md)
- [actionlint usage](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/usage.md)
- [actionlint configuration](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/config.md)
