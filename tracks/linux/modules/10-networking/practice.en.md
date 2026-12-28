---
title: "Practicum: networking"
lang: en
track: linux
kind: module
doc: practice
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-28
---

# Practicum: networking

🌐 [Русский](practice.ru.md) · **English**

Addresses and routes, name resolution, listening ports and the difference between 127.0.0.1 and 0.0.0.0. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq iproute2 iputils-ping curl netcat-openbsd bind9-dnsutils procps > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. Addresses and routes

```bash
ip -br addr
ip -br link
ip route
ip route get 1.1.1.1
```

```text
lo               UNKNOWN        127.0.0.1/8 ::1/128
eth0@if348       UP             172.17.0.2/16
lo               UNKNOWN        00:00:00:00:00:00 <LOOPBACK,UP,LOWER_UP>
eth0@if348       UP             6e:95:d4:a8:c8:87 <BROADCAST,MULTICAST,UP,LOWER_UP>
default via 172.17.0.1 dev eth0
172.17.0.0/16 dev eth0 proto kernel scope link src 172.17.0.2
1.1.1.1 via 172.17.0.1 dev eth0 src 172.17.0.2 uid 0
    cache
```

## Part 2. Names

`dig` and `ping` below need the network.

```bash
grep ^hosts /etc/nsswitch.conf
head -3 /etc/hosts
getent hosts localhost
getent hosts nosuchhost.invalid; echo "exit=$?"
dig +noall +answer example.com A
ping -c1 -W1 10.255.255.1 | tail -3 | head -2       # nobody answers: 100% packet loss
```

```text
hosts:          files dns
127.0.0.1	localhost
::1	localhost ip6-localhost ip6-loopback
fe00::	ip6-localnet
::1             localhost ip6-localhost ip6-loopback
exit=2
example.com.		177	IN	A	104.20.23.154
example.com.		177	IN	A	172.66.147.243
--- 10.255.255.1 ping statistics ---
1 packets transmitted, 0 received, 100% packet loss, time 0ms
```

## Part 3. 127.0.0.1 versus 0.0.0.0

```bash
ip=$(ip -4 -o addr show eth0 | awk '{print $4}' | cut -d/ -f1); echo "$ip"
serve() { ( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -s "$1" -p 8080 -q1 > /dev/null || break; done ) & srv=$!; sleep 1; }
stop() { kill $srv; pkill -f 'nc -l'; wait $srv 2>/dev/null; sleep 0.5; }

serve 127.0.0.1
ss -ltn
curl -s --max-time 2 http://127.0.0.1:8080/
curl -s --max-time 2 "http://$ip:8080/"; echo "exit=$?"      # 7 = connection refused
stop

serve 0.0.0.0
ss -ltn
curl -s --max-time 2 "http://$ip:8080/"; echo "exit=$?"
sleep 1    # the loop restarts nc after every request
curl -s -o /dev/null -w "%{http_code} %{size_download}\n" http://127.0.0.1:8080/
stop

curl -s --max-time 2 http://127.0.0.1:8080/; echo "exit=$?"  # nothing listens
```

```text
172.17.0.2
State  Recv-Q Send-Q Local Address:Port Peer Address:Port
LISTEN 0      1          127.0.0.1:8080      0.0.0.0:*
hi
exit=7
State  Recv-Q Send-Q Local Address:Port Peer Address:Port
LISTEN 0      1            0.0.0.0:8080      0.0.0.0:*
hi
exit=0
200 3
exit=7
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
