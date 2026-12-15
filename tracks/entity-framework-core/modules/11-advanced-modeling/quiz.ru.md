---
title: "Квиз: продвинутое моделирование"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
status: draft
updated: 2026-12-15
---

# Квиз: продвинутое моделирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как называются столбцы владеемого `Home` в таблице `Clients`?

- A) `Street`, `City`
- B) `Home_Street`, `Home_City`
- C) `HomeStreet`, `HomeCity`
- D) отдельная таблица

<details><summary>Ответ</summary>

**B.** Префикс по имени навигации (проверено).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Нужен ли `Include` для владеемого типа?

- A) да
- B) нет, он загружается с владельцем
- C) только в TPH
- D) только для коллекций

<details><summary>Ответ</summary>

**B.** `Home.City == "London"` без `Include`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что лежит в столбце `Tier` при `HasConversion<string>()` и значении `Tier.Gold`?

- A) `1`
- B) `"Gold"`
- C) `"gold"`
- D) `NULL`

<details><summary>Ответ</summary>

**B.** Проверено сырым SQL.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Есть ли у теневого свойства член в CLR-классе?

- A) да
- B) нет
- C) только в `record`
- D) только `internal`

<details><summary>Ответ</summary>

**B.** Доступ через `EF.Property` и `Entry`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какая стратегия наследования по умолчанию?

- A) TPT
- B) TPC
- C) TPH
- D) нет, нужно указывать

<details><summary>Ответ</summary>

**C.** TPH: одна таблица и `Discriminator`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Сколько таблиц у иерархии из `Payment` и двух наследников при TPC?

- A) 1
- B) 2
- C) 3
- D) 4

<details><summary>Ответ</summary>

**B.** Только конкретные типы (проверено: `CardPayment`, `CashPayment`).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем TPT дороже TPH при выборке наследника?

- A) шире строка
- B) требует соединения таблиц
- C) нет индексов
- D) использует `UNION`

<details><summary>Ответ</summary>

**B.** `LEFT JOIN "CardPayment"` (проверено).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🔴 Что делает безымянный `IgnoreQueryFilters()` с несколькими фильтрами?

- A) отключает один
- B) отключает все
- C) ничего
- D) исключение

<details><summary>Ответ</summary>

**B.** Поэтому используйте имена фильтров.
→ [Экспертная](expert.ru.md)

</details>

## 9. 🔴 Действует ли глобальный фильтр на `ExecuteUpdate`?

- A) нет
- B) да
- C) только на `ExecuteDelete`
- D) зависит от провайдера

<details><summary>Ответ</summary>

**B.** Проверено: обновлена только видимая строка.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему мягкое удаление требует внимания к уникальным индексам?

- A) индексы выключаются фильтром
- B) индекс видит скрытые строки
- C) индексы не поддерживают `bool`
- D) это не нужно

<details><summary>Ответ</summary>

**B.** Нужен фильтруемый индекс или составной ключ.
→ [Экспертная](expert.ru.md)

</details>
