---
title: "Упражнения: Сеть"
lang: ru
track: linux
kind: module
doc: exercises
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Упражнения: Сеть

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Где я в сети

**Задача:** выведите адреса интерфейсов и путь до `8.8.8.8`.

**Ожидаемый результат:** строки `lo` и `eth0…`, затем `8.8.8.8 via … dev eth0 src …`.

<details><summary>Подсказка</summary>

`ip -br addr`, `ip route get`.

</details>

<details><summary>Решение</summary>

```bash
ip -br addr
ip route get 8.8.8.8
```

</details>

## 2. 🟡 Слушает ли порт

**Задача:** запустите тестовый HTTP-сервер на 18080, найдите его в `ss` и получите ответ через `curl`.

**Ожидаемый результат:** `LISTEN … 0.0.0.0:18080` и `200 3`.

<details><summary>Подсказка</summary>

`nc -l` в цикле, `ss -ltn`, `curl -w`.

</details>

<details><summary>Решение</summary>

```bash
( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -p 18080 -q1 >/dev/null 2>&1; done ) &
sleep 1
ss -ltn | grep 18080
curl -s -o /dev/null -w "%{http_code} %{size_download}\n" localhost:18080
```

</details>

## 3. 🟡 Отказ или таймаут

**Задача:** покажите код `curl` для порта, где никто не слушает, и для порта, закрытого правилом `drop`.

**Ожидаемый результат:** `exit=7` и `exit=28`.

<details><summary>Подсказка</summary>

Нужен `--cap-add NET_ADMIN` и сервер из упражнения 2.

</details>

<details><summary>Решение</summary>

```bash
curl -s --max-time 2 localhost:18999; echo "exit=$?"
nft add table inet filter
nft add chain inet filter input '{ type filter hook input priority 0; policy accept; }'
nft add rule inet filter input tcp dport 18080 drop
curl -s --max-time 2 localhost:18080; echo "exit=$?"
nft flush ruleset
```

</details>

## 4. 🔴 Временный адрес

**Задача:** добавьте адрес `10.99.0.1/24` на `lo`, убедитесь, что он появился, и удалите его.

**Ожидаемый результат:** строка с `10.99.0.1/24`, затем без него.

<details><summary>Подсказка</summary>

`ip addr add/del … dev lo`.

</details>

<details><summary>Решение</summary>

```bash
ip addr add 10.99.0.1/24 dev lo
ip -br addr show lo
ip addr del 10.99.0.1/24 dev lo
ip -br addr show lo
```

</details>
