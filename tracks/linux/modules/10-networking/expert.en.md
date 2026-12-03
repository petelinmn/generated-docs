---
title: "Networking: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Networking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: iproute2 6.19, curl 8.18, nftables 1.1.6, BIND 9.20.

## Reference

### iproute2

| Command | Purpose |
|---|---|
| `ip -br addr`, `ip addr add/del ADDRESS/PREFIX dev IF` | addresses |
| `ip -br link`, `ip link set IF up/down` | interfaces |
| `ip route`, `ip route add/del NET via GW`, `ip route get ADDRESS` | routes |
| `ip neigh` | ARP/neighbours |
| `ip netns` | network namespaces |
| `ss -ltnup`, `ss -tan state established`, `ss -s` | sockets |

### Diagnostics

| Tool | What it checks |
|---|---|
| `ping -c N -W SEC` | ICMP reachability |
| `getent hosts NAME` | system name resolution |
| `dig [+short] [@server] NAME TYPE` | DNS directly |
| `curl -sS -o /dev/null -w '%{http_code}' --max-time N` | HTTP |
| `nc -zv -w N HOST PORT` | a TCP port |
| `tracepath`/`traceroute`, `mtr` | the path to a host |
| `tcpdump -i IF port N` | packets |

### curl exit codes

| Code | Meaning |
|---|---|
| 0 | success |
| 6 | could not resolve the name |
| 7 | could not connect |
| 22 | an HTTP error with `--fail` |
| 28 | timeout |
| 35, 60 | TLS errors |

### nftables

| Command | Purpose |
|---|---|
| `nft list ruleset` | show everything |
| `nft add table inet NAME` | a table |
| `nft add chain … '{ type filter hook input priority 0; policy drop; }'` | a chain |
| `nft add rule … tcp dport 22 accept`, `ct state established,related accept` | rules |
| `nft flush ruleset` | remove everything |
| `nft -f /etc/nftables.conf` | load from a file |

### Files

| File | Purpose |
|---|---|
| `/etc/hosts` | static names |
| `/etc/resolv.conf` | DNS servers |
| `/etc/nsswitch.conf` | source order |
| `/etc/netplan/*.yaml` | persistent network settings on Ubuntu |
| `/etc/nftables.conf` | persistent rules |
| `/proc/sys/net/…` (`sysctl`) | network stack parameters |

## Internals

- **The stack:** an application writes to a socket, the kernel chooses a route, an interface and a source address (`src` in `ip route get`).
- **A `LISTEN` port** is a socket on which the kernel accepts connections; the backlog is shown as `Send-Q` for `LISTEN` in `ss -l`.
- **A refusal** means the receiving kernel answered with a TCP RST (nobody listens); **a timeout** means no answer.
- **netfilter** is the kernel mechanism whose hooks nftables rules run on (`prerouting`, `input`, `forward`, `output`, `postrouting`).
- **Containers** get their own network namespace and a virtual interface (`eth0@if443` is a veth pair), see [Docker: networking](../../../docker/modules/05-networking/expert.en.md).

## Gotchas

### drop gives a timeout, not a refusal

With the rule `tcp dport 18080 drop`, `curl` waited until `--max-time` and returned 28, not 7 (see the [advanced theory](advanced.en.md#nftables-the-firewall)). For an explicit refusal use `reject`.

### dig asks the wrong server

```console
$ dig +short localhost @127.0.0.1
;; communications error to 127.0.0.1#53: connection refused
;; communications error to 127.0.0.1#53: connection refused
```

`@server` sets the DNS server explicitly; no DNS runs on `127.0.0.1`. Meanwhile `getent hosts localhost` worked through `/etc/hosts`: `dig` does not read `/etc/hosts`.

### `localhost` resolved to IPv6

```console
$ getent hosts localhost
::1             localhost ip6-localhost ip6-loopback
```

A service listening only on `127.0.0.1` may not answer a client that chose `::1`.

### ping is not a service check

ICMP is often blocked, and `ping` succeeds even when the application is down. Check the needed port.

### Losing SSH access

A `policy drop` in the `input` chain without allowing SSH and `ct state established,related accept` will cut off the current session. The order: allow SSH and established connections, then change the policy.

### Temporary changes

`ip addr add`, `ip route add` and `nft add` last until a reboot.

## Trade-offs and alternatives

- **nftables or ufw/firewalld:** wrappers are simpler, nftables is more flexible.
- **`curl` or `wget`/`httpie`:** `curl` is almost everywhere and gives precise exit codes.
- **`ss` or `netstat`/`lsof -i`:** `ss` is faster and ships with iproute2.
- **Manual setup or network managers:** managers persist configuration across reboots.

## Interview questions

<details><summary>1. How is `ip` better than `ifconfig`?</summary>

`ip` from iproute2 is the current tool: addresses, routes, rules, namespaces; `ifconfig` from net-tools is obsolete and often not installed.

→ [Basics](basics.en.md#addresses-and-interfaces)

</details>

<details><summary>2. What is the default route?</summary>

The `default via gateway` route used by packets without a more specific route.

→ [Basics](basics.en.md#routes)

</details>

<details><summary>3. How to find which way a packet will go?</summary>

`ip route get address`.

→ [Basics](basics.en.md#routes)

</details>

<details><summary>4. In what order are names resolved?</summary>

By `/etc/nsswitch.conf`: usually `files` (`/etc/hosts`), then `dns` (`/etc/resolv.conf`).

→ [Basics](basics.en.md#names-and-dns)

</details>

<details><summary>5. How does `getent hosts` differ from `dig`?</summary>

`getent` goes through the system resolver (like programs, honoring `/etc/hosts`), `dig` asks a DNS server directly.

→ [Basics](basics.en.md#names-and-dns)

</details>

<details><summary>6. How to find which process listens on a port?</summary>

`ss -ltnp` (as root for other users' processes).

→ [Advanced](advanced.en.md#who-listens-on-a-port-ss)

</details>

<details><summary>7. How does `0.0.0.0:80` differ from `127.0.0.1:80`?</summary>

The first listens on all addresses, the second only locally.

→ [Advanced](advanced.en.md#who-listens-on-a-port-ss)

</details>

<details><summary>8. How does Connection refused differ from a timeout?</summary>

Refused — the host answered with a refusal (port closed, `reject`); timeout — no answer (loss, `drop`).

→ [Advanced](advanced.en.md#refusal-timeout-and-port-checks)

</details>

<details><summary>9. What do `curl` codes 7 and 28 mean?</summary>

7 — failed to connect, 28 — the timeout expired.

→ [Advanced](advanced.en.md#nftables-the-firewall)

</details>

<details><summary>10. What does an nftables configuration consist of?</summary>

Tables (family `inet`, `ip`…), chains with hooks (`input`, `forward`, `output`) and a policy, rules.

→ [Advanced](advanced.en.md#nftables-the-firewall)

</details>

<details><summary>11. How not to lose access while configuring a firewall over SSH?</summary>

Allow SSH first, then enable default deny; keep a session open and/or a rollback timer.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>12. Do `ip addr add` changes survive a reboot?</summary>

No; persistent configuration is netplan, NetworkManager or systemd-networkd.

→ [Advanced](advanced.en.md#temporary-addresses-and-routes)

</details>

<details><summary>13. Why does `ping` not prove that a service works?</summary>

ICMP may be blocked, and a service may be down while the network works; check the needed port.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. How to check a port without `nc` and `curl`?</summary>

The bash built-in `/dev/tcp/host/port`: `exec 3<>/dev/tcp/host/port`.

→ [Advanced](advanced.en.md#refusal-timeout-and-port-checks)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Containers: [Docker: networking](../../../docker/modules/05-networking/expert.en.md), [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.en.md)

## Sources

- [ip(8) — man7](https://man7.org/linux/man-pages/man8/ip.8.html)
- [ss(8) — man7](https://man7.org/linux/man-pages/man8/ss.8.html)
- [curl: exit codes](https://curl.se/libcurl/c/libcurl-errors.html)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
- [Netplan documentation](https://netplan.readthedocs.io/en/stable/)
