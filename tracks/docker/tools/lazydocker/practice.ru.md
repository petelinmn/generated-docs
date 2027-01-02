---
title: "Практикум: lazydocker"
lang: ru
track: docker
kind: library
doc: practice
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Практикум: lazydocker

🌐 **Русский** · [English](practice.en.md)

Учебный проект из двух сервисов просматривается и управляется в lazydocker. Для каждого действия показана команда Docker, которая делает то же самое: по ней видно, что действие сработало.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

lazydocker ставится на компьютер одним из способов ниже. Ему нужен доступ к Docker текущего пользователя, отдельный сервер не требуется.

```bash
scoop install lazydocker                                     # Windows
brew install lazydocker                                      # macOS, Linux
go install github.com/jesseduffield/lazydocker@latest        # anywhere Go is installed
lazydocker --version
```

```bash
mkdir -p /tmp/dt-lazy && cd /tmp/dt-lazy
cat > compose.yaml <<'EOT'
name: learn-lazy
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18151:80"
  worker:
    image: alpine:3.22
    command: ["sh", "-c", "i=0; while true; do i=$$((i+1)); echo job $$i done; sleep 1; done"]
    init: true
EOT
docker compose --progress quiet up -d --quiet-pull
docker compose ps --format 'table {{.Service}}\t{{.State}}\t{{.Image}}'
```

```text
SERVICE   STATE     IMAGE
web       running   nginx:1.27-alpine
worker    running   alpine:3.22
```

## Часть 1. Первый запуск

Запуск из папки с `compose.yaml` открывает и раздел сервисов этого проекта.

```bash
cd /tmp/dt-lazy
lazydocker
```

1. Нажмите `2` — список сервисов, в нём `web` и `worker`. 2. Нажмите `3` — контейнеры вне проекта. 3. `x` открывает список действий для выбранной панели. 4. Выход — `q`.

## Часть 2. Логи

В панели сервисов выберите `worker`: справа на вкладке логов бегут строки. То же в терминале:

```bash
sleep 3
docker compose logs --no-log-prefix --tail 3 worker
```

```text
job 3 done
job 4 done
job 5 done
```

## Часть 3. Остановка и запуск

Выберите `worker`, нажмите `s` и подтвердите остановку. Состояние проверяется в соседнем терминале:

```bash
docker compose --progress quiet stop worker                  # the same as the s key
docker compose ps -a --format 'table {{.Service}}\t{{.State}}'
docker compose --progress quiet start worker                 # the same as the S key
docker compose ps -a --format 'table {{.Service}}\t{{.State}}'
```

```text
SERVICE   STATE
web       running
worker    exited
SERVICE   STATE
web       running
worker    running
```

**Проверка:** после `s` сервис в состоянии `exited`, после `S` — снова `running`.

## Часть 4. Оболочка в контейнере

Клавиша `E` открывает оболочку в выбранном контейнере; выход из неё — `exit`.

```bash
docker compose exec -T web sh -c 'hostname; nginx -v 2>&1; ls /usr/share/nginx/html'
```

```text
c170e8e83ec8
nginx version: nginx/1.27.5
50x.html
index.html
```

## Часть 5. Нагрузка

На вкладке статистики у `web` видны графики процессора и памяти. Чтобы линия двинулась, нужны запросы:

```bash
for i in $(seq 1 200); do curl -s -o /dev/null localhost:18151/; done; echo "200 requests sent"
docker compose logs --no-log-prefix web | grep -c 'GET / '
docker stats --no-stream --format 'table {{.Name}}\t{{.MemUsage}}' learn-lazy-web-1 learn-lazy-worker-1
```

```text
200 requests sent
200
NAME                  MEM USAGE / LIMIT
learn-lazy-web-1      18.15MiB / 31.18GiB
learn-lazy-worker-1   620KiB / 31.18GiB
```

## Часть 6. Своя команда

Команды из файла настроек вызываются клавишей `c`. Путь к файлу печатает сама программа, правки действуют после перезапуска.

```yaml
customCommands:
  containers:
    - name: who am i
      attach: false
      command: 'docker exec {{ .Container.ID }} id'
      serviceNames: []
```

Проверить команду удобнее сначала в терминале, подставив имя контейнера:

```bash
docker exec learn-lazy-web-1 id
```

```text
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
```

## Убрать за собой

Клавиша `d` в lazydocker удаляет выбранный контейнер, образ или том, поэтому проверяйте, что выбрано. Учебный проект убирается одной командой:

```bash
docker compose --progress quiet down
cd ~ && rm -rf /tmp/dt-lazy && echo removed
```

```text
removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
