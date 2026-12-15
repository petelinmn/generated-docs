---
title: "Квиз: коммуникация"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
status: draft
updated: 2026-12-15
---

# Квиз: коммуникация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает таймаут вызова?

- A) сервер упал
- B) работа не выполнена
- C) исход неизвестен
- D) работа выполнена

<details><summary>Ответ</summary>

**C.** Запрос или ответ могли потеряться. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Из чего складывается «ровно один раз»?

- A) повторы и идемпотентная обработка
- B) одна отправка
- C) более быстрая сеть
- D) шифрование

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чем опасен повтор?

- A) ничем
- B) он медленный
- C) он шифруется
- D) он увеличивает нагрузку и может выполниться дважды

<details><summary>Ответ</summary>

**D.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как выбирать таймаут?

- A) наугад
- B) по распределению задержек (чуть выше хвоста)
- C) бесконечный
- D) 1 секунда всегда

<details><summary>Ответ</summary>

**B.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько запросов успешно выполнено при немедленных повторах в модели?

- A) 16 800
- B) 15 600
- C) 16 520
- D) 1 400

<details><summary>Ответ</summary>

**D.** Метастабильный сбой. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что спасло систему в модели?

- A) backoff + jitter + сброс устаревших запросов
- B) только backoff
- C) только больше повторов
- D) ничего

<details><summary>Ответ</summary>

**A.** 16 800 из 16 800. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько различных моментов повтора у 1000 клиентов без jitter?

- A) 1000
- B) 101
- C) 1
- D) 0

<details><summary>Ответ</summary>

**C.** Все возвращаются одновременно. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает выключатель в состоянии open?

- A) пропускает все вызовы
- B) быстро отказывает без вызова
- C) повторяет вызов
- D) закрывается сам

<details><summary>Ответ</summary>

**B.** Вызовы 3–5. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что передаётся по цепочке вызовов вместо таймаута на каждом звене?

- A) ключ
- B) хеш
- C) токен
- D) дедлайн

<details><summary>Ответ</summary>

**D.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Сколько попыток возможно при 3 повторах на 3 уровнях?

- A) 9
- B) 27
- C) 6
- D) 3

<details><summary>Ответ</summary>

**B.** Перемножаются. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Зачем LIFO под перегрузкой?

- A) быстрее
- B) проще
- C) обслуживает свежие запросы, которых клиент ещё ждёт
- D) безопаснее для данных

<details><summary>Ответ</summary>

**C.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 На что должен срабатывать ключ идемпотентности?

- A) на логическую операцию, а не на попытку
- B) на каждую попытку
- C) на сервер
- D) на сеть

<details><summary>Ответ</summary>

**A.** См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
