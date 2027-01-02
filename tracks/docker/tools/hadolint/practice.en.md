---
title: "Practicum: hadolint"
lang: en
track: docker
kind: library
doc: practice
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Practicum: hadolint

🌐 [Русский](practice.ru.md) · **English**

A bad Dockerfile is linted, fixed and linted again. Then come exceptions, the failure threshold and a check before the build.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

hadolint runs from its image and reads the Dockerfile from standard input, so nothing has to be installed. The `lint` function shortens the command and passes extra options.

```bash
docker pull -q hadolint/hadolint:latest-alpine
docker run --rm hadolint/hadolint:latest-alpine hadolint --version
mkdir -p /tmp/dt-hadolint && cd /tmp/dt-hadolint
lint() { f=$1; shift; docker run --rm -i hadolint/hadolint:latest-alpine hadolint "$@" - < "$f"; }
```

```text
docker.io/hadolint/hadolint:latest-alpine
Haskell Dockerfile Linter 2.20.0
```

## Part 1. The first check

```bash
cat > Dockerfile <<'EOT'
FROM python:latest
WORKDIR app
ADD app.py .
RUN cd /tmp && pip install requests
CMD python app/app.py
EOT
echo 'print("hi")' > app.py
lint Dockerfile; echo "exit=$?"
```

```text
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
-:2 DL3000 error: Use absolute WORKDIR
-:3 DL3020 error: Use COPY instead of ADD for files and folders
-:4 DL3003 warning: Use WORKDIR to switch to a directory
-:4 DL3042 warning: Avoid use of cache directory with pip. Use `pip install --no-cache-dir <package>`
-:4 DL3013 warning: Pin versions in pip. Instead of `pip install <package>` use `pip install <package>==<version>` or `pip install --requirement <requirements f…
-:5 DL3025 warning: Use arguments JSON notation for CMD and ENTRYPOINT arguments
exit=1
```

**Check:** each line holds the line number, the rule code, the level and advice. The exit code is 1: in CI this check stops the pipeline.

## Part 2. The fix

```bash
cat > Dockerfile.fixed <<'EOT'
FROM python:3.12-alpine
WORKDIR /app
COPY app.py .
RUN pip install --no-cache-dir requests==2.32.5
USER 10001
CMD ["python", "app.py"]
EOT
lint Dockerfile.fixed; echo "exit=$?"
```

```text
exit=0
```

**Check:** no findings, exit code 0.

## Part 3. Errors inside RUN

hadolint checks shell commands too: the `SC…` rules come from ShellCheck.

```bash
cat > Dockerfile.shell <<'EOT'
FROM alpine:3.22
RUN NAME="a b"; mkdir $NAME
RUN wget -qO- https://example.com | sh
EOT
lint Dockerfile.shell; echo "exit=$?"
```

```text
-:2 SC2086 info: Double quote to prevent globbing and word splitting.
-:3 DL4006 warning: Set the SHELL option -o pipefail before RUN with a pipe in it. If you are using /bin/sh in an alpine image or if your shell is symlinked to …
exit=1
```

## Part 4. The failure threshold

`--failure-threshold` decides from which level the exit code becomes non-zero. The messages stay.

```bash
cat > Dockerfile.warn <<'EOT'
FROM alpine:latest
CMD ["true"]
EOT
lint Dockerfile.warn; echo "default: exit=$?"
lint Dockerfile.warn --failure-threshold error; echo "threshold error: exit=$?"
```

```text
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
default: exit=1
-:1 DL3007 warning: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
threshold error: exit=0
```

## Part 5. Exceptions

An exception is a comment next to the instruction and concerns only it, so the reason is visible to the reader.

```bash
cat > Dockerfile.ignore <<'EOT'
FROM debian:13
# hadolint ignore=DL3008 # security updates must stay current
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
EOT
lint Dockerfile.ignore; echo "exit=$?"
lint Dockerfile.ignore --disable-ignore-pragma; echo "without the pragma: exit=$?"
```

```text
exit=0
-:3 DL3008 warning: Pin versions in apt get install. Instead of `apt-get install <package>` use `apt-get install <package>=<version>`
without the pragma: exit=1
```

**Check:** with the comment the check passes; without it rule `DL3008` fires.

## Part 6. Project-wide settings

`.hadolint.yaml` goes to the repository root. The image does not see the project folder, so the file is mounted and passed with `-c`; an installed hadolint would find it by itself.

```bash
cat > .hadolint.yaml <<'EOT'
failure-threshold: warning
override:
  error:
    - DL3007
trustedRegistries:
  - ghcr.io
EOT
docker run --rm -i -v "$(cygpath -m "$PWD" 2>/dev/null || pwd)/.hadolint.yaml:/cfg.yaml" hadolint/hadolint:latest-alpine hadolint -c /cfg.yaml - < Dockerfile.warn; echo "exit=$?"
```

```text
-:1 DL3007 error: Using latest is prone to errors if the image will ever update. Pin the version explicitly to a release tag
-:1 DL3026 error: Use only an allowed registry (ghcr.io) in the FROM image
exit=1
```

**Check:** `DL3007` became an error, and `DL3026` asks for an image from a trusted registry.

## Part 7. A check before the build

`docker build --check` applies its own rules and builds nothing. It finds less but needs no extra tool.

```bash
docker build --check . 2>&1 | grep -E '^(WARNING|Check)'
lint Dockerfile.fixed && docker build --check -q -f Dockerfile.fixed . >/dev/null 2>&1 && echo "ready to build"
```

```text
Check complete, 2 warnings have been found!
WARNING: WorkdirRelativePath - https://docs.docker.com/go/dockerfile/rule/workdir-relative-path/
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
ready to build
```

## Cleaning up

```bash
docker image rm hadolint/hadolint:latest-alpine >/dev/null && echo "image removed"
cd ~ && rm -rf /tmp/dt-hadolint
```

```text
image removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
