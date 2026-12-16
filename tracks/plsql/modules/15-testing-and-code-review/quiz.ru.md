---
title: "Квиз: тестирование и code review"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
status: draft
updated: 2026-12-16
---

# Квиз: тестирование и code review

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает тест после проверки?

- A) Удаляет схему
- B) Перезапускает базу
- C) Откатывает изменения
- D) Фиксирует

<details><summary>Ответ</summary>

**C.** Изоляция.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Фреймворк тестов PL/SQL?

- A) JUnit
- B) pytest
- C) xUnit
- D) utPLSQL

<details><summary>Ответ</summary>

**D.** Стандарт сообщества.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что проверять в `discount`?

- A) Границу 100
- B) Имя файла
- C) Цвет
- D) Версию клиента

<details><summary>Ответ</summary>

**A.** Граничное значение.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где ошибки компиляции?

- A) `V$SQL`
- B) `USER_ERRORS`
- C) `USER_TABLES`
- D) `DUAL`

<details><summary>Ответ</summary>

**B.** Словарь.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что находит PL/Scope?

- A) Блокировки
- B) Права сети
- C) Неиспользуемые переменные
- D) Медленные диски

<details><summary>Ответ</summary>

**C.** Идентификаторы.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `$IF`?

- A) Проверку во время выполнения
- B) Цикл
- C) Транзакцию
- D) Ветки на этапе компиляции

<details><summary>Ответ</summary>

**D.** Условная компиляция.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему `COMMIT` мешает тестам?

- A) Откат невозможен
- B) Замедляет
- C) Ломает типы
- D) Даёт права

<details><summary>Ответ</summary>

**A.** Данные остаются.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 После `ALTER TABLE` зависимая процедура…

- A) перестаёт видеть права
- B) становится `INVALID`
- C) удаляется
- D) не меняется никогда

<details><summary>Ответ</summary>

**B.** Зависимости.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Тест исключения без провала после вызова…

- A) не компилируется
- B) откатывает схему
- C) проходит даже без исключения
- D) всегда падает

<details><summary>Ответ</summary>

**C.** Нужен явный провал.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что защищает `INSERT` от нового столбца?

- A) `PRAGMA UDF`
- B) `NOCOPY`
- C) `FORALL`
- D) Список столбцов

<details><summary>Ответ</summary>

**D.** Без списка нужны все значения.
→ [Экспертная](expert.ru.md)

</details>
