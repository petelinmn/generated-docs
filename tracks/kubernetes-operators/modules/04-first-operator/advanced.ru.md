---
title: "04 · Первый оператор: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · Первый оператор: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что делает менеджер

**Менеджер** (manager) из `cmd/main.go` держит общий кэш, клиент и контроллеры, отдаёт проверки здоровья и метрики и участвует в выборе лидера (флаг `--leader-elect`).

- Чтение идёт из кэша на [informer](../02-client-go/basics.ru.md), запись — прямо в API-сервер. Только что записанное может ещё не быть в кэше.
- События превращаются в ключи `namespace/name` и попадают в очередь; одинаковые ключи склеиваются.
- Ошибка из `Reconcile` возвращает ключ в очередь с растущей паузой.

## Конфликт версий

В одном из прогонов в журнале появилась ошибка обновления статуса:

```text
Operation cannot be fulfilled on teashops.shop.example.com "main": the object has been modified; please apply your changes to the latest version and try again
```

Объект в кэше оказался старее, чем на сервере. Это не поломка: ключ вернётся в очередь, и следующий проход прочтёт свежую версию. Разбор — в [модуле 05](../05-reconcile-patterns/overview.ru.md).

## RBAC из маркеров

```go
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
```

`controller-gen` пишет по ним `config/rbac/role.yaml`. Нужны ровно те действия, что выполняет код: чтение через кэш требует `list` и `watch`.

## Связанные материалы

- [Свои ресурсы](../03-custom-resources/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Go](../../../golang/overview.ru.md)

## Источники

- [Manager](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/manager)
- [RBAC markers](https://book.kubebuilder.io/reference/markers/rbac.html)
