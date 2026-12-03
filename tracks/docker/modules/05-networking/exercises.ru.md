---
title: "Упражнения: Сети Docker"
lang: ru
track: docker
kind: module
doc: exercises
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Упражнения: Сети Docker

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 DNS по имени

**Задача:** создайте сеть `learn-n`, запустите в ней nginx `learn-s` и обратитесь к нему по имени из другого контейнера.

**Ожидаемый результат:** первая строка HTML-ответа `<!DOCTYPE html>`.

<details><summary>Подсказка</summary>

`--network learn-n` у обоих контейнеров; дайте nginx пару секунд на запуск.

</details>

<details><summary>Решение</summary>

```bash
docker network create learn-n
docker run -d --name learn-s --network learn-n nginx:1.27-alpine
sleep 2
docker run --rm --network learn-n alpine:3.20 wget -qO- http://learn-s | head -1   # <!DOCTYPE html>
docker rm -f learn-s; docker network rm learn-n
```

</details>

## 2. 🟢 Сеть по умолчанию

**Задача:** убедитесь, что в сети по умолчанию имя соседнего контейнера не разрешается.

**Ожидаемый результат:** `bad address`.

<details><summary>Подсказка</summary>

Запустите nginx без `--network`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-s nginx:1.27-alpine
sleep 2
docker run --rm alpine:3.20 wget -qO- -T 3 http://learn-s   # wget: bad address 'learn-s'
docker rm -f learn-s
```

</details>

## 3. 🟡 Псевдоним

**Задача:** дайте nginx псевдоним `site` и обратитесь к `http://site`.

**Ожидаемый результат:** `<!DOCTYPE html>`.

<details><summary>Подсказка</summary>

`--network-alias`.

</details>

<details><summary>Решение</summary>

```bash
docker network create learn-n
docker run -d --name learn-s --network learn-n --network-alias site nginx:1.27-alpine
sleep 2
docker run --rm --network learn-n alpine:3.20 wget -qO- http://site | head -1
docker rm -f learn-s; docker network rm learn-n
```

</details>

## 4. 🔴 Изоляция

**Задача:** покажите, что в `--network none` нет ничего, кроме `lo`.

**Ожидаемый результат:** `lo 127.0.0.1/8` и `lo ::1/128`.

<details><summary>Подсказка</summary>

`ip -o addr`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --network none alpine:3.20 ip -o addr | awk '{print $2, $4}'
# lo 127.0.0.1/8
# lo ::1/128
```

</details>
