---
title: "Self-hosted раннеры: продвинутая теория"
lang: ru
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

# Self-hosted раннеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow проверен actionlint 1.7.12, файл values — разбором YAML; установка ARC требует кластера и GitHub App — команды и поля взяты из документации GitHub и `values.yaml` чарта `gha-runner-scale-set` 0.15.1.

## Эфемерные и JIT-раннеры

**Эфемерный раннер** берёт одно задание, после чего GitHub снимает его с регистрации:

```bash
./config.sh --url https://github.com/acme --token <REGISTRATION_TOKEN> --ephemeral
./run.sh    # takes one job, after which GitHub de-registers the runner
```

Уничтожить машину или контейнер и поднять новую — задача вашей автоматизации. GitHub рекомендует эфемерные раннеры для автоскейлинга; логи с них нужно отправлять во внешнее хранилище — машина исчезает.

**JIT-раннер** (just-in-time) получает готовую конфигурацию из REST API, без регистрационного токена на машине:

```bash
# a JIT config: one runner, one job, no registration step on the machine
gh api -X POST /orgs/acme/actions/runners/generate-jitconfig \
  -f name=jit-0042 -F runner_group_id=1 -f 'labels[]=self-hosted' -f 'labels[]=linux' \
  --jq .encoded_jit_config > jit.txt
./run.sh --jitconfig "$(cat jit.txt)"
```

- `POST /repos/{owner}/{repo}/actions/runners/generate-jitconfig` (или `/orgs/{org}/…`): поля `name`, `runner_group_id`, `labels` (1–100), `work_folder`.
- JIT-раннер выполняет одно задание; если он так и не взял задание, GitHub удаляет его сам.
- Автоматизации нужен доступ к API, но не к токену регистрации на каждой машине.

## Группы раннеров

Группа ограничивает, какие репозитории и workflow могут использовать раннеры:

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

- `runs-on.group` — только раннеры группы; с `labels` раннер должен подходить и по группе, и по меткам.
- В группы входят только self-hosted и larger runners.
- Публичные репозитории по умолчанию не могут использовать раннеры из группы.

## Actions Runner Controller

ARC — оператор Kubernetes от GitHub. Два Helm-чарта: контроллер (в `arc-systems`) и runner scale set (в `arc-runners`):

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
  G[GitHub: задание для arc-linux] --> L[Listener scale set]
  L --> C[Контроллер ARC]
  C --> P1[Под-раннер]
  C --> P2[Под-раннер]
  P1 --> X[Удаляется после задания]
```

- В `runs-on` пишут имя scale set: имя Helm-релиза или `runnerScaleSetName` (`runs-on: arc-linux`). Метку `self-hosted` ARC не поддерживает.
- Поды-раннеры эфемерны: создаются под задание и удаляются после него; число — от `minRunners` (тёплый резерв) до `maxRunners`.
- `githubConfigSecret`: для production — GitHub App; PAT подходит для пробы (для раннеров репозитория и организации — права `repo` и `admin:org`).
- `containerMode.type`: `dind` — Docker в поде (нужен для `container:` и `docker build`); `kubernetes` — шаги-контейнеры как отдельные поды через хуки.
- Контроллер и раннеры — в разных namespace: так проще ограничить права.

## Стоимость

Минуты self-hosted бесплатны, а стоимость складывается из машин и работы людей. Грубая оценка:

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

Цены VM и часы администрирования — допущения для примера; цена GitHub-hosted — с [страницы цен](https://docs.github.com/en/billing/reference/actions-runner-pricing). Вывод: при небольшом объёме GitHub-hosted дешевле; свои раннеры окупаются на больших объёмах, на особом железе или когда нужна внутренняя сеть. Автоскейлинг (ARC с `minRunners: 0`) снижает простой.

## Best practices

- Эфемерные раннеры: VM или под на одно задание.
- Отдельные группы раннеров для доверенных workflow (выкладка) и для остальных.
- Минимум прав у пользователя раннера; без Docker-сокета хоста.
- Сеть раннеров отделена от production; доступ — только к нужным системам.
- Логи раннеров — во внешнее хранилище.
- Автообновление раннера включено или обновление автоматизировано.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- Kubernetes: [Helm](../../../kubernetes/modules/13-helm/basics.ru.md), [Автомасштабирование](../../../kubernetes/modules/15-autoscaling/basics.ru.md), [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Actions Runner Controller](https://docs.github.com/en/actions/concepts/runners/actions-runner-controller)
- [GitHub Docs: ARC quickstart](https://docs.github.com/en/actions/tutorials/use-actions-runner-controller/quickstart)
- [gha-runner-scale-set values.yaml](https://github.com/actions/actions-runner-controller/blob/master/charts/gha-runner-scale-set/values.yaml)
- [REST API: Self-hosted runners](https://docs.github.com/en/rest/actions/self-hosted-runners)
- [GitHub Docs: Actions runner pricing](https://docs.github.com/en/billing/reference/actions-runner-pricing)
