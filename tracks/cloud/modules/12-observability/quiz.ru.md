---
title: "Квиз: 12 · Наблюдаемость"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 12 · Наблюдаемость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Diagnostic setting не создана. Логи ресурса:

- A) Доступны по запросу в поддержку
- B) Не собираются
- C) Хранятся 90 дней
- D) Попадают в Activity log

<details><summary>Ответ</summary>

**B.** Задним числом их не получить.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вызов базы данных из приложения в Application Insights — это:

- A) Исключение
- B) Метрика платформы
- C) Зависимость
- D) Запрос

<details><summary>Ответ</summary>

**C.** Исходящий вызов — dependency.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Строку подключения в production задают:

- A) Константой в коде
- B) В имени сервиса
- C) Заголовком запроса
- D) Переменной `APPLICATIONINSIGHTS_CONNECTION_STRING`

<details><summary>Ответ</summary>

**D.** Настройка не должна быть в коде.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 3% запросов длятся 3 с, остальные 40 мс. Что покажет хвост?

- A) p99
- B) p50
- C) p95
- D) Минимум

<details><summary>Ответ</summary>

**A.** p95 попадает в быстрые запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Первый фильтр в запросе KQL лучше:

- A) `union *`
- B) По времени
- C) По тексту сообщения
- D) Сортировка

<details><summary>Ответ</summary>

**B.** Это резко сокращает объём.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сообщение прошло через очередь, а трейс разорвался. Причина:

- A) Мало памяти
- B) Нет Activity log
- C) Контекст не передан с сообщением
- D) Очередь всегда рвёт трейсы

<details><summary>Ответ</summary>

**C.** Нужен `traceparent`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Оповещение с состоянием:

- A) Срабатывает на каждой проверке
- B) Не имеет получателей
- C) Хранит секреты
- D) Срабатывает один раз до разрешения

<details><summary>Ответ</summary>

**D.** Это снижает шум.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Дистрибутив .NET по умолчанию:

- A) Ограничивает 5 трейсами в секунду
- B) Хранит всё
- C) Берёт 1%
- D) Сэмплирует только метрики

<details><summary>Ответ</summary>

**A.** Это rate-limited sampling.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Точное число запросов при сэмплировании берут из:

- A) Action group
- B) Метрик
- C) `count()` по трейсам
- D) Числа span в коде

<details><summary>Ответ</summary>

**B.** Метрики не сэмплируются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Перевод таблицы в план Auxiliary:

- A) Ускоряет запросы
- B) Включает сэмплирование метрик
- C) Отключает оповещения по ней
- D) Удаляет данные

<details><summary>Ответ</summary>

**C.** Планы различаются возможностями.
→ [Экспертная теория](expert.ru.md)

</details>
