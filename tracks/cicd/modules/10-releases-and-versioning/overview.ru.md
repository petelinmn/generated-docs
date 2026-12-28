---
title: "Релизы и версии"
lang: ru
track: cicd
kind: module
doc: overview
slug: 10-releases-and-versioning
part: 2
levels: [1, 2, 3, 4]
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Релизы и версии

🌐 **Русский** · [English](overview.en.md)

> Как превратить коммит в версию: номер по semver, тег, changelog, GitHub Release и пакет в реестре — автоматически и без ручных ошибок.

## Коротко

Релиз — это неизменяемая точка истории с номером версии, описанием изменений и собранными файлами. **Семантическое версионирование (semver)** задаёт смысл номера `MAJOR.MINOR.PATCH`. **Conventional Commits** — формат сообщений коммитов, из которого инструменты сами выводят следующую версию и changelog. CI собирает релиз по тегу или по слиянию release PR и публикует его: GitHub Release, PyPI, npm, реестр образов.

## Ключевые идеи

- Номер версии — обещание пользователям: MAJOR ломает, MINOR добавляет, PATCH чинит.
- Тег `vX.Y.Z` — источник истины для релиза; версия в файле проекта должна с ним совпадать.
- Сообщения коммитов в формате `feat:`, `fix:`, `feat!:` позволяют вычислить версию и changelog автоматически.
- release-please копит изменения в release PR, semantic-release выпускает сразу на каждый push.
- Публикация в реестр — отдельный job с минимальными правами; PyPI и npm принимают OIDC вместо токенов.
- Уже опубликованную версию нельзя «переопубликовать»: исправление — это новая версия.

## Минимальный пример

```yaml
name: Release
on:
  push:
    tags: ["v*.*.*"]
permissions:
  contents: read
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - name: Tag must match pyproject version
        run: |
          version=$(python -c 'import tomllib; print(tomllib.load(open("pyproject.toml", "rb"))["project"]["version"])')
          echo "tag=$GITHUB_REF_NAME pyproject=$version"
          if [ "v$version" != "$GITHUB_REF_NAME" ]; then
            echo "::error::tag $GITHUB_REF_NAME does not match version $version"
            exit 1
          fi
      - run: pip install build==1.3.0
      - run: python -m build
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  release:
    needs: build
    runs-on: ubuntu-latest
    permissions:
      contents: write
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist/
      - run: gh release create "$GITHUB_REF_NAME" dist/* --repo "$GITHUB_REPOSITORY" --generate-notes --verify-tag
        env:
          GH_TOKEN: ${{ github.token }}
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Подход |
|---|---|
| Библиотека, CLI, пакет — у вас есть потребители | semver + релизы по тегу + changelog |
| Команда пишет Conventional Commits | release-please или semantic-release |
| Веб-сервис, который деплоится с каждого коммита | версия = SHA коммита или дата; релизы не обязательны |
| Прототип | без формальных релизов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | semver, теги, workflow релиза по тегу, Conventional Commits, changelog |
| [2. Продвинутая теория](advanced.ru.md) | release-please и semantic-release, публикация в PyPI через OIDC, ручной релиз, release notes, неизменяемые релизы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 10-releases-and-versioning level 5` |
| 6. Тесты | пока не создан — `/learn cicd 10-releases-and-versioning level 6` |

## Связанные материалы

- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md) (артефакты), [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md)
- Теги и ветки: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)
- Теги образов: [08 · Контейнеры в CI](../08-containers-in-ci/overview.ru.md)
- Дальше: [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md)
- Дальше: [15 · Цепочка поставок](../15-supply-chain/overview.ru.md) — подписанные релизы
- [GitHub CLI (gh)](../../tools/gh/overview.ru.md)
- [Образ Docker в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- [Автоматические релизы](../../recipes/automated-releases/overview.ru.md)
