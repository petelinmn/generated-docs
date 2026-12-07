---
title: "Квиз: pgvector"
lang: ru
track: llm
kind: library
doc: quiz
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# Квиз: pgvector

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как подключить pgvector?

- A) Работает без действий
- B) `CREATE EXTENSION vector`
- C) `CREATE DATABASE vector`
- D) `ALTER SYSTEM vector`

<details><summary>Ответ</summary>

**B.** Расширение включается в базе.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Меньшее значение `<=>` значит:

- A) ошибка
- B) ничего
- C) ближе
- D) дальше

<details><summary>Ответ</summary>

**C.** Это расстояние.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что без индекса?

- A) Ошибка
- B) Приближённый поиск
- C) Пустой результат
- D) Точный поиск полным просмотром

<details><summary>Ответ</summary>

**D.** Медленно на больших объёмах.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где задаётся размерность?

- A) В типе колонки `vector(n)`
- B) В запросе
- C) В `postgresql.conf`
- D) В клиенте

<details><summary>Ответ</summary>

**A.** Другая длина даст ошибку.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Индекс создан с `vector_l2_ops`, запрос использует `<=>`. Что будет?

- A) Результат будет L2
- B) Индекс не применится
- C) Применится
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Класс операторов должен совпадать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Под фильтром 200 подходящих строк, а `LIMIT 10` вернул 1. Причина?

- A) Нужен `ANALYZE` обязательно
- B) Ошибка драйвера
- C) Фильтр после приближённого индекса
- D) Порча данных

<details><summary>Ответ</summary>

**C.** Помогает iterative scan.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как повысить точность HNSW без перестроения?

- A) Увеличить `LIMIT` в 100 раз
- B) Удалить индекс навсегда
- C) Изменить `m` в сессии
- D) Увеличить `hnsw.ef_search`

<details><summary>Ответ</summary>

**D.** `m` требует перестроения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем pgvector удобен для прав доступа?

- A) Те же роли, WHERE и RLS, что и для данных
- B) Права хранятся в векторе
- C) Модель сама фильтрует
- D) Никак

<details><summary>Ответ</summary>

**A.** Это обычные таблицы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Эмбеддинги на 3072 измерения, нужен HNSW. Что делать?

- A) Невозможно никак
- B) Использовать `halfvec` или уменьшить размерность
- C) Обычный `vector`
- D) IVFFlat с `vector` без ограничений

<details><summary>Ответ</summary>

**B.** Предел `vector` для индекса — 2000.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Запрос `ORDER BY 1 - (embedding <=> $1) DESC LIMIT 5` медленный. Почему?

- A) Нужен `$2`
- B) Косинус не индексируется
- C) Выражение не сопоставляется с индексом
- D) `LIMIT` мал

<details><summary>Ответ</summary>

**C.** Сортируйте по оператору по возрастанию.
→ [Экспертная теория](expert.ru.md)

</details>
