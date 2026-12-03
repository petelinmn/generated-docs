---
title: "Упражнения: Безопасность Docker: углублённо"
lang: ru
track: docker
kind: module
doc: exercises
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Упражнения: Безопасность Docker: углублённо

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 NoNewPrivs

**Задача:** сравните `NoNewPrivs` без флага и с `--security-opt no-new-privileges`.

**Ожидаемый результат:** `0` и `1`.

<details><summary>Подсказка</summary>

`grep NoNewPrivs /proc/self/status`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
```

</details>

## 2. 🟡 Лимит процессов

**Задача:** убедитесь, что при `--pids-limit 20` порождение 40 процессов даёт ошибку.

**Ожидаемый результат:** строка `Resource temporarily unavailable`.

<details><summary>Подсказка</summary>

Цикл `sleep 2 &` и `wait`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -i "resource temporarily" | head -1
```

</details>

## 3. 🟡 Порт 80 не-root

**Задача:** узнайте, может ли процесс с UID 10001 слушать порт 80 в контейнере.

**Ожидаемый результат:** `0` — нижняя граница непривилегированных портов; `nc` не получает отказа.

<details><summary>Подсказка</summary>

Прочитайте sysctl `ip_unprivileged_port_start`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --user 10001 alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start   # 0
docker run --rm --user 10001 --cap-drop ALL alpine:3.20 sh -c 'nc -l -p 80 -w 1; echo exit=$?'  # nc: timeout, exit=1
```

</details>

## 4. 🔴 Минимальные права

**Задача:** запустите контейнер с `--user 10001`, `--read-only`, `--cap-drop ALL`, `no-new-privileges` и `--pids-limit 50` и проверьте `NoNewPrivs` и `CapEff`.

**Ожидаемый результат:** `NoNewPrivs: 1` и `CapEff: 0000000000000000`.

<details><summary>Подсказка</summary>

Объедините флаги в одной команде.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --user 10001 --read-only --cap-drop ALL \
  --security-opt no-new-privileges --pids-limit 50 alpine:3.20 \
  sh -c 'grep -E "NoNewPrivs|CapEff" /proc/self/status'
```

</details>
