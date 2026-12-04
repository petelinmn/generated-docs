---
title: "Self-hosted раннеры: экспертная теория"
lang: ru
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

# Self-hosted раннеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Параметр | Значение |
|---|---|
| Сеть | исходящий HTTPS 443 к `github.com`, `api.github.com`, `*.actions.githubusercontent.com` и др.; не меньше 70 кбит/с |
| Регистрационный токен | действует 1 час; API `POST …/actions/runners/registration-token` |
| `--labels a,b` | дополнительные метки; метки не зависят от регистра |
| `--no-default-labels` | не добавлять метку `self-hosted` |
| `--ephemeral` | одно задание, затем снятие с регистрации |
| `--disableupdate` | без автообновления; обновить нужно в течение 63 дней после выхода версии |
| `run.sh --jitconfig` | запуск по JIT-конфигурации |
| `svc.sh install/start/status/stop/uninstall` | служба в Linux и macOS |
| Очередь | задание ждёт подходящий раннер; через 24 часа падает |
| Назначенное задание | если раннер не взял его за 60 секунд — снова в очередь |
| Автоудаление | обычный раннер — нет связи больше 14 дней; эфемерный — больше 1 дня; JIT — если не выполнил задание |

Поля `gha-runner-scale-set` (0.15.1):

| Поле | Смысл |
|---|---|
| `githubConfigUrl` | URL репозитория, организации или enterprise |
| `githubConfigSecret` | `github_token`, данные GitHub App или имя готового Secret |
| `runnerScaleSetName` | имя для `runs-on`; по умолчанию — имя Helm-релиза |
| `scaleSetLabels` | дополнительные метки scale set |
| `minRunners` / `maxRunners` | простаивающие раннеры / предел масштабирования |
| `containerMode.type` | `dind`, `kubernetes`, `kubernetes-novolume` |
| `template.spec` | шаблон пода; по умолчанию образ `ghcr.io/actions/actions-runner:latest`, команда `/home/runner/run.sh` |

## Внутреннее устройство

- **Раннер** держит долгий HTTPS-опрос к сервису Actions; получив задание, скачивает actions, выполняет шаги и отправляет логи. GitHub не открывает соединений к раннеру.
- **Автообновление**: раннер обновляется, когда получает задание, или в течение недели после выхода версии, если заданий нет.
- **ARC**: контроллер создаёт для scale set listener — под, который держит долгий опрос к GitHub и сообщает, сколько заданий ждёт. Контроллер меняет число желаемых раннеров (`EphemeralRunnerSet`), каждый раннер — под с JIT-конфигурацией, который после задания удаляется.
- **Режим `kubernetes`**: шаги с `container:` и сервисы запускаются отдельными подами через runner container hooks; Docker в поде раннера не нужен.

## Подвохи

### actionlint и пользовательские метки

actionlint знает метки GitHub-hosted и стандартные (`self-hosted`, `linux`, `x64`, `arm64`, …). Свои метки и имена scale set он считает опечатками:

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

С этим файлом actionlint выходит с кодом 0.

### Отключённое автообновление

Образ раннера с `--disableupdate` удобен для неизменяемых образов, но обновлять его нужно самим: через 63 дня после выхода новой версии GitHub перестанет давать заданиям старый раннер, и очередь встанет.

### Эфемерный раннер на постоянной машине

`--ephemeral` снимает раннер с регистрации, но не очищает машину. Если скрипт просто регистрирует раннер заново на той же VM, состояние сохраняется, как у постоянного. Эфемерность — это новая VM или под.

### Docker-сокет хоста

Смонтированный в раннер `/var/run/docker.sock` даёт любому заданию root на хосте: `docker run -v /:/host`. Используют `dind` в поде, rootless-сборку или режим `kubernetes`.

### Широкая метка

`runs-on: self-hosted` подходит любому раннеру организации — задание сборки может попасть на машину выкладки с доступом к production. Разделяют группами и точными метками.

### minRunners: 0 и холодный старт

С `minRunners: 0` под-раннер создаётся по заданию: задержка — планирование пода и загрузка образа раннера. Для частых коротких заданий держат небольшой тёплый резерв.

## Компромиссы и альтернативы

- **GitHub-hosted** — ноль обслуживания, чистая VM на задание; ограничены железо и сеть.
- **Larger runners** — больше ядер, GPU, статические IP, Azure private networking; платно, без своего обслуживания.
- **ARC** — автоскейлинг в своём Kubernetes; нужен кластер и его безопасность.
- **Свои скрипты с JIT** — эфемерные VM в облаке через API; гибко, но писать и поддерживать самим.
- **Сторонние провайдеры раннеров** — дешевле минуты, но код и секреты проходят через третью сторону.

## Вопросы с собеседований

<details><summary>1. Когда нужны self-hosted раннеры?</summary>

Особое железо (GPU, ARM, большие машины), доступ во внутреннюю сеть, требования к размещению данных, большой объём минут, где свои машины дешевле.

→ [basics](basics.ru.md#зачем-свои-раннеры)

</details>

<details><summary>2. Как задание выбирает self-hosted раннер?</summary>

По `runs-on`: раннер должен иметь **все** перечисленные метки (без учёта регистра); можно указать группу. Подходящего свободного раннера нет — задание ждёт в очереди.

→ [basics](basics.ru.md#метки-и-runs-on)

</details>

<details><summary>3. Почему self-hosted раннер опасен для публичного репозитория?</summary>

Код PR из форка выполняется на вашей машине: он может оставить вредный инструмент, украсть данные соседних заданий, атаковать внутреннюю сеть. GitHub рекомендует self-hosted только для частных репозиториев.

→ [basics](basics.ru.md#постоянный-раннер-и-состояние)

</details>

<details><summary>4. Что делает флаг `--ephemeral`?</summary>

Раннер берёт одно задание, после чего GitHub снимает его с регистрации. Машину или контейнер затем уничтожают — следующее задание стартует с чистого состояния.

→ [advanced](advanced.ru.md#эфемерные-и-jit-раннеры)

</details>

<details><summary>5. Чем JIT-раннер отличается от эфемерного?</summary>

JIT-конфигурация создаётся через REST API (`generate-jitconfig`) заранее, на машине не нужен шаг регистрации с токеном; раннер выполняет одно задание. Если он так и не взял задание, его удаляют автоматически.

→ [advanced](advanced.ru.md#эфемерные-и-jit-раннеры)

</details>

<details><summary>6. Что такое Actions Runner Controller?</summary>

Оператор Kubernetes от GitHub: контроллер и runner scale set ставятся Helm-чартами; поды-раннеры создаются под задания и удаляются после них, масштабирование от `minRunners` до `maxRunners`.

→ [advanced](advanced.ru.md#actions-runner-controller)

</details>

<details><summary>7. Что пишут в `runs-on` для ARC?</summary>

Имя scale set: имя Helm-релиза или `runnerScaleSetName`. Метка `self-hosted` для ARC не поддерживается.

→ [advanced](advanced.ru.md#actions-runner-controller)

</details>

<details><summary>8. Какие режимы контейнеров есть у ARC?</summary>

`dind` (Docker-in-Docker в поде), `kubernetes` и `kubernetes-novolume` (шаги-контейнеры как отдельные поды через хуки); без `containerMode` — шаблон пода задаётся вручную.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>9. Когда раннеры удаляются автоматически?</summary>

Обычный — если не подключался больше 14 дней; эфемерный — больше 1 дня; JIT — если так и не выполнил задание.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>10. Что будет, если отключить автообновление раннера?</summary>

С `--disableupdate` обновлять нужно самому: не позже 63 дней после выхода новой версии, иначе GitHub перестанет давать раннеру задания.

→ [expert](expert.ru.md#отключённое-автообновление)

</details>

<details><summary>11. Почему actionlint ругается на `runs-on: [self-hosted, gpu]`?</summary>

Он знает только метки GitHub-hosted и стандартные; пользовательские метки перечисляют в `.github/actionlint.yaml` (`self-hosted-runner.labels`).

→ [expert](expert.ru.md#actionlint-и-пользовательские-метки)

</details>

<details><summary>12. Дешевле ли свои раннеры?</summary>

Минуты self-hosted бесплатны, но платите за машины и администрирование. При небольшом объёме дешевле GitHub-hosted; выигрыш — на десятках тысяч минут или при особом железе.

→ [advanced](advanced.ru.md#стоимость)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [14 · Безопасность конвейера](../14-pipeline-security/expert.ru.md)
- [Kubernetes: безопасность](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [GitHub Docs: Self-hosted runners reference](https://docs.github.com/en/actions/reference/runners/self-hosted-runners)
- [GitHub Docs: Removing self-hosted runners](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/remove-runners)
- [GitHub Docs: Configuring the runner application as a service](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/configure-the-application)
- [GitHub Docs: Actions Runner Controller](https://docs.github.com/en/actions/concepts/runners/actions-runner-controller)
- [gha-runner-scale-set values.yaml](https://github.com/actions/actions-runner-controller/blob/master/charts/gha-runner-scale-set/values.yaml)
- [actionlint: configuration](https://github.com/rhysd/actionlint/blob/main/docs/config.md)
