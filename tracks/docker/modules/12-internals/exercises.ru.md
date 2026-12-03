---
title: "Упражнения: Внутреннее устройство Docker"
lang: ru
track: docker
kind: module
doc: exercises
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Упражнения: Внутреннее устройство Docker

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Информация о движке

**Задача:** выведите драйвер хранения, рантайм и версию cgroup.

**Ожидаемый результат:** `storage=… runtime=runc cgroup=2 os=linux`.

<details><summary>Подсказка</summary>

`docker info --format`.

</details>

<details><summary>Решение</summary>

```bash
docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
```

</details>

## 2. 🟢 Namespaces

**Задача:** выведите список namespaces процесса контейнера.

**Ожидаемый результат:** `cgroup ipc mnt net pid … uts`.

<details><summary>Подсказка</summary>

`ls /proc/self/ns`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm alpine:3.20 ls /proc/self/ns | tr '\n' ' '
```

</details>

## 3. 🟡 Общая сеть

**Задача:** запустите два контейнера с общим net-пространством и убедитесь, что `net` совпадает, а `uts` нет.

**Ожидаемый результат:** `net: same`, `uts: different`.

<details><summary>Подсказка</summary>

`--network container:learn-a`; `readlink /proc/self/ns/net`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-a alpine:3.20 sleep 300
docker run -d --name learn-b --network container:learn-a alpine:3.20 sleep 300
for n in net uts; do
  a=$(docker exec learn-a readlink /proc/self/ns/$n); b=$(docker exec learn-b readlink /proc/self/ns/$n)
  [ "$a" = "$b" ] && echo "$n: same" || echo "$n: different"
done
docker rm -f learn-a learn-b
```

</details>

## 4. 🔴 Свой PID namespace

**Задача:** в одноразовом контейнере создайте новый PID namespace через `unshare` и покажите, что `ps` видит только себя.

**Ожидаемый результат:** один процесс с PID 1.

<details><summary>Подсказка</summary>

Нужен `--privileged` — только в одноразовом контейнере.

</details>

<details><summary>Решение</summary>

```bash
# WARNING: --privileged only for a disposable container on a throwaway machine
docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps
```

</details>
