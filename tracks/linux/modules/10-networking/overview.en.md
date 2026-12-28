---
title: "Networking"
lang: en
track: linux
kind: module
doc: overview
slug: 10-networking
part: 2
levels: [1, 2, 3, 4]
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-28
---

# Networking

🌐 [Русский](overview.ru.md) · **English**

> Almost any "it does not work" problem on a server comes down to four questions: is there an address, is there a route, does the name resolve and is the port listening.

## In short

An interface has an **address** (`ip addr`), the system has a **routing table** (`ip route`), names are translated into addresses through `/etc/hosts` and **DNS** (`getent`, `dig`), and programs **listen on ports** (`ss -ltn`). Connectivity is checked with `ping` (ICMP) and `curl` (HTTP), and traffic is filtered with **nftables** (or its wrapper `ufw`).

## Key ideas

- **`ip`** from iproute2 replaced the obsolete `ifconfig` and `route`.
- **The default route** (`default via …`) sends everything that has no more specific route.
- **The name resolution order** is set by `/etc/nsswitch.conf`: usually `/etc/hosts` first, then DNS.
- **`ss -ltnp`** shows who listens on a TCP port.
- **`curl`** tells errors apart by exit codes: 7 — connection refused, 28 — timeout.
- **The firewall** in modern Linux is nftables: tables, chains, rules.

## Minimal example

```console
$ ip -br addr
lo               UNKNOWN        127.0.0.1/8 ::1/128
eth0@if443       UP             172.17.0.2/16
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Symptom | Where to look |
|---|---|
| No connectivity at all | `ip addr`, `ip route`, `ping` the gateway |
| Fails by name but works by IP | DNS: `getent hosts`, `dig`, `/etc/resolv.conf` |
| `Connection refused` | nobody listens on the port: `ss -ltn` |
| A timeout | the firewall or a route: `nft list ruleset`, `ip route get` |

- ❌ Do not switch off the firewall entirely "to make it work": find the specific rule.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | addresses, routes, DNS, `ping`, `curl` |
| [2. Advanced theory](advanced.en.md) | `ss`, ports, nftables, routing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 10-networking level 5` |
| 6. Tests | not created yet — `/learn linux 10-networking level 6` |

## Related materials

- Before: [09 · Bash scripting](../09-bash-scripting/overview.en.md), [06 · Processes and signals](../06-processes/overview.en.md)
- Containers: [Docker: networking](../../../docker/modules/05-networking/overview.en.md), [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.en.md)
- Next: [11 · systemd](../11-systemd/overview.en.md), [12 · SSH](../12-ssh/overview.en.md)
- [Recipe: Nginx as a reverse proxy](../../recipes/nginx-reverse-proxy/overview.en.md)
- [Cloud: networking](../../../cloud/modules/05-networking/overview.en.md)
- [Tool: curl](../../tools/curl/overview.en.md)
- [Tool: nginx](../../tools/nginx/overview.en.md)
