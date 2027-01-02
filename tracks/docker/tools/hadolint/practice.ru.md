---
title: "Практикум: hadolint"
lang: ru
track: docker
kind: library
doc: practice
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Практикум: hadolint

🌐 **Русский** · [English](practice.en.md)

Плохой Dockerfile проверяется линтером, исправляется и проверяется снова. Затем настраиваются исключения, порог ошибок и проверка перед сборкой.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

hadolint запускается из образа и читает Dockerfile со стандартного ввода, устанавливать его не нужно. Функция `lint` сокращает команду и передаёт дополнительные параметры.

```bash
docker pull -q hadolint/hadolint:latest-alpine
docker run --rm hadolint/hadolint:latest-alpine hadolint --version
mkdir -p /tmp/dt-hadolint && cd /tmp/dt-hadolint
lint() { f=$1; shift; docker run --rm -i hadolint/hadolint:latest-alpine hadolint "$@" - < "$f"; }
```

```text
docker.io/hadolint/hadolint:latest-alpine
Haskell Dockerfile Linter 2.20.0
```

## Часть 1. Первая проверка

```bash
cat > Dockerfile <<'EOT'
FROM python:latest
WORKDIR app
ADD app.py .
RUN cd /tmp && pip install requests
CMD python app/app.py
EOT
echo 'print("hi")' > app.py
lint Dockerfile; echo "exit=$?"
```

```text
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
-:2 DL3000 error: Use absolute WORKDIR
-:3 DL3020 error: Use COPY instead of ADD for files and folders
-:4 DL3003 warning: Use WORKDIR to switch to a directory
-:4 DL3042 warning: Avoid use of cache directory with pip. Use `pip install --no-cache-dir <package>`
-:4 DL3013 warning: Pin versions in pip. Instead of `pip install <package>` use `pip install <package>==<version>` or `pip install --requirement <requirements f…
-:5 DL3025 warning: Use arguments JSON notation for CMD and ENTRYPOINT arguments
exit=1
```

**Проверка:** каждая строка — номер строки файла, код правила, уровень и совет. Код возврата 1: в CI такая проверка остановит сборку.

## Часть 2. Исправление

```bash
cat > Dockerfile.fixed <<'EOT'
FROM python:3.12-alpine
WORKDIR /app
COPY app.py .
RUN pip install --no-cache-dir requests==2.32.5
USER 10001
CMD ["python", "app.py"]
EOT
lint Dockerfile.fixed; echo "exit=$?"
```

```text
exit=0
```

**Проверка:** замечаний нет, код возврата 0.

## Часть 3. Ошибки внутри RUN

hadolint проверяет и команды оболочки: правила `SC…` приходят из ShellCheck.

```bash
cat > Dockerfile.shell <<'EOT'
FROM alpine:3.22
RUN NAME="a b"; mkdir $NAME
RUN wget -qO- https://example.com | sh
EOT
lint Dockerfile.shell; echo "exit=$?"
```

```text
-:2 SC2086 info: Double quote to prevent globbing and word splitting.
-:3 DL4006 warning: Set the SHELL option -o pipefail before RUN with a pipe in it. If you are using /bin/sh in an alpine image or if your shell is symlinked to …
exit=1
```

## Часть 4. Порог ошибок

`--failure-threshold` решает, с какого уровня код возврата станет ненулевым. Сообщения при этом не пропадают.

```bash
cat > Dockerfile.warn <<'EOT'
FROM alpine:latest
CMD ["true"]
EOT
lint Dockerfile.warn; echo "default: exit=$?"
lint Dockerfile.warn --failure-threshold error; echo "threshold error: exit=$?"
```

```text
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
default: exit=1
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
threshold error: exit=0
```

## Часть 5. Исключения

Исключение ставится комментарием рядом с инструкцией и касается только её, поэтому причина видна при чтении файла.

```bash
cat > Dockerfile.ignore <<'EOT'
FROM debian:13
# hadolint ignore=DL3008 # security updates must stay current
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
EOT
lint Dockerfile.ignore; echo "exit=$?"
lint Dockerfile.ignore --disable-ignore-pragma; echo "without the pragma: exit=$?"
```

```text
exit=0
-:3 DL3008 warning: Pin versions in apt get install. Instead of `apt-get install <package>` use `apt-get install <package>=<version>`
without the pragma: exit=1
```

**Проверка:** с комментарием проверка проходит, без него правило `DL3008` срабатывает.

## Часть 6. Общие настройки проекта

Файл `.hadolint.yaml` кладут в корень репозитория. Образ не видит папку проекта, поэтому файл монтируется и передаётся параметром `-c`; установленный hadolint нашёл бы его сам.

```bash
cat > .hadolint.yaml <<'EOT'
failure-threshold: warning
override:
  error:
    - DL3007
trustedRegistries:
  - ghcr.io
EOT
docker run --rm -i -v "$(cygpath -m "$PWD" 2>/dev/null || pwd)/.hadolint.yaml:/cfg.yaml" hadolint/hadolint:latest-alpine hadolint -c /cfg.yaml - < Dockerfile.warn; echo "exit=$?"
```

```text
-:1 DL3007 error: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
-:1 DL3026 error: Use only an allowed registry (ghcr.io) in the FROM image
exit=1
```

**Проверка:** `DL3007` стал ошибкой, а `DL3026` требует образ из доверенного реестра.

## Часть 7. Проверка перед сборкой

`docker build --check` разбирает файл своими правилами и ничего не собирает. Он находит меньше, зато не требует отдельного инструмента.

```bash
docker build --check . 2>&1 | grep -E '^(WARNING|Check)'
lint Dockerfile.fixed && docker build --check -q -f Dockerfile.fixed . >/dev/null 2>&1 && echo "ready to build"
```

```text
Check complete, 2 warnings have been found!
WARNING: WorkdirRelativePath - https://docs.docker.com/go/dockerfile/rule/workdir-relative-path/
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
ready to build
```

## Убрать за собой

```bash
docker image rm hadolint/hadolint:latest-alpine >/dev/null && echo "image removed"
cd ~ && rm -rf /tmp/dt-hadolint
```

```text
image removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
