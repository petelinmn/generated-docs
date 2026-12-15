---
title: "Упражнения: соответствие требованиям"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
status: draft
updated: 2026-12-15
---

# Упражнения: соответствие требованиям

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свежесть

Для контроля `IR-1` с ручной проверкой задан срок 120 дней. Через сколько дней после 2 сентября доказательство устареет?

<details><summary>Подсказка</summary>

Прибавьте 120 дней.

</details>

<details><summary>Решение</summary>

Ровно через 120 дней, 31 декабря 2026, оно ещё свежее (порог — строго больше 120); с 1 января 2027 — `stale`.

</details>

## 2. Новый контроль

Добавьте контроль `BK-1` «резервные копии проверяются ежемесячно» (ручной) и сопоставьте с `soc2-like`.

<details><summary>Подсказка</summary>

Три места.

</details>

<details><summary>Решение</summary>

Добавить запись в `CONTROLS`, в список `soc2-like` и доказательство в `EVIDENCE`.

</details>

## 3. Исключение

Что делать с исключением, срок которого истёк?

<details><summary>Подсказка</summary>

Нарушение.

</details>

<details><summary>Решение</summary>

Считать контроль проваленным; либо устранить причину, либо продлить исключение с новым обоснованием и решением владельца риска.

</details>

## 4. Подготовка

Составьте список из пяти пунктов подготовки к аудиту.

<details><summary>Подсказка</summary>

Область, владельцы, доказательства.

</details>

<details><summary>Решение</summary>

Область и системы; владельцы контролей; свежие доказательства; реестр исключений; отчёты по инцидентам и разборы.

</details>
