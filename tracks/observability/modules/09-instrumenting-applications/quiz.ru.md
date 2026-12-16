---
title: "Квиз: инструментирование приложений"
lang: ru
track: observability
kind: module
doc: quiz
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
status: draft
updated: 2026-12-16
---

# Квиз: инструментирование приложений

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернул `StartActivity` без слушателя?

- A) `null`
- B) Пустой `Activity`
- C) Исключение
- D) Строку

<details><summary>Ответ</summary>

**A.** Поэтому `?.`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что значит R в RED?

- A) Replica
- B) Rate
- C) Retry
- D) Resource

<details><summary>Ответ</summary>

**B.** Запросы в секунду.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где Prometheus берёт метрики?

- A) Из кода напрямую
- B) Из базы приложения
- C) С `/metrics`
- D) Из логов

<details><summary>Ответ</summary>

**C.** Pull.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что в корзине `le="0.5"`?

- A) Только от 0.1 до 0.5
- B) Только 0.5
- C) Больше 0.5
- D) Все наблюдения ≤ 0.5

<details><summary>Ответ</summary>

**D.** Накопительно.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как OpenTelemetry узнаёт о вашем `Meter`?

- A) `AddMeter` с его именем
- B) Автоматически всегда
- C) По имени сборки
- D) Через `appsettings`

<details><summary>Ответ</summary>

**A.** Явное подключение.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Какое имя метрики правильно?

- A) `metric1`
- B) `shop_checkout_duration_seconds`
- C) `checkoutTimeMs_total_avg`
- D) `order_8731_time`

<details><summary>Ответ</summary>

**B.** Единица в имени.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где уместен span?

- A) На каждую итерацию цикла
- B) Нигде
- C) Вокруг внешнего вызова
- D) На каждый геттер

<details><summary>Ответ</summary>

**C.** Значимые операции.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что пишет `_sum`?

- A) Число наблюдений
- B) Максимум
- C) Число корзин
- D) Сумму наблюдений

<details><summary>Ответ</summary>

**D.** `_count` — число.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Как не тратить время на дорогие атрибуты?

- A) Проверить, нужны ли данные
- B) Всегда считать
- C) Убрать метрики
- D) Считать в другом процессе

<details><summary>Ответ</summary>

**A.** `IsAllDataRequested`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что не так с `$"order {id}"` в логе?

- A) Всё так
- B) Теряется структурированное поле
- C) Не компилируется
- D) Медленнее на 0 нс

<details><summary>Ответ</summary>

**B.** Используйте шаблон сообщения.
→ [Экспертная](expert.ru.md)

</details>
