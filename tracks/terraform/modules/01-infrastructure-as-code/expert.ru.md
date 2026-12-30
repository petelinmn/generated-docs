---
title: "Инфраструктура как код: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Инфраструктура как код: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Что делает plan

Читает конфигурацию и state, опрашивает провайдеров о реальном состоянии (refresh), строит граф зависимостей и вычисляет разницу. Ничего не меняет.

## Режимы

`-refresh-only` показывает только расхождение state и реальности; `-destroy` — план удаления.

## Идемпотентность

Повтор безопасен, пока провайдер точно читает состояние. Provisioners и внешние скрипты этого не гарантируют.

## Подвохи

- Успешный план не гарантирует успешного применения.
- Частично выполненный `apply` не откатывается: state отражает то, что успело создаться.
- Нестабильные значения (время, случайные) дают вечный дрейф.

## Компромиссы

Единый инструмент и ревью против необходимости беречь state и учить язык.

## Code review

Плохо:

```bash
terraform apply -auto-approve   # on a laptop, against production
```

Замечания: нет плана на ревью, нет следа, кто и что применил.

Лучше: сохранить план в CI, показать его в pull request и применить именно его.

## Чек-лист code review

- Прочитаны ли удаления и замены?
- Закоммичен ли lock-файл?
- Нет ли секретов и state в diff?

## Вопросы с собеседований

**1. Что такое IaC?**

<details><summary>Ответ</summary>

Описание инфраструктуры кодом.

</details>

**2. Декларативный против императивного?**

<details><summary>Ответ</summary>

Результат против шагов.

</details>

**3. Что делает `init`?**

<details><summary>Ответ</summary>

Скачивает провайдеры и модули, настраивает backend.

</details>

**4. Что меняет `plan`?**

<details><summary>Ответ</summary>

Ничего.

</details>

**5. Что такое дрейф?**

<details><summary>Ответ</summary>

Расхождение реальности и кода.

</details>

**6. Что значит `~`?**

<details><summary>Ответ</summary>

Изменение на месте.

</details>

**7. Что значит `-/+`?**

<details><summary>Ответ</summary>

Замена.

</details>

**8. Зачем lock-файл?**

<details><summary>Ответ</summary>

Одинаковые версии провайдеров.

</details>

**9. Есть ли откат при ошибке apply?**

<details><summary>Ответ</summary>

Нет.

</details>

**10. Что делает `destroy`?**

<details><summary>Ответ</summary>

Удаляет управляемые ресурсы.

</details>

## Шпаргалка

- `init` → `fmt` → `validate` → `plan` → `apply`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Dependency lock file](https://developer.hashicorp.com/terraform/language/files/dependency-lock)
- [Terraform CLI: init](https://developer.hashicorp.com/terraform/cli/commands/init)
