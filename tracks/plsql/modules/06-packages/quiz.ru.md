---
title: "Квиз: пакеты"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
status: draft
updated: 2026-12-16
---

# Квиз: пакеты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое спецификация пакета?

- A) Копия таблицы
- B) Журнал
- C) Только комментарии
- D) Публичный интерфейс

<details><summary>Ответ</summary>

**D.** Тело содержит реализацию.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Можно ли извне вызвать подпрограмму, объявленную только в теле?

- A) Нет
- B) Да
- C) Только владельцу через точку
- D) Только из SQL

<details><summary>Ответ</summary>

**A.** Она приватна.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как вызвать подпрограмму пакета?

- A) `CALL package name`
- B) `package.name`
- C) `name@package`
- D) `package::name`

<details><summary>Ответ</summary>

**B.** Через точку.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое перегрузка?

- A) Повторная компиляция
- B) Слишком долгий вызов
- C) Одно имя, разные параметры
- D) Два пакета с одним именем

<details><summary>Ответ</summary>

**C.** Выбор по аргументам.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Переменная пакета после `ROLLBACK`…

- A) обнуляется
- B) становится `NULL`
- C) вызывает ошибку
- D) сохраняет значение

<details><summary>Ответ</summary>

**D.** Она не транзакционна.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Кто видит значение переменной пакета?

- A) Только этот сеанс
- B) Все сеансы
- C) Только DBA
- D) Все после `COMMIT`

<details><summary>Ответ</summary>

**A.** Своя копия на сессию.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Замена только тела…

- A) невозможна
- B) не инвалидирует вызывающих
- C) удаляет вызывающих
- D) инвалидирует все объекты схемы

<details><summary>Ответ</summary>

**B.** Они зависят от спецификации.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Когда сработает блок инициализации?

- A) При каждом вызове
- B) При `COMMIT`
- C) При первом обращении в сеансе
- D) При компиляции

<details><summary>Ответ</summary>

**C.** Один раз на сессию.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Вызов `fmt.show(NULL)` при трёх перегрузках?

- A) Выберет первую
- B) Вернёт `NULL`
- C) ORA-04068
- D) PLS-00307, неоднозначность

<details><summary>Ответ</summary>

**D.** Нужен явный тип.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что означает ORA-04068?

- A) Состояние пакета отброшено
- B) Нет прав
- C) Пакет не найден
- D) Deadlock

<details><summary>Ответ</summary>

**A.** После перекомпиляции.
→ [Экспертная](expert.ru.md)

</details>
