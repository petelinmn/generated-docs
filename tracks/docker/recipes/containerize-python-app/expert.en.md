---
title: "Containerizing a Python application: expert"
lang: en
track: docker
kind: recipe
doc: expert
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Containerizing a Python application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: Docker 29.6, `python:3.12-slim`.

## Reference

| Decision | Why | Verified |
|---|---|---|
| `COPY requirements.txt` before `COPY app.py` | the dependency layer cache | yes |
| `RUN useradd --uid 10001` and `USER app` | not root | yes |
| `HEALTHCHECK` | the `healthy` state | yes |
| `CMD [...]` in exec form | signals reach the process | yes (the form is used) |
| `.dockerignore` | a smaller context, no secrets | yes |
| `PYTHONUNBUFFERED=1` | unbuffered logs | set |
| `PIP_NO_CACHE_DIR=1` | no pip cache in the layer | set |
| `EXPOSE` | documents the port | set |
| several gunicorn workers, `--graceful-timeout` | production settings | not run |

> ⚠️ Check: production gunicorn settings (the number of workers, `--graceful-timeout`, `--access-logfile`) and the behaviour of a shell-form `CMD` on `docker stop` — see the gunicorn and Docker documentation; not run here.

## Internals

Every `COPY` and `RUN` instruction creates a layer; the layer cache is valid while the instruction and the contents of its inputs (for `COPY`, the files) are unchanged. That is why the rarely changing `requirements.txt` is copied separately and before the code. `HEALTHCHECK` is a command the Docker daemon runs periodically inside the container; the result (`healthy` or `unhealthy`) is visible in `docker inspect` and `docker ps`.

## Gotchas

- **uid 10001 with no write access to `/app`:** if the application writes next to the code, permissions must be granted (`--chown`).
- **An image with `HEALTHCHECK` does not restart itself:** without an orchestrator the status is informational only.
- **`pip install` without pinned versions:** builds at different times give different images; pin versions and use a lock file.
- **`docker build` and `.dockerignore` in a subdirectory:** the file is read from the context root.

## Trade-offs and alternatives

- **`slim` or `alpine`:** alpine is smaller but uses musl; some Python wheels are unavailable (see a minimal image).
- **gunicorn or uvicorn:** the choice depends on a WSGI/ASGI application.
- **`HEALTHCHECK` in the image or in Compose/Kubernetes:** orchestrator probes are more flexible; the image holds a default.

> ⚠️ Check: the compatibility of Python wheels with musl and the comparison of gunicorn and uvicorn — see the documentation; not run.

## Interview questions

<details><summary>1. Why is `requirements.txt` copied separately and before the code?</summary>

The dependency-install layer is cached and rebuilt only when `requirements.txt` changes, not on every code edit.

→ [basics](basics.en.md#what-is-wrong-here)

</details>

<details><summary>2. Why is running as root in a container bad?</summary>

A vulnerability in the application gives root inside the container; limit it with an unprivileged user.

→ [basics](basics.en.md#the-improved-dockerfile)

</details>

<details><summary>3. Why a numeric uid for the user?</summary>

Checks like `runAsNonRoot` in Kubernetes compare the numeric identifier.

→ [basics](basics.en.md#the-improved-dockerfile)

</details>

<details><summary>4. What is `HEALTHCHECK`?</summary>

A command the daemon runs periodically in the container; the result is `healthy` or `unhealthy`.

→ [basics](basics.en.md#the-improved-dockerfile)

</details>

<details><summary>5. What does `.dockerignore` do?</summary>

It excludes files from the build context: `.git`, `.env`, environments.

→ [basics](basics.en.md#what-is-wrong-here)

</details>

<details><summary>6. How do you check that the cache worked?</summary>

Rebuild after a code edit: the dependency layers are CACHED and only `COPY app.py` runs.

→ [advanced level](advanced.en.md#the-layer-cache-on-a-code-edit)

</details>

<details><summary>7. Why is `CMD` better in exec form?</summary>

The process gets signals directly, not through `/bin/sh`.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. What happens if `USER` goes before `pip install`?</summary>

Installing into system directories fails because of permissions.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>9. Will Docker restart an unhealthy container by itself?</summary>

No, without an orchestrator the status is informational.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. `slim` or `alpine`?</summary>

alpine is smaller but has musl and unavailable wheels; slim is more reliable for Python.

→ [expert level](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [A minimal image](../minimal-image/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)

## Sources

- [Docker: Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
- [Docker: Build cache](https://docs.docker.com/build/cache/)
