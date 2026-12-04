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
updated: 2026-12-04
---

# Self-hosted runners: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md#jobs-steps-and-runners). Registering a runner needs a repository on GitHub — it is described from the GitHub documentation. Runner selection by labels is modeled with a Python 3.13 script, state between jobs is shown in `python:3.12-slim` containers (Docker 29.6).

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

## Related materials

- [Advanced theory](advanced.en.md): ephemeral runners, ARC, cost
- [14 · Pipeline security](../14-pipeline-security/basics.en.md)

## Sources

- [GitHub Docs: Adding self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)
- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Using labels with self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/apply-labels)
- [GitHub Docs: Workflow syntax — runs-on](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idruns-on)
