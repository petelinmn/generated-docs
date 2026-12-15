---
title: "Упражнения: обнаружение и мониторинг"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
status: draft
updated: 2026-12-15
---

# Упражнения: обнаружение и мониторинг

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Окно времени

Доработайте правило подбора: ≥5 неудач за 10 секунд.

<details><summary>Подсказка</summary>

Разбор времени `datetime.fromisoformat`.

</details>

<details><summary>Решение</summary>

Хранить времена неудач по источнику; считать окно скользящим; срабатывает, если в окне ≥5.

</details>

## 2. Правило

Напишите правило Sigma-подобной записью: `sudo` запускает `/usr/bin/systemctl stop auditd`.

<details><summary>Подсказка</summary>

`cmd~`.

</details>

<details><summary>Решение</summary>

`{'id':'R3','title':'Audit stopped','all':{'kind':'sudo','cmd~':r'systemctl stop auditd'}}`.

</details>

## 3. Сужение

Как сузить `R2`, чтобы повысить точность?

<details><summary>Подсказка</summary>

Метод входа и время.

</details>

<details><summary>Решение</summary>

Только вход root по паролю или вне окна обслуживания; исключить известные адреса.

</details>

## 4. Оповещение

Составьте runbook для оповещения «успех после подбора».

<details><summary>Подсказка</summary>

Изоляция, проверка, ключи.

</details>

<details><summary>Решение</summary>

Изолировать хост; завершить сессию; проверить действия пользователя; сменить учётные данные; перейти к реагированию на инцидент.

</details>
