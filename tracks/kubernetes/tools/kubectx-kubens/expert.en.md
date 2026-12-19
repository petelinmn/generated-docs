---
title: "kubectx and kubens: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx and kubens: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Command reference

| Command | Action | kubectl equivalent |
|---|---|---|
| `kubectx` | list contexts | `kubectl config get-contexts -o name` |
| `kubectx NAME` | switch | `kubectl config use-context NAME` |
| `kubectx -` | the previous one | — |
| `kubectx -c` | the current one | `kubectl config current-context` |
| `kubectx -u` | unset the current one | `kubectl config unset current-context` |
| `kubectx NEW=OLD`, `NEW=.` | rename | `kubectl config rename-context` |
| `kubectx -d NAME…` | delete a context | `kubectl config delete-context` |
| `kubectx -s NAME`, `-r NAME` | a shell with one context / read-only | — |
| `kubens` | list namespaces | `kubectl get ns` |
| `kubens NAME` | select | `kubectl config set-context --current --namespace=NAME` |
| `kubens NAME -f` | select without a check | the same |
| `kubens -` | the previous one | — |
| `kubens -c` | the current one | `kubectl config view --minify` |
| `kubens -u` | back to `default` | — |
| `-V`, `-h` | version and help | — |

## Internals

Both programs read and rewrite the kubeconfig (the path from `KUBECONFIG`, otherwise `~/.kube/config`). They keep the "previous value" for `-` in their own files in the `~/.kube` directory. For `kubens` without `--force` and for the namespace list a request goes to the API server, so permission to read namespaces is needed; `kubectx` does not talk to a server.

> ⚠️ Check: the location of the state files and the behaviour with several files in `KUBECONFIG` — see the source code and documentation; not checked here.

## Gotchas

- **Shared state:** parallel terminals and tools (including CI on the same machine) see the new value.
- **`-d` leaves the user and the cluster** in the file (checked above).
- **A context name does not prove where it points:** a renamed `dev` may look at production.
- **`kubens` changes the namespace of the current context only.**
- **A copy of a kubeconfig holds the same credentials:** keep it just as carefully.

## Trade-offs and alternatives

- **Only `kubectl`:** no installation, but longer.
- **Separate files and `KUBECONFIG`:** reliable isolation, more manual work.
- **A shell prompt with the context and namespace (kube-ps1):** lowers the risk of a mistake.
- **k9s:** switching inside the UI.

> ⚠️ Check: kube-ps1 and similar prompt extensions were not run.

## Interview questions

<details><summary>1. What is a context in a kubeconfig?</summary>

A named combination of a cluster, a user and (optionally) a namespace.

→ [basics](basics.en.md#preparing-contexts)

</details>

<details><summary>2. What exactly does `kubectx` change?</summary>

The `current-context` field of the kubeconfig file, so every process using the file sees the change.

→ [advanced](advanced.en.md#isolating-a-terminal)

</details>

<details><summary>3. How does `kubens` differ from `kubectx`?</summary>

`kubens` changes the namespace of the current context, `kubectx` the context itself.

→ [basics](basics.en.md#namespaces)

</details>

<details><summary>4. How to go back to the previous context?</summary>

`kubectx -` (for namespaces `kubens -`).

→ [basics](basics.en.md#listing-and-switching)

</details>

<details><summary>5. What happens on `kubens no-such-ns`?</summary>

An error and a non-zero code; `--force` writes the name without a check.

→ [advanced](advanced.en.md#non-existent-values)

</details>

<details><summary>6. Does `kubectx -d` delete credentials?</summary>

No, only the context entry.

→ [advanced](advanced.en.md#deleting)

</details>

<details><summary>7. How to run one command against another cluster?</summary>

`kubectl --context <name> -n <ns> …` without switching.

→ [advanced](advanced.en.md#without-switching)

</details>

<details><summary>8. How to isolate two terminals?</summary>

Give each its own file through `KUBECONFIG`, or use `kubectx -s`.

→ [advanced](advanced.en.md#isolating-a-terminal)

</details>

<details><summary>9. Why not switch the context in scripts?</summary>

The result depends on external state and changes it for others; pass `--context` explicitly.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>10. Which of the two tools needs access to the API server?</summary>

`kubens` (checking and listing namespaces); `kubectx` works only with the file.

→ [expert](expert.en.md#internals)

</details>

<details><summary>11. How to reduce the risk of a command hitting production?</summary>

A separate kubeconfig, `kubectx -u` after work, a shell prompt with the context, read-only permissions.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [Kubernetes: Configure access to multiple clusters](https://kubernetes.io/docs/tasks/access-application-cluster/configure-access-multiple-clusters/)
