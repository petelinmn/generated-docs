---
title: "Development loop: expert theory"
lang: en
track: kubernetes
kind: recipe
doc: expert
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Development loop: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Ways of delivering changes

| Way | Speed | What is needed | Verified |
|---|---|---|---|
| build → `kind load` → a new tag | medium | kind | yes |
| the same tag + `rollout restart` | medium | `IfNotPresent` | yes |
| a local registry and push | medium | cluster configuration | no |
| `kubectl cp` / sync | high | code reload in the application, `tar` | copying — yes |
| Skaffold `dev` | high | `skaffold.yaml` | no |
| Tilt `up` | high | `Tiltfile` | no |
| an ephemeral container for debugging | — | `kubectl debug` | no |

> ⚠️ Check: rows with the status "no" — see the tools' documentation.

## Internals

`kind load` exports the image from Docker and imports it into containerd inside the node container. With `IfNotPresent` the kubelet uses an already present image with that name. A Deployment creates new pods only when the **template** changes — the image name and tag, not the image content.

## Gotchas

- **An image name without a registry** looks like `docker.io/learn/dev-web` in the cluster: the `Always` policy would try to pull it from Docker Hub.
- **The default `imagePullPolicy`** depends on the tag at the moment the object is created.
- **A multi-node kind cluster:** the image is loaded onto all nodes, which takes time.
- **port-forward does not balance** — it goes to one pod.
- **Changes through `exec`/`cp` are not reproducible.**

> ⚠️ Check: behaviour on a multi-node cluster was not checked here.

## Trade-offs and alternatives

- **Developing without Kubernetes** (Compose, a local process) is faster but does not show cluster specifics.
- **Remote development against the cluster** (Telepresence, mirrord): a local process with traffic from the cluster.
- **A CI check** on kind before merging.

> ⚠️ Check: Telepresence and mirrord — see the documentation; not run.

## Interview questions

<details><summary>1. How to get a local image into kind?</summary>

`kind load docker-image <image> --name <cluster>`.

→ [basics](basics.en.md#the-first-run)

</details>

<details><summary>2. You rebuilt the image with the same tag — why did nothing change?</summary>

The Deployment template did not change, so no new pods are created.

→ [basics](basics.en.md#the-same-tag-does-not-update-pods)

</details>

<details><summary>3. How to update reliably in the dev loop?</summary>

A unique tag per build and `kubectl set image`.

→ [basics](basics.en.md#a-loop-script)

</details>

<details><summary>4. Why `imagePullPolicy: IfNotPresent`?</summary>

To use the loaded image instead of looking for it in a registry.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>5. Why is the `latest` tag risky locally?</summary>

The default policy is `Always`: the cluster goes to a registry.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>6. Is `kubectl cp` enough to update code?</summary>

No: the process must reread the code, and the changes vanish with the pod.

→ [advanced](advanced.en.md#copying-files-without-a-rebuild)

</details>

<details><summary>7. What does `port-forward` do?</summary>

It tunnels a local port to one pod.

→ [advanced](advanced.en.md#access-from-the-developers-machine)

</details>

<details><summary>8. What do Skaffold and Tilt automate?</summary>

File watching, building, delivery and manifest updates.

→ [advanced](advanced.en.md#skaffold-and-tilt)

</details>

<details><summary>9. When is Kubernetes overkill for development?</summary>

When cluster behaviour is not needed: Compose or a local run is simpler.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>10. What does a source hash in the tag give?</summary>

Identical code gives the same tag and no needless update.

→ [basics](basics.en.md#a-loop-script)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [20 · GitOps](../../modules/20-gitops/overview.en.md)
- [Zero-downtime deployment](../zero-downtime-deploy/overview.en.md)

## Sources

- [kind: Quick start](https://kind.sigs.k8s.io/docs/user/quick-start/)
- [Kubernetes: Images](https://kubernetes.io/docs/concepts/containers/images/)
