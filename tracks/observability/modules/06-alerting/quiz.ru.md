---
title: "Квиз: алертинг"
lang: ru
track: observability
kind: module
doc: quiz
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
status: draft
updated: 2026-12-16
---

# Квиз: алертинг

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `for: 5m`?

- A) Повторяет алерт каждые 5 минут
- B) Хранит алерт 5 минут
- C) Ждёт 5 минут перед запросом
- D) Требует, чтобы условие держалось 5 минут

<details><summary>Ответ</summary>

**D.** Защита от всплесков.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Кто рассылает уведомления?

- A) Alertmanager
- B) Экспортер
- C) Grafana Loki
- D) `promtool`

<details><summary>Ответ</summary>

**A.** Prometheus только отправляет алерты ему.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что напечатал `amtool` для `severity=page`?

- A) `page`
- B) `on-call`
- C) `team-chat`
- D) `data-team`

<details><summary>Ответ</summary>

**B.** Дочерний маршрут.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Куда идёт `severity=ticket` без `team`?

- A) Никуда
- B) `data-team`
- C) `team-chat`
- D) `on-call`

<details><summary>Ответ</summary>

**C.** Получатель корня.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему тест `wrong.yml` упал?

- A) Неверный YAML
- B) Нет Prometheus
- C) Нет меток
- D) `for` ещё не выполнен

<details><summary>Ответ</summary>

**D.** Ожидали алерт слишком рано.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем `group_by`?

- A) Одно уведомление на группу
- B) Сортировать метрики
- C) Ускорить запросы
- D) Шифровать

<details><summary>Ответ</summary>

**A.** Меньше шума.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает inhibit-правило в примере?

- A) Отключает Alertmanager
- B) Глушит алерты датацентра, если он лежит целиком
- C) Удаляет метрики
- D) Повышает severity

<details><summary>Ответ</summary>

**B.** Следствия не нужны.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем поймать исчезнувшую метрику?

- A) `topk()`
- B) `sum()`
- C) `absent()`
- D) `rate()`

<details><summary>Ответ</summary>

**C.** Обычное выражение вернёт пустоту.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что происходит с `for` при мигающем условии?

- A) Накапливается
- B) Алерт срабатывает сразу
- C) Ничего
- D) Счётчик начинается заново

<details><summary>Ответ</summary>

**D.** Нужно непрерывно.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем `keep_firing_for`?

- A) Не снимать алерт из-за короткого перерыва
- B) Быстрее будить
- C) Хранить в TSDB
- D) Повторять уведомление

<details><summary>Ответ</summary>

**A.** Против дребезга.
→ [Экспертная](expert.ru.md)

</details>
