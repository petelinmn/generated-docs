---
title: "Упражнения: Контейнеры и Docker"
lang: ru
track: docker
kind: module
doc: exercises
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Упражнения: Контейнеры и Docker

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Код выхода

**Задача:** запустите контейнер, который завершается с кодом 7, и выведите этот код.

**Ожидаемый результат:** `exit code: 7`.

<details><summary>Подсказка</summary>

`sh -c 'exit 7'`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm alpine:3.20 sh -c 'exit 7'; echo "exit code: $?"
# exit code: 7
```

</details>

## 2. 🟢 Фоновый контейнер

**Задача:** запустите `sleep 300` в фоне под именем `learn-ex`, выполните в нём `echo inside`, остановите (`-t 1`) и удалите.

**Ожидаемый результат:** `inside`, затем `exited exit=137`.

<details><summary>Подсказка</summary>

`run -d`, `exec`, `stop -t 1`, `inspect`, `rm`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-ex alpine:3.20 sleep 300
docker exec learn-ex echo inside
docker stop -t 1 learn-ex
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-ex
docker rm learn-ex
```

</details>

## 3. 🟡 Лимит памяти

**Задача:** убедитесь, что `--memory=32m` превращается в нужное число в cgroup.

**Ожидаемый результат:** `33554432`.

<details><summary>Подсказка</summary>

Файл `/sys/fs/cgroup/memory.max`; 32 × 1024 × 1024.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --memory=32m alpine:3.20 cat /sys/fs/cgroup/memory.max
# 33554432
```

</details>

## 4. 🔴 Эфемерность

**Задача:** докажите, что файл из одного контейнера не виден в другом, и покажите изменение через `docker diff`.

**Ожидаемый результат:** `A /note.txt` и ошибка `No such file` во втором контейнере.

<details><summary>Подсказка</summary>

Первый контейнер без `--rm`, чтобы выполнить `diff`.

</details>

<details><summary>Решение</summary>

```bash
docker run --name learn-ex2 alpine:3.20 sh -c 'echo data > /note.txt'
docker diff learn-ex2          # A /note.txt
docker run --rm alpine:3.20 cat /note.txt   # No such file or directory
docker rm learn-ex2
```

</details>
