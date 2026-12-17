---
title: "03 · A background worker image"
lang: en
track: docker
kind: code-review
doc: task
slug: 03-worker-image
part: 3
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 03 · A background worker image 🔴

🌐 [Русский](03-worker-image.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A worker image: every second it reports that it is alive. The worker script is embedded in the Dockerfile (a `COPY <<EOF` heredoc) so that the whole PR is in one file.

Requirements:

- The worker's messages are visible in `docker logs`.
- `docker stop` stops the worker immediately and cleanly: exit code `0`, the message `worker stopped`.
- The orchestrator sees the state: the image has a `HEALTHCHECK` that becomes `healthy` while the worker is alive.
- The image is built with a minimal number of layers.

## Code

`Dockerfile`:

```dockerfile
FROM alpine:3.22
COPY <<'EOF' /worker.sh
#!/bin/sh
echo "worker started"
while true; do
  date >> /data/heartbeat
  sleep 1
done
EOF
RUN chmod +x /worker.sh
CMD /worker.sh
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 4 · blocker · the script is PID 1 with no `SIGTERM` handler**

A process with PID 1 in a container gets no default actions for signals: without its own `SIGTERM` handler the signal is ignored. `docker stop` waits for 10 seconds and kills the process with `SIGKILL`, exit code `137`, no shutdown message. It needs `trap '...; exit 0' TERM INT`. And for the `trap` to fire at once instead of after the current `sleep`, wait with `sleep 1 & wait $!`: the built-in `wait` is interrupted by a signal.

**PR comment:** "Add a `trap` for `TERM` and `INT`"

</details>

<details><summary>Problem 2</summary>

**Line 6 · blocker · the message goes into a file in a missing directory, not to stdout**

The image has no `/data` directory, so `date >> /data/heartbeat` prints "can't create ... nonexistent directory" every second and no record appears. Even with the directory the requirement "visible in `docker logs`" would fail: `docker logs` shows only the stdout and stderr of the process and does not read files inside the container. A container process writes logs to stdout: `echo "heartbeat $(date +%s)"`.

**PR comment:** "Blocker: write to stdout, not to a file"

</details>

<details><summary>Problem 3</summary>

**Line 10 · minor · an extra layer for `chmod`**

`RUN chmod` creates a separate layer, while `COPY` sets the permissions for free: `COPY --chmod=755 <<'EOF' /worker.sh`. The requirement is a minimal number of layers.

**PR comment:** "Use `COPY --chmod`"

</details>

<details><summary>Problem 4</summary>

**Line 11 · important · `CMD` in shell form**

`CMD /worker.sh` turns into `/bin/sh -c /worker.sh`: PID 1 is the shell and the script is its child, so the signals sent to the container reach the shell, not the script. Even with a `trap` the script would not get `SIGTERM`. Use the exec form (`ENTRYPOINT ["/worker.sh"]`) so that the script itself is PID 1.

**PR comment:** "Use the exec form"

</details>

<details><summary>Problem 5</summary>

**Line 11 · important · no `HEALTHCHECK`**

To the orchestrator a process is alive until it exits, even if the worker hangs. The requirement is a `healthy` state based on the worker's work: the worker refreshes the file `/tmp/alive` and the `HEALTHCHECK` verifies that the file is fresh (`find /tmp/alive -mmin -1`).

**PR comment:** "Add a `HEALTHCHECK` based on file freshness"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** An infinite loop is the normal form of a long-lived worker, not a "hung process": it stops on a signal, as it should. The remark here concerns only how the loop is interrupted.

</details>

<details><summary>Comments that do not count</summary>

Pinning the base by digest (`alpine:3.22@sha256:...`) is worth considering, but a tag with a minor version is acceptable for a worker.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/worker-image/Dockerfile](code/fixed/worker-image/Dockerfile), [code/tests/worker-image.bats](code/tests/worker-image.bats).

```bash
cd tracks/docker/code-review/code
bats tests/worker-image.bats
```

</details>

<details><summary>Related materials</summary>

- [Dockerfile](../modules/03-dockerfile/overview.en.md)
- [Runtime configuration](../modules/10-runtime-configuration/overview.en.md)
- [Docker internals](../modules/12-internals/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Dockerfile reference: ENTRYPOINT (exec form and signals)](https://docs.docker.com/reference/dockerfile/#entrypoint)
- [Dockerfile reference: HEALTHCHECK](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [docker stop](https://docs.docker.com/reference/cli/docker/container/stop/)
- [Dockerfile reference: COPY --chmod and heredocs](https://docs.docker.com/reference/dockerfile/#copy)

</details>
