---
title: "Runtime configuration: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Runtime configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Flag | Purpose |
|---|---|
| `-e`, `--env-file` | environment variables |
| `--health-cmd`, `--health-interval`, `--health-timeout`, `--health-retries`, `--health-start-period`, `--no-healthcheck` | health check |
| `--log-driver`, `--log-opt` | log driver and options |
| `--memory`, `--memory-swap`, `--cpus`, `--cpu-shares`, `--pids-limit` | resources |
| `--ulimit` | process limits |
| `--sysctl` | kernel parameters in the container namespace |
| `--label`, `--label-file` | labels |
| `--stop-signal`, `--stop-timeout` | stopping |
| `--restart` | restart policy |
| `--init` | an init process |

Log drivers: `json-file` (default), `local`, `syslog`, `journald`, `gelf`, `fluentd`, `none` and others.

## Internals

- **Container configuration** is stored in the Engine (`docker inspect`): `Config` (from the image and flags) and `HostConfig` (resources, network, logs).
- **Limits** become cgroup parameters; `docker update` changes them on a running container.
- **A health check** is run by the Engine through `exec` in the container at the given interval; results are stored in `State.Health`.
- **Logs:** the Engine reads stdout/stderr of the main process and hands them to the driver; `json-file` writes JSON lines into files on the host.

## Gotchas

### 1. Quotes in `--env-file`

The value is taken as is; quotes stay part of the value.

### 2. Health before readiness

If `--health-retries` is small and the service starts slowly, the status is temporarily `unhealthy`, as in our run; use `--health-start-period`.

### 3. Logs and `docker logs`

Whether logs can be read through `docker logs` depends on the driver: for external drivers check the driver documentation.

### 4. `docker update` is not everything

You cannot change the image, environment variables and ports of a running container.

### 5. `-e` against a value in `ENV`

`-e` overrides `ENV` from the image.

## Trade-offs and alternatives

- **Variables or configuration files:** simplicity against structure.
- **`json-file` or an external log collector:** simplicity against centralized search.
- **`docker update` or recreating the container:** speed against reproducibility.

## Interview questions

<details><summary>1. How to pass configuration without rebuilding the image?</summary>

Environment variables (`-e`, `--env-file`), mounted files and volumes, command arguments.

→ [Basics](basics.en.md#environment-variables)

</details>

<details><summary>2. Which has priority: `--env-file` or `-e`?</summary>

`-e`: in the example `B=override` overrode `B=two` from the file.

→ [Basics](basics.en.md#environment-variables)

</details>

<details><summary>3. What does `-e NAME` without a value do?</summary>

Takes the variable's value from the environment of the shell that ran `docker`.

→ [Basics](basics.en.md#environment-variables)

</details>

<details><summary>4. How does a health check work?</summary>

Docker periodically runs a command inside the container: success → `healthy`, a series of failures → `unhealthy`; before the first results — `starting`.

→ [Basics](basics.en.md#a-health-check-at-start)

</details>

<details><summary>5. Does Docker restart an `unhealthy` container?</summary>

No, it is a status; the reaction is set by an orchestrator or an external script.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>6. What is dangerous about default logs?</summary>

The `json-file` driver without `max-size` grows without limit and can fill the disk.

→ [Advanced](advanced.en.md#logs-and-their-rotation)

</details>

<details><summary>7. How to change the memory limit of a running container?</summary>

`docker update --memory … --memory-swap …`.

→ [Advanced](advanced.en.md#limits-and-changing-on-the-fly)

</details>

<details><summary>8. What is `--ulimit`?</summary>

Process resource limits (open files, processes and so on), for example `nofile=256:256`.

→ [Advanced](advanced.en.md#limits-and-changing-on-the-fly)

</details>

<details><summary>9. Why labels?</summary>

Search and filtering (`--filter label=…`), monitoring, automation; Compose marks project resources with them.

→ [Advanced](advanced.en.md#labels)

</details>

<details><summary>10. Why not put secrets into the image `ENV`?</summary>

The value is kept in the image metadata and can be read through `docker inspect`/`history`.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Config and secrets](../../../kubernetes/modules/07-config-and-secrets/overview.en.md), [Probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [Logging — Docker Docs](https://docs.docker.com/engine/logging/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
