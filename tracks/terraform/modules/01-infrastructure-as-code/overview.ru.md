---
title: "Инфраструктура как код"
lang: ru
track: terraform
kind: module
doc: overview
slug: 01-infrastructure-as-code
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Инфраструктура как код

🌐 **Русский** · [English](overview.en.md)

## Коротко

Инфраструктуру описывают в файлах, а программа приводит реальность к этому описанию. Перед изменением она показывает план.

## Ключевые идеи

- Описывают результат, а не шаги.
- `plan` показывает изменения до их выполнения.
- Повторный `apply` без изменений ничего не делает.
- Правка руками обнаруживается как дрейф.

## Минимальный пример

```bash
terraform init
terraform plan
terraform apply
```

## Когда это нужно

- ✅ Инфраструктура, которую нужно повторять и ревьюить.
- ❌ Разовый эксперимент в консоли облака.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | декларативный подход, init, plan, apply, destroy, дрейф |
| [2. Продвинутая теория](advanced.ru.md) | цикл в команде, коды возврата |
| [3. Экспертная теория](expert.ru.md) | граф и обновление состояния, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 01-infrastructure-as-code level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 01-infrastructure-as-code level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Дальше: [02 · HCL и ресурсы](../02-hcl-and-resources/overview.ru.md)
- [Облака](../../../cloud/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md)
