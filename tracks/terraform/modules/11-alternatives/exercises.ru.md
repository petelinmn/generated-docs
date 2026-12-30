---
title: "Упражнения: Альтернативы"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; остальные инструменты по документации"
status: draft
updated: 2026-12-30
---

# Упражнения: Альтернативы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Таблица выбора

**Задача:** оценить три инструмента по пяти критериям для своего проекта.

**Ожидаемый результат:** таблица и вывод.

<details><summary>Подсказка</summary>

Платформы, навыки, лицензия, состояние, модули.

</details>

<details><summary>Решение</summary>

Пример вывода: два облака и опыт HCL — OpenTofu или Terraform, решает лицензия; единственный Azure и команда .NET — Bicep или Pulumi.

</details>

## 2. 🟡 Границы

**Задача:** разделить обязанности Terraform и Ansible для веб-сервера.

**Ожидаемый результат:** два списка.

<details><summary>Подсказка</summary>

Что снаружи и внутри машины.

</details>

<details><summary>Решение</summary>

Terraform: сеть, машина, диск, DNS, правила доступа. Ansible: пакеты, пользователи, конфигурация веб-сервера, службы.

</details>

## 3. 🔴 План миграции

**Задача:** описать переход с ручных ресурсов на Terraform.

**Ожидаемый результат:** шаги с проверкой.

<details><summary>Подсказка</summary>

Модуль 07.

</details>

<details><summary>Решение</summary>

Инвентаризация → описание → `import` по группам → план без замен → запрет ручных изменений → проверка дрейфа по расписанию.

</details>
