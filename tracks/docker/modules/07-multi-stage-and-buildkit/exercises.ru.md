---
title: "Упражнения: Многоэтапная сборка и BuildKit"
lang: ru
track: docker
kind: module
doc: exercises
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Упражнения: Многоэтапная сборка и BuildKit

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Две сборки

**Задача:** соберите `hello.c` одноэтапно и двухэтапно и сравните размеры образов.

**Ожидаемый результат:** 62579132 байт против 29004 (в нашем запуске).

<details><summary>Подсказка</summary>

Размер: `docker image inspect --format '{{.Size}}'`.

</details>

<details><summary>Решение</summary>

```bash
mkdir learn-m && cd learn-m
cat > hello.c <<'E'
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
E
printf 'FROM alpine:3.20\nRUN apk add --no-cache gcc musl-dev\nCOPY hello.c .\nRUN gcc -static -o /hello hello.c\nCMD ["/hello"]\n' > Dockerfile.single
printf 'FROM alpine:3.20 AS build\nRUN apk add --no-cache gcc musl-dev\nCOPY hello.c .\nRUN gcc -static -o /hello hello.c\n\nFROM scratch\nCOPY --from=build /hello /hello\nCMD ["/hello"]\n' > Dockerfile.multi
docker build -q -t learn/single:1 -f Dockerfile.single . >/dev/null
docker build -q -t learn/multi:1 -f Dockerfile.multi . >/dev/null
docker image inspect learn/single:1 learn/multi:1 --format '{{.Size}}'
docker run --rm learn/multi:1
docker rmi learn/single:1 learn/multi:1
```

</details>

## 2. 🟡 Остановка на этапе

**Задача:** соберите только этап `build` и запустите в нём `/hello`.

**Ожидаемый результат:** `hello from a static binary`.

<details><summary>Подсказка</summary>

`--target build`.

</details>

<details><summary>Решение</summary>

```bash
docker build -q --target build -t learn/multi-build:1 -f Dockerfile.multi . >/dev/null
docker run --rm learn/multi-build:1 /hello
docker rmi learn/multi-build:1
```

</details>

## 3. 🔴 Секрет сборки

**Задача:** передайте секрет через `--secret`, прочитайте его размер на шаге сборки и убедитесь, что `/run/secrets` нет в образе.

**Ожидаемый результат:** `18` и `No such file or directory`.

<details><summary>Подсказка</summary>

Файл секрета создайте командой `printf`; работайте в папке из упражнения 1.

</details>

<details><summary>Решение</summary>

```bash
printf 'SECRET-TOKEN-12345' > tok.txt
printf 'FROM alpine:3.20\nRUN --mount=type=secret,id=tok sh -c "wc -c < /run/secrets/tok > /size.txt"\n' > Dockerfile.secret
docker build -q --secret id=tok,src=tok.txt -t learn/sec:1 -f Dockerfile.secret . >/dev/null
docker run --rm learn/sec:1 cat /size.txt        # 18
docker run --rm learn/sec:1 ls /run/secrets      # No such file or directory
cd .. && rm -rf learn-m; docker rmi learn/sec:1
```

</details>
