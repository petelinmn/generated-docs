---
title: "Упражнения: Конфигурация во время выполнения"
lang: ru
track: docker
kind: module
doc: exercises
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Упражнения: Конфигурация во время выполнения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Переменные

**Задача:** создайте `app.env` с `A=1` и `B=two`, запустите контейнер с `--env-file` и `-e B=override` и выведите `A` и `B`.

**Ожидаемый результат:** `1|override`.

<details><summary>Подсказка</summary>

`-e` перекрывает файл.

</details>

<details><summary>Решение</summary>

```bash
printf 'A=1\nB=two\n' > app.env
docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B"'   # 1|override
rm app.env
```

</details>

## 2. 🟢 Ulimit

**Задача:** ограничьте число открытых файлов до 256 и проверьте.

**Ожидаемый результат:** `256`.

<details><summary>Подсказка</summary>

`ulimit -n` внутри контейнера.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --ulimit nofile=256:256 alpine:3.20 sh -c 'ulimit -n'   # 256
```

</details>

## 3. 🟡 Лимит на лету

**Задача:** запустите контейнер с памятью 64m, увеличьте до 128m и проверьте `HostConfig.Memory`.

**Ожидаемый результат:** `134217728`.

<details><summary>Подсказка</summary>

`docker update --memory 128m --memory-swap 128m`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-u --memory 64m alpine:3.20 sleep 300
docker update --memory 128m --memory-swap 128m learn-u
docker inspect -f '{{.HostConfig.Memory}}' learn-u   # 134217728
docker rm -f learn-u
```

</details>

## 4. 🔴 Здоровье

**Задача:** запустите контейнер, который создаёт `/ready` через 3 с, с проверкой `test -f /ready`; дождитесь `healthy`.

**Ожидаемый результат:** `healthy`.

<details><summary>Подсказка</summary>

Используйте `--health-start-period 5s` или опросите статус через 7 с.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-h --health-cmd 'test -f /ready' --health-interval 1s \
  --health-retries 2 --health-start-period 5s alpine:3.20 sh -c 'sleep 3; touch /ready; sleep 300'
sleep 7
docker inspect -f '{{.State.Health.Status}}' learn-h   # healthy
docker rm -f learn-h
```

</details>
