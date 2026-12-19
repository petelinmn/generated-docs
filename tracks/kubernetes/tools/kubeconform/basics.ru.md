---
title: "kubeconform: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-05
---

# kubeconform: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Для первого знакомства. Примеры выполнены с kubeconform 0.8.0 (Windows, bash) и kubectl 1.36.1; схемы скачиваются из сети.

## Установка

`kubeconform` — один статический бинарный файл на Go. Способы: релизы на GitHub, пакетные менеджеры (`brew install kubeconform`), `go install github.com/yannh/kubeconform/cmd/kubeconform@latest`, образ `ghcr.io/yannh/kubeconform`. Команда `go install` в примерах оставляет в `-v` версию `development`, поэтому версия 0.8.0 взята из модуля сборки (`go version -m`).

## Проверка файла

`good.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```console
$ kubeconform good.yaml; echo "exit=$?"
exit=0
$ kubeconform -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -verbose -summary good.yaml
good.yaml - Deployment web is valid
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Без флагов инструмент молчит, если всё верно, и печатает по строке на каждую проблему. `-summary` добавляет итоговую строку, `-verbose` — строку на каждый проверенный ресурс. Строка `exit=0` — код возврата, который читает CI.

## Что считается ошибкой

Тип поля не совпал со схемой:

```console
$ kubeconform badtype.yaml; echo "exit=$?"
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
exit=1
```

Сообщение называет путь `/spec/replicas` и объясняет: строка вместо числа. Код возврата `1`.

## Каталоги и несколько файлов

Аргументом может быть каталог: проверяются все `.yaml`, `.yml` и `.json` рекурсивно.

```console
$ kubeconform -summary manifests; echo "exit=$?"
manifests/b-bad.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
Summary: 3 resources found in 3 files - Valid: 2, Invalid: 1, Errors: 0, Skipped: 0
exit=1
```

Ошибка в одном файле не останавливает проверку остальных; в итоге `Invalid: 1`, а код возврата `1`.

## Ввод из stdin

Дефис `-` читает манифесты из стандартного ввода. Это способ проверить результат генераторов — `helm template`, `kubectl kustomize`:

```console
$ cat good.yaml | kubeconform -summary -
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl kustomize . | kubeconform -summary -
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Деплой, kubectl и манифесты](../../modules/03-local-cluster-and-kubectl/overview.ru.md)
- [14 · Kustomize](../../modules/14-kustomize/overview.ru.md)

## Источники

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [Kubernetes: Managing resources](https://kubernetes.io/docs/concepts/workloads/management/)
