---
title: "Практикум: контейнеры в CI"
lang: ru
track: cicd
kind: module
doc: practice
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Практикум: контейнеры в CI

🌐 **Русский** · [English](practice.en.md)

Сборка образа приложения, workflow сборки и публикации, задание в контейнере с сервисом PostgreSQL. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci08 && cd learn-ci08
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig08" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Образ приложения

```bash
cat > price.py <<'EOF'
def total(items, discount=0.0):
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
EOF
cat > Dockerfile <<'EOF'
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "from price import total; print(total([(10.0, 2), (5.5, 1)], 0.1))"]
EOF
docker build -q -t learn/shop:ci . > /dev/null && docker run --rm learn/shop:ci
```

```text
22.95
```

## Часть 2. Workflow сборки образа

```bash
mkdir -p .github/workflows
cat > .github/workflows/image.yml <<'EOF'
name: Image
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: docker/setup-buildx-action@v4
        with:
          driver: docker
      - uses: docker/build-push-action@v7
        with:
          context: .
          load: true
          push: false
          tags: learn/shop:ci
      - run: docker run --rm learn/shop:ci
EOF
actionlint && echo "workflow is valid"
```

```text
workflow is valid
```

⚠️ Проверить: чтобы этот workflow выполнился в act, контейнеру задания нужен доступ к сокету Docker вашей машины, а это права администратора над ней. Здесь он отключён (`--container-daemon-socket -` в `.actrc`), и запуск при составлении практикума не выполнялся. На GitHub сокет есть на раннере, и workflow работает без настроек.

## Часть 3. Задание в контейнере и сервис

```bash
cat > .github/workflows/services.yml <<'EOF'
name: Services
on: workflow_dispatch
jobs:
  db-test:
    runs-on: ubuntu-latest
    container: postgres:17-alpine
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: postgres
        options: >-
          --health-cmd pg_isready
          --health-interval 5s
          --health-timeout 5s
          --health-retries 5
    steps:
      - name: Query the service
        env:
          PGHOST: postgres
          PGUSER: postgres
          PGPASSWORD: postgres
        run: |
          psql -tAc "select 'server ' || current_setting('server_version')"
          psql -tAc "create table orders(id int, total numeric); insert into orders values (1, 22.95); select sum(total) from orders"
EOF
actionlint && echo "valid"
git add . && git commit -qm "Add workflows"
act workflow_dispatch -W .github/workflows/services.yml 2>&1 | grep -E 'Job |Failure|\| '
```

```text
valid
[Services/db-test]   | server 17.12
[Services/db-test]   | CREATE TABLE
[Services/db-test]   | INSERT 0 1
[Services/db-test]   | 22.95
[Services/db-test] 🏁  Job succeeded
```

**Проверка:** задание обращается к базе по имени сервиса `postgres`.

## Часть 4. Образ за собой

```bash
docker rmi learn/shop:ci | head -1
```

```text
Untagged: learn/shop:ci
```

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci08 gitconfig08
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
