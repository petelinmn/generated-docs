---
title: "Exercises: Docker internals"
lang: en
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

# Exercises: Docker internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Engine information

**Task:** print the storage driver, the runtime and the cgroup version.

**Expected result:** `storage=… runtime=runc cgroup=2 os=linux`.

<details><summary>Hint</summary>

`docker info --format`.

</details>

<details><summary>Solution</summary>

```bash
docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
```

</details>

## 2. 🟢 Namespaces

**Task:** print the list of the container process's namespaces.

**Expected result:** `cgroup ipc mnt net pid … uts`.

<details><summary>Hint</summary>

`ls /proc/self/ns`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm alpine:3.20 ls /proc/self/ns | tr '\n' ' '
```

</details>

## 3. 🟡 A shared network

**Task:** start two containers with a shared net namespace and check that `net` matches while `uts` does not.

**Expected result:** `net: same`, `uts: different`.

<details><summary>Hint</summary>

`--network container:learn-a`; `readlink /proc/self/ns/net`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 Your own PID namespace

**Task:** in a disposable container create a new PID namespace with `unshare` and show that `ps` sees only itself.

**Expected result:** one process with PID 1.

<details><summary>Hint</summary>

`--privileged` is needed — only in a disposable container.

</details>

<details><summary>Solution</summary>

```bash
# WARNING: --privileged only for a disposable container on a throwaway machine
docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps
```

</details>
