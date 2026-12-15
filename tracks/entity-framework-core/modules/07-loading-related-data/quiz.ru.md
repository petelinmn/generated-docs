---
title: "Квиз: загрузка связанных данных"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
status: draft
updated: 2026-12-15
---

# Квиз: загрузка связанных данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Заполнится ли `customer.Orders` без `Include`?

- A) да, при первом обращении
- B) нет, она пуста
- C) да, но только для обязательных связей
- D) зависит от провайдера

<details><summary>Ответ</summary>

**B.** EF Core не делает скрытых запросов; без загрузки коллекция пуста.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько команд отправляет `Include(c => c.Orders).ThenInclude(o => o.Lines)` в одиночном режиме?

- A) одну
- B) две
- C) три
- D) по числу строк

<details><summary>Ответ</summary>

**A.** Один запрос с `JOIN` (проверено: `(3, 1)`).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как узнать, загружена ли навигация, не обращаясь к ней?

- A) `Count == 0`
- B) `Entry(e).Collection(...).IsLoaded`
- C) `context.IsLoaded(e)`
- D) никак

<details><summary>Ответ</summary>

**B.** До `Load()` — `false`, после — `true`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `Include` после `Select` в проекцию?

- A) загружает связи
- B) выбрасывает исключение
- C) игнорируется
- D) превращает запрос в раздельный

<details><summary>Ответ</summary>

**C.** Форму результата задаёт проекция.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько команд у цикла по трём клиентам с запросом заказов на каждом?

- A) 1
- B) 3
- C) 4
- D) 6

<details><summary>Ответ</summary>

**C.** `1 + N` = 4 (проблема N+1, проверено).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как посчитать заказы всех клиентов одной командой?

- A) `foreach` с `Count`
- B) проекция `Select(c => c.Orders.Count)`
- C) `Include` и `Count()` в памяти по каждому
- D) нельзя

<details><summary>Ответ</summary>

**B.** Агрегат выполняет база: `[2, 2, 1]` одной командой.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько команд даёт `AsSplitQuery` с `Orders` и `Lines`?

- A) 1
- B) 2
- C) 3
- D) 5

<details><summary>Ответ</summary>

**C.** Одна на клиентов и по одной на каждую коллекцию (проверено: 3).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нужно для ленивой загрузки через прокси? (несколько)

- A) пакет `Proxies` и `UseLazyLoadingProxies()`
- B) `virtual`-навигации
- C) `sealed`-классы
- D) `AsNoTracking()`

<details><summary>Ответ</summary>

**A, B.** Запечатанные классы проксировать нельзя.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 В чём слабость `AsSplitQuery`?

- A) медленнее на `LEFT JOIN`
- B) нет единого снимка данных между командами
- C) не работает с `Include`
- D) отключает трекер

<details><summary>Ответ</summary>

**B.** Данные могут измениться между командами.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что вернёт цикл `Select(d => d.Emps.Count)` без прокси?

- A) верные размеры
- B) нули, запросов нет
- C) исключение
- D) `null`

<details><summary>Ответ</summary>

**B.** Проверено: `[0]` и одна команда.
→ [Экспертная](expert.ru.md)

</details>
