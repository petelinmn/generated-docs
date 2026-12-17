---
title: "01 · The image of a small service"
lang: en
track: docker
kind: code-review
doc: task
slug: 01-service-image
part: 1
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 01 · The image of a small service 🟢

🌐 [Русский](01-service-image.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The Dockerfile of a new service. The project directory holds `app.sh` (the service itself), `install.sh` (installs the dependencies from `deps.txt`; a long step) and a local `.env` file with a development token.

Requirements:

- The `API_TOKEN` token is **not stored in the image**: the service gets it at startup (`docker run -e API_TOKEN=...`).
- The image is reproducible: builds at different times give the same base.
- Editing `app.sh` must not install the dependencies again (the `install.sh` step comes from the cache).
- The service does not run as root, and `.env` and other local files do not get into the image.

## Code

`Dockerfile`:

```dockerfile
FROM alpine:latest
ENV API_TOKEN=s3cret-token-value
WORKDIR /app
COPY . /app
RUN sh ./install.sh
EXPOSE 8080
CMD ["sh", "./app.sh"]
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · important · the `latest` base image**

`latest` is just a tag that moves with every release: a build today and in a month gives different images, and a rollback to the "previous build" is impossible. The requirement is reproducibility, so a specific tag is needed (`alpine:3.22`), and for strictness a digest too (`alpine:3.22@sha256:...`).

**PR comment:** "Pin the base image version"

</details>

<details><summary>Problem 2</summary>

**Line 2 · blocker · a secret written into the image with `ENV`**

A value from `ENV` goes into the image metadata: `docker inspect` and `docker history` show it, it travels to the registry with the image and is present in every container. The requirement forbids storing the token in the image directly. The token is passed at startup (`-e`, `--env-file`, orchestrator secrets); if it is needed at build time, use a BuildKit secret (`RUN --mount=type=secret`), which does not stay in the layers. The token from `.env` should be treated as leaked and a new one issued.

**PR comment:** "Blocker: the secret goes into the run environment, not `ENV`"

</details>

<details><summary>Problem 3</summary>

**Line 4 · important · `COPY .` before installing dependencies breaks the cache**

The `COPY . /app` layer changes with any edit of any file, so all the following layers are rebuilt, including the long `install.sh`. First copy only what the installation depends on (`deps.txt`, `install.sh`), install, and only then copy the rest of the code: an edit of `app.sh` touches only the last layer.

**PR comment:** "Copy the dependency files separately and before the code"

</details>

<details><summary>Problem 4</summary>

**Line 4 · important · `COPY .` takes `.env` and everything else from the directory**

Without `.dockerignore` everything in the directory gets into the image: `.env` with the token, `.git` with the history, notes. A file with a secret in a layer can be read by anyone who has the image, even if it is deleted later with `RUN rm`. It needs a `.dockerignore` and precise `COPY` commands.

**PR comment:** "Add a `.dockerignore`"

</details>

<details><summary>Problem 5</summary>

**Line 7 · important · the container runs as root**

Without a `USER` instruction the process runs as root: with a vulnerability in the service the attacker has root rights inside the container, and with a configuration mistake a chance to reach the host. It needs a separate user (`adduser`, `USER app`), created after the installation so that `install.sh` still has the rights.

**PR comment:** "Run the service as an unprivileged user"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 6.** `EXPOSE` publishes nothing and the line looks useless, but it is correct documentation: it says which port the service listens on and is used by the `-P` flag. Only `-p` publishes a port. No comment is needed here.

</details>

<details><summary>Comments that do not count</summary>

A `HEALTHCHECK` could be added for a small service; it is not required in this PR.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/service-image/Dockerfile](code/fixed/service-image/Dockerfile), [code/tests/service-image.bats](code/tests/service-image.bats).

```bash
cd tracks/docker/code-review/code
bats tests/service-image.bats
```

</details>

<details><summary>Related materials</summary>

- [Dockerfile](../modules/03-dockerfile/overview.en.md)
- [Image optimization and security](../modules/08-image-optimization-and-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Dockerfile reference: ENV](https://docs.docker.com/reference/dockerfile/#env)
- [Docker: Build secrets](https://docs.docker.com/build/building/secrets/)
- [Docker: Build cache](https://docs.docker.com/build/cache/)
- [Docker: .dockerignore](https://docs.docker.com/build/concepts/context/#dockerignore-files)
- [Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)

</details>
