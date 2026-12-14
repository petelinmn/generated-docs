---
title: "lazydocker: базовая теория"
lang: ru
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

# lazydocker: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится через `brew install lazydocker`, `scoop install lazydocker`, `choco install lazydocker`, из релиза или через `go install github.com/jesseduffield/lazydocker@latest`. README требует Docker 29.0.0 или новее. При запуске в папке с `compose.yaml` добавляется панель сервисов.

## Панели

| Клавиша | Панель |
|---|---|
| `1` | проект |
| `2` | сервисы |
| `3` | контейнеры |
| `4` | образы |
| `5` | тома |
| `6` | сети |

`Enter` переводит в главную панель, `Esc` возвращает, `[` и `]` переключают вкладки, `/` фильтрует список, `+` и `_` меняют режим экрана.

## Пример проекта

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

## Действия с контейнером

| Клавиша | Действие | Эквивалент |
|---|---|---|
| `m` | логи | `docker logs` |
| `E` | shell в контейнере | `docker exec -it … sh` |
| `a` | присоединиться | `docker attach` |
| `s` | остановить | `docker stop` |
| `r` | перезапустить | `docker restart` |
| `p` | пауза | `docker pause` |
| `d` | удалить | `docker rm` |
| `w` | открыть в браузере | первый опубликованный порт |

Логи по умолчанию показываются за последний час. То же из CLI:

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
