---
title: "Квиз: курсоры и Shared Pool"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
status: draft
updated: 2026-12-16
---

# Квиз: курсоры и Shared Pool

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранятся разобранные запросы?

- A) В undo
- B) В файле приложения
- C) В Shared Pool
- D) В redo

<details><summary>Ответ</summary>

**C.** Это часть SGA.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что дают связанные переменные?

- A) Только красоту кода
- B) Отключение оптимизатора
- C) Шифрование
- D) Переиспользование курсора и защиту от инъекций

<details><summary>Ответ</summary>

**D.** Значение не входит в текст.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Различаются ли курсоры из-за лишнего пробела?

- A) Да
- B) Нет
- C) Только в PL/SQL
- D) Только с индексом

<details><summary>Ответ</summary>

**A.** Сравнивается текст.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что дорого в первую очередь?

- A) `COMMIT` без изменений
- B) Жёсткий разбор
- C) Мягкий разбор
- D) Присваивание переменной

<details><summary>Ответ</summary>

**B.** Нужна оптимизация и защёлки.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что такое bind peeking?

- A) Чтение чужих данных
- B) Проверка прав
- C) План строится под значение первого разбора
- D) Шифрование переменных

<details><summary>Ответ</summary>

**C.** Отсюда нестабильность при перекосе.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что означает `is_bind_aware = Y`?

- A) Переменных нет
- B) План заморожен
- C) Курсор недействителен
- D) Курсор выбирается по значению переменной

<details><summary>Ответ</summary>

**D.** Это adaptive cursor sharing.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `CURSOR_SHARING=FORCE`?

- A) Заменяет литералы переменными
- B) Запрещает литералы ошибкой
- C) Очищает пул
- D) Отключает разбор

<details><summary>Ответ</summary>

**A.** Появляются `:"SYS_B_0"`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что происходит с курсором после `ALTER TABLE`?

- A) Блокирует базу
- B) Инвалидируется
- C) Остаётся
- D) Удаляет таблицу

<details><summary>Ответ</summary>

**B.** Следующий запуск разберёт заново.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему один запрос имеет три дочерних курсора?

- A) Ошибка словаря
- B) Три индекса
- C) Adaptive cursor sharing или разное окружение
- D) Три пользователя всегда

<details><summary>Ответ</summary>

**C.** Причины видны в `V$SQL_SHARED_CURSOR`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Типичная причина ORA-04031 при литералах?

- A) Мало undo
- B) Нет индекса
- C) Мало redo
- D) Shared Pool забит одноразовыми курсорами

<details><summary>Ответ</summary>

**D.** Связанные переменные решают.
→ [Экспертная](expert.ru.md)

</details>
