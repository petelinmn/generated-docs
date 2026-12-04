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
updated: 2026-12-04
---

# Self-hosted раннеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md#jobs-steps-и-раннеры). Регистрация раннера требует репозитория на GitHub — она описана по документации GitHub. Выбор раннера по меткам смоделирован скриптом на Python 3.13, состояние между заданиями показано в контейнерах `python:3.12-slim` (Docker 29.6).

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): эфемерные раннеры, ARC, стоимость
- [14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md)

## Источники

- [GitHub Docs: Adding self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)
- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Using labels with self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/apply-labels)
- [GitHub Docs: Workflow syntax — runs-on](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idruns-on)
