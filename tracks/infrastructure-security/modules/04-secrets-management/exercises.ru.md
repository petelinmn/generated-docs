---
title: "Упражнения: управление секретами"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
status: draft
updated: 2026-12-15
---

# Упражнения: управление секретами

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Шамир

Разделите секрет на 4 доли с порогом 2 и проверьте восстановление любой парой.

<details><summary>Подсказка</summary>

`split(secret, 2, 4)`.

</details>

<details><summary>Решение</summary>

`combine` любых двух долей возвращает секрет; одна доля — нет.

</details>

## 2. Конверт

Проверьте, что смена контекста ломает расшифровку.

<details><summary>Подсказка</summary>

`InvalidTag`.

</details>

<details><summary>Решение</summary>

`open_(env, b'record:43')` для записи `record:42` бросает `InvalidTag`.

</details>

## 3. Сканер

Добавьте шаблон для токена `ghp_` плюс 36 символов и проверьте на примере.

<details><summary>Подсказка</summary>

Регулярное выражение.

</details>

<details><summary>Решение</summary>

`r"ghp_[A-Za-z0-9]{36}"`; `re.findall` на строке с токеном даёт 1.

</details>

## 4. Инцидент

Составьте план действий при коммите ключа API в публичный репозиторий.

<details><summary>Подсказка</summary>

Отзыв, замена, журнал, история.

</details>

<details><summary>Решение</summary>

1) отозвать ключ; 2) выпустить новый и обновить потребителей; 3) проверить журнал использования старого; 4) удалить из истории (не заменяет шаг 1); 5) добавить сканер и разобрать причину.

</details>
