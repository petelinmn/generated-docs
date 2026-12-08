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
updated: 2026-12-08
---

# Квиз: 12 · Наблюдаемость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где выполняются запросы KQL по логам?

- A) В Activity log как файле
- B) В Log Analytics workspace
- C) В базе метрик
- D) В Key Vault

<details><summary>Ответ</summary>

**B.** Логи хранятся там.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Diagnostic setting не создана. Логи ресурса:

- A) Попадают в Activity log
- B) Доступны по запросу в поддержку
- C) Не собираются
- D) Хранятся 90 дней

<details><summary>Ответ</summary>

**C.** Задним числом их не получить.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Вызов базы данных из приложения в Application Insights — это:

- A) Запрос
- B) Исключение
- C) Метрика платформы
- D) Зависимость

<details><summary>Ответ</summary>

**D.** Исходящий вызов — dependency.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Строку подключения в production задают:

- A) Переменной `APPLICATIONINSIGHTS_CONNECTION_STRING`
- B) Константой в коде
- C) В имени сервиса
- D) Заголовком запроса

<details><summary>Ответ</summary>

**A.** Настройка не должна быть в коде.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 3% запросов длятся 3 с, остальные 40 мс. Что покажет хвост?

- A) Минимум
- B) p99
- C) p50
- D) p95

<details><summary>Ответ</summary>

**B.** p95 попадает в быстрые запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Первый фильтр в запросе KQL лучше:

- A) Сортировка
- B) `union *`
- C) По времени
- D) По тексту сообщения

<details><summary>Ответ</summary>

**C.** Это резко сокращает объём.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Сообщение прошло через очередь, а трейс разорвался. Причина:

- A) Очередь всегда рвёт трейсы
- B) Мало памяти
- C) Нет Activity log
- D) Контекст не передан с сообщением

<details><summary>Ответ</summary>

**D.** Нужен `traceparent`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Оповещение с состоянием:

- A) Срабатывает один раз до разрешения
- B) Срабатывает на каждой проверке
- C) Не имеет получателей
- D) Хранит секреты

<details><summary>Ответ</summary>

**A.** Это снижает шум.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Дистрибутив .NET по умолчанию:

- A) Сэмплирует только метрики
- B) Ограничивает 5 трейсами в секунду
- C) Хранит всё
- D) Берёт 1%

<details><summary>Ответ</summary>

**B.** Это rate-limited sampling.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Точное число запросов при сэмплировании берут из:

- A) Числа span в коде
- B) Action group
- C) Метрик
- D) `count()` по трейсам

<details><summary>Ответ</summary>

**C.** Метрики не сэмплируются.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Перевод таблицы в план Auxiliary:

- A) Удаляет данные
- B) Ускоряет запросы
- C) Включает сэмплирование метрик
- D) Отключает оповещения по ней

<details><summary>Ответ</summary>

**D.** Планы различаются возможностями.
→ [Экспертная теория](expert.ru.md)

</details>
