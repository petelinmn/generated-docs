---
title: "Практикум: Dockerfile"
lang: ru
track: docker
kind: module
doc: practice
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Практикум: Dockerfile

🌐 **Русский** · [English](practice.en.md)

Сборка своего образа, кеш слоёв, `ENTRYPOINT` и `CMD`, `.dockerignore` и формы записи команды. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Все файлы создаются в отдельной папке — она и есть контекст сборки.

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker03 && cd /tmp/docker03
```

```text
docker.io/library/alpine:3.20
```

## Часть 1. Первый Dockerfile

```bash
echo 'curl>=8' > deps.txt
echo 'echo "app started with args: $*"' > app.sh
cat > Dockerfile <<'EOT'
FROM alpine:3.20
WORKDIR /app
COPY deps.txt .
RUN echo "installing dependencies" && cat deps.txt
COPY app.sh .
ENTRYPOINT ["sh", "app.sh"]
CMD ["--default"]
EOT
docker build -q -t learn/app:1 .                    # the dot is the build context
docker run --rm learn/app:1                         # ENTRYPOINT + CMD
docker run --rm learn/app:1 --custom 42             # arguments replace CMD only
docker run --rm --entrypoint echo learn/app:1 override
```

```text
sha256:<id>
app started with args: --default
app started with args: --custom 42
override
```

## Часть 2. Кеш слоёв

Меняется только код: шаг с зависимостями берётся из кеша, потому что `deps.txt` не изменился.

```bash
echo 'echo "app v2 started with args: $*"' > app.sh
docker build --progress=plain -t learn/app:2 . 2>&1 | grep -E '^#[0-9]+ (\[|CACHED)' | grep -v 'load'
```

```text
#5 [1/5] FROM docker.io/library/alpine:3.20@sha256:<id>
#6 [2/5] WORKDIR /app
#6 CACHED
#7 [3/5] COPY deps.txt .
#7 CACHED
#8 [4/5] RUN echo "installing dependencies" && cat deps.txt
#8 CACHED
#9 [5/5] COPY app.sh .
```

**Проверка:** у шагов `COPY deps.txt` и `RUN` стоит `CACHED`, а `COPY app.sh` выполнен заново.

## Часть 3. Контекст и .dockerignore

```bash
echo "password=secret" > .env
printf 'FROM alpine:3.20\nCOPY . /ctx\n' > ctx.Dockerfile
docker build -q -f ctx.Dockerfile -t learn/ctx:1 . && docker run --rm learn/ctx:1 ls -A ctx     # .env got into the image
printf '.env\n*.Dockerfile\n' > .dockerignore
docker build -q -f ctx.Dockerfile -t learn/ctx:2 . && docker run --rm learn/ctx:2 ls -A ctx     # now it did not
```

```text
sha256:<id>
.env
Dockerfile
app.sh
ctx.Dockerfile
deps.txt
sha256:<id>
.dockerignore
Dockerfile
app.sh
deps.txt
```

**Проверка:** во втором списке нет `.env`.

## Часть 4. Форма exec и форма shell

```bash
printf 'FROM alpine:3.20\nCMD sleep 300\n' > shell.Dockerfile
printf 'FROM alpine:3.20\nCMD ["sleep", "300"]\n' > exec.Dockerfile
docker build -q -f shell.Dockerfile -t learn/form:shell . >/dev/null
docker build -q -f exec.Dockerfile -t learn/form:exec . >/dev/null
docker image inspect -f '{{json .Config.Cmd}}' learn/form:shell      # wrapped in /bin/sh -c
docker image inspect -f '{{json .Config.Cmd}}' learn/form:exec       # the program itself
```

```text
["/bin/sh","-c","sleep 300"]
["sleep","300"]
```

В форме shell сигнал получает оболочка, а не приложение; для своих образов берут форму exec.

## Убрать за собой

```bash
docker rmi learn/app:1 learn/app:2 learn/ctx:1 learn/ctx:2 learn/form:shell learn/form:exec >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker03
```

```text
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
