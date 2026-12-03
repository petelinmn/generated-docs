---
title: "Docker networking: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Docker networking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Driver | Purpose |
|---|---|
| `bridge` | a single-host network (default) |
| `host` | no network isolation: the host stack |
| `none` | loopback only |
| `overlay` | a network between hosts (Swarm) |
| `macvlan`, `ipvlan` | the container gets an address in the physical network |

| Command / flag | Purpose |
|---|---|
| `docker network create/ls/inspect/rm/prune` | network management |
| `docker network connect/disconnect` | attach/detach a container |
| `--network`, `--network-alias`, `--ip`, `--dns` | container parameters |
| `-p`, `-P`, `--expose` | publishing and documenting ports |
| `docker port` | show published ports |

## Internals

- **The `net` namespace:** each container has its own interfaces, routing table and rules; in `none` mode only `lo` remains.
- **Bridge:** Docker creates a virtual switch on the host and a pair of virtual interfaces (veth) per container: one end inside the container, the other in the bridge. On Docker Desktop all this happens inside the Linux VM.
- **DNS:** in the internal DNS of user-defined networks a container is reachable by name and aliases; queries outside the network go to the host's DNS.
- **Port publishing:** Docker sets up forwarding rules (NAT) from the host port to the container address.

## Gotchas

### 1. `localhost` inside a container

It is the container itself. To reach the host from a container use `host.docker.internal` (Docker Desktop) or the gateway address.

### 2. The application listens on `127.0.0.1`

Inside the container it is unreachable through the published port: it needs `0.0.0.0`.

### 3. The default network

Names are not resolved; a frequent cause of "cannot find host".

### 4. Removing a network with active containers

`docker network rm` fails while containers are attached to the network.

### 5. `EXPOSE` and `-p`

`EXPOSE` only documents a port; `-p`/`-P` publishes.

## Trade-offs and alternatives

- **bridge or host:** isolation and manageability against no network-layer overhead.
- **Your own networks or Compose:** Compose creates a project network automatically (module 06).
- **Docker networks or Kubernetes Services:** a single host against a cluster.

## Interview questions

<details><summary>1. Why do containers see each other by name in a user-defined network but not in the default one?</summary>

User-defined networks have Docker's built-in DNS that resolves container names and aliases; the default `bridge` has none.

→ [Basics](basics.en.md#the-default-network-without-dns)

</details>

<details><summary>2. Is publishing a port needed for one container to reach another in the same network?</summary>

No. The call goes by name and the container's own port; `-p` is needed only for access from the host.

→ [Basics](basics.en.md#a-user-defined-network-and-dns-by-name)

</details>

<details><summary>3. What does `--network none` do?</summary>

Leaves only loopback: a container with no external or internal connectivity.

→ [Basics](basics.en.md#no-network)

</details>

<details><summary>4. What does `localhost` mean inside a container?</summary>

The container itself: it has its own network stack. Other containers are reachable by name.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>5. How does `-p 127.0.0.1:8080:80` differ from `-p 8080:80`?</summary>

The first listens only on the host loopback, the second on all interfaces.

→ [Advanced](advanced.en.md#binding-a-port-to-an-interface)

</details>

<details><summary>6. Gotcha: a port is published but the connection is reset. What to check?</summary>

Whether the application inside the container listens on `0.0.0.0` rather than `127.0.0.1`.

→ [Advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>7. What is `--network-alias` for?</summary>

An extra DNS name of the container in the network; several containers with one alias give DNS balancing.

→ [Advanced](advanced.en.md#aliases)

</details>

<details><summary>8. How to isolate a database from the outside world?</summary>

Do not publish its ports and attach it to an internal network accessible only to the application.

→ [Advanced](advanced.en.md#several-networks)

</details>

<details><summary>9. Why not rely on a container's IP?</summary>

The address is assigned dynamically and changes when the container is recreated.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>10. Which network drivers does Docker have?</summary>

`bridge`, `host`, `none`, `overlay`, `macvlan`, `ipvlan`.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>11. How can a container reach the host?</summary>

Through the special name `host.docker.internal` in Docker Desktop or through the network gateway; it depends on the platform.

→ [Expert](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Services](../../../kubernetes/modules/06-services/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Network drivers — Docker Docs](https://docs.docker.com/engine/network/drivers/)
- [Networking overview — Docker Docs](https://docs.docker.com/engine/network/)
- [network_namespaces(7) — Linux man page](https://man7.org/linux/man-pages/man7/network_namespaces.7.html)
