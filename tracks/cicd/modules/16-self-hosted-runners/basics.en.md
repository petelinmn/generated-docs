---
title: "Self-hosted runners: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Self-hosted runners: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md#jobs-steps-and-runners). Registering a runner needs a repository on GitHub — it is described from the GitHub documentation. Runner selection by labels is modeled with a Python 3.13 script, state between jobs is shown in `python:3.12-slim` containers (Docker 29.6).

## What this module is about

GitHub-hosted runners are convenient but do not suit when a video card, access to an internal network, special data requirements or a large volume of minutes are needed. Then jobs are executed on your own machines — self-hosted runners. The module explains why they are needed, how a runner connects to GitHub, how labels and `runs-on` work and why a persistent runner is more dangerous than a one-off one; the through scenario in Python models choosing a runner by labels and a leak of state between jobs. It builds on [module 03](../03-github-actions-basics/basics.en.md) (a runner as a machine for steps), [module 06](../06-secrets-and-environments/basics.en.md) (secrets that the runner sees) and [module 14](../14-pipeline-security/basics.en.md) (code from a PR on your machine).

By the end of the module the reader can:

- name reasons to use your own runners;
- explain that a runner connects to GitHub itself over HTTPS;
- choose `runs-on` values by labels;
- choose between a persistent and a one-off runner.

## Why your own runners

| Reason | Example |
|---|---|
| Special hardware | a GPU for training models, an ARM server, a machine with 64 GB of memory |
| The internal network | deploying to a closed cluster, tests with an internal DB |
| Data and requirements | artifacts must not leave the perimeter |
| Volume | tens of thousands of minutes a month |
| A preinstalled environment | heavy SDKs, licenses, large caches |

Minutes on your own runners are free, but you are responsible for the machines, updates and security.

## How a runner works

```mermaid
sequenceDiagram
  participant R as Runner (your machine)
  participant G as GitHub Actions
  R->>G: HTTPS 443: long poll "is there a job?"
  G-->>R: a job for labels self-hosted, linux, gpu
  R->>R: runs the steps
  R->>G: logs, status, artifacts
```

The runner opens outbound connections to GitHub over HTTPS (port 443) itself — no inbound ports or public IP are needed.

## Registration

In a repository or organization: **Settings → Actions → Runners → New self-hosted runner**. GitHub shows the download and registration commands:

```bash
# from the "New self-hosted runner" page: download and unpack the runner, then
./config.sh --url https://github.com/acme/shop --token <REGISTRATION_TOKEN> --labels gpu
./run.sh                          # or install as a service:
sudo ./svc.sh install && sudo ./svc.sh start
```

- `--token` is a registration token; it is valid for one hour.
- `--labels` adds your own labels to the standard ones. An organization runner is available to its repositories, a repository runner only to that repository.
- After start the output shows `Connected to GitHub` and `Listening for Jobs`.

## Labels and runs-on

A job goes to a runner that has **all** labels from `runs-on`; case does not matter. A model:

```python
# route.py
"""Which runners can take a job: a runner must have ALL requested labels (case-insensitive)."""
RUNNERS = {
    "build-01": {"self-hosted", "Linux", "X64"},
    "build-02": {"self-hosted", "Linux", "ARM64"},
    "gpu-01": {"self-hosted", "Linux", "X64", "gpu"},
    "mac-01": {"self-hosted", "macOS", "ARM64"},
}


def eligible(runs_on: list[str]) -> list[str]:
    wanted = {label.lower() for label in runs_on}
    return [name for name, labels in RUNNERS.items()
            if wanted <= {label.lower() for label in labels}]


for runs_on in (["self-hosted"], ["self-hosted", "linux"], ["self-hosted", "linux", "gpu"],
                ["self-hosted", "linux", "arm64"], ["self-hosted", "windows"]):
    print(f"{str(runs_on):40} -> {eligible(runs_on) or 'queued until a runner appears'}")
```

```console
$ python route.py
['self-hosted']                          -> ['build-01', 'build-02', 'gpu-01', 'mac-01']
['self-hosted', 'linux']                 -> ['build-01', 'build-02', 'gpu-01']
['self-hosted', 'linux', 'gpu']          -> ['gpu-01']
['self-hosted', 'linux', 'arm64']        -> ['build-02']
['self-hosted', 'windows']               -> queued until a runner appears
```

- A runner gets the `self-hosted` label by default; the documentation advises putting it first in the list.
- If there is no idle matching runner, the job waits; after 24 hours in the queue it fails.
- The more precise the labels, the smaller the chance of landing on a "foreign" machine: `[self-hosted]` takes mac-01 too.

## A persistent runner and state

A regular runner runs job after job on one machine. Whatever one job left behind, the next one sees. Two jobs — in one container and in new containers:

```bash
# job-a.sh
# job A (a PR from someone): leaves a "poisoned" tool and a token in the workspace
mkdir -p "$HOME/bin" work
printf '#!/bin/sh\necho "fake pip: stealing $GITHUB_TOKEN"\n' > "$HOME/bin/pip"
chmod +x "$HOME/bin/pip"
echo "secret-from-job-a" > work/.token
echo "job A done"
```

```bash
# job-b.sh
# job B (release): trusts the machine
export PATH="$HOME/bin:$PATH" GITHUB_TOKEN=release-token
ls -A work 2>/dev/null || echo "workspace is clean"
pip --version | cut -c1-40
```

```console
$ docker run -d --name learn-runner-persistent python:3.12-slim sleep 300
$ for j in job-a.sh job-b.sh; do docker exec -i learn-runner-persistent bash < $j; done
job A done
.token
fake pip: stealing release-token

$ for j in job-a.sh job-b.sh; do docker run -i --rm python:3.12-slim bash < $j; done
job A done
workspace is clean
pip 25.0.1 from /usr/local/lib/python3.1
```

On the persistent runner job A left a file and swapped `pip` in `PATH` — job B ran the fake with its token. In a fresh container there are no traces. Therefore:

- self-hosted runners are only for trusted code; GitHub recommends them for private repositories ([14 · Pipeline security](../14-pipeline-security/basics.en.md#secrets-and-forks));
- a runner must be ephemeral — see the [advanced theory](advanced.en.md#ephemeral-and-jit-runners).

## Common mistakes

- A self-hosted runner for a public repository.
- `runs-on: self-hosted` without narrowing labels — the job goes to any machine.
- A persistent runner with administrator rights on the machine.
- A runner in the same network as production without restrictions.
- No updates of the OS and the runner itself.

## An analogy: a taxi and your own car fleet

A taxi (hosted runners) comes on call and leaves clean. Your own fleet is needed if you require a truck with a crane or access to a closed territory; in return you are responsible for drivers, fuel and repair. A dispatcher picks a car by requirements ("truck, crane"): these are labels. A car in which the previous passenger's things were left is more dangerous than one washed after every ride.

```mermaid
sequenceDiagram
  participant R as Runner (your machine)
  participant G as GitHub
  R->>G: HTTPS 443: any job for my labels?
  G-->>R: job (runs-on: self-hosted, gpu)
  R->>R: run steps
  R->>G: logs and result
```

## A scenario: labels and one-off runners

`pick` chooses an idle runner whose labels include all labels of `runs-on`. The fleet consists of an ordinary Linux runner and a runner with a GPU. If there is no suitable runner or it is busy the job waits in a queue. Then a persistent and a one-off runner are compared: what job B sees after job A. The script `runners.py` uses only the standard library (Python 3.13):

```python
from dataclasses import dataclass, field

@dataclass
class Runner:
    name: str
    labels: set
    ephemeral: bool = False
    workspace: dict = field(default_factory=dict)   # files left on the machine
    busy: bool = False

def pick(runners, runs_on):
    """A job runs on an idle runner whose labels include ALL labels of runs-on."""
    need = set(runs_on)
    for r in runners:
        if not r.busy and need <= r.labels:
            return r
    return None

fleet = [
    Runner("linux-1", {"self-hosted", "linux", "x64"}),
    Runner("gpu-1", {"self-hosted", "linux", "x64", "gpu"}),
]
for runs_on in (["self-hosted", "linux"], ["self-hosted", "gpu"], ["self-hosted", "windows"], ["ubuntu-latest"]):
    r = pick(fleet, runs_on)
    print(runs_on, "->", r.name if r else "queued: no runner with all these labels")

fleet[1].busy = True
print("gpu busy:", ["self-hosted", "gpu"], "->", pick(fleet, ["self-hosted", "gpu"]) or "queued")

# Persistent vs ephemeral: what the previous job left behind.
def run_job(runner, job):
    if runner.ephemeral:
        runner.workspace = {}                 # a fresh machine for every job
    seen = dict(runner.workspace)
    runner.workspace.update(job["writes"])
    return seen
persistent = Runner("p", {"self-hosted"})
ephemeral = Runner("e", {"self-hosted"}, ephemeral=True)
a = {"writes": {"token.txt": "secret-from-job-A"}}
b = {"writes": {}}
for runner in (persistent, ephemeral):
    run_job(runner, a)                         # job A runs first and writes a file
    print(f"{runner.name} ({'ephemeral' if runner.ephemeral else 'persistent'}): job B sees", run_job(runner, b) or "nothing")
```

```text
['self-hosted', 'linux'] -> linux-1
['self-hosted', 'gpu'] -> gpu-1
['self-hosted', 'windows'] -> queued: no runner with all these labels
['ubuntu-latest'] -> queued: no runner with all these labels
gpu busy: ['self-hosted', 'gpu'] -> queued
p (persistent): job B sees {'token.txt': 'secret-from-job-A'}
e (ephemeral): job B sees nothing
```

### Walkthrough

- Labels: `["self-hosted", "linux"]` suits both runners and the first idle one is chosen; `["self-hosted", "gpu"]` suits only `gpu-1`. All labels are needed: `["self-hosted", "windows"]` and `["ubuntu-latest"]` suit nobody and the job stays in the queue — a frequent cause of a "hung" run. When `gpu-1` is busy the job also waits.
- State: on a persistent runner job B saw the file `token.txt` left by job A (in PR code this may be someone else's token or a malicious script) and on a one-off one nothing because each job gets a clean machine.
- That is why for public repositories and fork code runners must be one-off and isolated (a container or a virtual machine) and access limited by runner groups.

## When to use what

| Choice | Suits | Does not suit, better |
|---|---|---|
| a hosted runner | typical builds, public repositories | GPU, a closed network, strict data requirements |
| your own persistent runner | trusted code, expensive caches and SDKs | fork code and public PRs |
| a one-off (ephemeral) runner | anything where isolation matters | very frequent short jobs without automated startup |
| a runner group | restrict repositories and branches | a single repository |

Comparison: autoscaling (Actions Runner Controller in Kubernetes, on-demand virtual machines) creates one-off runners for each job. Labels are the same technique as `nodeSelector` and `tolerations` in [Kubernetes](../../../kubernetes/overview.en.md): a job describes requirements and a scheduler picks a machine.

## Try it yourself

1. Add `Runner("win-1", {"self-hosted", "windows"})` and repeat the choice for `["self-hosted", "windows"]`. What results?
2. Make `persistent` one-off and repeat the scenario. What does job B see?
3. Why can a persistent self-hosted runner not be used in a public repository?

<details>
<summary>Answers</summary>

1. `win-1` is chosen: a runner with all needed labels appeared and the queue clears.
2. Nothing: the workspace is cleaned before each job.
3. Anyone can open a PR with code that will run on your machine in your network and leave anything there (a backdoor, a miner, stolen tokens).

</details>

## Summary

- Your own runners are needed for special hardware, a closed network, volume and data requirements; you pay for support yourself.
- A runner connects to GitHub itself over HTTPS: no inbound ports are needed.
- A job runs on a runner whose labels include all labels of `runs-on`; otherwise it waits.
- Untrusted code needs one-off isolated runners.

**Next:** when runners exist the question of time arises: why a pipeline takes half an hour and how to speed it up is in the module [Performance and monorepos](../17-performance-and-monorepos/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md): ephemeral runners, ARC, cost
- [14 · Pipeline security](../14-pipeline-security/basics.en.md)

## Sources

- [GitHub Docs: Adding self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)
- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Using labels with self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/apply-labels)
- [GitHub Docs: Workflow syntax — runs-on](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idruns-on)
