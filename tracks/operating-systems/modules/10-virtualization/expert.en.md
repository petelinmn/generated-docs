---
title: "Virtualization and containers: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtualization and containers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**A container is an ordinary process.** The runtime creates namespaces, puts the process into a cgroup, switches the root file system and drops privileges.

**Further barriers:** capabilities split root's powers, seccomp filters system calls, LSMs (AppArmor, SELinux) restrict access.

**Lightweight VMs** (Firecracker, Kata Containers) combine a separate kernel with fast startup.

## Reference

| Namespace | Isolates |
|---|---|
| mount | mount points |
| pid | process numbers |
| network | interfaces, ports, routes |
| uts | host name |
| ipc | inter-process objects |
| user | users and privileges |
| cgroup | view of the cgroup hierarchy |
| time | some clocks |

| | Virtual machine | Container |
|---|---|---|
| kernel | own | shared |
| start | seconds or more | fraction of a second |
| overhead | higher | small |
| isolation | stronger | weaker |
| different OS | yes | same kernel only |

```python
import os, platform

print(os.cpu_count() >= 1, platform.system() in ("Windows", "Linux", "Darwin"))
```

```text
True True
```

## Gotchas

### Deletion does not remove from a layer

```python
lower = {"secret.key": "abc123"}
upper = {}
upper["secret.key"] = None                 # a "whiteout" marks deletion

visible = {k: v for k, v in {**lower, **upper}.items() if v is not None}
print(visible, lower)
```

```text
{} {'secret.key': 'abc123'}
```

A secret added in one image layer and deleted in the next is still in the image.

### A quota looks like latency

A multithreaded process can burn its quota early in the period and stall for the rest although average usage is low.

### The application sees host resources

Some programs count the host's cores and memory rather than the limit and create too many threads.

### PID 1

A container's first process gets special signal treatment and must reap zombies.

## Trade-offs and alternatives

- **Isolation or density:** VMs are safer, more containers fit.
- **Resource oversubscription:** saves money, risks latency.
- ```python
host_gb = 64
vms = [16, 16, 16, 16, 16]
print(sum(vms), sum(vms) / host_gb)
```

```text
80 1.25
```

## Interview questions

**1. Container vs VM?**

<details><summary>Answer</summary>

Shared kernel and OS-level isolation.

</details>

**2. What is a hypervisor?**

<details><summary>Answer</summary>

The layer that runs virtual machines.

</details>

**3. Hypervisor types?**

<details><summary>Answer</summary>

Type 1 on hardware, type 2 an application in an OS.

</details>

**4. What is a VM exit?**

<details><summary>Answer</summary>

Transfer of control from guest to hypervisor.

</details>

**5. Why EPT/NPT?**

<details><summary>Answer</summary>

Hardware second-level translation instead of shadow tables.

</details>

**6. What do namespaces and cgroups do?**

<details><summary>Answer</summary>

The former limit visibility, the latter consumption.

</details>

**7. What is seccomp?**

<details><summary>Answer</summary>

A filter of allowed system calls.

</details>

**8. Why is an image large after deleting files?**

<details><summary>Answer</summary>

They remain in lower layers.

</details>

**9. Can a Windows container run on a Linux kernel?**

<details><summary>Answer</summary>

No: a container uses the host kernel.

</details>

**10. What is live migration?**

<details><summary>Answer</summary>

Moving a running VM between hosts with a minimal pause.

</details>

## Cheat sheet

| Question | Mechanism |
|---|---|
| what it sees | namespaces |
| how much it takes | cgroups |
| what it may do | capabilities, seccomp, LSM |
| where files come from | overlayfs |

## Related materials

- [Scheduling and quotas](../03-cpu-scheduling/overview.en.md)
- [Cloud services](../../../cloud/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [Linux man-pages: seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [Docker: Engine security](https://docs.docker.com/engine/security/)
- [Firecracker](https://firecracker-microvm.github.io/)
