---
title: "Квиз: безопасность"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нужно для входа?

- A) `DBA`
- B) `CREATE TABLE`
- C) `SELECT ANY TABLE`
- D) `CREATE SESSION`

<details><summary>Ответ</summary>

**D.** Право входа.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое роль?

- A) Набор прав
- B) Пользователь
- C) Таблица
- D) Схема

<details><summary>Ответ</summary>

**A.** Группировка.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что получит `UPDATE` без права?

- A) Зависание
- B) ORA-41900
- C) Успех
- D) Пустой результат

<details><summary>Ответ</summary>

**B.** Как в примере.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что шифрует TDE?

- A) Тексты SQL в приложении
- B) Сеть всегда
- C) Данные на диске
- D) Пароли клиентов

<details><summary>Ответ</summary>

**C.** Файлы.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает политика VPD?

- A) Удаляет строки
- B) Шифрует столбец
- C) Выдаёт роль
- D) Добавляет условие к запросу

<details><summary>Ответ</summary>

**D.** Прозрачно для приложения.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как разрешить одно конкретное изменение?

- A) `EXECUTE` на процедуру
- B) `UPDATE ANY TABLE`
- C) Роль `DBA`
- D) `PUBLIC`

<details><summary>Ответ</summary>

**A.** Процедура с правами владельца.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Попадёт ли откатанный `DELETE` в аудит?

- A) Только ошибка
- B) Да
- C) Нет
- D) Только при `COMMIT`

<details><summary>Ответ</summary>

**B.** Аудит независим от транзакции.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Роли в definer-процедуре…

- A) действуют для `SELECT`
- B) зависят от профиля
- C) не действуют
- D) действуют

<details><summary>Ответ</summary>

**C.** Нужны прямые права.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что даёт `GRANT SELECT ANY TABLE ON SCHEMA`?

- A) Все таблицы базы
- B) Только существующие
- C) Только словарь
- D) И будущие таблицы схемы

<details><summary>Ответ</summary>

**D.** Право на схему.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Кто не ограничен VPD?

- A) `SYS`
- B) `app_reader`
- C) Любая роль
- D) Владелец сеанса

<details><summary>Ответ</summary>

**A.** И `EXEMPT ACCESS POLICY`.
→ [Экспертная](expert.ru.md)

</details>
