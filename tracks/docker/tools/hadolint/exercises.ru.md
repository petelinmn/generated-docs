---
title: "Упражнения: hadolint"
lang: ru
track: docker
kind: library
doc: exercises
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Упражнения: hadolint

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Убрать замечание о форме CMD

**Задача:** исправьте файл так, чтобы `--check` не жаловался.

**Ожидаемый результат:** ноль замечаний.

<details><summary>Подсказка</summary>

JSON-форма.

</details>

<details><summary>Решение</summary>

```dockerfile
FROM alpine:3.22
CMD ["echo", "hello"]
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, no warnings found.
exit=0
```

</details>

## 2. Регистр инструкций

**Задача:** объясните замечание.

**Ожидаемый результат:** правило о регистре.

<details><summary>Подсказка</summary>

инструкции пишут единообразно.

</details>

<details><summary>Решение</summary>

```dockerfile
FROM alpine:3.22
run echo hi
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 1 warning has been found!
WARNING: ConsistentInstructionCasing - https://docs.docker.com/go/dockerfile/rule/consistent-instruction-casing/
exit=1
```

</details>

## 3. Секрет в ENV

**Задача:** найдите, что скажет проверка о токене в `ENV`.

**Ожидаемый результат:** предупреждение о секрете.

<details><summary>Подсказка</summary>

передавайте через `--mount=type=secret`.

</details>

<details><summary>Решение</summary>

```dockerfile
FROM alpine:3.22
ENV API_TOKEN=demo
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 1 warning has been found!
WARNING: SecretsUsedInArgOrEnv - https://docs.docker.com/go/dockerfile/rule/secrets-used-in-arg-or-env/
exit=1
```

</details>
