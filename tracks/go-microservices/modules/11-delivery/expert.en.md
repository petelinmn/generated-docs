---
title: "11 · Delivery: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Delivery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A release and turning on are different things

A release puts code into production, a **flag** turns a feature on. An error in the new price is cured by turning the flag off in seconds, without rolling the version back.

| | A canary | A flag |
|---|---|---|
| divides | requests between versions | customers within a version |
| catches | leaks, panics, slowness | an error in the feature itself |
| rollback | return the share | turn off |

The distribution from the [overview](overview.en.md) is a hash of "flag name + customer". The name is needed so that not the same people get into all experiments. A flag lives for weeks: then both it and the old branch of code are removed.

## A decision by numbers

A canary without a comparison is just a slow release. The new version is compared with the **old one at the same time** and not with yesterday: the share of errors, p99, memory, orders a minute.

A small share sees little: with 1000 requests an hour and 5% a canary gets 50. If every hundredth breaks, the probability of seeing no error in an hour is 0.99⁵⁰ ≈ 61%. So either the share is bigger or one waits longer. Argo Rollouts and Flagger automate it.

## Memory

The container limit is 128 MiB. The garbage collector does not know about it, and with 70 MiB alive it lets the heap grow to 140 (`GOGC=100`): the pod is killed. `GOMEMLIMIT=115MiB` makes it collect more often.

- The limit is soft: if there are more live data, Go exceeds it, but first spends up to half of the processor on collecting.
- Stacks and the heap are included, memory of cgo and `mmap` is not.
- Go does **not** take it from the container automatically: you set it yourself.

## Processors

Since Go 1.25 `GOMAXPROCS` takes the container limit into account. Before that, on a machine with 64 cores a program with a limit of 2 started 64 threads and stood idle by the quota; the `automaxprocs` library helped.

The manifest above has no processor limit, only a request: without a limit the pod takes what is free and does not stand idle. But then `GOMAXPROCS` equals the number of cores of the machine. If there is a limit, a number below one is rounded up to two: with 250m the threads quickly use up the quota.

## Tracing the origin

- `go version -m orders` shows the modules and the commit built into the file.
- `-trimpath` and one version of Go give the same file from the same code.
- An SBOM (syft), a signature (cosign), an image check (trivy), `govulncheck` are in CI.
- In the manifest there is `image@sha256:…`: a tag can be moved, a digest cannot.

## Gotchas

- **Without handling `SIGTERM`** a Go program ends at once with code 143 (128 + 15), breaking off the requests it began. Code 137 (128 + 9) means that the pod was killed by force: the term or the memory ran out.
- **Long gRPC connections** are tied to old pods: new copies stand empty. `MaxConnectionAge`.
- **Time zones** are missing in `scratch`: `import _ "time/tzdata"`.
- **`kubectl rollout undo`** returns the code but not the database.
- **Debugging without a shell:** `kubectl debug` attaches a temporary container.

## Interview questions

<details>
<summary>How does liveness differ from readiness?</summary>


The first restarts, the second takes out of balancing.


</details>

<details>
<summary>Why must the database not be in liveness?</summary>


Its failure restarts all copies.


</details>

<details>
<summary>Why `preStop`?</summary>


To give load balancers time to learn that the pod is leaving.


</details>

<details>
<summary>How to rename a column without downtime?</summary>


Add, write to both, move, read the new one, remove the old one.


</details>

<details>
<summary>Why `GOMEMLIMIT`?</summary>


So that the collector knows about the limit before the kernel kills the process.


</details>

<details>
<summary>What does `CGO_ENABLED=0` give?</summary>


A file without system libraries: an empty image fits.


</details>

<details>
<summary>Why not `latest`?</summary>


It is unknown what is running, and there is nowhere to roll back.


</details>

<details>
<summary>How does a flag differ from a canary?</summary>


A flag turns a feature on for a customer, a canary divides requests between versions.


</details>

<details>
<summary>How to understand that a canary is bad?</summary>


Compare with the old version at the same time.


</details>

<details>
<summary>The update passed, and new pods have no load. Why?</summary>


Long connections stayed with the old ones.


</details>

## Code review checklist

- The image is without root and a shell, the version is pinned.
- `SIGTERM` is handled, the stop numbers add up.
- Liveness does not depend on neighbours.
- The migration is compatible with the old version.
- `GOMEMLIMIT` agrees with the limit.
- There is a way to roll back, and it was checked.

## Related materials

- [The service skeleton](../01-service-skeleton/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Go: GC guide](https://go.dev/doc/gc-guide)
- [Go blog: Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
- [Argo Rollouts](https://argo-rollouts.readthedocs.io/en/stable/)
