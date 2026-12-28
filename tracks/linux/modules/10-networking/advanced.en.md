---
title: "Networking: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-28
---

# Networking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs.

## Who listens on a port: ss

```console
$ ss -ltn | grep 18080
LISTEN 0      1            0.0.0.0:18080      0.0.0.0:*
$ ss -ltnp | grep 18080
LISTEN 0      1            0.0.0.0:18080      0.0.0.0:*    users:(("nc",pid=N,fd=N))
$ ss -s | head -2
Total: 2
TCP:   574 (estab 0, closed 573, orphaned 0, timewait 5)
```

- Flags: `-l` listening, `-t` TCP, `-u` UDP, `-n` no name resolution, `-p` the process (root is needed for other users' processes).
- `0.0.0.0:18080` listens on all addresses; `127.0.0.1:…` only locally (not reachable from outside).
- `ss -s` is a summary; the numbers depend on the machine.

## Refusal, timeout and port checks

```console
$ nc -zv -w1 127.0.0.1 18999 2>&1; echo exit=$?
nc: connect to 127.0.0.1 port 18999 (tcp) failed: Connection refused
exit=1
$ bash -c "exec 3<>/dev/tcp/127.0.0.1/18999"; echo exit=$?
bash: connect: Connection refused
bash: line 1: /dev/tcp/127.0.0.1/18999: Connection refused
exit=1
```

- **Connection refused** — the host was reached but the port is closed (nobody listens or a `reject` rule).
- **A timeout** — no answer at all: the packet was lost or dropped by a firewall.
- `/dev/tcp/host/port` is a built-in bash feature, handy when there is no `nc` or `curl`.

## nftables: the firewall

```console
$ nft list ruleset; echo exit=$?
exit=0
$ nft add table inet filter
$ nft add chain inet filter input '{ type filter hook input priority 0; policy accept; }'
$ nft add rule inet filter input tcp dport 18080 drop
$ nft list ruleset
table inet filter {
	chain input {
		type filter hook input priority filter; policy accept;
		tcp dport 18080 drop
	}
}
$ curl -s --max-time 2 localhost:18080; echo exit=$?
exit=28
$ nft flush ruleset; curl -s --max-time 2 localhost:18080
hi
```

- A **table** (`inet` — IPv4 and IPv6 together) holds **chains**; a chain with `hook input` sees incoming packets, `policy` is the default action.
- A `drop` rule silently discards packets, so `curl` got a **timeout** (code 28), not a refusal.
- `nft flush ruleset` removes all rules. Rules added by commands live until a reboot; persistent ones go into `/etc/nftables.conf`.
- `ufw` (Ubuntu) and `firewalld` (Fedora/RHEL) are wrappers that create nftables rules for you.

## Temporary addresses and routes

```console
$ ip addr add 10.99.0.1/24 dev lo; ip -br addr show lo; ip addr del 10.99.0.1/24 dev lo; ip -br addr show lo
lo               UNKNOWN        127.0.0.1/8 10.99.0.1/24 ::1/128
lo               UNKNOWN        127.0.0.1/8 ::1/128
$ ip route add 10.77.0.0/16 via 127.0.0.1 dev lo; ip route show | grep 10.77; ip route del 10.77.0.0/16
10.77.0.0/16 via 127.0.0.1 dev lo
```

Changes made with `ip` do not survive a reboot; persistent configuration is done through netplan (Ubuntu), NetworkManager or systemd-networkd.

## Best practices

- Diagnose by layers: interface → route → DNS → port → application.
- Listen on `127.0.0.1` if the service needs no external access.
- In the firewall deny incoming by default and open what is needed; on a remote server allow SSH first.
- To check HTTP use `curl -sS -o /dev/null -w '%{http_code}'` and exit codes.

## Common mistakes

- ❌ Confusing "refused" and "timeout" → ✅ refused — the port is closed, timeout — packets are lost or dropped.
- ❌ The service listens on `127.0.0.1` while clients come from outside → ✅ `ss -ltn` shows the address.
- ❌ Applying a `drop` rule for SSH on a remote server → ✅ an `accept` rule for SSH first.
- ❌ Expecting `ip addr add` to survive a reboot → ✅ persistent configuration.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [ss(8) — man7](https://man7.org/linux/man-pages/man8/ss.8.html)
- [nft(8) — nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
- [nftables: Quick reference in 10 minutes](https://wiki.nftables.org/wiki-nftables/index.php/Quick_reference-nftables_in_10_minutes)
- [Ubuntu Server: firewall (ufw)](https://documentation.ubuntu.com/server/how-to/security/firewalls/)
- [Bash: Redirections (/dev/tcp)](https://www.gnu.org/software/bash/manual/html_node/Redirections.html)
