---
title: "Self-hosted runners: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Self-hosted runners: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The workflow was checked with actionlint 1.7.12, the values file by parsing the YAML; installing ARC needs a cluster and a GitHub App — the commands and fields come from the GitHub documentation and the `values.yaml` of the `gha-runner-scale-set` 0.15.1 chart.

## Ephemeral and JIT runners

An **ephemeral runner** takes one job, after which GitHub de-registers it:

```bash
./config.sh --url https://github.com/acme --token <REGISTRATION_TOKEN> --ephemeral
./run.sh    # takes one job, after which GitHub de-registers the runner
```

Destroying the machine or container and bringing up a new one is the job of your automation. GitHub recommends ephemeral runners for autoscaling; their logs must be shipped to external storage — the machine disappears.

A **JIT runner** (just-in-time) gets a ready configuration from the REST API, without a registration token on the machine:

```bash
# a JIT config: one runner, one job, no registration step on the machine
gh api -X POST /orgs/acme/actions/runners/generate-jitconfig \
  -f name=jit-0042 -F runner_group_id=1 -f 'labels[]=self-hosted' -f 'labels[]=linux' \
  --jq .encoded_jit_config > jit.txt
./run.sh --jitconfig "$(cat jit.txt)"
```

- `POST /repos/{owner}/{repo}/actions/runners/generate-jitconfig` (or `/orgs/{org}/…`): fields `name`, `runner_group_id`, `labels` (1–100), `work_folder`.
- A JIT runner runs one job; if it never takes a job, GitHub removes it itself.
- The automation needs API access, but not a registration token on every machine.

## Runner groups

A group limits which repositories and workflows can use the runners:

```yaml
name: Train
on: workflow_dispatch
permissions:
  contents: read
jobs:
  train:
    runs-on: [self-hosted, linux, gpu]
    timeout-minutes: 60
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - run: python train.py
  build:
    runs-on:
      group: build-runners
      labels: [linux, x64]
    steps:
      - run: make build
  arc:
    runs-on: arc-runner-set
    steps:
      - run: echo "on an ARC scale set"
```

- `runs-on.group` — only the group's runners; with `labels` the runner must match both the group and the labels.
- Groups contain only self-hosted and larger runners.
- Public repositories cannot use runners from a group by default.

## Actions Runner Controller

ARC is a Kubernetes operator from GitHub. Two Helm charts: the controller (in `arc-systems`) and a runner scale set (in `arc-runners`):

```bash
helm install arc --namespace arc-systems --create-namespace \
  oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set-controller

helm install arc-linux --namespace arc-runners --create-namespace \
  -f values.yaml \
  oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set
```

```yaml
# values.yaml
# values for oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set
githubConfigUrl: https://github.com/acme
githubConfigSecret: arc-github-app   # a pre-created Kubernetes secret with GitHub App credentials
runnerScaleSetName: arc-linux        # the runs-on value; defaults to the Helm release name
minRunners: 0                        # idle runners kept warm
maxRunners: 10
containerMode:
  type: dind                         # dind | kubernetes | kubernetes-novolume
```

```mermaid
flowchart LR
  G[GitHub: a job for arc-linux] --> L[Scale set listener]
  L --> C[ARC controller]
  C --> P1[Runner pod]
  C --> P2[Runner pod]
  P1 --> X[Removed after the job]
```

- `runs-on` holds the scale set name: the Helm release name or `runnerScaleSetName` (`runs-on: arc-linux`). ARC does not support the `self-hosted` label.
- Runner pods are ephemeral: created for a job and removed after it; their number is from `minRunners` (a warm reserve) to `maxRunners`.
- `githubConfigSecret`: for production — a GitHub App; a PAT is fine for a trial (for repository and organization runners — the `repo` and `admin:org` scopes).
- `containerMode.type`: `dind` — Docker in the pod (needed for `container:` and `docker build`); `kubernetes` — container steps as separate pods via hooks.
- The controller and the runners are in different namespaces: that makes it easier to restrict permissions.

## Cost

Self-hosted minutes are free, and the cost consists of machines and people's work. A rough estimate:

```python
# cost.py
"""Rough monthly cost: GitHub-hosted per-minute price vs a self-hosted machine."""
HOSTED_PER_MIN = 0.006      # USD, Linux 2-core (GitHub pricing page)
FREE_MIN = 3000             # assumed included minutes; check your plan
VM_PER_MONTH = 70.0         # USD, an assumed 2-vCPU cloud VM running 24/7
ADMIN_HOURS = 4             # assumed hours/month for patching and upgrades
HOUR_RATE = 50.0            # USD per engineer hour (assumption)


def hosted(minutes: int) -> float:
    return max(0, minutes - FREE_MIN) * HOSTED_PER_MIN


def self_hosted(minutes: int, machines: int = 1) -> float:
    return machines * VM_PER_MONTH + ADMIN_HOURS * HOUR_RATE


for minutes in (3_000, 20_000, 50_000, 100_000):
    print(f"{minutes:>7} min/month: hosted ${hosted(minutes):8.2f} | self-hosted ${self_hosted(minutes):8.2f}")
breakeven = FREE_MIN + self_hosted(0) / HOSTED_PER_MIN
print(f"break-even ~ {breakeven:,.0f} min/month")
```

```console
$ python cost.py
   3000 min/month: hosted $    0.00 | self-hosted $  270.00
  20000 min/month: hosted $  102.00 | self-hosted $  270.00
  50000 min/month: hosted $  282.00 | self-hosted $  270.00
 100000 min/month: hosted $  582.00 | self-hosted $  270.00
break-even ~ 48,000 min/month
```

The VM prices and administration hours are assumptions for the example; the GitHub-hosted price comes from the [pricing page](https://docs.github.com/en/billing/reference/actions-runner-pricing). Conclusion: at a small volume GitHub-hosted is cheaper; your own runners pay off at large volumes, on special hardware or when the internal network is needed. Autoscaling (ARC with `minRunners: 0`) reduces idle time.

## Best practices

- Ephemeral runners: a VM or a pod per job.
- Separate runner groups for trusted workflows (deployment) and for the rest.
- Minimal rights for the runner user; no host Docker socket.
- The runner network is separated from production; access only to the needed systems.
- Runner logs go to external storage.
- Runner auto-update is enabled or updating is automated.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- Kubernetes: [Helm](../../../kubernetes/modules/13-helm/basics.en.md), [Autoscaling](../../../kubernetes/modules/15-autoscaling/basics.en.md), [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Actions Runner Controller](https://docs.github.com/en/actions/concepts/runners/actions-runner-controller)
- [GitHub Docs: ARC quickstart](https://docs.github.com/en/actions/tutorials/use-actions-runner-controller/quickstart)
- [gha-runner-scale-set values.yaml](https://github.com/actions/actions-runner-controller/blob/master/charts/gha-runner-scale-set/values.yaml)
- [REST API: Self-hosted runners](https://docs.github.com/en/rest/actions/self-hosted-runners)
- [GitHub Docs: Actions runner pricing](https://docs.github.com/en/billing/reference/actions-runner-pricing)
