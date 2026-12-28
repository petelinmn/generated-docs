---
title: "Сборка и тесты в CI: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Сборка и тесты в CI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Матрица: include и exclude

```yaml
name: Matrix
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: ["3.12", "3.13"]
        db: [sqlite, postgres]
        exclude:
          - python: "3.12"
            db: postgres
        include:
          - python: "3.13"
            db: postgres
            experimental: true
          - python: "3.14"
            db: sqlite
    continue-on-error: ${{ matrix.experimental == true }}
    steps:
      - run: echo "python=${{ matrix.python }} db=${{ matrix.db }} experimental=${{ matrix.experimental }}"
```

```console
$ act workflow_dispatch -W .github/workflows/matrix.yml
[Matrix/test-1]   | python=3.12 db=sqlite experimental=
[Matrix/test-2]   | python=3.13 db=sqlite experimental=
[Matrix/test-3]   | python=3.13 db=postgres experimental=true
[Matrix/test-4]   | python=3.14 db=sqlite experimental=
```

Как получились четыре jobs:

1. Произведение `python × db` — 4 комбинации.
2. `exclude` убирает `3.12 + postgres` — остаётся 3.
3. Первый объект `include` совпадает с `3.13 + postgres`, ничего не перезаписывает и **добавляет** к ней `experimental: true`.
4. Второй объект `include` (`3.14`) перезаписал бы исходное значение `python` в любой комбинации, поэтому становится **новой** комбинацией.

`continue-on-error: ${{ matrix.experimental == true }}` разрешает падать только экспериментальной комбинации. У остальных `matrix.experimental` пуст, и выражение даёт `false`.

## fail-fast, max-parallel, continue-on-error

| Ключ | По умолчанию | Действие |
|---|---|---|
| `strategy.fail-fast` | `true` | при падении job матрицы отменить её выполняющиеся и ожидающие jobs |
| `strategy.max-parallel` | без ограничения | сколько jobs матрицы выполнять одновременно |
| `jobs.<id>.continue-on-error` | `false` | падение этого job не делает запуск красным |

```yaml
name: Fail fast
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        shard: [1, 2, 3]
    steps:
      - run: |
          if [ "${{ matrix.shard }}" = 2 ]; then echo "shard 2 fails"; exit 1; fi
          sleep 15
          echo "shard ${{ matrix.shard }} done"
```

```console
$ act workflow_dispatch -W .github/workflows/failfast.yml
[Fail fast/test-2]   | shard 2 fails
[Fail fast/test-2]   ❌  Failure - Main if [ "2" = 2 ]; then echo "shard 2 fails"; exit 1; fi
[Fail fast/test-3]   | shard 3 done
[Fail fast/test-1]   | shard 1 done
Error: Job 'test' failed
```

На GitHub с `fail-fast: true` (по умолчанию) падение шарда 2 отменило бы шарды 1 и 3, ещё не закончившие `sleep 15`. **act отмену не реализует**: шарды 1 и 3 доработали. Это различие act и GitHub, а не поведение GitHub.

Когда что выбирать:

- Тесты на нескольких версиях — `fail-fast: false`: нужно знать все версии, где падает.
- Долгая матрица, где любое падение — повод всё остановить, — `fail-fast: true` экономит минуты.
- Экспериментальная версия (следующий Python) — `continue-on-error` для её комбинации.

## actions/cache: key и restore-keys

Когда встроенного кэша `setup-*` нет (свой инструмент, скачанные данные, сборочный кэш), используют `actions/cache@v6`:

```yaml
name: Cache
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: cache
        uses: actions/cache@v6
        with:
          path: ~/.cache/demo
          key: deps-${{ runner.os }}-${{ hashFiles('requirements-dev.txt') }}
          restore-keys: |
            deps-${{ runner.os }}-
      - run: echo "cache-hit=${{ steps.cache.outputs.cache-hit }}"
      - if: steps.cache.outputs.cache-hit != 'true'
        run: mkdir -p ~/.cache/demo && date -u +%s > ~/.cache/demo/stamp && echo "filled cache"
```

```console
$ act workflow_dispatch -W .github/workflows/cache.yml      # run 1: no cache yet
[Cache/build]   | Cache not found for input keys: deps-Linux-5529…, deps-Linux-
[Cache/build]   | cache-hit=
[Cache/build]   | filled cache
[Cache/build]   | Cache saved with key: deps-Linux-5529…
$ act workflow_dispatch -W .github/workflows/cache.yml      # run 2: nothing changed
[Cache/build]   | Cache restored from key: deps-linux-5529…
[Cache/build]   | cache-hit=true
[Cache/build]   | Cache hit occurred on the primary key deps-Linux-5529…, not saving cache.
$ echo "# bump" >> requirements-dev.txt                    # run 3: dependencies changed
$ act workflow_dispatch -W .github/workflows/cache.yml
[Cache/build]   | Cache restored from key: deps-linux-6ca4…
[Cache/build]   | cache-hit=false
[Cache/build]   | filled cache
[Cache/build]   | Cache saved with key: deps-Linux-bc68…
```

| Запуск | Что произошло | `cache-hit` |
|---|---|---|
| 1 | ключа нет, префикса нет — промах; кэш сохраняется в конце job | пусто |
| 2 | точное совпадение ключа; сохранение пропущено | `true` |
| 3 | ключ новый, восстановлена последняя запись по префиксу `deps-Linux-`; в конце сохранён новый ключ | `false` |

Правила:

- Запись с существующим ключом **не перезаписывается** — поэтому в ключ входит хеш того, что определяет содержимое.
- `restore-keys` проверяются по порядку; при нескольких совпадениях берётся самая свежая запись.
- Восстановление по префиксу — «почти подходящий» кэш: зависимости всё равно доустанавливаются, а условие пишут как `cache-hit != 'true'`.
- В act ключ восстановленной записи печатается в нижнем регистре (`deps-linux-…`) — особенность сервера кэша act.

Дополнительные варианты `actions/cache`: `actions/cache/restore` и `actions/cache/save` — раздельные шаги (например, сохранять кэш только в `main`), параметр `lookup-only` — проверить наличие без скачивания, `fail-on-cache-miss` — падать при промахе.

## Артефакты между jobs

```yaml
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: mkdir -p dist && echo "app v1" > dist/app.txt
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  verify:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - run: cat dist/app.txt
```

```console
$ act workflow_dispatch -W .github/workflows/pass.yml --artifact-server-path ../artifacts   # actions @v4 for act
[Pass/build]   | Artifact dist has been successfully uploaded! Final size is 137 bytes. …
[Pass/build] 🏁  Job succeeded
[Pass/verify]   | app v1
[Pass/verify] 🏁  Job succeeded
```

- `download-artifact@v8` без `name` скачивает все артефакты запуска, каждый в свою папку.
- С v4 артефакты **неизменяемы**: повторная загрузка с тем же именем — ошибка. Для замены есть `overwrite: true`.
- Артефакт из другого запуска или репозитория скачивается с `run-id` и `github-token`.
- Для короткой строки (версия, тег) артефакт не нужен — хватает `outputs`.

## Отчёты о тестах

- **JUnit XML** (`pytest --junitxml`, `dotnet test --logger trx` с конвертацией, `jest-junit`) — стандартный формат, который понимают сторонние actions для аннотаций в PR.
- **Сводка запуска:** markdown, записанный в файл `$GITHUB_STEP_SUMMARY`, показывается на странице запуска:

```yaml
- if: always()
  run: |
    echo "## Tests (${{ matrix.python }})" >> "$GITHUB_STEP_SUMMARY"
    echo "Report: report-${{ matrix.python }}.xml" >> "$GITHUB_STEP_SUMMARY"
```

- **Аннотации:** `::error file=…,line=…::текст` подсвечивает строку в diff PR ([03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#команды-workflow)).
- **Покрытие:** считать в одной комбинации матрицы, публиковать как артефакт или в сводку; порог покрытия — тема [09 · Quality gates](../09-quality-gates/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Выражения в `continue-on-error` и `if`: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Кэш слоёв Docker в CI: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)

## Источники

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.strategy`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idstrategy)
- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/cache](https://github.com/actions/cache)
- [actions/download-artifact](https://github.com/actions/download-artifact)
- [GitHub Docs: Adding a job summary](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands#adding-a-job-summary)
