---
title: "03 · Вычисления: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Вычисления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Какие сервисы есть и за что вы платите.

## Спектр сервисов

| Сервис | Единица | Вы управляете | Масштабирование |
|---|---|---|---|
| Virtual Machines | машина | ОС и всё выше | вручную |
| Virtual Machine Scale Sets | группа машин | ОС и образ | автоматически |
| App Service | приложение в плане | приложение | по плану |
| Container Apps | контейнер, ревизия | образ | правила, до нуля |
| Azure Functions | функция | код | по событиям |
| AKS | кластер Kubernetes | манифесты и пулы узлов | средствами Kubernetes |

У Scale Sets два режима оркестрации, Uniform и Flexible; режим выбирают при создании и изменить нельзя.

## Состояния виртуальной машины и оплата

| Состояние | Железо | Вычисления оплачиваются |
|---|---|---|
| Running | выделено | да |
| Stopped (выключена изнутри или `az vm stop`) | выделено | да |
| Stopped (deallocated) | освобождено | нет |

Диски и сетевые ресурсы оплачиваются в любом состоянии. Об этом предупреждает сам CLI:

```console
$ az vm stop --help
    az vm stop : Power off (stop) a running VM.
        The VM will continue to be billed. To avoid this, you can deallocate the VM through "az vm
        deallocate".
```

Для экономии нужен `az vm deallocate`, а не выключение из ОС.

## App Service plan

План — это набор машин, за который вы платите (кроме бесплатного уровня). Все приложения и слоты одного плана делят эти машины и масштабируются вместе. Поэтому несколько небольших приложений в одном плане экономят деньги, но «прожорливое» приложение мешает соседям. Уровни Free и Shared не масштабируются горизонтально.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Compute decision tree](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Virtual Machine Scale Sets](https://learn.microsoft.com/en-us/azure/virtual-machine-scale-sets/overview)
- [App Service plans](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans)
- [Deployment slots](https://learn.microsoft.com/en-us/azure/app-service/deploy-staging-slots)
- [Container Apps scaling](https://learn.microsoft.com/en-us/azure/container-apps/scale-app)
- [Azure Functions hosting](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
- [Autoscale best practices](https://learn.microsoft.com/en-us/azure/azure-monitor/autoscale/autoscale-best-practices)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)
