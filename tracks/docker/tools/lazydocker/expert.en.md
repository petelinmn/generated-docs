---
title: "lazydocker: expert"
lang: en
track: docker
kind: library
doc: expert
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# lazydocker: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Safe cleanup and command templates.

## Care with cleanup

Bulk actions include prune — removal of all unused objects, not just those of the current project. The CLI can limit it by label:

```console
$ docker volume create --label learn=lazy learn-lazy-data
learn-lazy-data
$ docker volume ls --filter label=learn=lazy -q
learn-lazy-data
$ docker volume prune -f --filter label=learn=lazy
Total reclaimed space: 0B
$ docker volume ls --filter label=learn=lazy -q
learn-lazy-data
$ docker volume prune -af --filter label=learn=lazy
Deleted Volumes:
learn-lazy-data

Total reclaimed space: 0B
```

A plain `volume prune` does not remove a named volume: that needs `-a`. Volumes hold data that cannot be recovered.

```console
$ docker compose down 2>&1
 Container learn-lazy-web-1 Stopping 
 Container learn-lazy-worker-1 Stopping 
 Container learn-lazy-worker-1 Stopped 
 Container learn-lazy-worker-1 Removing 
 Container learn-lazy-worker-1 Removed 
 Container learn-lazy-web-1 Stopped 
 Container learn-lazy-web-1 Removing 
 Container learn-lazy-web-1 Removed 
 Network learn-lazy_default Removing 
 Network learn-lazy_default Removed 
$ docker ps -a --filter label=com.docker.compose.project=learn-lazy -q | wc -l
0
```

`down` without `-v` removes containers and networks but not volumes.

## Compose command templates

```yaml
commandTemplates:
  dockerCompose: docker compose -f compose.yaml -f compose.dev.yaml
```

`commandTemplates` overrides the commands lazydocker uses to manage services (`up`, `down`, `restartService`, `serviceLogs` and others). To see which services a set of files yields:

```console
$ docker compose config --services
worker
web
```

## Remote hosts and permissions

- lazydocker works through the Docker API, so the same `DOCKER_HOST` and contexts apply as for the CLI; check which daemon you are connected to before deleting.
- Access to the Docker socket is equivalent to root on the host. Running lazydocker in a container requires mounting the socket.
- Custom commands from someone else's configuration run on your system — read them.
- Anything done regularly belongs in commands or a Makefile: keypresses are not reproducible.

> ⚠️ Check: lazydocker was not run: panels, keys, settings and requirements come from the README, `Config.md` and the key list; support for `DOCKER_HOST` and contexts was not verified.

## Interview questions

<details><summary>1. Which key opens the containers panel?</summary>

`3`.

→ [basics](basics.en.md#panels)

</details>

<details><summary>2. Which key opens a shell?</summary>

`E`.

→ [basics](basics.en.md#container-actions)

</details>

<details><summary>3. How do `s` and `D` differ?</summary>

`s` stops a service, `D` takes the project down.

→ [advanced](advanced.en.md#services)

</details>

<details><summary>4. When do settings apply?</summary>

After a restart.

→ [advanced](advanced.en.md#the-configuration-file)

</details>

<details><summary>5. Does a plain `volume prune` remove a named volume?</summary>

No.

→ [expert](expert.en.md#care-with-cleanup)

</details>

<details><summary>6. What is socket access equivalent to?</summary>

Root on the host.

→ [expert](expert.en.md#remote-hosts-and-permissions)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Compose](../../modules/06-compose/overview.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)
- [14 · Troubleshooting](../../modules/14-troubleshooting/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
- [k9s](../../../kubernetes/tools/k9s/overview.en.md)

## Sources

- [lazydocker README](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/README.md)
- [Configuration](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/Config.md)
- [Keybindings](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/keybindings/Keybindings_en.md)
- [docker volume prune](https://docs.docker.com/reference/cli/docker/volume/prune/)
