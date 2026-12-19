---
title: "kubeconform: валидация манифестов"
lang: ru
track: kubernetes
kind: library
doc: overview
slug: kubeconform
part: 2
levels: [1, 2, 3, 4]
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# kubeconform: валидация манифестов

🌐 **Русский** · [English](overview.en.md)

> Инструмент: `kubeconform` — быстрая офлайн-проверка манифестов Kubernetes по JSON-схемам, без доступа к кластеру.

## Коротко

`kubeconform` читает YAML-файлы (или stdin), определяет `apiVersion` и `kind` каждого ресурса, скачивает (и кэширует) соответствующую JSON Schema и проверяет по ней манифест. Он ловит опечатки в именах полей, неверные типы и несуществующие kind, не подключаясь к кластеру, поэтому подходит для pre-commit и CI. Это развитие `kubeval`. Версия в примерах: kubeconform 0.8.0, схемы Kubernetes 1.37.

## Ключевые идеи

- Проверка только по схеме: синтаксис и типы, но не смысл (селектор не совпадает с метками — схема не заметит).
- `-strict` запрещает лишние и дублирующиеся поля — именно он ловит опечатки.
- `-kubernetes-version` выбирает версию схем, по умолчанию `master`.
- Для CRD нужны свои схемы: `-schema-location` или `-ignore-missing-schemas`.
- Код возврата `1` при любой ошибке — готовый шлюз для CI.
- Схемы загружаются из сети; для CI и офлайна их кэшируют (`-cache`).

## Минимальный пример

```console
$ kubeconform good.yaml; echo "exit=$?"
exit=0
$ kubeconform -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -verbose -summary good.yaml
good.yaml - Deployment web is valid
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Выше `good.yaml` — обычный Deployment. Код возврата `0` и пустой вывод означают, что всё корректно.

## Когда применять

| Ситуация | Решение |
|---|---|
| Проверить манифесты до коммита и в CI | `kubeconform -strict -summary` |
| Проверить результат `helm template` или `kubectl kustomize` | `… \| kubeconform -` |
| Проверить манифесты с CRD | `-schema-location` с каталогом CRD или `-ignore-missing-schemas` |
| Проверить смысл (политики, лучшие практики) | не kubeconform: kube-linter, Kyverno, OPA/conftest; см. Trivy |
| Проверка с учётом реального кластера (admission) | `kubectl apply --dry-run=server` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | установка, проверка файлов и каталогов, коды возврата |
| [2. Продвинутая теория](advanced.ru.md) | строгий режим, версия Kubernetes, CRD, выбор вывода, CI |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes tools/kubeconform level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes tools/kubeconform level 6` |

## Связанные материалы

- [13 · Helm](../../modules/13-helm/overview.ru.md) и [14 · Kustomize](../../modules/14-kustomize/overview.ru.md) — источники манифестов для проверки
- [05 · Deployment и ReplicaSet](../../modules/05-deployments/overview.ru.md)
- [Trivy](../trivy/overview.ru.md) — сканирование манифестов на мисконфигурации
- [cert-manager](../cert-manager/overview.ru.md) — его CRD нужны отдельные схемы
- [CI/CD · Контроль качества](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [Схемы: yannh/kubernetes-json-schema](https://github.com/yannh/kubernetes-json-schema)
