---
title: "Docker networking: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Docker networking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md).

## Aliases

```console
$ docker run -d --name learn-bn --network learn-net --network-alias site nginx:1.27-alpine
$ docker run --rm --network learn-net alpine:3.20 wget -qO- http://site | head -1
<!DOCTYPE html>
```

`--network-alias site` gives the container a second name in this network. Several containers with the same alias form simple DNS balancing (the answer contains several addresses).

## Several networks

A container can be attached to several networks (`docker network connect network container`), which separates traffic: for example a web server sees both an "outer" and an "inner" network, while a database sees only the inner one.

## Binding a port to an interface

`-p 127.0.0.1:18081:80` opens the port only on the host's loopback: it is unreachable from outside. Without an address the port listens on all interfaces. For local development it is better to bind to `127.0.0.1`.

## Best practices

- A network of your own per application; service names instead of IPs.
- Ports outward only for entry points (a web server, an API), not for databases.
- Bind to `127.0.0.1` if access is needed only from this host.
- Check connectivity from inside: `docker exec … wget`/`nslookup`.

## Common mistakes

- ❌ The application listens on `127.0.0.1` inside the container and is unreachable from outside → ✅ listen on `0.0.0.0`.
- ❌ A port is published, but the request goes to another host port → ✅ check `docker port name`.
- ❌ A container in the default network looks up a neighbor by name → ✅ a user-defined network.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Container networking — Docker Docs](https://docs.docker.com/engine/network/)
- [docker network connect — Docker Docs](https://docs.docker.com/reference/cli/docker/network/connect/)
