---
title: "Container security: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Container security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [host hardening](../02-host-hardening/basics.en.md), [Docker](../../../docker/overview.en.md) · **Time:** ~2 h

Kernel mechanisms were run on Ubuntu 24.04 (WSL2); the Dockerfile check on Python 3.14. The output was copied from the run.

## What isolates a container

A container is an ordinary Linux process. Isolation is created by the kernel:

| Mechanism | What it limits |
|---|---|
| namespaces | what the process "sees": PID, network, mounts, users |
| cgroups | how many resources (CPU, memory) |
| capabilities | which privileged operations are available |
| seccomp | which system calls are allowed |
| `no_new_privs` | a ban on gaining rights through setuid and file capabilities |

Let us try the mechanisms directly, without Docker:

```bash
unshare -U -r id -u
unshare -U -r grep CapEff /proc/self/status
unshare -U -r capsh --drop=all -- -c 'grep CapEff /proc/self/status'
setpriv --no-new-privs grep NoNewPrivs /proc/self/status
unshare -U -r -p -f --mount-proc sh -c 'echo pid=$$'
unshare -U -r -n sh -c 'cat /proc/net/dev | tail -n +3 | cut -d: -f1 | tr -d " "'
```

```text
0
CapEff:	000001ffffffffff
CapEff:	0000000000000000
NoNewPrivs:	1
pid=1
lo
```

- `unshare -U -r id -u` → `0`: in a user namespace the process is "root", but only inside it;
- `CapEff` with a full set, then `capsh --drop=all` → `0000000000000000`: capabilities dropped;
- `NoNewPrivs: 1` — the flag is on;
- in a new PID namespace the process sees itself as `pid=1`;
- in a new network namespace there is only the `lo` interface.

## Capabilities

Root is split into separate capabilities. Docker by default keeps a trimmed set; the mask decodes as:

```bash
capsh --decode=00000000a80425fb
```

```text
0x00000000a80425fb=cap_chown,cap_dac_override,cap_fowner,cap_fsetid,cap_kill,cap_setgid,cap_setuid,cap_setpcap,cap_net_bind_service,cap_net_raw,cap_sys_chroot,cap_mknod,cap_audit_write,cap_setfcap
```

Extra capabilities are removed (`--cap-drop=ALL`) and only the needed ones added, for example `NET_BIND_SERVICE`.

## Image and Dockerfile

A good image: a minimal base (slim, distroless), the version pinned by digest, a non-root user, no secrets. A simple Dockerfile check:

```dockerfile
FROM ubuntu:latest
ADD https://example.com/tool.sh /tool.sh
RUN curl -s https://example.com/install | sh
ENV API_TOKEN=abc123
COPY . /app
CMD ["/app/run"]
```

```dockerfile
FROM python:3.13-slim@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef
RUN useradd --system --uid 10001 app
COPY --chown=app app/ /app/
USER 10001
CMD ["python", "/app/main.py"]
```

```python
def lint(text):
    out = []
    lines = [l.strip() for l in text.splitlines() if l.strip() and not l.startswith("#")]
    for l in lines:
        ins, _, arg = l.partition(" ")
        ins = ins.upper()
        if ins == "FROM":
            img = arg.split()[0]
            if img.endswith(":latest") or (":" not in img and "@" not in img):
                out.append(f"unpinned base image: {img}")
            elif "@sha256:" not in img:
                out.append(f"tag without digest: {img}")
        if ins == "ADD" and re.match(r"https?://", arg):
            out.append("ADD from URL (use COPY or verify checksum)")
        if ins == "RUN" and re.search(r"curl[^|]*\|\s*(sh|bash)", arg):
            out.append("pipe to shell")
        if ins == "ENV" and re.search(r"(?i)(token|password|secret|key)\s*=", arg):
            out.append("secret in ENV")
    users = [l for l in lines if l.upper().startswith("USER ")]
    if not users or users[-1].split()[1] in ("root", "0"):
        out.append("runs as root (no non-root USER)")
    return out
```

```text
bad -> ['unpinned base image: ubuntu:latest', 'ADD from URL (use COPY or verify checksum)', 'pipe to shell', 'secret in ENV', 'runs as root (no non-root USER)']
good -> no findings
```

The bad Dockerfile gives five findings; the good one none.

> ⚠️ Verify: `docker run`, images, `docker scan`/Trivy, seccomp and AppArmor profiles were not run: the test environment has no Docker daemon. Only kernel mechanisms (namespaces, capabilities, `no_new_privs`) were verified through `unshare`/`capsh`/`setpriv` in WSL2. Check the mask `a80425fb` as Docker's default capability set and the `docker run` flags against the Docker documentation.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
