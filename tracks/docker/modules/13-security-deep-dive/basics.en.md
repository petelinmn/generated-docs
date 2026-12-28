---
title: "Docker security: basics of the deep dive"
lang: en
track: docker
kind: module
doc: basics
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Docker security: basics of the deep dive

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 08](../08-image-optimization-and-security/advanced.en.md). Output is from real runs (Docker Desktop, WSL2).

## What this module is about

[Module 12](../12-internals/basics.en.md) showed that a container is a process on a shared kernel and [module 08](../08-image-optimization-and-security/basics.en.md) showed separate protection measures. Here they are put into one picture: which threats are real for the shop service and which start settings counter them. By the end of the module the reader can:

- name the main threats to a container and the measures against each;
- start a container with a set of restrictions and check that they work;
- explain what `no-new-privileges`, seccomp and `--pids-limit` do;
- explain why `--privileged` cancels the protection.

## The model: several barriers one after another

A **threat model** is a list of what one protects against. For a container these are a break-in into the application itself, escaping the container through the kernel, a malicious image, resource exhaustion by a neighbor and leaking of secrets. No single measure covers everything so protection is **defense in depth**: if an attacker passed one barrier the next one stops them. **seccomp** is a filter of kernel system calls: by default Docker blocks dangerous ones. **`no-new-privileges`** forbids a process and its descendants to gain rights above the current ones (for example through programs with the setuid bit). **`--pids-limit`** limits the number of processes.

An analogy: a bank protects money not with one lock but with a door, guards, a safe and an alarm.

```mermaid
flowchart TD
  A[attacker in the app process] --> B1[not root: --user]
  B1 --> B2[no capabilities: --cap-drop ALL]
  B2 --> B3[read-only file system]
  B3 --> B4[no-new-privileges + seccomp]
  B4 --> B5[pids and memory limits]
  B5 --> H[host and neighbors are protected]
```

## The threat model

| Threat | Main measures |
|---|---|
| A compromised application inside the container | not root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` |
| Escaping the container through the kernel | an up-to-date kernel, seccomp, a sandbox runtime |
| A malicious or vulnerable image | trusted sources, pinning by digest, scanning |
| Resource exhaustion by a neighbor | `--memory`, `--cpus`, `--pids-limit` |
| Leaking secrets | build and run secrets, not `ENV` |

## no-new-privileges and seccomp

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

- `NoNewPrivs` is `0` until `--security-opt no-new-privileges` is enabled; after that the process and its descendants cannot gain more rights (for example through setuid programs).
- `Seccomp: 2` means a system call filter is applied to the process: Docker has a default profile that blocks dangerous calls.

## The process limit

```console
$ docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"
1
```

With `--pids-limit 20` the shell could not spawn 40 processes: `Resource temporarily unavailable` messages appeared. The limit protects the host from a "fork bomb" in a container.

## A scenario: the same "attacker" actions in three configurations

The script `inside.sh` runs inside a container (passed through stdin) and tries five actions: writing to `/etc`, changing a file owner, mounting, reading `NoNewPrivs` and starting 40 processes. The script `attack.sh` runs it in an ordinary, a "hardened" and a privileged container. `--privileged` is shown only for comparison and is never used in production.

`inside.sh`:

```bash
# Runs inside the container (fed through stdin).
check() {  # label, then the command; prints ok or blocked with the reason
  label=$1; shift
  if out=$("$@" 2>&1); then echo "  $label ok"; else echo "  $label blocked: $(echo "$out" | head -1 | sed 's/^[a-z]*: //')"; fi
}
check "write /etc/pwned:  " sh -c 'echo x > /etc/pwned'
check "chown a file:      " sh -c 'touch /tmp/f && chown 1:1 /tmp/f'
check "mount a tmpfs:     " mount -t tmpfs none /mnt
echo "  NoNewPrivs:        $(grep NoNewPrivs /proc/self/status | cut -f2)"
if sh -c 'for i in $(seq 1 40); do sleep 1 & done; wait' 2>&1 | grep -q "can't fork"; then echo "  40 processes:      blocked (can't fork)"; else echo "  40 processes:      ok"; fi
```

`attack.sh`:

```bash
#!/usr/bin/env bash
# The same "attacker" actions (inside.sh) run in three container configurations.
set -u
export MSYS_NO_PATHCONV=1
HARD="--user 10001 --read-only --tmpfs /tmp --cap-drop ALL --security-opt no-new-privileges --pids-limit 20 --memory 64m"
run() { echo "$1:"; shift; docker run --rm -i "$@" alpine:3.20 sh -s < inside.sh 2>&1; }
run "default container" --tmpfs /tmp
run "hardened container" $HARD
run "privileged container (never in production)" --privileged --tmpfs /tmp
```

```text
default container:
  write /etc/pwned:   ok
  chown a file:       ok
  mount a tmpfs:      blocked: permission denied (are you root?)
  NoNewPrivs:        0
  40 processes:      ok
hardened container:
  write /etc/pwned:   blocked: can't create /etc/pwned: Read-only file system
  chown a file:       blocked: /tmp/f: Operation not permitted
  mount a tmpfs:      blocked: permission denied (are you root?)
  NoNewPrivs:        1
  40 processes:      blocked (can't fork)
privileged container (never in production):
  write /etc/pwned:   ok
  chown a file:       ok
  mount a tmpfs:      ok
  NoNewPrivs:        0
  40 processes:      ok
```

### Walkthrough

- An ordinary container allows writing a file to `/etc`, changing an owner and starting forty processes; mounting is blocked because by default Docker has no `CAP_SYS_ADMIN` right.
- The "hardened" container blocks every action: the file system is read-only, rights are taken away (`Operation not permitted`), `NoNewPrivs` is 1 and 40 processes run into `--pids-limit 20` (`can't fork`).
- The privileged container allows everything including mounting: `--privileged` removes the restrictions and the host can be controlled from such a container.
- The measures are independent: each closes its own path so they are applied together.

## When to use what

| Threat | Measure | Does not suit, better |
|---|---|---|
| a break-in into the application | not root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` | `--privileged` "to make it work" |
| escape through the kernel | a fresh kernel, default seccomp, a sandbox | disabling seccomp because of a minor error: allow one call |
| a malicious image | trusted sources, a digest, scanning | `latest` from an unknown registry |
| resource exhaustion | `--memory`, `--cpus`, `--pids-limit` | no limits |
| leaking secrets | build and run secrets | `ENV` and build arguments |

Comparison with analogues: in Kubernetes the same barriers are `securityContext`, Pod Security Standards and NetworkPolicy ([Kubernetes track](../../../kubernetes/overview.en.md)); general principles are in the [infrastructure security](../../../infrastructure-security/overview.en.md) and [application security](../../../application-security/overview.en.md) tracks.

## Try it yourself

1. Start an ordinary container with `--cap-add SYS_ADMIN` and run `mount -t tmpfs none /mnt`. What happens?
2. Raise `--pids-limit` to 100 and repeat starting forty processes. What changes?
3. Why are there several measures if `--read-only` already forbids writing?

<details>
<summary>Answers</summary>

1. Mounting succeeds (checked by running: `mounted`): the added right `SYS_ADMIN` opens what Docker closes by default; such rights are added only deliberately.
2. All forty processes start (checked: `all-forked`): the limit is more than needed.
3. `--read-only` does not prevent changing an owner, starting processes and using the network; each measure closes its own class of actions.

</details>

## Common beginner mistakes

- ❌ Thinking a single flag is enough → ✅ several barriers together.
- ❌ Switching default security profiles off because of a minor problem → ✅ find the specific call and allow only it.
- ❌ Not setting limits → ✅ memory, CPU, processes.

## Summary

- Threats to a container: a break-in into the application, escape through the kernel, a malicious image, resource exhaustion, leaking of secrets.
- Protection is layered: not root, `--cap-drop ALL`, `--read-only`, `no-new-privileges`, limits.
- seccomp blocks dangerous system calls by default; there is no need to switch it off entirely.
- `--pids-limit` protects the host from a fork bomb.
- `--privileged` and unneeded `--cap-add` cancel the protection.

**Next:** what to do when a container still does not work — in [module 14](../14-troubleshooting/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Image optimization and security](../08-image-optimization-and-security/basics.en.md)

## Sources

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [no_new_privs — Linux kernel documentation](https://docs.kernel.org/userspace-api/no_new_privs.html)
