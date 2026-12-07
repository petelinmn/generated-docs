---
title: "Квиз: opensearch-py"
lang: ru
track: opensearch
kind: library
doc: quiz
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Квиз: opensearch-py

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `client.create` с существующим `_id`?

- A) Молча пропускает
- B) `ConflictError`
- C) Перезаписывает
- D) Создаёт копию

<details><summary>Ответ</summary>

**B.** `create` только создаёт.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько документов вернёт поиск без `size`?

- A) 100
- B) 10000
- C) До 10
- D) Все

<details><summary>Ответ</summary>

**C.** Значение по умолчанию — 10.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем задаются тела запросов?

- A) SQL
- B) XML
- C) Только классами DSL
- D) Словарями

<details><summary>Ответ</summary>

**D.** Это тот же JSON.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что вернёт `helpers.bulk` при ошибке одного документа по умолчанию?

- A) Бросит `BulkIndexError`
- B) Вернёт `False`
- C) Откатит пачку
- D) Проигнорирует

<details><summary>Ответ</summary>

**A.** `raise_on_error=True`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что выведет код, если результат `parallel_bulk` не читать?

- A) Запишется половина
- B) Ничего не запишется
- C) Запишется в фоне
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Генератор ленив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему стоит задавать `_id` при загрузке?

- A) Поиск станет быстрее вдвое
- B) Это включает сжатие
- C) Повтор не создаст дубли
- D) Иначе ошибка

<details><summary>Ответ</summary>

**C.** Идемпотентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что менять для многопоточного приложения?

- A) `chunk_size`
- B) `scroll`
- C) `ignore`
- D) `pool_maxsize`

<details><summary>Ответ</summary>

**D.** Иначе соединения создаются заново.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чем опасен `retry_on_timeout=True`?

- A) Запись может выполниться дважды
- B) Отключает TLS
- C) Уменьшает пул
- D) Ничем

<details><summary>Ответ</summary>

**A.** Сервер мог уже выполнить запрос.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Может ли `Document.init` сменить тип поля?

- A) Да, с `refresh`
- B) Нет, нужен новый индекс
- C) Да
- D) Только для чисел

<details><summary>Ответ</summary>

**B.** Отображение существующего поля неизменно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему синхронный клиент плох в asyncio?

- A) Не поддерживает bulk
- B) Требует Linux
- C) Блокирует цикл событий
- D) Не умеет JSON

<details><summary>Ответ</summary>

**C.** Вызовы не awaitable.
→ [Экспертная теория](expert.ru.md)

</details>
