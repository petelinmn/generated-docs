---
title: "Практикум: безопасность конвейера"
lang: ru
track: cicd
kind: module
doc: practice
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Практикум: безопасность конвейера

🌐 **Русский** · [English](practice.en.md)

Внедрение команды через заголовок pull request, исправление через `env`, минимальные права и закрепление actions по SHA. Атака разыгрывается локально в контейнере act. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci14 && cd learn-ci14
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig14" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Уязвимый workflow

```bash
mkdir -p .github/workflows
cat > .github/workflows/greet.yml <<'EOF'
name: Greet
on: pull_request
permissions: {}
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: ${{ github.event.pull_request.title }}"
EOF
cat > ../evil.json <<'EOF'
{"pull_request": {"title": "fix typo\"; echo \"INJECTED: running as $(id -un)\"; echo \"", "head": {"ref": "fix"}, "base": {"ref": "main"}}}
EOF
git add . && git commit -qm "Add greeting"
act pull_request -e ../evil.json -W .github/workflows/greet.yml 2>&1 | grep -E 'Job |\| '
actionlint .github/workflows/greet.yml | head -1
```

```text
[Greet/greet]   | Thanks for the PR: fix typo
[Greet/greet]   | INJECTED: running as root
[Greet/greet]   |
[Greet/greet] 🏁  Job succeeded
.github/workflows/greet.yml:8:43: "github.event.pull_request.title" is potentially untrusted. avoid using it directly in inline scripts. instead, pass it thr...
```

**Проверка:** строка `INJECTED` — это выполненная команда из заголовка PR; actionlint находит проблему без запуска.

## Часть 2. Исправление: значение через env

```bash
sed -i 's|      - run: \||      - env:\n          TITLE: ${{ github.event.pull_request.title }}\n        run: \||; s|\${{ github.event.pull_request.title }}"$|$TITLE"|' .github/workflows/greet.yml
cat .github/workflows/greet.yml | tail -4
actionlint .github/workflows/greet.yml && echo "no findings"
git commit -qam "Fix the injection"
act pull_request -e ../evil.json -W .github/workflows/greet.yml 2>&1 | grep -E 'Job |\| '
```

```text
      - env:
          TITLE: ${{ github.event.pull_request.title }}
        run: |
          echo "Thanks for the PR: $TITLE"
no findings
[Greet/greet]   | Thanks for the PR: fix typo"; echo "INJECTED: running as $(id -un)"; echo "
[Greet/greet] 🏁  Job succeeded
```

## Часть 3. Закрепление по SHA и минимальные права

```bash
git ls-remote https://github.com/actions/checkout refs/tags/v7.0.1        # needs the network
git ls-remote https://github.com/actions/setup-python refs/tags/v7.1.0
cat > .github/workflows/pinned.yml <<'EOF'
name: Pinned
on: push
permissions: {}
jobs:
  test:
    runs-on: ubuntu-latest
    permissions:
      contents: read
    steps:
      - uses: actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1
        with:
          persist-credentials: false
      - uses: actions/setup-python@6d4fd22b20465ccc0f7354476588e8df7c9ca0e0 # v7.1.0
        with:
          python-version: "3.13"
      - run: python --version
EOF
actionlint .github/workflows/pinned.yml && echo "valid"
git add . && git commit -qm "Add pinned workflow"
act push -W .github/workflows/pinned.yml 2>&1 | grep -E 'Job |\| Python|Failure'
```

```text
3d3c42e5aac5ba805825da76410c181273ba90b1	refs/tags/v7.0.1
6d4fd22b20465ccc0f7354476588e8df7c9ca0e0	refs/tags/v7.1.0
valid
[Pinned/test]   | Python 3.13.18
[Pinned/test] 🏁  Job succeeded
```

SHA из комментария сверяют с выводом `git ls-remote`: тег можно переставить, коммит — нет.

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci14 gitconfig14
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
