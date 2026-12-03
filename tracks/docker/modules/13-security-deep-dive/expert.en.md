---
title: "Docker security: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Docker security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Mechanism | Flag / setting | What to check |
|---|---|---|
| User | `USER`, `--user` | `id` inside |
| Capabilities | `--cap-drop`, `--cap-add` | `CapEff` |
| Seccomp | `--security-opt seccomp=…` | `Seccomp:` in `/proc/self/status` |
| AppArmor/SELinux | `--security-opt apparmor=…`, `label=…` | host-dependent |
| No new privileges | `--security-opt no-new-privileges` | `NoNewPrivs:` |
| Process limit | `--pids-limit` | `Resource temporarily unavailable` messages |
| Resources | `--memory`, `--cpus` | cgroup |
| Read-only FS | `--read-only`, `--tmpfs` | writing gives `Read-only file system` |
| User namespace | `userns-remap` (daemon) | the UID on the host |
| Rootless | a separate daemon mode | a daemon without root |
| Sysctl | `--sysctl` | parameters in the namespace |

## Internals

- **Seccomp-bpf:** the kernel filters system calls with a BPF program; Docker's default profile is an allow list of calls.
- **NoNewPrivs:** a bit in the process state; inherited by descendants and irreversible; blocks privilege escalation on `execve` of setuid files.
- **Capabilities:** bits in several sets (`CapEff`, `CapPrm`, `CapBnd` and others); `--cap-drop ALL` clears them.
- **Sysctl in the net namespace:** `ip_unprivileged_port_start` is a network namespace parameter, so Docker sets it for the container.
- **Rootless and userns:** map the container UID to an unprivileged host UID, reducing damage on escape.

## Gotchas

### 1. Default profiles are not a panacea

They do not block every dangerous capability; layered protection is needed.

### 2. Docker Desktop differs

Seccomp/AppArmor check results on Docker Desktop (WSL2) may differ from a Linux host; check on the target platform.

### 3. A port < 1024 without capabilities

It works thanks to the container sysctl, but may differ with `--network host` or in other runtimes.

### 4. `--cap-add` without `--cap-drop`

Adding to the default set widens rights; first `--cap-drop ALL`.

### 5. `--privileged`

Enables all capabilities and device access and removes the seccomp/AppArmor profiles.

## Trade-offs and alternatives

- **Rootless or ordinary Docker:** host security against feature completeness.
- **runc or gVisor/Kata:** speed and compatibility against stronger isolation.
- **Strict profiles or simplicity:** protection against effort.

## Interview questions

<details><summary>1. What is defense in depth?</summary>

Several independent barriers (not root, capabilities, seccomp, limits, read-only and so on): bypassing one does not open everything.

→ [Basics](basics.en.md#the-threat-model)

</details>

<details><summary>2. What does `no-new-privileges` do?</summary>

Sets the kernel flag `NoNewPrivs=1` on the process: descendants cannot gain more rights, for example through setuid.

→ [Basics](basics.en.md#no-new-privileges-and-seccomp)

</details>

<details><summary>3. What does `Seccomp: 2` in `/proc/self/status` mean?</summary>

A seccomp filter (filter mode) is applied to the process.

→ [Basics](basics.en.md#no-new-privileges-and-seccomp)

</details>

<details><summary>4. Why `--pids-limit`?</summary>

Limits the number of processes in a container and protects the host from a "fork bomb".

→ [Basics](basics.en.md#the-process-limit)

</details>

<details><summary>5. Why can a non-root process listen on port 80 without capabilities?</summary>

Docker sets `net.ipv4.ip_unprivileged_port_start=0` in the container.

→ [Advanced](advanced.en.md#not-root-and-privileged-ports)

</details>

<details><summary>6. Why is `docker.sock` inside a container dangerous?</summary>

It is access to the daemon API: a privileged container with the host root can be started — equivalent to root on the host.

→ [Advanced](advanced.en.md#the-docker-socket-and-privileged-mode)

</details>

<details><summary>7. How to run Docker in CI more safely?</summary>

An isolated daemon (DinD, rootless, a remote builder) instead of forwarding the host `docker.sock`.

→ [Advanced](advanced.en.md#the-docker-socket-and-privileged-mode)

</details>

<details><summary>8. Is switching seccomp off enough for `unshare` to work?</summary>

No: `CAP_SYS_ADMIN` is also needed; the barriers are independent.

→ [Advanced](advanced.en.md#what-does-not-switch-seccomp-off-in-this-environment)

</details>

<details><summary>9. When is a container not enough for isolation?</summary>

When running untrusted code: you need a sandbox runtime (gVisor, Kata) or a virtual machine.

→ [Basics](basics.en.md#the-threat-model)

</details>

<details><summary>10. How to protect against malicious images?</summary>

Trusted sources, pinning by digest, scanning, signatures and attestations.

→ [Advanced](advanced.en.md#secrets-and-the-supply-chain)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Security](../../../kubernetes/modules/17-security/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [seccomp(2) — Linux man page](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [capabilities(7) — Linux man page](https://man7.org/linux/man-pages/man7/capabilities.7.html)
