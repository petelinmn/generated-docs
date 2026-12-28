---
title: "Practicum: Dockerfile"
lang: en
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

# Practicum: Dockerfile

🌐 [Русский](practice.ru.md) · **English**

Building your own image, the layer cache, `ENTRYPOINT` and `CMD`, `.dockerignore` and the forms of a command. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

All files are created in a separate folder, which is the build context.

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker03 && cd /tmp/docker03
```

```text
docker.io/library/alpine:3.20
```

## Part 1. The first Dockerfile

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

## Part 2. The layer cache

Only the code changes: the dependency step comes from the cache because `deps.txt` did not change.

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

**Check:** the `COPY deps.txt` and `RUN` steps are `CACHED`, `COPY app.sh` ran again.

## Part 3. The context and .dockerignore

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

**Check:** there is no `.env` in the second list.

## Part 4. The exec form and the shell form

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

In the shell form the shell receives the signal, not the application; own images use the exec form.

## Cleaning up

```bash
docker rmi learn/app:1 learn/app:2 learn/ctx:1 learn/ctx:2 learn/form:shell learn/form:exec >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker03
```

```text
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
