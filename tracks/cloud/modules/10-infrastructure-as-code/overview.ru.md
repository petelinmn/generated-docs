---
title: "10 · Инфраструктура как код"
lang: ru
track: cloud
kind: module
doc: overview
slug: 10-infrastructure-as-code
part: 2
levels: [1, 2, 3, 4]
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 10 · Инфраструктура как код

🌐 **Русский** · [English](overview.en.md)

> Инфраструктура как код (IaC) — это описание ресурсов в файлах, которые проходят ревью и применяются автоматически. В Azure родной язык для этого — Bicep.

## Коротко

Описывается желаемое состояние, а не последовательность действий. Фрагменты Bicep взяты из документации и не компилировались; механика зависимостей и сравнения состояний показана моделями на .NET 11.

## Ключевые идеи

- Один и тот же файл даёт одинаковые среды.
- Зависимости выводятся из ссылок между ресурсами.
- Перед применением смотрите what-if.
- Bicep не хранит состояние, Terraform хранит.
- Ручные изменения в портале расходятся с кодом.

## Минимальный пример

```console
$ az deployment group what-if --resource-group learn --template-file main.bicep
$ az deployment group create  --resource-group learn --template-file main.bicep
```

## Когда использовать и когда нет

| Ситуация | Инструмент |
|---|---|
| Только Azure | Bicep |
| Несколько облаков и сторонние сервисы | Terraform (или OpenTofu) |
| Разовый эксперимент | портал или CLI, но потом удалить |
| Инфраструктура на обычном языке | Pulumi |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем, Bicep: параметры, ресурсы, выходы, модули |
| [2. Продвинутая теория](advanced.ru.md) | зависимости, what-if, stacks, Terraform |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 10-infrastructure-as-code level 5` |
| 6. Тесты | пока не создан — `/learn cloud 10-infrastructure-as-code level 6` |

## Связанные материалы

- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [GitOps](../../../cicd/modules/13-gitops/overview.ru.md)
- [Helm в Kubernetes](../../../kubernetes/modules/13-helm/overview.ru.md)
- [Облака: управление и стандарты](../16-governance/overview.ru.md)
- [Облака: мультиоблако и миграция](../17-multicloud-and-migration/overview.ru.md)
- Настройка внутри машин: [Ansible](../../../linux/tools/ansible/overview.ru.md)
