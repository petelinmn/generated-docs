---
title: "Terraform в CI/CD"
lang: ru
track: terraform
kind: module
doc: overview
slug: 09-ci-cd
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Terraform в CI/CD

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конвейер строит план на pull request и после одобрения применяет именно этот план с временными учётными данными.

## Ключевые идеи

- Ревьюят план, а не только код.
- Применяют сохранённый план.
- Долгоживущие ключи не нужны.
- Дрейф ищут по расписанию.

## Минимальный пример

```bash
terraform plan -out=tfplan
terraform apply tfplan
```

## Когда это нужно

- ✅ Инфраструктура, которую меняет команда.
- ❌ Личный временный стенд.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сохранённый план, коды возврата, устаревший план |
| [2. Продвинутая теория](advanced.ru.md) | OIDC, разрешения, конвейер |
| [3. Экспертная теория](expert.ru.md) | безопасность конвейера, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 09-ci-cd level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 09-ci-cd level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [08 · Тесты](../08-testing-and-policy/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- Дальше: [10 · Большие конфигурации](../10-at-scale/overview.ru.md)
