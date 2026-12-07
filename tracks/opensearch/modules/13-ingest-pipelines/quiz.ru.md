---
title: "Квиз: Приём данных"
lang: ru
track: opensearch
kind: module
doc: quiz
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Квиз: Приём данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое ingest-конвейер?

- A) Тип поля
- B) Процессоры, применяемые к документу перед индексацией
- C) Очередь поисковых запросов
- D) Резервное копирование

<details><summary>Ответ</summary>

**B.** Выполняется на узле.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как проверить конвейер без записи?

- A) `_count`
- B) `_cat`
- C) `_simulate`
- D) `_validate` индекса

<details><summary>Ответ</summary>

**C.** Возвращает преобразованные документы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 В каком порядке выполняются процессоры?

- A) По алфавиту
- B) Параллельно
- C) Случайно
- D) В порядке списка

<details><summary>Ответ</summary>

**D.** Следующий видит результат предыдущего.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как указать конвейер в запросе?

- A) Параметром `pipeline`
- B) Заголовком `Host`
- C) Полем `_source`
- D) Именем индекса

<details><summary>Ответ</summary>

**A.** Или настройкой индекса.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Grok не совпал, `on_failure` нет. Что с документом?

- A) поставлен в очередь
- B) отклонён с ошибкой
- C) записан без изменений
- D) записан наполовину

<details><summary>Ответ</summary>

**B.** Клиент получает ошибку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Bulk вернул HTTP 200. Все документы записаны?

- A) Да, если был конвейер
- B) Нет, ни один
- C) Не обязательно: смотрите `errors` и статусы
- D) Да

<details><summary>Ответ</summary>

**C.** Статус общий не отражает элементы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Запрос с `pipeline=_none` к индексу с final_pipeline:

- A) не выполнится ничего
- B) ошибка
- C) выполнится default
- D) final всё равно выполнится

<details><summary>Ответ</summary>

**D.** Final не отключается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как убрать документы health-check?

- A) `drop` с условием `if`
- B) `remove` поля path
- C) `ignore_failure`
- D) `trim`

<details><summary>Ответ</summary>

**A.** `remove` удаляет только поле.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Изменили конвейер. Что с ранее записанными документами?

- A) Пересчитаются при поиске
- B) Не изменятся без переиндексации
- C) Пересчитаются сами
- D) Удалятся

<details><summary>Ответ</summary>

**B.** Обработка происходит при записи.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему search pipeline с фильтром — не защита?

- A) Он медленный
- B) Он только для записи
- C) Клиент может не указать его
- D) Фильтр не работает

<details><summary>Ответ</summary>

**C.** Права задаются ролями.
→ [Экспертная теория](expert.ru.md)

</details>
