---
title: "01 · Основы облаков и Azure"
lang: ru
track: cloud
kind: module
doc: overview
slug: 01-cloud-fundamentals
part: 1
levels: [1, 2, 3, 4]
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 01 · Основы облаков и Azure

🌐 **Русский** · [English](overview.en.md)

> Облако — это вычисления, хранение и сеть, которые заказываются по API и оплачиваются по потреблению. В Azure всё, что вы создаёте, — ресурс в иерархии, а управляет иерархией Azure Resource Manager.

## Коротко

Чем выше модель услуги (IaaS → PaaS → SaaS), тем меньше вы обслуживаете сами, но данные, учётные записи и доступ всегда ваши. Примеры на C# выполнены без подписки: вместо Azure отвечает заглушка внутри процесса, поэтому видно, какие именно запросы отправляет SDK.

## Ключевые идеи

- Иерархия: management group → subscription → resource group → resource.
- Всё управление идёт через Resource Manager — это REST API.
- Плоскость управления и плоскость данных — разные вещи с разными правами.
- Зона защищает от отказа датацентра, но не от отказа региона.
- Теги не наследуются, блокировки наследуются.

## Минимальный пример

```console
$ az group create --name learn-demo --location westeurope
$ az group delete --name learn-demo   # deletes everything inside
```

## Когда использовать и когда нет

| Ситуация | Что выбрать |
|---|---|
| Нужен полный контроль над ОС | IaaS: виртуальные машины |
| Нужно запустить приложение, а не серверы | PaaS или serverless |
| Нужна готовая программа | SaaS |
| Постоянная предсказуемая нагрузка и жёсткие требования к железу | возможно, свои серверы дешевле |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели услуг, иерархия, регионы и зоны, CLI |
| [2. Продвинутая теория](advanced.ru.md) | Resource Manager как API, плоскости, блокировки, теги, режимы развёртывания |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 01-cloud-fundamentals level 5` |
| 6. Тесты | пока не создан — `/learn cloud 01-cloud-fundamentals level 6` |

## Связанные материалы

- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Облака: идентичность и доступ](../02-identity-and-access/overview.ru.md)
- [Облака: вычисления](../03-compute/overview.ru.md)
- [Облака: хранилище](../04-storage/overview.ru.md)
- [Облака: сети](../05-networking/overview.ru.md)
- [Облака: инфраструктура как код](../10-infrastructure-as-code/overview.ru.md)
- [Облака: надёжность и восстановление](../13-reliability-and-disaster-recovery/overview.ru.md)
- [Облака: стоимость](../15-cost-management/overview.ru.md)
- [Облака: мультиоблако и миграция](../17-multicloud-and-migration/overview.ru.md)
