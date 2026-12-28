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
updated: 2026-12-28
---

# Networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container (iproute2 6.19, iputils 20250605, curl 8.18, BIND `dig` 9.20, nftables 1.1.6, netcat-openbsd) started with `--cap-add NET_ADMIN`. Gateway and container addresses in the output are replaced with `GW` and `IP` where they depend on the machine.

> ⚠️ Firewall rules and routes change the network. Run the examples in a disposable container: `docker run --rm -it --cap-add NET_ADMIN ubuntu:26.04 bash`, then `apt-get update && apt-get install -y iproute2 iputils-ping curl dnsutils netcat-openbsd nftables`. On a real server over SSH a wrong firewall rule can cut off your access.

## What this module is about

Servers work in a network: clients reach services by an address and a port, and names are turned into addresses through DNS. When "the site does not open", the cause can lie at any stage, and the module gives tools for checking in order: interfaces and addresses, routes, names, ports and the services themselves.

By the end of the module the reader can:

- look at addresses, interfaces and routes (`ip addr`, `ip route`);
- check name resolution (`getent hosts`, `dig`) and availability (`ping`, `curl`);
- see which ports the machine listens on and at which address (`ss -ltn`);
- explain the difference between `127.0.0.1` and `0.0.0.0` and diagnose "connection refused".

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

## An analogy: a building with several entrances

A machine is a building. An interface address is an entrance from the street, `127.0.0.1` is an inner door used only by residents. A service is a reception desk on a floor, and it sits either at the inner door (listens on `127.0.0.1`) or at all doors at once (`0.0.0.0`). A visitor from the street reaches only a desk that serves the external entrance. A port is the number of a window at the desk. "Connection refused" means the window is closed, "timeout" means a guard stands at the entrance who does not answer at all.

```mermaid
flowchart LR
    C["client"] -->|"name"| D["DNS / hosts"]
    D -->|"address"| R["route (ip route)"]
    R --> F["firewall"]
    F --> P["port: is a service listening (ss -ltn)"]
    P --> S["the service answers"]
```

## A scenario: a service reachable only from the machine itself

A typical complaint: "it works on the server, it does not open from outside". The scenario starts a simple HTTP responder (an `nc` command in a loop) first on `127.0.0.1:8080`, then on `0.0.0.0:8080` and checks availability through the loopback address and through the `eth0` interface address (an Ubuntu 26.04 container; `iproute2`, `curl` and `netcat-openbsd` are installed with `apt-get install`):

```bash
ip=$(ip -4 -o addr show eth0 | awk '{print $4}' | cut -d/ -f1)
serve() { # serve BIND_ADDR: answer one-line HTTP responses in a loop
  ( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -s "$1" -p 8080 -q1 >/dev/null; done ) &
  echo $! > /tmp/srv.pid; sleep 1
}
stop() { kill "$(cat /tmp/srv.pid)" 2>/dev/null; pkill -f 'nc -l' 2>/dev/null; sleep 0.5; }
echo "=== server bound to 127.0.0.1"
serve 127.0.0.1
ss -ltn | awk 'NR==1 || /:8080/'
echo -n "via loopback:   "; curl -s --max-time 2 http://127.0.0.1:8080/ || echo "failed (exit=$?)"
echo -n "via the eth0 IP: "; curl -s --max-time 2 "http://$ip:8080/"; echo "exit=$?"
stop
echo "=== server bound to 0.0.0.0"
serve 0.0.0.0
ss -ltn | awk 'NR==1 || /:8080/'
echo -n "via the eth0 IP: "; curl -s --max-time 2 "http://$ip:8080/"; echo "exit=$?"
stop
echo "=== nothing listens"
curl -s --max-time 2 "http://$ip:8080/"; echo "exit=$?"
```

```text
=== server bound to 127.0.0.1
State  Recv-Q Send-Q Local Address:Port Peer Address:Port
LISTEN 0      1          127.0.0.1:8080      0.0.0.0:*   
via loopback:   hi
via the eth0 IP: exit=7
=== server bound to 0.0.0.0
State  Recv-Q Send-Q Local Address:Port Peer Address:Port
LISTEN 0      1            0.0.0.0:8080      0.0.0.0:*   
via the eth0 IP: hi
exit=0
=== nothing listens
exit=7
```

### Walkthrough

- `ss -ltn` (listening, TCP, numeric) shows which ports the machine listens on and at which address: the `Local Address:Port` column contains `127.0.0.1:8080` in the first experiment and `0.0.0.0:8080` in the second. This is the most important check on the complaint "unreachable from outside": it takes a second and at once shows the service is bound to the wrong place.
- When bound to `127.0.0.1`, a request through the loopback interface works (`hi`), while a request to the `eth0` address ends with code 7 (`Failed to connect`): the packet arrives at the interface address but there is no listener, and the kernel answers with a refusal. The service "works" but can be reached only from the machine itself.
- After restarting on `0.0.0.0` the same request to the `eth0` address passes. `0.0.0.0` means "all IPv4 addresses of this machine". Containers and services behind a reverse proxy are configured this way, but only what must be available from outside should be opened on all addresses.
- When nobody listens on the port the result is the same as in the first experiment: code 7. So the error "connection refused" itself does not tell "the service is not running" from "listens on another address": `ss -ltn` does.
- A refusal (`refused`, code 7) and a timeout (code 28) say different things: a refusal means the packet reached the address but the port is closed; a timeout means packets are lost on the way (a firewall, a wrong route, a switched-off machine). This is how the check narrows the circle of suspects.
- The order of checks from the client: name → address (`getent hosts`) → route (`ip route get`) → port reachability (`curl`, `ss` on the server) → the service's answer.

## Address, mask and gateway

An IPv4 address consists of four numbers from 0 to 255, and the number after the slash (`/16`) shows how many leading bits of the address define the network. Addresses whose bits match are "in one network" and packets to them go directly through the interface. All the rest are sent to the default gateway (`default via …` in the routing table), which knows how to pass them on. So the three commands `ip -br addr`, `ip route` and `ip route get ADDRESS` hold almost the whole local picture: who I am, who my neighbours are and through whom I reach the rest of the world.

## When to use what

| Question | Command | What it shows |
|---|---|---|
| which addresses the machine has | `ip -br addr` | interfaces and IPs |
| where a packet will go | `ip route get ADDRESS` | gateway and interface |
| what the machine listens on | `ss -ltn` | ports and bind addresses |
| how a name turns into an address | `getent hosts name`, `dig` | how programs and DNS itself see it |
| whether the service answers | `curl -v`, `curl -w` | response code, time |
| whether there is a path to the machine | `ping`, `traceroute` | ICMP is often closed, do not trust |
| filtering rules | `nft list ruleset`, `ufw status` | firewall ([advanced theory](advanced.en.md)) |

Comparison: on Windows the same questions are solved by `ipconfig`, `netstat -ano`, `Test-NetConnection`; in modern Linux `ip` and `ss` are used instead of the outdated `ifconfig` and `netstat`. The logic is the same in any OS and in containers: an interface address, a port, a service binding. The only difference is that in containers each has its own network stack, and a port has to be "published" outward ([Docker: networking](../../../docker/modules/05-networking/basics.en.md)).

## Try it yourself

1. Start the responder on `127.0.0.1` and request the `eth0` address. Will an answer come and what will `ss -ltn` show?
2. What does binding a service to `0.0.0.0` mean and when is it better not to use it?
3. How does code 7 differ from code 28 in `curl`?

<details>
<summary>Answers</summary>

1. No: the answer `hi` came only through `127.0.0.1`, while through the `eth0` interface address the connection was refused (`exit=7`). `ss -ltn` shows the cause beforehand: `127.0.0.1:8080` is listened on, i.e. only the loopback interface.
2. The service is reachable on all the machine's addresses: `0.0.0.0` means "all IPv4 interfaces". Such a choice opens the port to the external network too, so for services that need no external access (a database) `127.0.0.1` is left.
3. Code `7` of `curl` means it failed to connect: nobody listens on the port or the connection is refused. A timeout instead of a refusal (code `28`) would mean packets are lost, for example because of a firewall or a route.

</details>

## Common beginner mistakes

- ❌ `ifconfig` and `netstat` → ✅ `ip` and `ss` (the old tools are often missing on minimal systems).
- ❌ Checking DNS with `ping` → ✅ `getent hosts`, `dig`.
- ❌ Drawing conclusions from `ping`: ICMP is often blocked → ✅ check the needed port (`curl`, `nc -z`).
- ❌ Editing `/etc/resolv.conf` by hand on a system with systemd-resolved → ✅ settings through the network manager.

## Summary

- Network diagnosis goes along a chain: an interface and address, a route, a name, a port, a service; each step has its own command (`ip`, `getent`, `ss`, `curl`).
- `ss -ltn` shows the address a service listens on: `127.0.0.1` is reachable only from the machine itself, `0.0.0.0` on all addresses.
- "Connection refused" (code 7) means the port is closed and a timeout (code 28) means packets are lost on the way.
- Names are checked with `getent hosts` and `dig`, while `ping` is unreliable: ICMP is often closed.
- The modern tools are `ip` and `ss`, not `ifconfig` and `netstat`.

**Next:** services that listen on ports are started and restarted by the system. [Module 11](../11-systemd/basics.en.md) explains systemd, unit files and the journal.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Containers: [Docker: networking](../../../docker/modules/05-networking/basics.en.md)

## Sources

- [ip(8) — man7](https://man7.org/linux/man-pages/man8/ip.8.html)
- [ip-route(8) — man7](https://man7.org/linux/man-pages/man8/ip-route.8.html)
- [nsswitch.conf(5) — man7](https://man7.org/linux/man-pages/man5/nsswitch.conf.5.html)
- [curl man page](https://curl.se/docs/manpage.html)
