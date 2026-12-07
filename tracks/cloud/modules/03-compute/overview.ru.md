---
title: "03 · Вычисления"
lang: ru
track: cloud
kind: module
doc: overview
slug: 03-compute
part: 1
levels: [1, 2, 3, 4]
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 03 · Вычисления

🌐 **Русский** · [English](overview.en.md)

> Вычисления в Azure — это спектр от виртуальной машины, где всё делаете вы, до функций, где платформа запускает ваш код по событию.

## Коротко

Выбор определяется тем, сколько управления вам нужно и как меняется нагрузка. Что можно воспроизвести локально — конфигурацию, масштабирование и завершение работы — выполнено на .NET 11.

## Ключевые идеи

- Остановленная VM и освобождённая (deallocated) VM оплачиваются по-разному.
- Приложения одного App Service plan делят одни и те же машины.
- Масштабируйте горизонтально и держите экземпляры без состояния.
- Узкий зазор между порогами вызывает колебания.
- Экземпляр могут остановить в любой момент: завершайтесь корректно.

## Минимальный пример

```console
$ az vm deallocate --resource-group learn --name vm1   # releases the hardware
$ az webapp deployment slot swap --resource-group learn --name shop --slot staging
```

## Когда использовать и когда нет

| Нужно | Сервис |
|---|---|
| Своя ОС, особое ПО, драйверы | Virtual Machines, Scale Sets |
| Веб-приложение или API без управления ОС | App Service |
| Контейнеры с масштабированием, в том числе до нуля | Container Apps |
| Код по событию | Azure Functions |
| Полный Kubernetes | AKS |
| Пакетные задания | Azure Batch, Container Apps jobs |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервисы вычислений и выбор, состояния VM, планы |
| [2. Продвинутая теория](advanced.ru.md) | конфигурация, слоты, автомасштабирование, корректное завершение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 03-compute level 5` |
| 6. Тесты | пока не создан — `/learn cloud 03-compute level 6` |

## Связанные материалы

- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Облака: сети](../05-networking/overview.ru.md)
- [Облака: serverless](../08-serverless/overview.ru.md)
- [Облака: контейнеры в Azure](../09-containers/overview.ru.md)
- [Облака: стоимость](../15-cost-management/overview.ru.md)
