---
title: "Практикум: секреты и окружения"
lang: ru
track: cicd
kind: module
doc: practice
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Практикум: секреты и окружения

🌐 **Русский** · [English](practice.en.md)

Секреты и переменные, маскирование в логах и его пределы, права `GITHUB_TOKEN` и окружения. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci06 && cd learn-ci06
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig06" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Секреты и переменные

Значение `s3cr3t-value` — учебное. Настоящие секреты не передают в командной строке: она остаётся в истории терминала.

```bash
mkdir -p .github/workflows
cat > .github/workflows/secrets.yml <<'EOF'
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add secrets workflow"
act workflow_dispatch -W .github/workflows/secrets.yml --secret API_TOKEN=s3cr3t-value --var REGION=eu-west 2>&1 | grep -E 'Job |\| '
```

```text
workflow is valid
[Secrets/deploy]   | region=eu-west
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 12
[Secrets/deploy]   | base64: czNjcjN0LXZhbHVl
[Secrets/deploy]   | token is configured
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

**Проверка:** сам токен заменён на `***`, а его base64-представление напечатано открытым текстом.

## Часть 2. Без секрета

```bash
act workflow_dispatch -W .github/workflows/secrets.yml 2>&1 | grep -E 'Job |\| '
```

```text
[Secrets/deploy]   | region=
[Secrets/deploy]   | token:
[Secrets/deploy]   | length: 0
[Secrets/deploy]   | base64:
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

## Часть 3. Секреты из файла

```bash
echo 'API_TOKEN=from-file-123' > .secrets
echo '.secrets' >> .gitignore                        # never commit this file
act workflow_dispatch -W .github/workflows/secrets.yml 2>&1 | grep -E 'token:|length:'
git status --short
rm .secrets
```

```text
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 13
?? .gitignore
```

## Часть 4. Окружения на GitHub

⚠️ Проверить: настройка выполняется в веб-интерфейсе своего тестового репозитория и при составлении практикума не выполнялась. Settings → Environments → New environment `production`: добавьте Required reviewers и секрет окружения. Задание с `environment: production` остановится и будет ждать подтверждения.

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci06 gitconfig06
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
