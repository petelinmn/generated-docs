---
title: "Релизы и версии: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Релизы и версии: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow этого уровня проверены actionlint 1.7.12; release-please, публикация в PyPI и `gh release create` в act не запускались — им нужен настоящий GitHub и реестр, поведение описано по документации.

## Release-please

release-please (Google) не выпускает релиз на каждый push. Он поддерживает **release PR**: на каждый push в основную ветку пересчитывает следующую версию по Conventional Commits и обновляет PR с новым номером в файлах проекта и changelog. Пока PR не слит, изменения копятся. Слияние PR — решение «выпускаем»: action создаёт тег и GitHub Release.

```yaml
name: Release Please
on:
  push:
    branches: [main]
permissions:
  contents: write
  issues: write
  pull-requests: write
jobs:
  release-please:
    runs-on: ubuntu-latest
    outputs:
      created: ${{ steps.rp.outputs.release_created }}
      tag: ${{ steps.rp.outputs.tag_name }}
    steps:
      - uses: googleapis/release-please-action@v5
        id: rp
        with:
          release-type: python
  publish:
    needs: release-please
    if: needs.release-please.outputs.created == 'true'
    runs-on: ubuntu-latest
    environment: pypi
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: actions/checkout@v7
        with:
          ref: ${{ needs.release-please.outputs.tag }}
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install build==1.3.0 && python -m build
      - uses: pypa/gh-action-pypi-publish@release/v1
```

- Права `contents`, `issues`, `pull-requests: write` нужны action для PR, меток и релиза; в настройках репозитория должно быть разрешено «Allow GitHub Actions to create and approve pull requests».
- `release-type: python` — какие файлы обновлять (есть `node`, `go`, `rust`, `java`, `simple` и другие).
- Выходы `release_created` и `tag_name` есть только у запуска, который создал релиз, — по ним стартует публикация.
- Конфигурация для монорепозиториев — `release-please-config.json` и `.release-please-manifest.json`.
- v5 работает на Node 24; ранние примеры в интернете используют `@v4`.

## Release-please или semantic-release

| | release-please | semantic-release |
|---|---|---|
| Когда релиз | при слиянии release PR | на каждый push с `feat`/`fix` |
| Контроль | человек решает, когда сливать | полностью автоматически |
| Версия в файлах | обновляет в PR | плагинами при релизе |
| Экосистема | action, много языков | npm-пакет с плагинами (v26), по умолчанию соглашения Angular |
| Подходит | библиотеки, где релиз — событие | частые выпуски без ручного шага |

## Публикация в PyPI без токена

Trusted publishing: в настройках проекта на PyPI указывают владельца, репозиторий, имя файла workflow и (по желанию) окружение. Workflow получает OIDC-токен и обменивает его на короткоживущий токен PyPI — долгоживущих секретов нет. Пример — job `publish` выше:

- `id-token: write` обязателен; документация PyPI рекомендует задавать его на уровне job, а не workflow;
- окружение `pypi` не обязательно, но настоятельно рекомендуется: на него вешают обязательных проверяющих ([06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md));
- `pypa/gh-action-pypi-publish@release/v1` по умолчанию публикует и attestations — подписанные сведения о происхождении пакета ([15 · Цепочка поставок](../15-supply-chain/basics.ru.md));
- action — Docker-based, работает только на Linux и не поддерживается в job с `container:` и из reusable workflow;
- сборку лучше держать в отдельном job без `id-token: write`, а публиковать скачанный артефакт.

## Ручной релиз через workflow_dispatch

Когда релиз решает человек, а не тег:

```yaml
name: Manual release
on:
  workflow_dispatch:
    inputs:
      version:
        description: "Version without the v prefix, e.g. 1.6.0"
        required: true
        type: string
      prerelease:
        type: boolean
        default: false
permissions:
  contents: write
jobs:
  release:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - name: Validate version
        env:
          VERSION: ${{ inputs.version }}
        run: |
          if ! [[ "$VERSION" =~ ^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$ ]]; then
            echo "::error::not a semver: $VERSION"
            exit 1
          fi
      - name: Create release
        env:
          GH_TOKEN: ${{ github.token }}
          VERSION: ${{ inputs.version }}
          PRERELEASE: ${{ inputs.prerelease }}
        run: |
          flags=(--generate-notes --target "$GITHUB_SHA")
          if [ "$PRERELEASE" = "true" ]; then flags+=(--prerelease); fi
          gh release create "v$VERSION" "${flags[@]}"
```

Проверка формата — до создания чего-либо. Входы передаются через `env`, а не подставляются в скрипт (`${{ inputs.version }}` прямо в `run` — инъекция, см. [14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md#инъекция-в-run)). Проверка в act на пяти значениях:

```console
$ for v in 1.6.0 01.6.0 1.6 1.6.0-rc.1 v1.6.0; do …act workflow_dispatch -e in.json…; done
1.6.0:      ✅  Success - Main Validate version
01.6.0:     ❗  ::error::not a semver: 01.6.0
1.6:        ❗  ::error::not a semver: 1.6
1.6.0-rc.1: ✅  Success - Main Validate version
v1.6.0:     ❗  ::error::not a semver: v1.6.0
```

## Release notes по меткам PR

`gh release create --generate-notes` (или кнопка в интерфейсе) собирает список слитых PR с прошлого релиза. Группировку задаёт `.github/release.yml`:

```yaml
changelog:
  exclude:
    labels: [ignore-for-release]
    authors: [dependabot]
  categories:
    - title: Breaking changes
      labels: [breaking-change]
    - title: Features
      labels: [enhancement]
    - title: Bug fixes
      labels: [bug]
    - title: Other changes
      labels: ["*"]
```

- `exclude.labels` и `exclude.authors` убирают PR из списка;
- категории проверяются по порядку, `"*"` — всё, что не попало в другие;
- подходит, если коммиты не в формате Conventional Commits, но PR размечены.

## Pre-release и каналы

- Pre-release `2.0.0-rc.1` даёт пользователям попробовать версию; `gh release create --prerelease` не делает её *latest*.
- PyPI считает pre-release по PEP 440 (`2.0.0rc1`): по умолчанию pip выбирает стабильные версии, pre-release — с флагом `--pre`. Нормализация `2.0.0-rc.1` → `2.0.0rc1` делается сборщиком автоматически.
- npm использует dist-tags: `npm publish --tag next`, по умолчанию `latest`.

## Неизменяемые релизы

Настройка репозитория или организации «Enable release immutability»: после публикации релиза тег нельзя переместить, а файлы — изменить или удалить; название и текст можно править. GitHub автоматически создаёт attestation релиза. Порядок работы: создать черновик (`--draft`), приложить файлы, опубликовать. Настройка действует только на новые релизы.

## Best practices

- Один источник версии: тег или файл проекта, второй проверяется по первому.
- Публикация — отдельный job с минимальными правами и окружением.
- OIDC вместо API-токенов там, где реестр поддерживает.
- Сначала черновик релиза, файлы — потом публикация.
- Проверка Conventional Commits в PR (например, по заголовку PR при squash merge), иначе автоматика ошибётся в версии.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md) — окружения и `id-token`
- [07 · Переиспользование](../07-reusable-workflows-and-actions/overview.ru.md) — почему публикация в PyPI не работает из reusable workflow
- Дальше: [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md)

## Источники

- [googleapis/release-please-action](https://github.com/googleapis/release-please-action)
- [semantic-release](https://github.com/semantic-release/semantic-release)
- [PyPI Docs: Publishing with a Trusted Publisher](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
- [pypa/gh-action-pypi-publish](https://github.com/pypa/gh-action-pypi-publish)
- [GitHub Docs: Automatically generated release notes](https://docs.github.com/en/repositories/releasing-projects-on-github/automatically-generated-release-notes)
- [GitHub Docs: Immutable releases](https://docs.github.com/en/code-security/supply-chain-security/understanding-your-software-supply-chain/immutable-releases)
