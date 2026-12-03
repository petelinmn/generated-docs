---
title: "Упражнения: Оптимизация и безопасность образов"
lang: ru
track: docker
kind: module
doc: exercises
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Упражнения: Оптимизация и безопасность образов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Не root

**Задача:** соберите образ с `USER` 10001 и выведите `id`.

**Ожидаемый результат:** `uid=10001(appuser) …`.

<details><summary>Подсказка</summary>

`adduser -D -u 10001 appuser`.

</details>

<details><summary>Решение</summary>

```bash
mkdir learn-s && cd learn-s
printf 'FROM alpine:3.20\nRUN adduser -D -u 10001 appuser\nUSER appuser\nCMD ["id"]\n' > Dockerfile
docker build -q -t learn/nonroot:1 . >/dev/null
docker run --rm learn/nonroot:1
cd .. && rm -rf learn-s; docker rmi learn/nonroot:1
```

</details>

## 2. 🟢 Только чтение

**Задача:** покажите, что `--read-only` запрещает запись в `/f`, а `--tmpfs /tmp` позволяет писать в `/tmp`.

**Ожидаемый результат:** `Read-only file system` и `ok`.

<details><summary>Подсказка</summary>

Две команды `docker run`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --read-only alpine:3.20 sh -c 'echo x > /f'
docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo ok'
```

</details>

## 3. 🟡 Capabilities

**Задача:** сравните `CapEff` с `--cap-drop ALL` и без него.

**Ожидаемый результат:** ненулевое и нулевое значения.

<details><summary>Подсказка</summary>

`grep CapEff /proc/self/status`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm alpine:3.20 grep CapEff /proc/self/status
docker run --rm --cap-drop ALL alpine:3.20 grep CapEff /proc/self/status
```

</details>

## 4. 🔴 Минимум прав

**Задача:** запустите `id` с `--user 10001`, `--read-only`, `--cap-drop ALL` и `--security-opt no-new-privileges`.

**Ожидаемый результат:** `uid=10001 gid=0(root)…` или аналогично.

<details><summary>Подсказка</summary>

Все флаги в одной команде.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --user 10001 --read-only --cap-drop ALL \
  --security-opt no-new-privileges alpine:3.20 id
```

</details>
