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
updated: 2026-12-08
---

# Квиз: opensearch-py

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вернёт `client.get` для отсутствующего документа?

- A) `False`
- B) Бросит `NotFoundError`
- C) Вернёт `None`
- D) Пустой словарь

<details><summary>Ответ</summary>

**B.** Статус 404 становится исключением.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `client.create` с существующим `_id`?

- A) Создаёт копию
- B) Молча пропускает
- C) `ConflictError`
- D) Перезаписывает

<details><summary>Ответ</summary>

**C.** `create` только создаёт.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сколько документов вернёт поиск без `size`?

- A) Все
- B) 100
- C) 10000
- D) До 10

<details><summary>Ответ</summary>

**D.** Значение по умолчанию — 10.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем задаются тела запросов?

- A) Словарями
- B) SQL
- C) XML
- D) Только классами DSL

<details><summary>Ответ</summary>

**A.** Это тот же JSON.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт `helpers.bulk` при ошибке одного документа по умолчанию?

- A) Проигнорирует
- B) Бросит `BulkIndexError`
- C) Вернёт `False`
- D) Откатит пачку

<details><summary>Ответ</summary>

**B.** `raise_on_error=True`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет код, если результат `parallel_bulk` не читать?

- A) Ошибка
- B) Запишется половина
- C) Ничего не запишется
- D) Запишется в фоне

<details><summary>Ответ</summary>

**C.** Генератор ленив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему стоит задавать `_id` при загрузке?

- A) Иначе ошибка
- B) Поиск станет быстрее вдвое
- C) Это включает сжатие
- D) Повтор не создаст дубли

<details><summary>Ответ</summary>

**D.** Идемпотентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что менять для многопоточного приложения?

- A) `pool_maxsize`
- B) `chunk_size`
- C) `scroll`
- D) `ignore`

<details><summary>Ответ</summary>

**A.** Иначе соединения создаются заново.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем опасен `retry_on_timeout=True`?

- A) Ничем
- B) Запись может выполниться дважды
- C) Отключает TLS
- D) Уменьшает пул

<details><summary>Ответ</summary>

**B.** Сервер мог уже выполнить запрос.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Может ли `Document.init` сменить тип поля?

- A) Только для чисел
- B) Да, с `refresh`
- C) Нет, нужен новый индекс
- D) Да

<details><summary>Ответ</summary>

**C.** Отображение существующего поля неизменно.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему синхронный клиент плох в asyncio?

- A) Не умеет JSON
- B) Не поддерживает bulk
- C) Требует Linux
- D) Блокирует цикл событий

<details><summary>Ответ</summary>

**D.** Вызовы не awaitable.
→ [Экспертная теория](expert.ru.md)

</details>
