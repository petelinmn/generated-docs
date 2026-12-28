---
title: "Self-hosted раннеры: базовая теория"
lang: ru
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

# Self-hosted раннеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md#jobs-steps-и-раннеры). Регистрация раннера требует репозитория на GitHub — она описана по документации GitHub. Выбор раннера по меткам смоделирован скриптом на Python 3.13, состояние между заданиями показано в контейнерах `python:3.12-slim` (Docker 29.6).

## О чём этот модуль

Облачные раннеры GitHub удобны, но не подходят, когда нужны видеокарта, доступ во внутреннюю сеть, особые требования к данным или большой объём минут. Тогда задания выполняют на собственных машинах — self-hosted runners. Модуль объясняет, зачем они нужны, как раннер подключается к GitHub, как работают метки и `runs-on` и чем постоянный раннер опаснее одноразового; сквозной сценарий на Python моделирует выбор раннера по меткам и утечку состояния между заданиями. Опирается на [модуль 03](../03-github-actions-basics/basics.ru.md) (раннер как машина для шагов), [модуль 06](../06-secrets-and-environments/basics.ru.md) (секреты, которые видит раннер) и [модуль 14](../14-pipeline-security/basics.ru.md) (код из PR на вашей машине).

К концу модуля читатель умеет:

- назвать причины использовать собственные раннеры;
- объяснить, что раннер сам подключается к GitHub по HTTPS;
- выбрать значения `runs-on` по меткам;
- выбрать между постоянным и одноразовым раннером.

## Зачем свои раннеры

| Причина | Пример |
|---|---|
| Особое железо | GPU для обучения моделей, ARM-сервер, машина с 64 ГБ памяти |
| Внутренняя сеть | деплой в закрытый кластер, тесты с внутренней БД |
| Данные и требования | артефакты не должны покидать периметр |
| Объём | десятки тысяч минут в месяц |
| Предустановленное окружение | тяжёлые SDK, лицензии, большие кэши |

Минуты на своих раннерах бесплатны, но за машины, обновления и безопасность отвечаете вы.

## Как работает раннер

```mermaid
sequenceDiagram
  participant R as Раннер (ваша машина)
  participant G as GitHub Actions
  R->>G: HTTPS 443: долгий опрос «есть задание?»
  G-->>R: задание для меток self-hosted, linux, gpu
  R->>R: выполняет шаги
  R->>G: логи, статус, артефакты
```

Раннер сам открывает исходящие соединения к GitHub по HTTPS (порт 443) — входящие порты и публичный IP не нужны.

## Регистрация

В репозитории или организации: **Settings → Actions → Runners → New self-hosted runner**. GitHub показывает команды скачивания и регистрации:

```bash
# from the "New self-hosted runner" page: download and unpack the runner, then
./config.sh --url https://github.com/acme/shop --token <REGISTRATION_TOKEN> --labels gpu
./run.sh                          # or install as a service:
sudo ./svc.sh install && sudo ./svc.sh start
```

- `--token` — регистрационный токен; он действует один час.
- `--labels` добавляет свои метки к стандартным. Раннер организации доступен её репозиториям, раннер репозитория — только ему.
- После запуска в выводе — `Connected to GitHub` и `Listening for Jobs`.

## Метки и runs-on

Задание попадает на раннер, у которого есть **все** метки из `runs-on`; регистр не важен. Модель:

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

- Метку `self-hosted` раннер получает по умолчанию; документация советует ставить её первой в списке.
- Свободного подходящего раннера нет — задание ждёт; через 24 часа в очереди оно падает.
- Чем точнее метки, тем меньше шанс попасть на «чужую» машину: `[self-hosted]` возьмёт и mac-01.

## Постоянный раннер и состояние

Обычный раннер выполняет задание за заданием на одной машине. Всё, что оставило одно задание, видит следующее. Два задания — в одном контейнере и в новых контейнерах:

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

На постоянном раннере задание A оставило файл и подменило `pip` в `PATH` — задание B запустило подделку со своим токеном. В свежем контейнере следов нет. Поэтому:

- self-hosted раннеры — только для доверенного кода; GitHub рекомендует их для частных репозиториев ([14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md#секреты-и-форки));
- раннер должен быть эфемерным — об этом [продвинутая теория](advanced.ru.md#эфемерные-и-jit-раннеры).

## Частые ошибки

- Self-hosted раннер для публичного репозитория.
- `runs-on: self-hosted` без уточняющих меток — задание уходит на любую машину.
- Постоянный раннер с правами администратора на машине.
- Раннер в той же сети, что и production, без ограничений.
- Нет обновлений ОС и самого раннера.

## Аналогия: такси и собственный автопарк

Такси (облачные раннеры) приезжает по вызову и уезжает чистым. Собственный автопарк нужен, если вам требуется грузовик с краном или проезд на закрытую территорию; зато вы отвечаете за водителей, топливо и ремонт. Диспетчер подбирает машину по требованиям («грузовик, кран»): это метки. Машина, на которой остались вещи прошлого пассажира, опаснее той, которую моют после каждой поездки.

```mermaid
sequenceDiagram
  participant R as Runner (your machine)
  participant G as GitHub
  R->>G: HTTPS 443: any job for my labels?
  G-->>R: job (runs-on: self-hosted, gpu)
  R->>R: run steps
  R->>G: logs and result
```

## Сценарий: метки и одноразовые раннеры

`pick` выбирает свободный раннер, чьи метки включают все метки `runs-on`. Парк состоит из обычного Linux-раннера и раннера с GPU. Если подходящего раннера нет или он занят, задание стоит в очереди. Затем сравниваются постоянный и одноразовый раннеры: что видит задание B после задания A. Скрипт `runners.py` использует только стандартную библиотеку (Python 3.13):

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

### Разбор

- Метки: `["self-hosted", "linux"]` подходит обоим раннерам, выбран первый свободный; `["self-hosted", "gpu"]` — только `gpu-1`. Нужны все метки: `["self-hosted", "windows"]` и `["ubuntu-latest"]` никому не подходят, и задание остаётся в очереди — частая причина «зависшего» запуска. Когда `gpu-1` занят, задание тоже ждёт.
- Состояние: на постоянном раннере задание B увидело файл `token.txt`, оставшийся от задания A (в коде PR это может быть чужой токен или зловредный скрипт), а на одноразовом — ничего, потому что каждое задание получает чистую машину.
- Поэтому для публичных репозиториев и кода из форков раннеры должны быть одноразовыми и изолированными (контейнер или виртуальная машина), а доступ ограничен группами раннеров.

## Когда что использовать

| Выбор | Подходит | Не подходит, лучше |
|---|---|---|
| облачный раннер | типичные сборки, публичные репозитории | GPU, закрытая сеть, строгие требования к данным |
| собственный постоянный раннер | доверенный код, дорогие кэши и SDK | код из форков и публичных PR |
| одноразовый (ephemeral) раннер | всё, где важна изоляция | очень частые короткие задания без автоматизации запуска |
| группа раннеров | ограничить репозитории и ветки | единственный репозиторий |

Сравнение: автомасштабирование (Actions Runner Controller в Kubernetes, виртуальные машины по требованию) создаёт одноразовые раннеры под каждое задание. Метки — тот же приём, что `nodeSelector` и `tolerations` в [Kubernetes](../../../kubernetes/overview.ru.md): задание описывает требования, а планировщик подбирает машину.

## Попробуйте сами

1. Добавьте `Runner("win-1", {"self-hosted", "windows"})` и повторите выбор для `["self-hosted", "windows"]`. Что получится?
2. Сделайте `persistent` одноразовым и повторите сценарий. Что увидит задание B?
3. Почему в публичном репозитории нельзя использовать постоянный self-hosted раннер?

<details>
<summary>Ответы</summary>

1. Выберется `win-1`: появился раннер со всеми нужными метками, и очередь рассосётся.
2. Ничего: рабочая область очищается перед каждым заданием.
3. Любой может открыть PR с кодом, который выполнится на вашей машине, в вашей сети и оставит там что угодно (бэкдор, майнер, украденные токены).

</details>

## Итоги

- Свои раннеры нужны для особого оборудования, закрытой сети, объёма и требований к данным; платите вы сами за поддержку.
- Раннер сам подключается к GitHub по HTTPS: входящие порты не нужны.
- Задание идёт на раннере, чьи метки включают все метки `runs-on`; иначе оно ждёт.
- Для недоверенного кода нужны одноразовые изолированные раннеры.

**Дальше:** когда раннеры есть, встаёт вопрос времени: почему конвейер идёт полчаса и как это ускорить — в модуле [«Скорость и монорепозитории»](../17-performance-and-monorepos/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): эфемерные раннеры, ARC, стоимость
- [14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md)

## Источники

- [GitHub Docs: Adding self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)
- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Using labels with self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/apply-labels)
- [GitHub Docs: Workflow syntax — runs-on](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idruns-on)
