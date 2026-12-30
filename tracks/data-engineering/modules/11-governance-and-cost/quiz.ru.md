---
title: "Квиз: Управление данными и стоимость"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Квиз: Управление данными и стоимость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто отвечает за смысл набора?

- A) любой, кто читает
- B) назначенный владелец
- C) администратор сервера
- D) никто

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое минимальные привилегии?

<details><summary>Ответ</summary>

Доступ только к необходимому.

</details>

## 3. 🟢 Что читает запрос за один день из партиций по дням?

<details><summary>Ответ</summary>

Только эту партицию.

</details>

## 4. 🟢 Что такое каталог?

<details><summary>Ответ</summary>

Описание наборов данных.

</details>

## 5. 🟡 Почему SHA-256 адреса не защищает?

<details><summary>Ответ</summary>

Адрес можно угадать и проверить.

</details>

## 6. 🟡 Анонимны ли данные после HMAC?

<details><summary>Ответ</summary>

Нет: это псевдонимизация.

</details>

## 7. 🟡 Найдите ошибку: копия боевой базы в тестовой среде

<details><summary>Ответ</summary>

Персональные данные с более слабой защитой.

</details>

## 8. 🟡 Счёт вырос вдвое. С чего начать?

<details><summary>Ответ</summary>

Измерить, какие запросы и таблицы его дают.

</details>

## 9. 🔴 Почему удаление имён не даёт анонимности?

<details><summary>Ответ</summary>

Сочетание признаков указывает на человека.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте доступ к данным клиентов

<details><summary>Ключевые пункты ответа</summary>

- слои с разными правами;
- роли;
- псевдонимы для аналитиков;
- аудит и пересмотр.

</details>
