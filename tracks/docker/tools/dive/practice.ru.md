---
title: "Практикум: dive"
lang: ru
track: docker
kind: library
doc: practice
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Практикум: dive

🌐 **Русский** · [English](practice.en.md)

Образ с 40 МБ скрытых файлов разбирается по слоям: сначала средствами Docker, затем в dive. После исправления та же проверка ставится в CI.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

dive запускается из образа и читает архив, сделанный `docker save`. Так ему не нужен доступ к сокету Docker, который равен правам администратора.

```bash
docker pull -q wagoodman/dive:latest
docker run --rm wagoodman/dive:latest --version
mkdir -p /tmp/dt-dive && cd /tmp/dt-dive
HERE=$(cygpath -m "$PWD" 2>/dev/null || pwd)                 # a path Docker understands, on Windows too
```

```text
docker.io/wagoodman/dive:latest
dive 0.13.1
```

## Часть 1. Образ с потерями

```bash
cat > Dockerfile <<'EOT'
FROM alpine:3.22
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none
RUN cp /tmp/build.bin /usr/local/bin/app.bin
RUN rm /tmp/build.bin
RUN chmod 755 /usr/local/bin/app.bin
EOT
docker build -q -t learn/dive:bad .
docker run --rm learn/dive:bad du -sh /usr/local/bin /tmp    # what the container sees
docker history --format 'table {{.Size}}\t{{.CreatedBy}}' learn/dive:bad | cut -c1-70
```

```text
sha256:<id>
20.0M	/usr/local/bin
4.0K	/tmp
SIZE      CREATED BY
21MB      RUN /bin/sh -c chmod 755 /usr/local/bin/app.…
8.19kB    RUN /bin/sh -c rm /tmp/build.bin # buildkit
21MB      RUN /bin/sh -c cp /tmp/build.bin /usr/local/…
21MB      RUN /bin/sh -c dd if=/dev/urandom of=/tmp/bu…
0B        CMD ["/bin/sh"]
8.97MB    ADD alpine-minirootfs-3.22.8-x86_64.tar.gz /…
```

**Проверка:** в контейнере виден один файл на 20 МБ, а слои вместе занимают больше 60 МБ.

## Часть 2. Отчёт dive

С `CI=true` интерфейс не открывается, а оценка печатается в терминал.

```bash
docker save learn/dive:bad -o bad.tar
docker run --rm -e CI=true -v "$HERE/bad.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar; echo "exit=$?"
```

```text
  Using default CI config
Image Source: docker-archive:///image.tar
Extracting image from docker-archive... (this can take a while for large images)
Analyzing image...
  efficiency: 41.1010 %
  wastedBytes: 62914560 bytes (63 MB)
  userWastedPercent: 100.0000 %
Inefficient Files:
Count  Wasted Space  File Path
    2         42 MB  /usr/local/bin/app.bin
    2         21 MB  /tmp/build.bin
Results:
  FAIL: highestUserWastedPercent: too many bytes wasted, relative to the user bytes added (%-user-wasted-bytes=1 > threshold=0.1)
  SKIP: highestWastedBytes: rule disabled
  FAIL: lowestEfficiency: image efficiency is too low (efficiency=0.4110102873626152 < threshold=0.9)
Result:FAIL [Total:3] [Passed:0] [Failed:2] [Warn:0] [Skipped:1]

exit=1
```

**Проверка:** отчёт называет файлы, которые занимают место зря, и правила, которые образ не прошёл.

## Часть 3. Интерфейс

Полноэкранный режим запускается в настоящем терминале; в Git Bash на Windows перед командой нужен `winpty`.

```bash
docker run --rm -it -v "$HERE/bad.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar
```

1. Стрелками выберите слой `RUN rm /tmp/build.bin`. 2. Нажмите `Tab`, чтобы перейти к дереву файлов. 3. Найдите `/tmp/build.bin`: он отмечен как удалённый. 4. Выход — `Ctrl+C`.

## Часть 4. Исправление

Временный файл остаётся на этапе сборки, права задаются при копировании.

```bash
cat > Dockerfile.good <<'EOT'
FROM alpine:3.22 AS build
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none

FROM alpine:3.22
COPY --from=build --chmod=755 /tmp/build.bin /usr/local/bin/app.bin
EOT
docker build -q -f Dockerfile.good -t learn/dive:good .
docker save learn/dive:good -o good.tar
docker run --rm -e CI=true -v "$HERE/good.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar; echo "exit=$?"
```

```text
sha256:<id>
  Using default CI config
Image Source: docker-archive:///image.tar
Extracting image from docker-archive... (this can take a while for large images)
Analyzing image...
  efficiency: 100.0000 %
  wastedBytes: 0 bytes (0 B)
  userWastedPercent: 0.0000 %
Inefficient Files:
Count  Wasted Space  File Path
None
Results:
  PASS: highestUserWastedPercent
  SKIP: highestWastedBytes: rule disabled
  PASS: lowestEfficiency
Result:PASS [Total:3] [Passed:2] [Failed:0] [Warn:0] [Skipped:1]

exit=0
```

**Проверка:** эффективность близка к 100 %, код возврата 0.

## Часть 5. Свои правила для CI

```bash
cat > .dive-ci <<'EOT'
rules:
  lowestEfficiency: 0.95
  highestWastedBytes: 20MB
  highestUserWastedPercent: 0.20
EOT
for i in bad good; do
  docker run --rm -e CI=true -v "$HERE/$i.tar:/image.tar" -v "$HERE/.dive-ci:/.dive-ci" wagoodman/dive:latest docker-archive:///image.tar --ci-config /.dive-ci | grep -E 'PASS|FAIL|Result'
done
```

```text
Results:
  FAIL: highestUserWastedPercent: too many bytes wasted, relative to the user bytes added (%-user-wasted-bytes=1 > threshold=0.2)
  FAIL: highestWastedBytes: too many bytes wasted (wasted-bytes=62914560 > threshold=20000000)
  FAIL: lowestEfficiency: image efficiency is too low (efficiency=0.4110102873626152 < threshold=0.95)
Result:FAIL [Total:3] [Passed:0] [Failed:3] [Warn:0] [Skipped:0]
Results:
  PASS: highestUserWastedPercent
  PASS: highestWastedBytes
  PASS: lowestEfficiency
Result:PASS [Total:3] [Passed:3] [Failed:0] [Warn:0] [Skipped:0]
```

**Проверка:** плохой образ не проходит, исправленный проходит. В CI ненулевой код возврата остановит публикацию.

## Убрать за собой

```bash
docker image rm learn/dive:bad learn/dive:good wagoodman/dive:latest >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dt-dive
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
