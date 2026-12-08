---
title: "lazydocker: advanced"
lang: en
track: docker
kind: library
doc: advanced
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# lazydocker: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Compose services, observation and configuration.

## Services

| Key | Action |
|---|---|
| `u` | up the service |
| `U` | up the project |
| `D` | down the project |
| `s` / `S` | stop / start |
| `r` | restart (`R` for options) |

```console
$ docker compose stop worker 2>&1
 Container learn-lazy-worker-1 Stopping 
 Container learn-lazy-worker-1 Stopped 
$ docker compose ps -a --format 'table {{.Service}}\t{{.State}}'
SERVICE   STATE
web       running
worker    exited
$ docker compose ps --format 'table {{.Service}}\t{{.State}}'
SERVICE   STATE
web       running
$ docker compose start worker 2>&1
 Container learn-lazy-worker-1 Starting 
 Container learn-lazy-worker-1 Started 
```

A stopped container remains and shows with `-a`; in lazydocker's list `e` hides and shows stopped containers.

## Resources and processes

The main panel's tabs show graphs and processes. In the CLI:

```console
$ docker stats --no-stream --format 'table {{.Name}}\t{{.CPUPerc}}\t{{.MemUsage}}' learn-lazy-web-1 learn-lazy-worker-1
NAME                  CPU %     MEM USAGE / LIMIT
learn-lazy-web-1      0.00%     9.625MiB / 31.22GiB
learn-lazy-worker-1   0.12%     636KiB / 31.22GiB
```

```console
$ docker compose top web | awk 'NR<=4' | cut -c1-100
SERVICE  #   UID    PID     PPID    C   STIME  TTY  TIME      CMD
web      1   root   338201  338159  0   11:10  ?    00:00:00  nginx: master process nginx -g daemon 
web      1   statd  338273  338201  0   11:10  ?    00:00:00  nginx: worker process
web      1   statd  338274  338201  0   11:10  ?    00:00:00  nginx: worker process
```

```console
$ docker inspect --format '{{.State.Status}} restarts={{.RestartCount}} ip={{range .NetworkSettings.Networks}}{{.IPAddress}}{{end}}' learn-lazy-web-1
running restarts=0 ip=172.19.0.3
```

## The configuration file

Location: Linux — `~/.config/lazydocker/config.yml`, macOS — `~/Library/Application Support/jesseduffield/lazydocker/config.yml`, Windows — `%APPDATA%\lazydocker\config.yml`. Changes apply after a restart; `o` in the project panel opens the file.

```yaml
gui:
  scrollHeight: 2
  wrapMainPanel: true
logs:
  timestamps: false
  since: '60m'
  tail: ''
customCommands:
  containers:
    - name: shell
      attach: true
      command: 'docker exec -it {{ .Container.ID }} sh'
      serviceNames: []
```

`c` runs custom commands, `b` opens bulk actions.

## Related materials

- [Expert theory](expert.en.md)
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
