---
title: "Упражнения: Self-hosted раннеры"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-04
---

# Упражнения: Self-hosted раннеры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Маршрутизация по меткам

**Задача:** напишите функцию, которая по `runs-on` возвращает подходящие раннеры: нужны все метки, регистр не важен.

**Ожидаемый результат:** `[self-hosted, linux, gpu]` → только gpu-01; `[self-hosted, windows]` — никого.

<details><summary>Подсказка</summary>

Подмножество множеств в нижнем регистре.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 2. 🟡 Утечка состояния

**Задача:** покажите в Docker, что задание на постоянном раннере видит следы предыдущего, а в свежем контейнере — нет.

**Ожидаемый результат:** в одном контейнере — `fake pip: stealing release-token`; в новых — `workspace is clean`.

<details><summary>Подсказка</summary>

`docker exec` в один контейнер против `docker run --rm` на каждое задание.

</details>

<details><summary>Решение</summary>

```bash
# job A (a PR from someone): leaves a "poisoned" tool and a token in the workspace
mkdir -p "$HOME/bin" work
printf '#!/bin/sh\necho "fake pip: stealing $GITHUB_TOKEN"\n' > "$HOME/bin/pip"
chmod +x "$HOME/bin/pip"
echo "secret-from-job-a" > work/.token
echo "job A done"
```

```bash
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

</details>

## 3. 🟡 Workflow для своих раннеров

**Задача:** workflow с тремя заданиями: по меткам, по группе с метками и на ARC scale set; actionlint без замечаний.

**Ожидаемый результат:** `actionlint` выходит с кодом 0.

<details><summary>Подсказка</summary>

Пользовательские метки — в `.github/actionlint.yaml`.

</details>

<details><summary>Решение</summary>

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

```yaml
self-hosted-runner:
  labels:
    - gpu
    - arc-runner-set
```

actionlint: `exit=0`.

</details>

## 4. 🔴 ARC и стоимость

**Задача:** подготовьте values для scale set `arc-linux` (GitHub App из Secret, 0–10 раннеров, Docker в поде) и посчитайте, при каком объёме минут свой раннер дешевле GitHub-hosted.

**Ожидаемый результат:** YAML разбирается; точка безубыточности при допущениях примера — около 48 000 минут в месяц.

<details><summary>Подсказка</summary>

`containerMode.type: dind`; стоимость своего раннера = машины + часы администрирования.

</details>

<details><summary>Решение</summary>

```yaml
# values for oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set
githubConfigUrl: https://github.com/acme
githubConfigSecret: arc-github-app   # a pre-created Kubernetes secret with GitHub App credentials
runnerScaleSetName: arc-linux        # the runs-on value; defaults to the Helm release name
minRunners: 0                        # idle runners kept warm
maxRunners: 10
containerMode:
  type: dind                         # dind | kubernetes | kubernetes-novolume
```

```bash
helm install arc --namespace arc-systems --create-namespace \
  oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set-controller

helm install arc-linux --namespace arc-runners --create-namespace \
  -f values.yaml \
  oci://ghcr.io/actions/actions-runner-controller-charts/gha-runner-scale-set
```

```python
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

</details>
