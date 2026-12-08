---
title: "lazydocker: продвинутая теория"
lang: ru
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

# lazydocker: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Сервисы

| Клавиша | Действие |
|---|---|
| `u` | поднять сервис |
| `U` | поднять проект |
| `D` | снять проект |
| `s` / `S` | остановить / запустить |
| `r` | перезапустить (`R` — варианты) |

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

Остановленный контейнер остаётся и виден с `-a`; в списке lazydocker клавиша `e` скрывает и показывает остановленные.

## Ресурсы и процессы

Вкладки главной панели показывают графики и процессы. В CLI:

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

## Файл настроек

Расположение: Linux — `~/.config/lazydocker/config.yml`, macOS — `~/Library/Application Support/jesseduffield/lazydocker/config.yml`, Windows — `%APPDATA%\lazydocker\config.yml`. Изменения применяются после перезапуска; из панели проекта файл открывается клавишей `o`.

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

Свои команды вызываются клавишей `c`, групповые действия — `b`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Compose](../../modules/06-compose/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)
- [14 · Поиск неисправностей](../../modules/14-troubleshooting/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
- [k9s](../../../kubernetes/tools/k9s/overview.ru.md)

## Источники

- [lazydocker README](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/README.md)
- [Configuration](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/Config.md)
- [Keybindings](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/keybindings/Keybindings_en.md)
- [docker volume prune](https://docs.docker.com/reference/cli/docker/volume/prune/)
