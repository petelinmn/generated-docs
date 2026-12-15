---
title: "Упражнения: основы безопасности инфраструктуры"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
status: draft
updated: 2026-12-15
---

# Упражнения: основы безопасности инфраструктуры

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Реестр рисков

Составьте реестр из пяти угроз вашей системы и отсортируйте по вероятности × ущерб.

<details><summary>Подсказка</summary>

Шкала 1–5.

</details>

<details><summary>Решение</summary>

См. код в базовой теории: сортировка по `l * i`, первым идёт наибольшее.

</details>

## 2. Поверхность

Какие из точек входа `ssh:22`, `postgres:5432`, `https:443`, `redis:6379` должны быть доступны из интернета публичному сервису?

<details><summary>Подсказка</summary>

Что нужно пользователю?

</details>

<details><summary>Решение</summary>

Только `https:443`; `ssh` — через бастион или VPN, БД и кеш — только из внутренней сети.

</details>

## 3. Общая слабость

Объясните, почему три слоя по 90% не дают 99,9%, если у них общая учётная запись.

<details><summary>Подсказка</summary>

Независимость.

</details>

<details><summary>Решение</summary>

Кража учётной записи обходит все слои сразу; вероятность отказа складывается из общей и независимой частей (в расчёте 94,9%).

</details>

## 4. Граница ответственности

Приведите по одному примеру ответственности провайдера и вашей в IaaS.

<details><summary>Подсказка</summary>

Физика и конфигурация.

</details>

<details><summary>Решение</summary>

Провайдер: физическая безопасность ЦОД и гипервизор; вы: обновления ОС виртуальной машины и правила сетевого доступа.

</details>
