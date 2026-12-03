---
title: "Exercises: Dockerfile"
lang: en
track: docker
kind: module
doc: exercises
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Exercises: Dockerfile

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 The first build

**Task:** build the image `learn/ex:1` from `FROM alpine:3.20` with `CMD ["echo", "hello"]` and run it.

**Expected result:** `hello`.

<details><summary>Hint</summary>

Create a temporary folder with a `Dockerfile`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-ex && cd learn-ex
printf 'FROM alpine:3.20\nCMD ["echo", "hello"]\n' > Dockerfile
docker build -q -t learn/ex:1 . >/dev/null
docker run --rm learn/ex:1          # hello
cd .. && rm -rf learn-ex
docker rmi learn/ex:1
```

</details>

## 2. 🟢 ENTRYPOINT and CMD

**Task:** make an image with `ENTRYPOINT ["echo"]` and `CMD ["default"]`; run it without arguments and with the argument `custom`.

**Expected result:** `default`, then `custom`.

<details><summary>Hint</summary>

Arguments replace `CMD`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-ex && cd learn-ex
printf 'FROM alpine:3.20\nENTRYPOINT ["echo"]\nCMD ["default"]\n' > Dockerfile
docker build -q -t learn/ex:2 . >/dev/null
docker run --rm learn/ex:2          # default
docker run --rm learn/ex:2 custom   # custom
cd .. && rm -rf learn-ex
docker rmi learn/ex:2
```

</details>

## 3. 🟡 .dockerignore

**Task:** prove that `.dockerignore` excludes the `big/` folder from an image with `COPY . /ctx`.

**Expected result:** `big` is visible without `.dockerignore` and not with it.

<details><summary>Hint</summary>

Build the image twice and run `ls -A /ctx`.

</details>

<details><summary>Solution</summary>

```bash
mkdir -p learn-ex/big && cd learn-ex
echo x > big/blob.txt; echo hi > keep.txt
printf 'FROM alpine:3.20\nCOPY . /ctx\n' > Dockerfile
docker build -q -t learn/ex:3 . >/dev/null
docker run --rm learn/ex:3 ls -A /ctx      # Dockerfile big keep.txt
echo 'big/' > .dockerignore
docker build -q -t learn/ex:3 . >/dev/null
docker run --rm learn/ex:3 ls -A /ctx      # .dockerignore Dockerfile keep.txt
cd .. && rm -rf learn-ex
docker rmi learn/ex:3
```

</details>

## 4. 🔴 Stopping

**Task:** compare the `docker stop` time for `CMD sleep 300` (exec form) without `--init` and with it.

**Expected result:** about 10 s without `--init`, fast with it.

<details><summary>Hint</summary>

Use `date +%s` before and after `docker stop`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-a alpine:3.20 sleep 300
docker run -d --init --name learn-b alpine:3.20 sleep 300
s=$(date +%s); docker stop learn-a >/dev/null; echo "no init: $(( $(date +%s) - s )) s"
s=$(date +%s); docker stop learn-b >/dev/null; echo "init: $(( $(date +%s) - s )) s"
docker rm learn-a learn-b
```

</details>
