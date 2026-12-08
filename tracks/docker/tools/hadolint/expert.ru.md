---
title: "hadolint: экспертная теория"
lang: ru
track: docker
kind: library
doc: expert
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что ещё находит BuildKit

```dockerfile
FROM alpine:3.22
ENV API_PASSWORD=demo
expose 80
FROM alpine:3.22 as final
COPY --from=0 /etc/alpine-release $MISSING/
ENTRYPOINT echo start
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 5 warnings have been found!
WARNING: SecretsUsedInArgOrEnv - https://docs.docker.com/go/dockerfile/rule/secrets-used-in-arg-or-env/
WARNING: ConsistentInstructionCasing - https://docs.docker.com/go/dockerfile/rule/consistent-instruction-casing/
WARNING: FromAsCasing - https://docs.docker.com/go/dockerfile/rule/from-as-casing/
WARNING: UndefinedVar - https://docs.docker.com/go/dockerfile/rule/undefined-var/
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
exit=1
```

## Сделать проверки ошибками

```dockerfile
# syntax=docker/dockerfile:1
# check=error=true
FROM alpine:3.22
ENV API_PASSWORD=demo
expose 80
FROM alpine:3.22 as final
COPY --from=0 /etc/alpine-release $MISSING/
ENTRYPOINT echo start
```

```console
$ docker build -t learn/strict:1 . 2>&1 | grep -E '^ERROR|lint violation|^WARNING|Check complete' | head -5; echo "exit=${PIPESTATUS[0]}"
ERROR: failed to build: failed to solve: lint violation found for rules: FromAsCasing, ConsistentInstructionCasing, SecretsUsedInArgOrEnv, UndefinedVar, JSONArgsRecommended
exit=1
```

Директива `# check=error=true` останавливает обычную сборку при замечаниях; `# check=skip=RuleName` отключает отдельное правило.

## Конвейер в RUN

```dockerfile
FROM alpine:3.22
RUN false | echo "build continues"
```

```console
$ docker build -q -t learn/pipe:1 . >/dev/null; echo "exit=$?"
exit=0
```

Сборка успешна, хотя первая команда упала: статус конвейера равен статусу последней команды. Именно это сообщает `DL4006`:

```dockerfile
FROM alpine:3.22
SHELL ["/bin/ash", "-o", "pipefail", "-c"]
RUN false | echo "build continues"
```

```console
$ docker build -q -t learn/pipe:2 . >/dev/null 2>&1; echo "exit=$?"
exit=1
```

## Справочник частых правил

| Правило | Уровень | Что требует |
|---|---|---|
| `DL3002` | warning | последний `USER` не root |
| `DL3006` | warning | явный тег образа |
| `DL3008` | warning | версии пакетов в `apt-get install` |
| `DL3009` | info | удалять списки apt |
| `DL3015` | info | `--no-install-recommends` |
| `DL3018` | warning | версии пакетов в `apk add` |
| `DL3026` | error | только разрешённые registry |
| `DL3059` | info | объединять подряд идущие `RUN` |

Закрепление точных версий системных пакетов повышает воспроизводимость, но требует обновлять их вручную, и старые версии исчезают из репозиториев. Это осознанный компромисс: решите его на уровне конфигурации, а не комментариями в каждом файле.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что означают префиксы `DL` и `SC`?</summary>

Правила hadolint и ShellCheck.

→ [основы](basics.ru.md#что-не-так-в-этом-файле)

</details>

<details><summary>2. Заменяет ли `--check` hadolint?</summary>

Нет, правила разные.

→ [основы](basics.ru.md#встроенная-проверка-docker)

</details>

<details><summary>3. Порог по умолчанию?</summary>

`info`.

→ [продвинутая](advanced.ru.md#параметры-командной-строки)

</details>

<details><summary>4. Объединяются ли файлы конфигурации?</summary>

Нет, берётся первый.

→ [продвинутая](advanced.ru.md#файл-конфигурации)

</details>

<details><summary>5. Как отключить правило для одной инструкции?</summary>

Комментарием `# hadolint ignore=`.

→ [продвинутая](advanced.ru.md#исключения-в-коде)

</details>

<details><summary>6. Как сделать замечания BuildKit ошибками?</summary>

`# check=error=true`.

→ [эксперт](expert.ru.md#сделать-проверки-ошибками)

</details>

<details><summary>7. Почему `false | echo` не роняет сборку?</summary>

Статус берётся от последней команды.

→ [эксперт](expert.ru.md#конвейер-в-run)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
