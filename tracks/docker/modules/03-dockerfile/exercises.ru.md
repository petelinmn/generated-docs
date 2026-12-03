---
title: "Упражнения: Dockerfile"
lang: ru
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

# Упражнения: Dockerfile

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Первая сборка

**Задача:** соберите образ `learn/ex:1` из `FROM alpine:3.20` с `CMD ["echo", "hello"]` и запустите его.

**Ожидаемый результат:** `hello`.

<details><summary>Подсказка</summary>

Создайте временную папку с `Dockerfile`.

</details>

<details><summary>Решение</summary>

```bash
mkdir learn-ex && cd learn-ex
printf 'FROM alpine:3.20\nCMD ["echo", "hello"]\n' > Dockerfile
docker build -q -t learn/ex:1 . >/dev/null
docker run --rm learn/ex:1          # hello
cd .. && rm -rf learn-ex
docker rmi learn/ex:1
```

</details>

## 2. 🟢 ENTRYPOINT и CMD

**Задача:** сделайте образ с `ENTRYPOINT ["echo"]` и `CMD ["default"]`; запустите без аргументов и с аргументом `custom`.

**Ожидаемый результат:** `default`, затем `custom`.

<details><summary>Подсказка</summary>

Аргументы заменяют `CMD`.

</details>

<details><summary>Решение</summary>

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

**Задача:** докажите, что `.dockerignore` исключает папку `big/` из образа с `COPY . /ctx`.

**Ожидаемый результат:** без `.dockerignore` виден `big`, с ним — нет.

<details><summary>Подсказка</summary>

Соберите образ дважды и выполните `ls -A /ctx`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Остановка

**Задача:** сравните время `docker stop` для `CMD sleep 300` (exec-форма) без `--init` и с ним.

**Ожидаемый результат:** без `--init` около 10 с, с `--init` — быстро.

<details><summary>Подсказка</summary>

Используйте `date +%s` до и после `docker stop`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-a alpine:3.20 sleep 300
docker run -d --init --name learn-b alpine:3.20 sleep 300
s=$(date +%s); docker stop learn-a >/dev/null; echo "no init: $(( $(date +%s) - s )) s"
s=$(date +%s); docker stop learn-b >/dev/null; echo "init: $(( $(date +%s) - s )) s"
docker rm learn-a learn-b
```

</details>
