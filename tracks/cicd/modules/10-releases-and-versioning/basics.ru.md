---
title: "Релизы и версии: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Релизы и версии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [02 · Git для CI/CD](../02-git-workflows/basics.ru.md) и [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. Пример — Python-пакет `learn-calc` с тегом `v1.4.2`.

## О чём этот модуль

Выпуск — это не просто «залить код»: у него должен быть номер, по которому пользователь понимает, безопасно ли обновляться, и описание изменений. Модуль объясняет семантическое версионирование (SemVer), теги и GitHub Release, workflow выпуска по тегу, Conventional Commits и журнал изменений (changelog); сквозной сценарий на Python выбирает следующую версию по сообщениям коммитов, сортирует версии с предварительными выпусками и собирает changelog. Опирается на [модуль 02](../02-git-workflows/basics.ru.md) (теги), [модуль 08](../08-containers-in-ci/basics.ru.md) (теги образов по версии) и [модуль 09](../09-quality-gates/basics.ru.md) (выпускается только то, что прошло проверки).

К концу модуля читатель умеет:

- выбрать MAJOR, MINOR или PATCH по характеру изменений;
- писать сообщения коммитов в формате Conventional Commits;
- упорядочивать версии с предварительными метками (`-rc.1`);
- объяснить, как тег запускает выпуск.

## Зачем релизы

Пока код живёт только в ветке `main`, пользователь не знает, какое состояние стабильно и что изменилось. Релиз отвечает на три вопроса:

- **что** — номер версии и тег в git, указывающий на конкретный коммит;
- **что изменилось** — changelog или release notes;
- **что скачать** — собранные файлы: пакет в реестре, архив в GitHub Release, образ.

В CI релиз — обычный workflow, который запускается на тег (или на слияние release PR) и делает сборку и публикацию без ручных шагов.

## Семантическое версионирование

Semver 2.0.0 — номер `MAJOR.MINOR.PATCH`:

| Часть | Когда увеличивается | Пример |
|---|---|---|
| MAJOR | несовместимое изменение публичного API | `1.4.2 → 2.0.0` |
| MINOR | новая обратно совместимая функциональность | `1.4.2 → 1.5.0` |
| PATCH | обратно совместимое исправление ошибки | `1.4.2 → 1.4.3` |

- При увеличении части младшие сбрасываются в ноль.
- Pre-release пишется через дефис: `2.0.0-rc.1`; такая версия младше `2.0.0`.
- Ведущие нули запрещены: `01.6.0` — не semver.
- `v` в `v1.5.0` — не часть версии, а префикс тега, принятый по соглашению.

## Теги и GitHub Release

Тег git — имя для коммита. Для релизов используют аннотированные теги:

```bash
git tag -a v1.5.0 -m "Release 1.5.0"
git push origin v1.5.0
```

GitHub Release — страница поверх тега: описание, файлы для скачивания, отметки *pre-release* и *latest*. Создаётся в интерфейсе, через API или из workflow командой `gh release create` (GitHub CLI предустановлен на раннерах GitHub, токен передаётся в переменной `GH_TOKEN`).

## Workflow релиза по тегу

Проект и workflow:

```toml
# pyproject.toml
[build-system]
requires = ["setuptools>=80"]
build-backend = "setuptools.build_meta"

[project]
name = "learn-calc"
version = "1.4.2"
requires-python = ">=3.12"
```

```yaml
# .github/workflows/release.yml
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

- `on.push.tags` с шаблоном `v*.*.*` — workflow запускается только на теги версий, не на ветки.
- Job `build` с правами только на чтение проверяет тег, собирает пакет и сохраняет его артефактом.
- Job `release` получает `contents: write` — единственный, кому нужна запись, — и создаёт GitHub Release с файлами и автоматически сгенерированными release notes. `--verify-tag` не даст `gh` создать тег, если его нет.

Тег поставили, а версию в `pyproject.toml` поднять забыли:

```console
$ git tag v1.5.0 && act push -W .github/workflows/release.yml -j build -e tag.json   # {"ref": "refs/tags/v1.5.0"}
[Release/build]   ✅  Success - Main actions/checkout@v7
[Release/build]   ✅  Success - Main actions/setup-python@v7
[Release/build]   | tag=v1.5.0 pyproject=1.4.2
[Release/build]   ❗  ::error::tag v1.5.0 does not match version 1.4.2
[Release/build]   ❌  Failure - Main Tag must match pyproject version
[Release/build] 🏁  Job failed
```

Проверка остановила релиз до публикации. Поднимаем версию, переносим тег:

```console
$ sed -i 's/1.4.2/1.5.0/' pyproject.toml && git commit -am "chore(release): 1.5.0" && git tag -f v1.5.0
$ act push -W .github/workflows/release.yml -j build -e tag.json --artifact-server-path /tmp/artifacts
[Release/build]   | tag=v1.5.0 pyproject=1.5.0
[Release/build]   ✅  Success - Main Tag must match pyproject version
[Release/build]   ✅  Success - Main pip install build==1.3.0
[Release/build]   | Successfully built learn_calc-1.5.0.tar.gz and learn_calc-1.5.0-py3-none-any.whl
[Release/build]   ✅  Success - Main python -m build
[Release/build]   | Artifact dist has been successfully uploaded! Final size is 1920 bytes. Artifact ID is 1281379241
[Release/build]   ✅  Success - Main actions/upload-artifact@v4
[Release/build] 🏁  Job succeeded
```

Для запуска в act `upload-artifact@v7` заменён на `@v4` с `--artifact-server-path` (см. [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md)). Job `release` в act не запускался: ему нужен настоящий GitHub.

## Conventional Commits

Формат сообщения коммита (Conventional Commits 1.0.0):

```text
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

| Коммит | Изменение версии |
|---|---|
| `fix: handle negative zero` | PATCH |
| `feat(cli): add --json flag` | MINOR |
| `feat!: drop Python 3.11` или футер `BREAKING CHANGE: …` | MAJOR |
| `docs:`, `chore:`, `ci:`, `refactor:`, `test:` … | не меняет версию |

Из такой истории следующую версию вычисляет программа. Упрощённая версия того, что делают release-please и semantic-release:

```python
# scripts/next_version.py
"""Compute the next semver from Conventional Commits since the last tag."""
import re
import subprocess
import sys

HEADER = re.compile(r"^(?P<type>\w+)(?:\((?P<scope>[^)]*)\))?(?P<bang>!)?: (?P<desc>.+)$")


def git(*args):
    return subprocess.run(["git", *args], check=True, capture_output=True, text=True).stdout


def bump_kind(messages):
    kind = None
    for msg in messages:
        header, _, body = msg.partition("\n")
        m = HEADER.match(header)
        if not m:
            continue
        if m["bang"] or re.search(r"^BREAKING[ -]CHANGE: ", body, re.M):
            return "major"
        if m["type"] == "feat":
            kind = "minor"
        elif m["type"] == "fix" and kind is None:
            kind = "patch"
    return kind


def next_version(current, kind):
    major, minor, patch = map(int, current.split("."))
    if kind == "major":
        return f"{major + 1}.0.0"
    if kind == "minor":
        return f"{major}.{minor + 1}.0"
    return f"{major}.{minor}.{patch + 1}"


if __name__ == "__main__":
    last = git("describe", "--tags", "--abbrev=0").strip()
    log = git("log", f"{last}..HEAD", "--format=%B%x00")
    messages = [m.strip() for m in log.split("\x00") if m.strip()]
    kind = bump_kind(messages)
    if kind is None:
        sys.exit(f"{last}: nothing to release")
    print(f"{last} -> v{next_version(last.lstrip('v'), kind)} ({kind}, {len(messages)} commits)")
```

```console
$ git log --oneline v1.4.2..HEAD
df8ac5b chore: bump ruff
f2078e0 feat(cli): add --json flag
04c3468 docs: describe add()
38ca1a1 fix: handle negative zero
$ python scripts/next_version.py
v1.4.2 -> v1.5.0 (minor, 4 commits)
```

Один `feat` среди `fix`, `docs` и `chore` — значит MINOR.

## Changelog

Changelog собирается из тех же коммитов: `feat` — в раздел «Features», `fix` — в «Bug Fixes», остальное пропускается. Скрипт `scripts/changelog.py` — в [упражнении 2](exercises.ru.md); его вывод для той же истории:

```console
$ python scripts/changelog.py 1.5.0
## 1.5.0

### Features

- **cli:** add --json flag (f2078e0)

### Bug Fixes

- handle negative zero (38ca1a1)
```

Если в команде не пишут Conventional Commits, есть второй путь — release notes GitHub по меткам PR (см. [продвинутую теорию](advanced.ru.md#release-notes-по-меткам-pr)).

## Частые ошибки

- Тег не совпадает с версией в файле проекта — опубликован не тот номер.
- Workflow релиза запускается на каждый push, а не на тег.
- Права `contents: write` на весь workflow, а не на один job.
- Перезапись тега после публикации: у пользователей и в кэшах уже старое содержимое.
- `chore: …` для изменения, которое ломает API: инструмент выпустит PATCH вместо MAJOR.

## Аналогия: номера версий в инструкции к прибору

Номер вида 2.7.1 подобен номеру редакции правил: поправка опечатки (PATCH) не требует перечитывать правила, новые разрешённые приёмы (MINOR) их дополняют, а изменение основных принципов (MAJOR) требует переучиться. Метка «проект» или «кандидат» (`-rc.1`) предупреждает, что редакция ещё не окончательна и стоит раньше итоговой.

```mermaid
flowchart LR
  C[commits since last tag] --> K{highest kind}
  K -->|breaking| MA[MAJOR + 1]
  K -->|feat| MI[MINOR + 1]
  K -->|fix| PA[PATCH + 1]
  K -->|docs, chore| N[no release]
  MA --> T[tag vX.Y.Z]
  MI --> T
  PA --> T
  T --> R[release workflow]
```

## Сценарий: следующая версия и changelog

`bump` выбирает следующую версию по сообщениям коммитов: нарушение совместимости (`!` или `BREAKING CHANGE`) даёт MAJOR, `feat` — MINOR, `fix` — PATCH, а документация и служебные изменения выпуска не требуют. `sort_key` упорядочивает версии по правилам SemVer, включая предварительные выпуски. `changelog` группирует изменения. Скрипт `release.py` использует только стандартную библиотеку (Python 3.13):

```python
import re

def parse(v):
    m = re.fullmatch(r"(\d+)\.(\d+)\.(\d+)(?:-([0-9A-Za-z.-]+))?", v)
    major, minor, patch, pre = m.groups()
    return int(major), int(minor), int(patch), pre

def bump(version, commits):
    """Pick the next version from Conventional Commits: breaking > feat > fix."""
    major, minor, patch, _ = parse(version)
    kinds = set()
    for c in commits:
        head = c.split(":")[0]
        if head.endswith("!") or "BREAKING CHANGE" in c:
            kinds.add("major")
        elif head.startswith("feat"):
            kinds.add("minor")
        elif head.startswith("fix"):
            kinds.add("patch")
    if "major" in kinds: return f"{major + 1}.0.0"
    if "minor" in kinds: return f"{major}.{minor + 1}.0"
    if "patch" in kinds: return f"{major}.{minor}.{patch + 1}"
    return version                      # docs/chore only: no release

def sort_key(v):
    major, minor, patch, pre = parse(v)
    # a prerelease sorts BEFORE the release it precedes; compare identifiers one by one
    pre_key = (1,) if pre is None else (0, *[(0, int(p), "") if p.isdigit() else (1, 0, p) for p in pre.split(".")])
    return (major, minor, patch, pre_key)

def changelog(version, commits):
    groups = {"feat": "Features", "fix": "Fixes"}
    lines = [f"## {version}"]
    for kind, title in groups.items():
        items = [c.split(": ", 1)[1] for c in commits if c.split(":")[0].rstrip("!").startswith(kind)]
        if items:
            lines += [f"### {title}"] + [f"- {i}" for i in items]
    return "\n".join(lines)

print(bump("1.4.2", ["fix: rounding", "docs: typo"]))
print(bump("1.4.2", ["fix: rounding", "feat: coupons"]))
print(bump("1.4.2", ["feat!: new totals API", "feat: coupons"]))
print(bump("1.4.2", ["docs: readme", "chore: bump ci"]))
order = ["1.10.0", "1.2.0", "1.2.0-rc.1", "1.2.0-beta.2", "1.2.0-beta.11", "1.9.9"]
print(sorted(order, key=sort_key))
print("as text:", sorted(order))
print(changelog("1.5.0", ["feat: coupons", "fix: rounding", "docs: readme"]))
```

```text
1.4.3
1.5.0
2.0.0
1.4.2
['1.2.0-beta.2', '1.2.0-beta.11', '1.2.0-rc.1', '1.2.0', '1.9.9', '1.10.0']
as text: ['1.10.0', '1.2.0', '1.2.0-beta.11', '1.2.0-beta.2', '1.2.0-rc.1', '1.9.9']
## 1.5.0
### Features
- coupons
### Fixes
- rounding
```

### Разбор

- Версии: исправление даёт `1.4.3`, добавление функции — `1.5.0`, несовместимое изменение — `2.0.0` (старшая часть побеждает), а только документация и `chore` оставляют `1.4.2`, и выпускать нечего. При старшем номере сбрасываются младшие.
- Сортировка: как строки `1.10.0` оказалась бы раньше `1.2.0`, а предварительные выпуски — после финального. По правилам SemVer числа сравниваются как числа (`1.2.0` < `1.9.9` < `1.10.0`), `beta.2` < `beta.11` < `rc.1`, и все они раньше `1.2.0`.
- Changelog собран из тех же сообщений: `docs` не попал в список, так как не влияет на пользователя. Формат Conventional Commits делает историю машиночитаемой, и выпуск можно автоматизировать.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| SemVer | библиотеки и API, у которых есть потребители | приложение с датой выпуска: CalVer (`2026.12`) |
| Conventional Commits | автоматические версии и changelog | команда не готова соблюдать формат: ручной changelog |
| выпуск по тегу | чёткая точка выпуска и повтор по тегу | непрерывное развёртывание каждой сборки |
| предварительные метки (`-rc.1`) | проверка кандидата пользователями | внутренний сервис с одним потребителем |

Сравнение: SemVer обещает совместимость в рамках MAJOR, но решение о том, что считать несовместимым, принимает человек. Календарное версионирование (CalVer) удобно приложениям, где важна дата. Что и когда выкатывать в окружения — в [стратегиях развёртывания](../11-deployment-strategies/basics.ru.md).

## Попробуйте сами

1. Вызовите `bump("1.4.2", ["fix!: drop old field"])`. Какая версия получится?
2. Что даст `bump("0.9.0", ["feat: a"])` и почему версии `0.x` особые?
3. Почему `sorted(["1.10.0", "1.2.0"])` как строки неверно?

<details>
<summary>Ответы</summary>

1. `2.0.0`: восклицательный знак после типа означает несовместимое изменение, неважно, что тип — `fix`.
2. `0.10.0`. Формально до `1.0.0` API считается нестабильным, и любое изменение может ломать совместимость, поэтому многие проекты не придерживаются схемы строго.
3. Строки сравниваются посимвольно: `"1.1"` меньше `"1.2"`, и `1.10.0` оказывается раньше `1.2.0`. Версии разбирают на числа.

</details>

## Итоги

- SemVer: MAJOR — несовместимое, MINOR — новая функция, PATCH — исправление.
- Conventional Commits делают тип изменения читаемым для машины и позволяют выбирать версию автоматически.
- Версии сравнивают по числам, а предварительные метки идут перед финальным выпуском.
- Тег запускает workflow выпуска, который собирает артефакты и создаёт GitHub Release.

**Дальше:** версия готова; как безопасно доставить её пользователям, не останавливая сервис, — в модуле [«Стратегии развёртывания»](../11-deployment-strategies/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): release-please, публикация в PyPI, ручной релиз
- [02 · Git для CI/CD](../02-git-workflows/overview.ru.md) — теги и ветки
- [08 · Контейнеры в CI](../08-containers-in-ci/basics.ru.md) — теги образов из версий

## Источники

- [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [GitHub CLI: gh release create](https://cli.github.com/manual/gh_release_create)
- [GitHub Docs: Using GitHub CLI in workflows](https://docs.github.com/en/actions/using-workflows/using-github-cli-in-workflows)
