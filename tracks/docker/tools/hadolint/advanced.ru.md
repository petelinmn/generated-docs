---
title: "hadolint: продвинутая теория"
lang: ru
track: docker
kind: library
doc: advanced
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Параметры командной строки

| Параметр | Назначение |
|---|---|
| `-f`, `--format` | `tty` (по умолчанию), `json`, `sarif`, `checkstyle`, `codeclimate`, `gitlab_codeclimate`, `gnu`, `codacy`, `sonarqube`, `junit` |
| `-t`, `--failure-threshold` | `error`, `warning`, `info` (по умолчанию), `style`, `ignore`, `none` |
| `--no-fail` | всегда успешный код возврата |
| `--ignore CODE` | отключить правило; список из конфигурации тогда не используется |
| `--error`, `--warning`, `--info`, `--style` | переназначить уровень правила |
| `--trusted-registry` | разрешённые источники образов |
| `--require-label name:format` | обязательные метки |
| `--strict-labels` | предупреждать о неописанных метках |
| `--disable-ignore-pragma` | не учитывать комментарии-исключения |

## Файл конфигурации

```yaml
failure-threshold: warning
ignored:
  - DL3008
override:
  error:
    - DL3007
trustedRegistries:
  - docker.io
  - ghcr.io
label-schema:
  version: semver
  git-revision: hash
```

Используется первый найденный файл, начиная с `.hadolint.yaml` в текущей папке; затем пользовательские каталоги. Файлы не объединяются. `--config` задаёт путь явно.

## Исключения в коде

```dockerfile
# hadolint global ignore=DL3059
FROM debian:13
# hadolint ignore=DL3008 # security updates must stay current
RUN apt-get update && apt-get install -y --no-install-recommends curl
```

Комментарий действует на следующую инструкцию, `global ignore` — на весь файл. Для PowerShell есть `# hadolint shell=powershell`. Указывайте причину исключения.

## В CI

```yaml
- uses: actions/checkout@v7
- uses: hadolint/hadolint-action@v3.5.0
  with:
    dockerfile: Dockerfile
    failure-threshold: warning
- run: docker build --check .
```

Закрепляйте версию или хэш действия. Вариант без стороннего действия — запуск образа hadolint с тегом версии.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
