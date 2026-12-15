---
title: "Квиз: отслеживание изменений"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
status: draft
updated: 2026-12-15
---

# Квиз: отслеживание изменений

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько записей в трекере после `context.Products.AsNoTracking().ToList()`?

- A) по числу товаров
- B) 0
- C) 1
- D) зависит от `Include`

<details><summary>Ответ</summary>

**B.** Без трекера записей нет (проверено: `0`, а с трекером — `6`).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Один и тот же `Robot` дважды в одном контексте: `ReferenceEquals`?

- A) `true`
- B) `false`
- C) зависит от провайдера
- D) исключение

<details><summary>Ответ</summary>

**A.** Идентичность: одна строка — один объект на контекст.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько команд у двух вызовов `Find(1)` подряд?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Ответ</summary>

**B.** Второй вызов берёт объект из трекера.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернёт `SaveChanges()` после изменения сущности из `AsNoTracking`?

- A) 1
- B) 0
- C) исключение
- D) число свойств

<details><summary>Ответ</summary>

**B.** Изменение не отслеживается (проверено: `0`).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт `SetValues(dto)` для `UPDATE`?

- A) все столбцы
- B) только отличающиеся
- C) только ключ
- D) ничего

<details><summary>Ответ</summary>

**B.** Проверено: изменилась цена — в `SET` один столбец.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает `Reload()`?

- A) сохраняет изменения
- B) перечитывает строку и сбрасывает правки
- C) очищает трекер
- D) закрывает контекст

<details><summary>Ответ</summary>

**B.** Проверено: `(99, 25, Unchanged)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько экземпляров клиентов у `AsNoTracking().Include(o => o.Customer)` для 5 заказов трёх клиентов?

- A) 3
- B) 5
- C) 1
- D) 0

<details><summary>Ответ</summary>

**B.** По одному на заказ; `...WithIdentityResolution` даёт 3.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какое событие приходит при загрузке сущности запросом?

- A) `StateChanged`
- B) `Tracked`
- C) оба
- D) никакого

<details><summary>Ответ</summary>

**B.** `Tracked`; `StateChanged` — только при дальнейших переходах.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Какое состояние покажет `Entry(e).State` после правки, если `AutoDetectChangesEnabled = false`?

- A) `Modified`
- B) `Unchanged` до `DetectChanges()`
- C) `Detached`
- D) исключение

<details><summary>Ответ</summary>

**B.** Проверено: `(Unchanged, Modified)` после явного вызова.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем опасен долгоживущий контекст?

- A) ничем
- B) трекер растёт и держит устаревшие объекты
- C) он закрывается сам
- D) запросы выполняются медленнее на сервере

<details><summary>Ответ</summary>

**B.** Все загруженные сущности остаются в памяти; используйте короткие контексты или `Clear()`.
→ [Экспертная](expert.ru.md)

</details>
