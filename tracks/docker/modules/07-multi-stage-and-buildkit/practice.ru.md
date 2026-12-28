---
title: "Практикум: многоэтапная сборка и BuildKit"
lang: ru
track: docker
kind: module
doc: practice
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Практикум: многоэтапная сборка и BuildKit

🌐 **Русский** · [English](practice.en.md)

Одноэтапная и многоэтапная сборка одной программы, `--target`, секреты сборки и cache mounts. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker07 && cd /tmp/docker07
cat > hello.c <<'EOT'
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
EOT
```

```text
docker.io/library/alpine:3.20
```

## Часть 1. Одноэтапная сборка

```bash
cat > single.Dockerfile <<'EOT'
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
EOT
docker build -q -f single.Dockerfile -t learn/single:1 .
docker run --rm learn/single:1
```

```text
sha256:<id>
hello from a static binary
```

## Часть 2. Многоэтапная сборка

Компилятор остаётся на этапе `build`, в результат копируется только программа.

```bash
cat > multi.Dockerfile <<'EOT'
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
EOT
docker build -q -f multi.Dockerfile -t learn/multi:1 .
docker run --rm learn/multi:1
for t in single multi; do echo "$t: $(( $(docker image inspect learn/$t:1 --format '{{.Size}}') / 1024 )) KiB"; done
docker image inspect learn/multi:1 --format 'layers={{len .RootFS.Layers}}'
```

```text
sha256:<id>
hello from a static binary
single: 61112 KiB
multi: 28 KiB
layers=1
```

**Проверка:** многоэтапный образ меньше на порядки и состоит из одного слоя.

## Часть 3. Остановиться на этапе

```bash
docker build -q -f multi.Dockerfile --target build -t learn/multi-build:1 .
MSYS_NO_PATHCONV=1 docker run --rm learn/multi-build:1 /hello
MSYS_NO_PATHCONV=1 docker run --rm learn/multi-build:1 gcc --version | head -1       # the tools are here
```

```text
sha256:<id>
hello from a static binary
gcc (Alpine 13.2.1_git20240309) 13.2.1 20240309
```

## Часть 4. Секрет сборки

```bash
echo "s3cr3t-token" > token.txt
cat > secret.Dockerfile <<'EOT'
FROM alpine:3.20
RUN --mount=type=secret,id=token echo "token length: $(wc -c < /run/secrets/token)"
EOT
docker build --no-cache --progress=plain -f secret.Dockerfile --secret id=token,src=token.txt -t learn/secret:1 . 2>&1 | grep -E 'token length: [0-9]'
docker history --no-trunc learn/secret:1 | grep -c 's3cr3t' || true                   # the value is not in the image
```

```text
#5 0.320 token length: 13
0
```

**Проверка:** длина секрета напечатана при сборке, а в истории образа его значения нет (0 совпадений).

## Часть 5. Cache mount

```bash
cat > cache.Dockerfile <<'EOT'
FROM alpine:3.20
ARG STEP
RUN --mount=type=cache,target=/cache echo "$STEP" >> /cache/log && echo "runs recorded: $(wc -l < /cache/log)"
EOT
for s in one two; do docker build --progress=plain -f cache.Dockerfile --build-arg STEP=$s-$RANDOM -t learn/cache:1 . 2>&1 | grep -E '^#[0-9]+ [0-9.]+ runs recorded'; done
```

```text
#5 0.356 runs recorded: 1
#5 0.292 runs recorded: 2
```

**Проверка:** второй запуск видит на одну запись больше: каталог кеша пережил сборку.

## Убрать за собой

```bash
docker rmi learn/single:1 learn/multi:1 learn/multi-build:1 learn/secret:1 learn/cache:1 >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker07
```

```text
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
