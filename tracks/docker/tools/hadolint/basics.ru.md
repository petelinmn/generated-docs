---
title: "hadolint: базовая теория"
lang: ru
track: docker
kind: library
doc: basics
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится из пакетного менеджера, готовым бинарным файлом из релиза или образом `hadolint/hadolint`, который читает Dockerfile из stdin: `docker run --rm -i hadolint/hadolint < Dockerfile`.

## Что не так в этом файле

```dockerfile
FROM python:latest
WORKDIR app
ADD app.py .
RUN cd /tmp && pip install requests
CMD python app/app.py
```

По таблице правил hadolint здесь ожидаются:

| Правило | Уровень | Смысл |
|---|---|---|
| `DL3007` | warning | тег `latest` меняется со временем |
| `DL3000` | error | `WORKDIR` должен быть абсолютным |
| `DL3020` | error | для файлов нужен `COPY`, а не `ADD` |
| `DL3003` | warning | вместо `cd` используйте `WORKDIR` |
| `DL3013` | warning | версия пакета pip не закреплена |
| `DL3042` | warning | не сохраняйте кэш pip (`--no-cache-dir`) |
| `DL3025` | warning | `CMD` в JSON-форме |

Исправленный вариант:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY app.py .
RUN pip install --no-cache-dir requests==2.32.5
USER 10001
CMD ["python", "app.py"]
```

## Встроенная проверка Docker

Для того же плохого файла:

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete|Dockerfile:|[0-9]+ warning)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 2 warnings have been found!
WARNING: WorkdirRelativePath - https://docs.docker.com/go/dockerfile/rule/workdir-relative-path/
Dockerfile:2
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
Dockerfile:5
exit=1
```

Для исправленного:

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, no warnings found.
exit=0
```

`--check` нашёл гораздо меньше: его правила касаются корректности самой сборки, а не всех практик. Инструменты дополняют друг друга.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
- [actionlint](../../../cicd/tools/actionlint/overview.ru.md)
- [pre-commit](../../../cicd/tools/pre-commit/overview.ru.md)

## Источники

- [hadolint README](https://github.com/hadolint/hadolint/blob/v2.16.0/README.md)
- [hadolint-action](https://github.com/hadolint/hadolint-action)
- [Docker build checks](https://docs.docker.com/build/checks/)
- [Dockerfile check directive](https://docs.docker.com/reference/dockerfile/#check)
