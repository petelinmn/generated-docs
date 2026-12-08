---
title: "lazydocker: basics"
lang: en
track: docker
kind: library
doc: basics
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# lazydocker: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install with `brew install lazydocker`, `scoop install lazydocker`, `choco install lazydocker`, a release or `go install github.com/jesseduffield/lazydocker@latest`. The README requires Docker 29.0.0 or newer. Starting it in a folder with `compose.yaml` adds the services panel.

## Panels

| Key | Panel |
|---|---|
| `1` | project |
| `2` | services |
| `3` | containers |
| `4` | images |
| `5` | volumes |
| `6` | networks |

`Enter` focuses the main panel, `Esc` returns, `[` and `]` switch tabs, `/` filters the list, `+` and `_` change the screen mode.

## A sample project

`compose.yaml`:

```yaml
name: learn-lazy
services:
  web:
    image: nginx:1.27-alpine
  worker:
    image: alpine:3.22
    command: ["sh", "-c", "i=0; while true; do i=$$((i+1)); echo job $$i done; sleep 1; done"]
    init: true
```

```console
$ docker compose up -d --quiet-pull 2>&1 | grep -v '^$'; sleep 4
 Network learn-lazy_default Creating 
 Network learn-lazy_default Created 
 Container learn-lazy-worker-1 Creating 
 Container learn-lazy-web-1 Creating 
 Container learn-lazy-worker-1 Created 
 Container learn-lazy-web-1 Created 
 Container learn-lazy-worker-1 Starting 
 Container learn-lazy-web-1 Starting 
 Container learn-lazy-worker-1 Started 
 Container learn-lazy-web-1 Started 
$ docker compose ps --format 'table {{.Service}}\t{{.State}}\t{{.Image}}'
SERVICE   STATE     IMAGE
web       running   nginx:1.27-alpine
worker    running   alpine:3.22
```

## Container actions

| Key | Action | Equivalent |
|---|---|---|
| `m` | logs | `docker logs` |
| `E` | shell in the container | `docker exec -it … sh` |
| `a` | attach | `docker attach` |
| `s` | stop | `docker stop` |
| `r` | restart | `docker restart` |
| `p` | pause | `docker pause` |
| `d` | remove | `docker rm` |
| `w` | open in a browser | the first published port |

Logs show the last hour by default. The same from the CLI:

```console
$ docker compose logs --no-log-prefix --since 60m --tail 3 worker
job 3 done
job 4 done
job 5 done
```

```console
$ docker compose exec -T web sh -c 'nginx -v 2>&1; id -u'
nginx version: nginx/1.27.5
0
```

## Related materials

- [Advanced theory](advanced.en.md)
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
