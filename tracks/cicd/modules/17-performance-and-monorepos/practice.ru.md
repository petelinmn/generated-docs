---
title: "Практикум: скорость и монорепозитории"
lang: ru
track: cicd
kind: module
doc: practice
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Практикум: скорость и монорепозитории

🌐 **Русский** · [English](practice.en.md)

Запуск только затронутых пакетов монорепозитория через матрицу, построенную первым заданием, и параллельные шарды тестов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci17 && cd learn-ci17
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig17" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Монорепозиторий

```bash
mkdir -p core billing orders docs .github/workflows
for p in core billing orders docs; do echo "# $p" > $p/README; done
cat > affected.sh <<'EOF'
#!/usr/bin/env bash
# Print the JSON list of packages to test: billing and orders depend on core.
set -euo pipefail
changed=$(git diff --name-only HEAD~1 | cut -d/ -f1 | sort -u)
grep -qx core <<< "$changed" && changed=$(printf 'core\nbilling\norders\n%s' "$changed")
list=$(grep -xE 'core|billing|orders' <<< "$changed" | sort -u | sed 's/.*/"&"/' | paste -sd, -)
echo "[$list]"
EOF
git add . && git commit -qm "Initial"
```

## Часть 2. Что затронуто

```bash
echo x >> billing/README && git commit -qam "billing change" && bash affected.sh
echo x >> core/README && git commit -qam "core change" && bash affected.sh
echo x >> docs/README && git commit -qam "docs change" && bash affected.sh
```

```text
["billing"]
["billing","core","orders"]
```

## Часть 3. Матрица из первого задания

```bash
cat > .github/workflows/mono.yml <<'EOF'
name: Monorepo
on: push
jobs:
  changes:
    runs-on: ubuntu-latest
    outputs:
      packages: ${{ steps.affected.outputs.packages }}
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 2
      - id: affected
        run: echo "packages=$(bash affected.sh)" >> "$GITHUB_OUTPUT"
  test:
    needs: changes
    if: needs.changes.outputs.packages != '[]'
    strategy:
      matrix:
        package: ${{ fromJSON(needs.changes.outputs.packages) }}
    runs-on: ubuntu-latest
    steps:
      - run: echo "testing ${{ matrix.package }}"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "ci: monorepo workflow"
echo y >> core/README && git commit -qam "core change" && act push 2>&1 | grep -E 'Job |\| '
echo y >> docs/README && git commit -qam "docs change" && act push 2>&1 | grep -E 'Job |\| '
```

```text
workflow is valid
[Monorepo/changes] 🏁  Job succeeded
[Monorepo/test-2 ]   | testing core
[Monorepo/test-2 ] 🏁  Job succeeded
[Monorepo/test-3 ]   | testing orders
[Monorepo/test-1 ]   | testing billing
[Monorepo/test-3 ] 🏁  Job succeeded
[Monorepo/test-1 ] 🏁  Job succeeded
[Monorepo/changes] 🏁  Job succeeded
```

**Проверка:** после изменения только `docs` задание `test` не запускается.

## Часть 4. Шарды и отмена устаревших запусков

```bash
cat > .github/workflows/shards.yml <<'EOF'
name: Shards
on: push
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: true
jobs:
  test:
    strategy:
      matrix:
        shard: [1, 2, 3]
    runs-on: ubuntu-latest
    steps:
      - run: seq 1 9 | awk -v s=${{ matrix.shard }} '(NR - 1) % 3 == s - 1' | paste -sd' ' -
EOF
actionlint && echo "valid"
git add . && git commit -qm "ci: shards"
act push -W .github/workflows/shards.yml 2>&1 | grep -E 'Job |\| '
```

```text
valid
[Shards/test-1] ⭐ Run Main seq 1 9 | awk -v s=1 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-2] ⭐ Run Main seq 1 9 | awk -v s=2 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-3] ⭐ Run Main seq 1 9 | awk -v s=3 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-1]   | 1 4 7
[Shards/test-1]   ✅  Success - Main seq 1 9 | awk -v s=1 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [501.9657ms]
[Shards/test-2]   | 2 5 8
[Shards/test-3]   | 3 6 9
[Shards/test-2]   ✅  Success - Main seq 1 9 | awk -v s=2 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [500.2809ms]
[Shards/test-3]   ✅  Success - Main seq 1 9 | awk -v s=3 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [492.178ms]
[Shards/test-1] 🏁  Job succeeded
[Shards/test-3] 🏁  Job succeeded
[Shards/test-2] 🏁  Job succeeded
```

`concurrency` отменяет прошлый запуск на GitHub; act запускает только один и эту отмену не показывает.

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci17 gitconfig17
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
