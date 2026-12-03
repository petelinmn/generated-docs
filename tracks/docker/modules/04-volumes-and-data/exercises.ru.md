---
title: "Упражнения: Тома и данные"
lang: ru
track: docker
kind: module
doc: exercises
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Упражнения: Тома и данные

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Том переживает контейнер

**Задача:** запишите файл в том `learn-v` одним контейнером и прочитайте другим.

**Ожидаемый результат:** `saved`.

<details><summary>Подсказка</summary>

`-v learn-v:/data`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm -v learn-v:/data alpine:3.20 sh -c 'echo saved > /data/n.txt'
docker run --rm -v learn-v:/data alpine:3.20 cat /data/n.txt   # saved
docker volume rm learn-v
```

</details>

## 2. 🟢 Только чтение

**Задача:** подключите папку хоста с `:ro` и убедитесь, что запись невозможна.

**Ожидаемый результат:** `Read-only file system`.

<details><summary>Подсказка</summary>

Используйте `$(pwd -W)` в Git Bash на Windows или `$PWD` в Linux/macOS.

</details>

<details><summary>Решение</summary>

```bash
mkdir learn-d && echo hi > learn-d/f.txt
docker run --rm -v "$PWD/learn-d:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt'
# sh: can't create /data/n.txt: Read-only file system
rm -rf learn-d
```

</details>

## 3. 🟡 tmpfs

**Задача:** покажите, что `/scratch` — файловая система типа `tmpfs`.

**Ожидаемый результат:** `tmpfs /scratch tmpfs`.

<details><summary>Подсказка</summary>

`mount | grep /scratch`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --tmpfs /scratch alpine:3.20 sh -c 'mount | grep /scratch | cut -d" " -f1,3,5'
# tmpfs /scratch tmpfs
```

</details>

## 4. 🔴 Резервная копия

**Задача:** создайте том с файлом и заархивируйте его в `backup.tgz` на хосте через временный контейнер.

**Ожидаемый результат:** файл `backup.tgz` на хосте; список содержит `n.txt`.

<details><summary>Подсказка</summary>

Смонтируйте том с `:ro` и папку хоста; `tar czf`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm -v learn-v:/data alpine:3.20 sh -c 'echo saved > /data/n.txt'
mkdir learn-b
docker run --rm -v learn-v:/data:ro -v "$PWD/learn-b:/backup" alpine:3.20 tar czf /backup/backup.tgz -C /data .
tar tzf learn-b/backup.tgz        # ./  ./n.txt
rm -rf learn-b; docker volume rm learn-v
```

</details>
