---
title: "Runtime configuration"
lang: en
track: docker
kind: module
doc: overview
slug: 10-runtime-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Runtime configuration

🌐 [Русский](overview.ru.md) · **English**

> One and the same image behaves differently in different environments: variables, health checks, logs and limits are set at run time, not at build time.

## In short

An image is built once, and configuration is supplied at run time: environment variables (`-e`, `--env-file`), health checks (`--health-cmd`), logging options (`--log-opt`), limits (`--memory`, `--ulimit`), labels (`--label`). Some parameters can be changed on a running container (`docker update`).

## Key ideas

- **Configuration outside the image:** variables and files at run time, not `ENV` with secrets.
- **`--env-file` and `-e`:** `-e` overrides the file; `-e NAME` takes the value from the shell.
- **A health check:** status `starting` → `healthy`/`unhealthy`.
- **Log rotation:** `max-size` and `max-file` for the `json-file` driver.
- **Limits:** memory, CPU, descriptors (`--ulimit`).
- **Labels:** arbitrary key-value pairs for search and automation.

## Minimal example

```console
$ docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'
1|override|three words
$ docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'   # -e NAME copies from the host shell
A=[fromhost]
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| Different settings in dev/prod | variables and `--env-file` |
| A container must report health | `HEALTHCHECK` / `--health-cmd` |
| Logs fill the disk | `--log-opt max-size`, `max-file` |
| A resource is short on the fly | `docker update` |

- ❌ Do not bake the environment into the image: one image, many configurations.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | variables, `--env-file`, health checks |
| [2. Advanced theory](advanced.en.md) | logs, limits, `docker update`, labels |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 10-runtime-configuration level 5` |
| 6. Tests | not created yet — `/learn docker 10-runtime-configuration level 6` |

## Related materials

- Before: [09 · Compose in practice](../09-compose-in-practice/overview.en.md), [01 · Containers and Docker](../01-containers-and-docker/overview.en.md)
- Next: [11 · Registries and CI](../11-registries-and-ci/overview.en.md)
- In Kubernetes: [Config and secrets](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)
- Foundation: [Linux: processes and signals](../../../linux/modules/06-processes/overview.en.md)
- Services on the host: [Linux: systemd](../../../linux/modules/11-systemd/overview.en.md)
- Secrets in CI: [CI/CD · 06 Secrets and environments](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
