---
title: "Self-hosted runners: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-04
---

# Self-hosted runners: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Parameter | Value |
|---|---|
| Network | outbound HTTPS 443 to `github.com`, `api.github.com`, `*.actions.githubusercontent.com` and others; at least 70 kbit/s |
| Registration token | valid for 1 hour; API `POST …/actions/runners/registration-token` |
| `--labels a,b` | additional labels; labels are case-insensitive |
| `--no-default-labels` | do not add the `self-hosted` label |
| `--ephemeral` | one job, then de-registration |
| `--disableupdate` | no auto-update; you must update within 63 days of a version's release |
| `run.sh --jitconfig` | start with a JIT configuration |
| `svc.sh install/start/status/stop/uninstall` | a service on Linux and macOS |
| Queue | a job waits for a matching runner; fails after 24 hours |
| An assigned job | if the runner does not pick it up within 60 seconds — back to the queue |
| Auto-removal | a regular runner — no connection for more than 14 days; an ephemeral one — more than 1 day; JIT — if it never ran a job |

`gha-runner-scale-set` fields (0.15.1):

| Field | Meaning |
|---|---|
| `githubConfigUrl` | the repository, organization or enterprise URL |
| `githubConfigSecret` | `github_token`, GitHub App data or the name of an existing Secret |
| `runnerScaleSetName` | the name for `runs-on`; defaults to the Helm release name |
| `scaleSetLabels` | additional scale set labels |
| `minRunners` / `maxRunners` | idle runners / the scaling limit |
| `containerMode.type` | `dind`, `kubernetes`, `kubernetes-novolume` |
| `template.spec` | the pod template; by default the image `ghcr.io/actions/actions-runner:latest`, the command `/home/runner/run.sh` |

## Internals

- **The runner** holds a long HTTPS poll to the Actions service; when it gets a job, it downloads the actions, runs the steps and sends the logs. GitHub opens no connections to the runner.
- **Auto-update**: the runner updates when it gets a job, or within a week of a version's release if there are no jobs.
- **ARC**: the controller creates a listener for the scale set — a pod that holds a long poll to GitHub and reports how many jobs are waiting. The controller changes the desired number of runners (`EphemeralRunnerSet`); each runner is a pod with a JIT configuration that is removed after the job.
- **The `kubernetes` mode**: steps with `container:` and services run as separate pods via runner container hooks; Docker in the runner pod is not needed.

## Gotchas

### actionlint and custom labels

actionlint knows GitHub-hosted and standard labels (`self-hosted`, `linux`, `x64`, `arm64`, …). It treats your own labels and scale set names as typos:

```console
$ actionlint
.github\workflows\gpu.yml:7:35: label "gpu" is unknown. available labels are "windows-latest", … "self-hosted", "x64", "arm", "arm64", "linux", "macos", "windows". if it is a custom label for self-hosted runner, set list of labels in actionlint.yaml config file [runner-label]
.github\workflows\gpu.yml:21:14: label "arc-runner-set" is unknown. …
```

```yaml
# .github/actionlint.yaml
self-hosted-runner:
  labels:
    - gpu
    - arc-runner-set
```

With this file actionlint exits with code 0.

### Disabled auto-update

A runner image with `--disableupdate` is convenient for immutable images, but you have to update it yourself: 63 days after a new version is released GitHub stops giving jobs to the old runner, and the queue stalls.

### An ephemeral runner on a persistent machine

`--ephemeral` de-registers the runner but does not clean the machine. If a script simply registers the runner again on the same VM, the state is preserved as with a persistent one. Ephemerality means a new VM or pod.

### The host Docker socket

`/var/run/docker.sock` mounted into a runner gives any job root on the host: `docker run -v /:/host`. Use `dind` in the pod, rootless builds or the `kubernetes` mode.

### A broad label

`runs-on: self-hosted` matches any runner of the organization — a build job may land on a deployment machine with access to production. Separate them with groups and precise labels.

### minRunners: 0 and a cold start

With `minRunners: 0` a runner pod is created per job: the delay is pod scheduling and pulling the runner image. For frequent short jobs keep a small warm reserve.

## Trade-offs and alternatives

- **GitHub-hosted** — zero maintenance, a clean VM per job; hardware and network are limited.
- **Larger runners** — more cores, GPU, static IPs, Azure private networking; paid, no maintenance of your own.
- **ARC** — autoscaling in your own Kubernetes; you need a cluster and its security.
- **Your own scripts with JIT** — ephemeral cloud VMs through the API; flexible, but you write and maintain it.
- **Third-party runner providers** — cheaper minutes, but code and secrets pass through a third party.

## Interview questions

<details><summary>1. When are self-hosted runners needed?</summary>

Special hardware (GPU, ARM, large machines), access to the internal network, data residency requirements, a large volume of minutes where your own machines are cheaper.

→ [basics](basics.en.md#why-your-own-runners)

</details>

<details><summary>2. How does a job choose a self-hosted runner?</summary>

By `runs-on`: the runner must have **all** listed labels (case-insensitive); a group can be specified. If no matching idle runner exists, the job waits in the queue.

→ [basics](basics.en.md#labels-and-runs-on)

</details>

<details><summary>3. Why is a self-hosted runner dangerous for a public repository?</summary>

PR code from a fork runs on your machine: it can leave a malicious tool, steal data from neighboring jobs, attack the internal network. GitHub recommends self-hosted runners only for private repositories.

→ [basics](basics.en.md#a-persistent-runner-and-state)

</details>

<details><summary>4. What does the `--ephemeral` flag do?</summary>

The runner takes one job, after which GitHub de-registers it. The machine or container is then destroyed — the next job starts from a clean state.

→ [advanced](advanced.en.md#ephemeral-and-jit-runners)

</details>

<details><summary>5. How does a JIT runner differ from an ephemeral one?</summary>

A JIT configuration is created in advance through the REST API (`generate-jitconfig`), the machine needs no registration step with a token; the runner runs one job. If it never takes a job, it is removed automatically.

→ [advanced](advanced.en.md#ephemeral-and-jit-runners)

</details>

<details><summary>6. What is Actions Runner Controller?</summary>

A Kubernetes operator from GitHub: the controller and a runner scale set are installed with Helm charts; runner pods are created for jobs and removed after them, scaling from `minRunners` to `maxRunners`.

→ [advanced](advanced.en.md#actions-runner-controller)

</details>

<details><summary>7. What goes into `runs-on` for ARC?</summary>

The scale set name: the Helm release name or `runnerScaleSetName`. The `self-hosted` label is not supported for ARC.

→ [advanced](advanced.en.md#actions-runner-controller)

</details>

<details><summary>8. What container modes does ARC have?</summary>

`dind` (Docker-in-Docker in the pod), `kubernetes` and `kubernetes-novolume` (container steps as separate pods via hooks); without `containerMode` the pod template is set manually.

→ [expert](expert.en.md#reference)

</details>

<details><summary>9. When are runners removed automatically?</summary>

A regular one — if it has not connected for more than 14 days; an ephemeral one — more than 1 day; a JIT one — if it never ran a job.

→ [expert](expert.en.md#reference)

</details>

<details><summary>10. What happens if you disable runner auto-update?</summary>

With `--disableupdate` you update it yourself: no later than 63 days after a new version is released, otherwise GitHub stops assigning jobs to the runner.

→ [expert](expert.en.md#disabled-auto-update)

</details>

<details><summary>11. Why does actionlint complain about `runs-on: [self-hosted, gpu]`?</summary>

It knows only GitHub-hosted and standard labels; custom labels are listed in `.github/actionlint.yaml` (`self-hosted-runner.labels`).

→ [expert](expert.en.md#actionlint-and-custom-labels)

</details>

<details><summary>12. Are your own runners cheaper?</summary>

Self-hosted minutes are free, but you pay for machines and administration. At a small volume GitHub-hosted is cheaper; the gain is at tens of thousands of minutes or with special hardware.

→ [advanced](advanced.en.md#cost)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [14 · Pipeline security](../14-pipeline-security/expert.en.md)
- [Kubernetes: security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Removing self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/remove-runners)
- [GitHub Docs: Configuring the runner application as a service](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/configure-the-application)
- [GitHub Docs: Actions Runner Controller](https://docs.github.com/en/actions/concepts/runners/actions-runner-controller)
- [gha-runner-scale-set values.yaml](https://github.com/actions/actions-runner-controller/blob/master/charts/gha-runner-scale-set/values.yaml)
- [actionlint: configuration](https://github.com/rhysd/actionlint/blob/main/docs/config.md)
