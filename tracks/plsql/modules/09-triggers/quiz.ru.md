---
title: "Квиз: триггеры"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: триггеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где можно изменить `:NEW`?

- A) `BEFORE … FOR EACH ROW`
- B) `AFTER … FOR EACH ROW`
- C) Операторный триггер
- D) Нигде

<details><summary>Ответ</summary>

**A.** До записи.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 `:OLD` при вставке?

- A) Ноль
- B) `NULL`
- C) Новое значение
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Прежней строки нет.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `UPDATE OF salary`?

- A) Запрещает изменение
- B) Добавляет столбец
- C) Срабатывает только при изменении столбца
- D) Меняет столбец

<details><summary>Ответ</summary>

**C.** Фильтр по столбцу.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что с аудитом триггера после `ROLLBACK`?

- A) Остаётся
- B) Фиксируется
- C) Дублируется
- D) Отменяется

<details><summary>Ответ</summary>

**D.** Одна транзакция.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Операторный триггер при `UPDATE` без строк?

- A) Срабатывает
- B) Не срабатывает
- C) Даёт ошибку
- D) Зависит от `WHEN`

<details><summary>Ответ</summary>

**A.** Один раз на оператор.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 ORA-04091 — это…

- A) дубликат ключа
- B) чтение мутирующей таблицы
- C) нет прав
- D) невалидный триггер

<details><summary>Ответ</summary>

**B.** Из строчного триггера.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для изменения через соединяющее представление с произвольной логикой?

- A) `WHEN`
- B) Ничего
- C) `INSTEAD OF`
- D) `BEFORE` на таблице

<details><summary>Ответ</summary>

**C.** Замещает DML.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Триггер скомпилирован с ошибкой. Что с DML?

- A) Работает без триггера
- B) Ждёт
- C) Триггер удаляется
- D) Падает с ORA-04098

<details><summary>Ответ</summary>

**D.** Нужна перекомпиляция.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Защищает ли проверка суммы в триггере от двух сеансов?

- A) Нет без блокировки
- B) Да всегда
- C) Только в `BEFORE`
- D) Только compound

<details><summary>Ответ</summary>

**A.** Чужие изменения не видны.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему строчный триггер может сработать дважды на строку?

- A) Из-за `WHEN`
- B) Сервер перезапускает оператор
- C) Ошибка клиента
- D) Из-за индекса

<details><summary>Ответ</summary>

**B.** Write consistency.
→ [Экспертная](expert.ru.md)

</details>
