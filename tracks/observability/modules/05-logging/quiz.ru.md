---
title: "Квиз: Логи"
lang: ru
track: observability
kind: module
doc: quiz
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Квиз: Логи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что индексирует Loki?

- A) Весь текст записей
- B) Метки потоков
- C) Только время
- D) Только уровни

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 В каком формате лучше писать логи?

<details><summary>Ответ</summary>

Структурированном (JSON, по объекту на строку) в stdout.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что возвращает успешный `push` в Loki?

- A) 200 и тело
- B) 204
- C) 404
- D) 500

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `|= "failed"`?

<details><summary>Ответ</summary>

Оставляет строки, содержащие текст `failed`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `| json`?

- A) Превращает вывод в JSON
- B) Разбирает JSON-строку и делает поля метками запроса
- C) Сжимает записи
- D) Удаляет метки

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `order_id` нельзя делать меткой?

<details><summary>Ответ</summary>

Каждое значение создаёт новый поток: взрыв кардинальности.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как получить число ошибок по уровням?

- A) `count({...})`
- B) `sum by (level) (count_over_time({service="api"} | json [10m]))`
- C) `rate(level)`
- D) Нельзя

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как найти все записи одного запроса?

<details><summary>Ответ</summary>

Фильтр по полю: `| json | trace_id="aaa2"`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Для чего `unwrap`?

<details><summary>Ответ</summary>

Берёт число из поля записи для функций вроде `avg_over_time`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Какие запросы дороги в Loki?

<details><summary>Ответ</summary>

Метрические запросы из логов и текстовый поиск по широкому селектору: они читают содержимое кусков.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что вернёт запрос с селектором несуществующего потока?

- A) Ошибку
- B) Пустой результат
- C) Все записи
- D) Таймаут

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `avg_over_time(... | json | unwrap f [10m])` вернул по значению на запись?

<details><summary>Ответ</summary>

Поля после `| json` стали метками, и каждое уникальное сочетание образует свой ряд. Нужно агрегировать (`avg(...)` или `by (service)`).
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Чем Loki отличается от OpenSearch?

<details><summary>Ответ</summary>

Loki индексирует только метки (дёшево, поиск перебором); OpenSearch — полнотекстовый индекс (быстрее и богаче, но дороже).
→ [Экспертная теория](expert.ru.md)

</details>
