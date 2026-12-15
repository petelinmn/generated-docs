---
title: "Упражнения: безопасность контейнеров"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
status: draft
updated: 2026-12-15
---

# Упражнения: безопасность контейнеров

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Возможности

Расшифруйте маску `00000000a80425fb` и найдите в списке `cap_net_raw`.

<details><summary>Подсказка</summary>

`capsh --decode`.

</details>

<details><summary>Решение</summary>

Список содержит `cap_net_raw`; зачем она нужна контейнеру (например, ping)? Если не нужна — снимите.

</details>

## 2. Линтер

Исправьте плохой Dockerfile так, чтобы линтер не выдавал замечаний.

<details><summary>Подсказка</summary>

Закрепить образ, убрать curl|sh и ENV, добавить USER.

</details>

<details><summary>Решение</summary>

`FROM python:3.13-slim@sha256:<64 hex>`; `COPY` вместо `ADD`; секрет передавать при запуске; `USER 10001`.

</details>

## 3. Правило

Добавьте в линтер проверку `--privileged` в строках `RUN`.

<details><summary>Подсказка</summary>

Регулярное выражение.

</details>

<details><summary>Решение</summary>

`if ins == 'RUN' and '--privileged' in arg: out.append('privileged')`.

</details>

## 4. Побег

Перечислите три настройки запуска, которые облегчают побег из контейнера.

<details><summary>Подсказка</summary>

Режимы и монтирования.

</details>

<details><summary>Решение</summary>

`--privileged`, монтирование сокета Docker, `--pid=host`/`--network=host`; ещё запись в монтирования хоста.

</details>
