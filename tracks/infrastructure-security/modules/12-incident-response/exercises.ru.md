---
title: "Упражнения: реагирование на инциденты"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
status: draft
updated: 2026-12-15
---

# Упражнения: реагирование на инциденты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Хронология

Добавьте событие «пользователь уведомлён» в 11:10 и посчитайте интервал от оповещения.

<details><summary>Подсказка</summary>

`datetime`.

</details>

<details><summary>Решение</summary>

11:10 − 10:41 = 29 минут.

</details>

## 2. Серьёзность

Какой уровень у утечки данных без распространения на бизнес-критичной системе?

<details><summary>Подсказка</summary>

`severity(True, False, True)`.

</details>

<details><summary>Решение</summary>

Счёт 2+0+1 = 3 → `SEV2`.

</details>

## 3. Цепочка

Сделайте проверку, которая сообщает, какая запись изменена, а также что делать при потере последней.

<details><summary>Подсказка</summary>

`verify`.

</details>

<details><summary>Решение</summary>

`verify` уже возвращает номер записи; для потери хвоста хранить внешний якорь — хэш последней записи отдельно.

</details>

## 4. Сценарий

Опишите первые пять действий при утечке ключа доступа в публичный репозиторий.

<details><summary>Подсказка</summary>

Отзыв, журнал, замена.

</details>

<details><summary>Решение</summary>

1) отозвать ключ; 2) снять журнал использования; 3) найти действия атакующего; 4) выпустить новый и обновить потребителей; 5) разбор и сканер секретов.

</details>
