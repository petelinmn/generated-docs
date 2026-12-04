---
title: "Релизы и версии: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Релизы и версии: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

### Semver

| Правило | Суть |
|---|---|
| Формат | `MAJOR.MINOR.PATCH`, неотрицательные целые без ведущих нулей |
| `0.y.z` | начальная разработка: что угодно может измениться в любой момент |
| `1.0.0` | определяет публичный API |
| Pre-release | `-` и идентификаторы через точку: `1.0.0-alpha.1`; младше релиза |
| Метаданные сборки | `+` и идентификаторы: `1.0.0+20261204`; при сравнении **игнорируются** |
| Порядок pre-release | `1.0.0-alpha < 1.0.0-alpha.1 < 1.0.0-alpha.beta < 1.0.0-beta < 1.0.0-beta.2 < 1.0.0-beta.11 < 1.0.0-rc.1 < 1.0.0` |
| Опубликованная версия | содержимое нельзя менять; исправление — новая версия |

Числовые идентификаторы pre-release сравниваются как числа (`beta.2 < beta.11`), буквенные — лексикографически, числовой младше буквенного.

### Conventional Commits 1.0.0

| Элемент | Правило |
|---|---|
| Заголовок | `<type>[optional scope]: <description>` |
| `feat` / `fix` | обязательные типы спецификации; MINOR / PATCH |
| `!` | сразу перед `:` — `feat!:`, `feat(api)!:`; футер тогда можно не писать |
| Футер | `BREAKING CHANGE: …` — только заглавными; `BREAKING-CHANGE` — синоним |
| Другие типы | разрешены (`docs`, `chore`, `ci`, `refactor`, `perf`, `test`, `build`, `style`), на версию не влияют без `!` |
| Регистр | всё, кроме `BREAKING CHANGE`, регистронезависимо |

### Триггеры релизного workflow

| Триггер | Когда использовать |
|---|---|
| `push: tags: ["v*.*.*"]` | тег ставит человек или инструмент с токеном App/PAT |
| `release: types: [published]` | сначала Release в интерфейсе, потом сборка файлов |
| `workflow_dispatch` с входом `version` | релиз по кнопке |
| `push: branches: [main]` + release-please | релиз по слиянию release PR |

### `gh release create`

| Флаг | Действие |
|---|---|
| `--generate-notes` | заголовок и текст из API release notes |
| `--notes-start-tag <tag>` | от какого тега считать изменения |
| `-F, --notes-file <file>` | текст из файла (`-` — stdin) |
| `-d, --draft` | черновик |
| `-p, --prerelease` | отметка pre-release |
| `--latest[=false]` | отметка latest; по умолчанию — автоматически |
| `--verify-tag` | ошибка, если тега нет в удалённом репозитории |
| `--target <branch/SHA>` | откуда создать тег, если его нет (по умолчанию основная ветка) |

### release-please-action@v5

| Вход | Смысл |
|---|---|
| `token` | по умолчанию `GITHUB_TOKEN` |
| `release-type` | `python`, `node`, `go`, `rust`, `java`, `simple`, … |
| `config-file` / `manifest-file` | по умолчанию `release-please-config.json` / `.release-please-manifest.json` |
| `target-branch` | ветка релизов |
| `skip-github-release` / `skip-github-pull-request` | только PR / только релиз |

| Выход | Смысл |
|---|---|
| `release_created` | `true` в запуске, создавшем релиз |
| `tag_name`, `version`, `major`, `minor`, `patch`, `sha` | данные релиза |
| `releases_created`, `paths_released`, `prs_created`, `pr` | для монорепозиториев и PR |

## Внутреннее устройство

Release-please на каждом запуске:

1. читает манифест с последней выпущенной версией каждого пакета;
2. берёт коммиты с прошлого релиза и разбирает их как Conventional Commits;
3. вычисляет версию и changelog и создаёт или обновляет release PR с меткой `autorelease: pending`;
4. слияние PR — это push в основную ветку; запуск на этот push находит слитый release PR, создаёт тег и Release и меняет метку на `autorelease: tagged`.

Отсюда следствие: релиз создаёт не тот запуск, что обновлял PR, а запуск на push от слияния, и `release_created` равен `true` только в нём.

## Подвохи

### Сортировка тегов не по semver

Поиск «последней версии» через `sort -V` или `git tag --sort=v:refname` ставит релиз раньше его pre-release:

```console
$ git tag --sort=v:refname
v1.0.0
v1.0.0-alpha
v1.0.0-rc.1
v1.4.2
v1.9.0
v1.10.0
$ git -c versionsort.suffix=- tag --sort=v:refname
v1.0.0-alpha
v1.0.0-rc.1
v1.0.0
v1.4.2
v1.9.0
v1.10.0
```

`versionsort.suffix=-` говорит git, что всё с дефисом — младше. Надёжнее сравнивать версии библиотекой (`packaging.version` в Python, `semver` в npm).

### Shallow clone и git describe

`actions/checkout` по умолчанию берёт один коммит без тегов. Команды, которые ищут прошлый тег, ломаются; так выглядит то же самое вручную:

```console
$ git init -q && git fetch --depth=1 --no-tags <repo> main && git checkout FETCH_HEAD   # what actions/checkout does by default
$ git describe --tags --abbrev=0
fatal: No names found, cannot describe anything.
$ git fetch --unshallow --tags <repo>
$ git describe --tags --abbrev=0
v1.5.0
$ git describe --tags
v1.5.0-1-ga46a2cd
```

В workflow — `fetch-depth: 0` у checkout (полная история с тегами) или `fetch-tags: true` с нужной глубиной.

### Тег от GITHUB_TOKEN не запускает workflow

Если job создаёт тег или Release с `GITHUB_TOKEN`, workflow на `push: tags` или `release: published` не запустится: события от этого токена не создают новых запусков (кроме `workflow_dispatch` и `repository_dispatch`). Это защита от бесконечных циклов. Решения: токен GitHub App или PAT в `token:`, либо сборка и публикация в том же workflow по выходу `release_created`, как в [примере](advanced.ru.md#release-please).

### Регистр BREAKING CHANGE

Футер `breaking change:` строчными — не признак MAJOR: спецификация требует заглавные. Скрипт из базовой теории ведёт себя по спецификации:

```console
$ git commit --allow-empty -m "refactor!: rename add() to plus()"
$ python scripts/next_version.py
v1.4.2 -> v2.0.0 (major, 5 commits)

$ git commit --allow-empty -m "feat: plus()" -m "BREAKING CHANGE: add() is removed"
$ python scripts/next_version.py
v1.4.2 -> v2.0.0 (major, 5 commits)

$ git commit --allow-empty -m "feat: plus()" -m "breaking change: add() is removed"
$ python scripts/next_version.py
v1.4.2 -> v1.5.0 (minor, 5 commits)
```

### Тег без проверки версии

Без шага «тег совпадает с версией» workflow соберёт `learn_calc-1.4.2` под тегом `v1.5.0`. PyPI не позволяет повторно использовать имя файла, даже после удаления, — ошибку исправит только новая версия.

### Pre-release и PEP 440

`2.0.0-rc.1` из тега в Python-пакете станет `2.0.0rc1`. Сравнение «тег = версия» нужно делать после нормализации (`packaging.version.Version`), иначе проверка упадёт на корректном pre-release.

## Компромиссы и альтернативы

- **Ручные теги** — просто и прозрачно, но версия зависит от внимательности человека.
- **release-please** — контроль момента релиза и читаемый changelog; цена — дисциплина Conventional Commits и второй запуск workflow.
- **semantic-release** — без ручных шагов; цена — релиз на каждый `feat`/`fix`, сложнее «придержать» изменения.
- **Версия из git (setuptools-scm, MinVer, GitVersion)** — номер вычисляется из ближайшего тега при сборке, файл не надо править; нужен `fetch-depth: 0`.
- **CalVer** (`2026.12.0`) — для продуктов без публичного API, где важна дата, а не совместимость.

## Вопросы с собеседований

<details><summary>1. Что означают три числа semver?</summary>

MAJOR — несовместимые изменения публичного API, MINOR — новая обратно совместимая функциональность, PATCH — обратно совместимые исправления.

→ [basics](basics.ru.md#семантическое-версионирование)

</details>

<details><summary>2. Как сравниваются `1.0.0-rc.1` и `1.0.0`? А `1.0.0+build.5` и `1.0.0`?</summary>

Pre-release младше релиза: `1.0.0-rc.1 < 1.0.0`. Метаданные сборки при сравнении игнорируются — версии равны по приоритету.

→ [expert](expert.ru.md#semver)

</details>

<details><summary>3. Что значит версия `0.y.z`?</summary>

Начальная разработка: по спецификации что угодно может измениться в любой момент, публичный API нестабилен.

→ [expert](expert.ru.md#semver)

</details>

<details><summary>4. Как Conventional Commits связаны с semver?</summary>

`fix` → PATCH, `feat` → MINOR, `!` перед двоеточием или футер `BREAKING CHANGE:` → MAJOR независимо от типа.

→ [basics](basics.ru.md#conventional-commits)

</details>

<details><summary>5. Почему `git describe` падает в CI, хотя локально работает?</summary>

`actions/checkout` по умолчанию делает shallow clone глубиной 1 без тегов. Нужен `fetch-depth: 0` (и теги приходят вместе с историей).

→ [expert](expert.ru.md#shallow-clone-и-git-describe)

</details>

<details><summary>6. Почему тег, созданный workflow, не запустил workflow релиза?</summary>

События от `GITHUB_TOKEN` не запускают новые workflow (кроме `workflow_dispatch` и `repository_dispatch`). Нужен токен GitHub App или PAT, либо релизная логика в том же workflow.

→ [expert](expert.ru.md#тег-от-github_token-не-запускает-workflow)

</details>

<details><summary>7. Как работает release-please?</summary>

На каждый push в основную ветку обновляет release PR: версия и changelog из Conventional Commits. Слияние PR создаёт тег и GitHub Release.

→ [advanced](advanced.ru.md#release-please)

</details>

<details><summary>8. Чем release-please отличается от semantic-release?</summary>

release-please копит изменения в PR, релиз — сознательное слияние. semantic-release выпускает релиз сразу на каждый подходящий push, без PR.

→ [advanced](advanced.ru.md#release-please-или-semantic-release)

</details>

<details><summary>9. Что такое trusted publishing в PyPI?</summary>

Публикация по OIDC-токену workflow без долгоживущего API-токена: PyPI доверяет конкретному репозиторию, workflow и окружению. Нужен `id-token: write`.

→ [advanced](advanced.ru.md#публикация-в-pypi-без-токена)

</details>

<details><summary>10. Зачем проверять совпадение тега и версии в файле проекта?</summary>

Иначе можно опубликовать пакет `1.4.2` под тегом `v1.5.0`: реестр примет файл, а версию уже не исправить.

→ [basics](basics.ru.md#workflow-релиза-по-тегу)

</details>

<details><summary>11. Почему `sort -V` и `git tag --sort=v:refname` ошибаются на pre-release?</summary>

Они ставят `1.0.0` раньше `1.0.0-alpha`, а по semver pre-release младше. В git помогает `versionsort.suffix=-`.

→ [expert](expert.ru.md#сортировка-тегов-не-по-semver)

</details>

<details><summary>12. Что такое неизменяемый релиз?</summary>

Настройка репозитория: после публикации тег нельзя переместить, а файлы релиза — изменить или удалить; GitHub создаёт attestation релиза.

→ [advanced](advanced.ru.md#неизменяемые-релизы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Git для CI/CD](../02-git-workflows/expert.ru.md)
- [06 · Секреты и окружения](../06-secrets-and-environments/expert.ru.md) — события от `GITHUB_TOKEN`

## Источники

- [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [GitHub CLI: gh release create](https://cli.github.com/manual/gh_release_create)
- [googleapis/release-please-action](https://github.com/googleapis/release-please-action)
- [git-config: versionsort.suffix](https://git-scm.com/docs/git-config#Documentation/git-config.txt-versionsortsuffix)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
