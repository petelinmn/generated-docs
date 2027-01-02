---
title: "Practicum: A minimal image"
lang: en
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

# Practicum: A minimal image

🌐 [Русский](practice.ru.md) · **English**

One program is built in four ways, and the size is compared after each. The goal is to see what an image consists of and what can be left out.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

A running Docker is needed. All files go to `/tmp/dr-minimal`, images are named `learn/min:*`.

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

## Part 1. An image with the compiler inside

The most direct way: install a compiler and build the program in the same image.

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

**Check:** the program printed its line, and the image takes more than 200 MB, almost all of it the compiler.

## Part 2. Why rm does not help

An attempt to delete the compiler with a separate command. Layers are immutable: a new layer only hides the files of the previous one.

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

**Check:** the container has no compiler, but the `apk add` layer is still in the history, and `rm` is not smaller than `full`.

## Part 3. A multi-stage build

The compiler stays in the `build` stage, and a single file is copied to the final image.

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

**Check:** `/hello` is in place, and the compiler did not get into the final image.

## Part 4. The empty scratch base

A static binary needs no system files, so the base can go entirely.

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

**Check:** the size fell to about a hundred kilobytes; there is no shell inside, so `docker exec` cannot open one in such a container.

## Part 5. Debugging an image without a shell

The files of such an image are examined from outside: create a container without starting it and export its file system.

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

**Check:** the list holds `/hello` and the service files Docker adds to any container (`/etc/hosts`, `/dev`, `/proc`).

## Cleaning up

```bash
docker image rm learn/min:full learn/min:rm learn/min:alpine learn/min:scratch >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-minimal
```

```text
images removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
