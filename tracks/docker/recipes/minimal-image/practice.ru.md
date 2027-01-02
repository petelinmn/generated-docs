---
title: "Практикум: Минимальный образ"
lang: ru
track: docker
kind: recipe
doc: practice
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2027-01-02
---

# Практикум: Минимальный образ

🌐 **Русский** · [English](practice.en.md)

Одна и та же программа собирается четырьмя способами, после каждого сравнивается размер. Цель — увидеть, из чего состоит образ и что из этого можно убрать.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен запущенный Docker. Все файлы создаются в папке `/tmp/dr-minimal`, образы получают имена `learn/min:*`.

```bash
docker version --format 'server {{.Server.Version}}'        # the daemon answers
mkdir -p /tmp/dr-minimal && cd /tmp/dr-minimal
cat > hello.c <<'EOT'
#include <stdio.h>

int main(void) {
  puts("hello from a container");
  return 0;
}
EOT
ls
```

```text
server 29.1.2
hello.c
```

## Часть 1. Образ вместе с компилятором

Самый прямой путь: поставить компилятор и собрать программу в том же образе.

```bash
cat > Dockerfile.full <<'EOT'
FROM alpine:3.22
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c
CMD ["/hello"]
EOT
docker build -q -f Dockerfile.full -t learn/min:full .
docker run --rm learn/min:full
docker image ls learn/min --format 'table {{.Tag}}\t{{.Size}}'
```

```text
sha256:<id>
hello from a container
TAG       SIZE
full      254MB
```

**Проверка:** программа напечатала строку, а образ занимает больше 200 МБ: почти всё это — компилятор.

## Часть 2. Почему rm не помогает

Попытка удалить компилятор отдельной командой. Слои неизменяемы: новый слой только прячет файлы предыдущего.

```bash
cat > Dockerfile.rm <<'EOT'
FROM alpine:3.22
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c
RUN apk del gcc musl-dev
CMD ["/hello"]
EOT
docker build -q -f Dockerfile.rm -t learn/min:rm .
docker run --rm learn/min:rm sh -c 'command -v gcc || echo "no gcc here"'
docker history --format 'table {{.Size}}\t{{.CreatedBy}}' learn/min:rm | cut -c1-80
docker image ls learn/min --format 'table {{.Tag}}\t{{.Size}}'
```

```text
sha256:<id>
no gcc here
SIZE      CREATED BY
0B        CMD ["/hello"]
73.7kB    RUN /bin/sh -c apk del gcc musl-dev # buildk…
81.9kB    RUN /bin/sh -c gcc -static -Os -o /hello hel…
8.19kB    COPY hello.c . # buildkit
176MB     RUN /bin/sh -c apk add --no-cache gcc musl-d…
0B        CMD ["/bin/sh"]
8.97MB    ADD alpine-minirootfs-3.22.8-x86_64.tar.gz /…
TAG       SIZE
rm        254MB
full      254MB
```

**Проверка:** компилятора в контейнере нет, но слой `apk add` остался в истории, и образ `rm` не меньше образа `full`.

## Часть 3. Многоэтапная сборка

Компилятор остаётся на этапе `build`, в итоговый образ копируется один файл.

```bash
cat > Dockerfile.alpine <<'EOT'
FROM alpine:3.22 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c

FROM alpine:3.22
COPY --from=build /hello /hello
CMD ["/hello"]
EOT
docker build -q -f Dockerfile.alpine -t learn/min:alpine .
docker run --rm learn/min:alpine
docker run --rm learn/min:alpine sh -c 'ls -l /hello; command -v gcc || echo "no gcc here"'
```

```text
sha256:<id>
hello from a container
-rwxr-xr-x    1 root     root         76488 Jan  2 06:23 /hello
no gcc here
```

**Проверка:** файл `/hello` на месте, а компилятор в итоговый образ не попал.

## Часть 4. Пустая база scratch

Статический бинарник не нуждается в файлах системы, поэтому базу можно убрать совсем.

```bash
sed 's/^FROM alpine:3.22$/FROM scratch/' Dockerfile.alpine > Dockerfile.scratch
cat Dockerfile.scratch | tail -3
docker build -q -f Dockerfile.scratch -t learn/min:scratch .
docker run --rm learn/min:scratch
docker run --rm learn/min:scratch sh 2>&1 | grep -o 'exec: "sh".*'      # no shell inside
docker image ls learn/min --format '{{.Size}}\t{{.Tag}}'
```

```text
FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
sha256:<id>
hello from a container
exec: "sh": executable file not found in $PATH
112kB	scratch
12.9MB	alpine
254MB	rm
254MB	full
```

**Проверка:** размер упал до сотни килобайт; оболочки внутри нет, поэтому зайти в такой контейнер через `docker exec` нельзя.

## Часть 5. Отладка образа без оболочки

Файлы такого образа смотрят снаружи: создают контейнер, не запуская его, и выгружают файловую систему.

```bash
docker create --name learn-min learn/min:scratch >/dev/null
docker export learn-min | tar -tv                            # everything the container sees
docker rm learn-min
```

```text
-rwxr-xr-x 0/0               0 2027-01-02 10:24 .dockerenv
drwxr-xr-x 0/0               0 2027-01-02 10:24 dev/
-rwxr-xr-x 0/0               0 2027-01-02 10:24 dev/console
drwxr-xr-x 0/0               0 2027-01-02 10:24 dev/pts/
drwxr-xr-x 0/0               0 2027-01-02 10:24 dev/shm/
drwxr-xr-x 0/0               0 2027-01-02 10:24 etc/
-rwxr-xr-x 0/0               0 2027-01-02 10:24 etc/hostname
-rwxr-xr-x 0/0               0 2027-01-02 10:24 etc/hosts
lrwxrwxrwx 0/0               0 2027-01-02 10:24 etc/mtab -> /proc/mounts
-rwxr-xr-x 0/0               0 2027-01-02 10:24 etc/resolv.conf
-rwxr-xr-x 0/0           76488 2027-01-02 10:23 hello
drwxr-xr-x 0/0               0 2027-01-02 10:24 proc/
drwxr-xr-x 0/0               0 2027-01-02 10:24 sys/
learn-min
```

**Проверка:** в списке — `/hello` и служебные файлы, которые Docker добавляет в любой контейнер (`/etc/hosts`, `/dev`, `/proc`).

## Убрать за собой

```bash
docker image rm learn/min:full learn/min:rm learn/min:alpine learn/min:scratch >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-minimal
```

```text
images removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
