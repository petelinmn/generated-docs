---
title: "Exercises: Networking"
lang: en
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

# Exercises: Networking

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Where am I on the network

**Task:** print interface addresses and the path to `8.8.8.8`.

**Expected result:** lines for `lo` and `eth0…`, then `8.8.8.8 via … dev eth0 src …`.

<details><summary>Hint</summary>

`ip -br addr`, `ip route get`.

</details>

<details><summary>Solution</summary>

```bash
ip -br addr
ip route get 8.8.8.8
```

</details>

## 2. 🟡 Is the port listening

**Task:** start the test HTTP server on 18080, find it in `ss` and get a response with `curl`.

**Expected result:** `LISTEN … 0.0.0.0:18080` and `200 3`.

<details><summary>Hint</summary>

`nc -l` in a loop, `ss -ltn`, `curl -w`.

</details>

<details><summary>Solution</summary>

```bash
( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -p 18080 -q1 >/dev/null 2>&1; done ) &
sleep 1
ss -ltn | grep 18080
curl -s -o /dev/null -w "%{http_code} %{size_download}\n" localhost:18080
```

</details>

## 3. 🟡 Refusal or timeout

**Task:** show the `curl` code for a port nobody listens on and for a port closed by a `drop` rule.

**Expected result:** `exit=7` and `exit=28`.

<details><summary>Hint</summary>

You need `--cap-add NET_ADMIN` and the server from exercise 2.

</details>

<details><summary>Solution</summary>

```bash
curl -s --max-time 2 localhost:18999; echo "exit=$?"
nft add table inet filter
nft add chain inet filter input '{ type filter hook input priority 0; policy accept; }'
nft add rule inet filter input tcp dport 18080 drop
curl -s --max-time 2 localhost:18080; echo "exit=$?"
nft flush ruleset
```

</details>

## 4. 🔴 A temporary address

**Task:** add the address `10.99.0.1/24` to `lo`, make sure it appeared and remove it.

**Expected result:** a line with `10.99.0.1/24`, then without it.

<details><summary>Hint</summary>

`ip addr add/del … dev lo`.

</details>

<details><summary>Solution</summary>

```bash
ip addr add 10.99.0.1/24 dev lo
ip -br addr show lo
ip addr del 10.99.0.1/24 dev lo
ip -br addr show lo
```

</details>
