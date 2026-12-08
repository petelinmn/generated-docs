---
title: "Квиз: Аналитика логов"
lang: ru
track: opensearch
kind: recipe
doc: quiz
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Квиз: Аналитика логов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какое поле обязательно в data stream?

- A) `level`
- B) `@timestamp`
- C) `id`
- D) `message`

<details><summary>Ответ</summary>

**B.** По нему организован поток.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что агрегирует события по интервалам времени?

- A) `percentiles`
- B) `filter`
- C) `date_histogram`
- D) `terms`

<details><summary>Ответ</summary>

**C.** `terms` группирует по значениям.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как удаляют логи старше 14 дней?

- A) Ежечасный `_delete_by_query`
- B) TTL документа
- C) Перезапуск узла
- D) ISM удаляет старые индексы

<details><summary>Ответ</summary>

**D.** Удаление индекса дёшево.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Тип поля для `service` при агрегации:

- A) `keyword`
- B) `text`
- C) `date`
- D) `flat_object`

<details><summary>Ответ</summary>

**A.** Нужны целые значения.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Среднее 150 мс, p99 900 мс. О чём это говорит?

- A) 99% запросов по 900 мс
- B) У части запросов большие задержки
- C) Все запросы по 150 мс
- D) Ошибка расчёта

<details><summary>Ответ</summary>

**B.** Это хвост распределения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Строка не разобралась, а `on_failure` не задан. Что будет?

- A) Конвейер отключится
- B) Повторится позже
- C) Документ отклонён
- D) Запишется как есть

<details><summary>Ответ</summary>

**C.** Клиент получит ошибку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `default_pipeline` задан только через `put_settings`. Что после rollover?

- A) Настройка копируется
- B) Rollover не пройдёт
- C) Конвейер удалится
- D) Новый backing index без конвейера

<details><summary>Ответ</summary>

**D.** Новый индекс создаётся из шаблона.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что сделает rollover с невыполненным условием?

- A) Ничего: `rolled_over: false`
- B) Всё равно сменит индекс
- C) Вернёт ошибку
- D) Удалит индекс

<details><summary>Ответ</summary>

**A.** Условия обязательны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Когда срабатывают переходы ISM?

- A) При каждом поиске
- B) При периодической проверке
- C) Мгновенно
- D) Только вручную

<details><summary>Ответ</summary>

**B.** Задание ISM запускается по расписанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Зачем `flat_object` для контекста?

- A) Шифрует значения
- B) Даёт числовые диапазоны
- C) Не раздувает отображение
- D) Ускоряет полнотекстовый поиск

<details><summary>Ответ</summary>

**C.** Все ключи — внутри одного поля.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 100 ГБ логов в день, одна реплика, 14 дней. Порядок объёма на диске?

- A) 100 ГБ
- B) 1,4 ТБ ровно всегда
- C) 30 ТБ
- D) Около 3 ТБ

<details><summary>Ответ</summary>

**D.** Первичные и реплики за 14 дней плюс накладные.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Кластер недоступен 10 минут. Что должно произойти с логами?

- A) Агент буферизует и досылает
- B) Приложение блокируется
- C) Логи теряются — это нормально
- D) Приложение перезапускается

<details><summary>Ответ</summary>

**A.** Доставка развязана с приложением.
→ [Экспертная теория](expert.ru.md)

</details>
