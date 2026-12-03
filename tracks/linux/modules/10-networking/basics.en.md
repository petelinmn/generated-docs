---
title: "Networking: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container (iproute2 6.19, iputils 20250605, curl 8.18, BIND `dig` 9.20, nftables 1.1.6, netcat-openbsd) started with `--cap-add NET_ADMIN`. Gateway and container addresses in the output are replaced with `GW` and `IP` where they depend on the machine.

> ⚠️ Firewall rules and routes change the network. Run the examples in a disposable container: `docker run --rm -it --cap-add NET_ADMIN ubuntu:26.04 bash`, then `apt-get update && apt-get install -y iproute2 iputils-ping curl dnsutils netcat-openbsd nftables`. On a real server over SSH a wrong firewall rule can cut off your access.

## Addresses and interfaces

```console
$ ip -br addr
lo               UNKNOWN        127.0.0.1/8 ::1/128
eth0@if443       UP             172.17.0.2/16
$ ip -br link
lo               UNKNOWN        00:00:00:00:00:00 <LOOPBACK,UP,LOWER_UP>
eth0@if443       UP             8e:97:de:fe:bd:b2 <BROADCAST,MULTICAST,UP,LOWER_UP>
```

- `lo` is the loopback interface (`127.0.0.1`), `eth0` is the container's network interface.
- `/16` is the network prefix length (mask): addresses `172.17.0.0–172.17.255.255` are in one network.
- `ip -br` is brief output; the full one is `ip addr show`.

## Routes

```console
$ ip route
default via GW dev eth0
172.17.0.0/16 dev eth0 proto kernel scope link src IP
$ ip route get 8.8.8.8
8.8.8.8 via GW dev eth0 src IP
```

Packets to the own network `172.17.0.0/16` go directly, everything else goes to the default gateway. `ip route get` shows which way a packet will go to a specific address.

## Names and DNS

```console
$ cat /etc/nsswitch.conf | grep ^hosts
hosts:          files dns
$ getent hosts localhost
::1             localhost ip6-localhost ip6-loopback
$ getent hosts nosuchhost.invalid; echo exit=$?
exit=2
$ dig +noall +answer example.com A | awk '{print $1, $3, $4}'
example.com. IN A
example.com. IN A
```

- First `/etc/hosts` (`files`), then the DNS servers from `/etc/resolv.conf`.
- `getent hosts` checks a name the same way ordinary programs do; `dig` asks DNS directly. `example.com` had two `A` records at the time of the check; the addresses themselves are hidden, they change.

## Checking connectivity: ping and curl

```console
$ ping -c1 -W1 10.255.255.1 | tail -3 | head -2
--- 10.255.255.1 ping statistics ---
1 packets transmitted, 0 received, 100% packet loss, time 0ms
$ curl -s localhost:18080
hi
$ curl -s -o /dev/null -w "%{http_code} %{size_download}\n" localhost:18080
200 3
$ curl -s --max-time 2 localhost:18999; echo exit=$?
exit=7
```

- `ping -c1 -W1` — one packet and one second of waiting. 100% loss means no reply (the host is unreachable or ICMP is filtered).
- `curl -w` prints the response code and size; `--max-time` limits waiting.
- Code 7 means the connection failed (here — refused: nobody listens on port 18999).

The test HTTP server on port 18080 for these examples:

```bash
( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -p 18080 -q1 >/dev/null 2>&1; done ) &
```

## Common beginner mistakes

- ❌ `ifconfig` and `netstat` → ✅ `ip` and `ss` (the old tools are often missing on minimal systems).
- ❌ Checking DNS with `ping` → ✅ `getent hosts`, `dig`.
- ❌ Drawing conclusions from `ping`: ICMP is often blocked → ✅ check the needed port (`curl`, `nc -z`).
- ❌ Editing `/etc/resolv.conf` by hand on a system with systemd-resolved → ✅ settings through the network manager.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Containers: [Docker: networking](../../../docker/modules/05-networking/basics.en.md)

## Sources

- [ip(8) — man7](https://man7.org/linux/man-pages/man8/ip.8.html)
- [ip-route(8) — man7](https://man7.org/linux/man-pages/man8/ip-route.8.html)
- [nsswitch.conf(5) — man7](https://man7.org/linux/man-pages/man5/nsswitch.conf.5.html)
- [curl man page](https://curl.se/docs/manpage.html)
