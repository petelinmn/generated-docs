---
title: "Упражнения: безопасность инфраструктуры как кода"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
status: draft
updated: 2026-12-15
---

# Упражнения: безопасность инфраструктуры как кода

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Правило

Добавьте правило: у базы данных нет резервных копий (`backups: false`).

<details><summary>Подсказка</summary>

Новая функция с декоратором.

</details>

<details><summary>Решение</summary>

`@rule('IAC006','medium') def no_backup(r): if r['type']=='database' and not r.get('backups'): return 'no backups'`.

</details>

## 2. Исключение

Сделайте исключения с датой окончания: после даты находка возвращается.

<details><summary>Подсказка</summary>

Словарь `{ключ: дата}`.

</details>

<details><summary>Решение</summary>

Хранить `{'IAC003:ssh': date(2027,1,31)}`; при `today > date` исключение игнорировать (дату передавать параметром — детерминизм).

</details>

## 3. Дрейф

Что покажет сравнение, если из реальности удалили `bucket.data`?

<details><summary>Подсказка</summary>

Три класса.

</details>

<details><summary>Решение</summary>

`missing: bucket.data`.

</details>

## 4. Конвейер

Опишите, какие проверки на каких шагах конвейера IaC вы поставите.

<details><summary>Подсказка</summary>

IDE → PR → plan → apply → дрейф.

</details>

<details><summary>Решение</summary>

pre-commit: секреты; PR: сканер и политики; plan: политики над планом; apply: из конвейера с ревью; ночью: поиск дрейфа.

</details>
