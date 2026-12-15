---
title: "Квиз: производительность"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
status: draft
updated: 2026-12-15
---

# Квиз: производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что показывает `ToQueryString()`?

- A) результат запроса
- B) SQL запроса без выполнения
- C) план выполнения
- D) число строк

<details><summary>Ответ</summary>

**B.** Включая `.param set @min 10` для переменной.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько столбцов читает `Select(p => new { p.Name, p.Price })`?

- A) все пять
- B) два
- C) один
- D) ни одного

<details><summary>Ответ</summary>

**B.** `Name, Price` против пяти у сущности.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько записей в трекере после `AsNoTracking().ToList()` шести товаров?

- A) 6
- B) 0
- C) 1
- D) зависит от ключей

<details><summary>Ответ</summary>

**B.** `0`, у обычного запроса — `6`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько команд в цикле с запросом на заказ при пяти заказах?

- A) 1
- B) 6
- C) 12
- D) 0

<details><summary>Ответ</summary>

**B.** Один запрос заказов и по одному на каждый из пяти (проверено: `6`).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько раз компилируется запрос с тремя разными литеральными константами?

- A) один раз
- B) три раза
- C) ни разу
- D) два раза

<details><summary>Ответ</summary>

**B.** Константа входит в форму запроса.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что происходит с переменной в запросе?

- A) вставляется константой
- B) становится параметром
- C) игнорируется
- D) вызывает ошибку

<details><summary>Ответ</summary>

**B.** Поэтому запрос компилируется один раз.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где хранить делегат `EF.CompileQuery`?

- A) в локальной переменной метода
- B) в `static readonly` поле
- C) в контексте
- D) в `Session`

<details><summary>Ответ</summary>

**B.** Делегат строится один раз и используется повторно.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт скомпилированный `SingleOrDefault` для несуществующего ключа?

- A) исключение
- B) `null`
- C) пустую сущность
- D) `0`

<details><summary>Ответ</summary>

**B.** Как и обычный `SingleOrDefault`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Где живёт кэш запросов?

- A) в каждом контексте
- B) в сервис-провайдере
- C) в базе
- D) в файле

<details><summary>Ответ</summary>

**B.** Второй контекст не компилирует запрос заново: `(1, 0)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что вернёт повторный `CreateDbContext` из пула после `Dispose`?

- A) новый экземпляр
- B) тот же экземпляр с очищенным трекером
- C) ошибку
- D) экземпляр с прежними сущностями

<details><summary>Ответ</summary>

**B.** Проверено: `(True, 0)`.
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Почему пагинация по ключу быстрее `Skip` на поздних страницах?

- A) использует кэш
- B) условие `Id > last` использует индекс и не проходит пропущенные строки
- C) меньше столбцов
- D) это не так

<details><summary>Ответ</summary>

**B.** `OFFSET` заставляет базу пройти пропускаемые строки.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что означает `SCAN Products` в плане SQLite?

- A) поиск по индексу
- B) полный проход таблицы
- C) кэш
- D) ошибку

<details><summary>Ответ</summary>

**B.** Против `SEARCH ... USING INDEX` при индексе на `Name`.
→ [Экспертная](expert.ru.md)

</details>
