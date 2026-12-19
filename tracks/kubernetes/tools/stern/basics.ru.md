---
title: "stern: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# stern: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Для первого знакомства. Примеры выполнены со stern 1.35.0 на кластере kind, Kubernetes 1.37.0. Пространство имён `learn-stern` содержит Deployment `web` (две реплики, два контейнера `app` и `sidecar`) и `api` (одна реплика).

## Установка

`stern` — один бинарный файл на Go: релизы на GitHub, `brew install stern`, `go install github.com/stern/stern@latest`, `krew install stern`. Чтобы читать логи кластера, нужен доступ через kubeconfig — как у `kubectl`.

## Поды по имени

Первый аргумент — регулярное выражение:

```console
$ stern -n learn-stern web --no-follow --tail 2 2>&1 | sort
+ web-<hash>-c4qqh › app
+ web-<hash>-c4qqh › sidecar
+ web-<hash>-qzvpr › app
+ web-<hash>-qzvpr › sidecar
- web-<hash>-c4qqh › app
- web-<hash>-c4qqh › sidecar
- web-<hash>-qzvpr › app
- web-<hash>-qzvpr › sidecar
web-<hash>-c4qqh app INFO request 10 ok
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 10 ok
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
```

Показаны последние две строки каждого контейнера каждого пода `web-…`. Формат строки: `<под> <контейнер> <сообщение>`. Строки `+ под › контейнер` и `- под › контейнер` сообщают о подключении и завершении чтения (stderr). Порядок строк между подами может отличаться: потоки читаются параллельно, поэтому в примере вывод отсортирован (`sort`).

## Только строки лога

`--only-log-lines` убирает префикс подов и служебные строки; с `.` берутся все поды:

```console
$ stern -n learn-stern . --no-follow --tail 1 --only-log-lines | sort
api-<hash>-ts7qr app api tick 11
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
```

## Выбор по меткам

```console
$ stern -n learn-stern -l app=api --no-follow --tail 1 2>&1
+ api-<hash>-ts7qr › app
api-<hash>-ts7qr app api tick 11
- api-<hash>-ts7qr › app
```

## Контейнеры

В поде `web` два контейнера. `-c` включает контейнеры по регулярному выражению, `-E` исключает:

```console
$ stern -n learn-stern web -c sidecar --no-follow --tail 1 2>/dev/null | sort
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
$ stern -n learn-stern web -E sidecar --no-follow --tail 1 2>/dev/null | sort
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-qzvpr app INFO request 11 ok
```

## Режим follow

Без `--no-follow` stern не завершается: он ждёт новые строки (здесь остановлен через `timeout`; код `124` — признак остановки по таймеру):

```console
$ timeout 5 stern -n learn-stern api --tail 1 --only-log-lines; echo "exit=$?"
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
exit=124
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Pod](../../modules/04-pods/overview.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)

## Источники

- [stern: README](https://github.com/stern/stern#readme)
- [Kubernetes: Logging architecture](https://kubernetes.io/docs/concepts/cluster-administration/logging/)
