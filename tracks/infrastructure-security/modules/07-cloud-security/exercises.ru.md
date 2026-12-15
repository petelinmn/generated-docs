---
title: "Упражнения: безопасность облака"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
status: draft
updated: 2026-12-15
---

# Упражнения: безопасность облака

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Политика

Напишите политику: чтение только `bucket/app/config/*`. Проверьте моделью три запроса.

<details><summary>Подсказка</summary>

`storage:Get*`.

</details>

<details><summary>Решение</summary>

Разрешение `storage:Get*` на `bucket/app/config/*`: чтение `config/a` — allow; запись — implicit deny; чтение `bucket/app/data/x` — implicit deny.

</details>

## 2. Аудит

Какие замечания даст аудит для `actions: ["*"]`, `resources: ["bucket/app/*"]`?

<details><summary>Подсказка</summary>

`all actions`.

</details>

<details><summary>Решение</summary>

`['all actions']`: ресурс ограничен, но все действия разрешены.

</details>

## 3. Хранилище

Добавьте в `check_bucket` проверку блокировки удаления (`object_lock`).

<details><summary>Подсказка</summary>

Новое поле.

</details>

<details><summary>Решение</summary>

`if not b.get('object_lock'): f.append('no object lock')`.

</details>

## 4. Инцидент

Перечислите шаги при утечке ключа доступа с широкими правами.

<details><summary>Подсказка</summary>

Отзыв, журнал, замена.

</details>

<details><summary>Решение</summary>

Отозвать ключ; изучить журнал действий по ключу; убрать созданные злоумышленником ресурсы и права; выпустить новую идентичность без статического ключа; сузить права.

</details>
