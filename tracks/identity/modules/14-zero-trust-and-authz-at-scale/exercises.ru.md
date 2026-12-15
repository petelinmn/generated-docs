---
title: "Упражнения: zero Trust и авторизация в масштабе"
lang: ru
track: identity
kind: module
doc: exercises
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
status: draft
updated: 2026-12-15
---

# Упражнения: zero Trust и авторизация в масштабе

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Прогон политики

Какое решение даст запрос на запись `ada` в документ, чей владелец `bob`, при `risk=10`?

<details><summary>Подсказка</summary>

Есть ли подходящий `permit`?

</details>

<details><summary>Решение</summary>

`DENY (no matching permit)`: `owner-write` не срабатывает.

</details>

## 2. Новое правило

Добавьте правило: запись запрещена вне рабочих часов (контекст `hour`).

<details><summary>Подсказка</summary>

`forbid` с условием.

</details>

<details><summary>Решение</summary>

`Policy("forbid", lambda p,a,r,c: a == "write" and not (9 <= c["hour"] < 18), "after-hours-write")` — запрет побеждает любое разрешение.

</details>

## 3. Свежесть кеша

Предложите два способа ограничить устаревание кеша решений.

<details><summary>Подсказка</summary>

Срок и события.

</details>

<details><summary>Решение</summary>

Короткий срок жизни записей и инвалидация по событию изменения прав; для критичных решений — свежая проверка.

</details>

## 4. Сбой PDP

Сервис оплаты не может связаться с PDP. Что выбрать и почему?

<details><summary>Подсказка</summary>

Цена ошибки.

</details>

<details><summary>Решение</summary>

Закрыть доступ (fail closed): цена неверного разрешения выше недоступности; предусмотреть оповещение и быстрое восстановление.

</details>
